using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using SigortaAcentesi.Data.Ayarlar;
using SigortaAcentesi.Domain.Arayuzler;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Filtreler;
using SigortaAcentesi.Domain.Modeller;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.Domain.Yardimcilar;

namespace SigortaAcentesi.Business.YapayZeka;

/// <summary>
/// Google Gemini'yi OpenAI uyumlu "chat/completions" uç noktası üzerinden HttpClient ile çağırır.
/// Adres, model, anahtar ve zaman aşımı appsettings.json'un YapayZeka bölümünden gelir.
/// Yapay zekadan her zaman JSON istenir; yanıt doğrulanıp alan nesnelerine çevrilir.
/// Ağ, anahtar, kota, zaman aşımı ve bozuk yanıt hataları YapayZekaException'a dönüştürülür.
/// </summary>
public class GeminiYapayZekaServisi : IYapayZekaServisi
{
    // Tek HttpClient tüm uygulama boyunca kullanılır; zaman aşımı her istekte ayrıca uygulanır.
    private static readonly HttpClient Istemci = new() { Timeout = Timeout.InfiniteTimeSpan };

    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    // Geçici sunucu hatalarında (5xx, örnek: 503 yoğunluk) ilk istek + 2 yeniden deneme; aralarında 2 saniye beklenir.
    private const int EnFazlaDeneme = 3;

    /// <summary>"Acil", "yakında bitecek" gibi ifadelerin karşılığı: bitişine en fazla bu kadar gün kalmış poliçeler.</summary>
    public const int AcilGun = 15;
    private static readonly TimeSpan YenidenDenemeBeklemesi = TimeSpan.FromSeconds(2);

    private static readonly JsonSerializerOptions JsonSecenekleri = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
        AllowTrailingCommas = true
    };

    private readonly YapayZekaAyarlari _ayarlar;

    public GeminiYapayZekaServisi(YapayZekaAyarlari ayarlar)
    {
        _ayarlar = ayarlar;
    }

    public bool HazirMi => _ayarlar.AnahtarGirilmisMi;

    private int ZamanAsimiSaniye => Math.Clamp(_ayarlar.ZamanAsimiSaniye, 5, 300);

    public async Task<PoliceFiltresi> PoliceFiltresiOlusturAsync(string soru, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(soru))
        {
            throw new YapayZekaException("Lütfen bir soru yazın. Örnek: \"İzmir'deki süresi dolmuş kasko poliçeleri\"");
        }

        FiltreYaniti yanit = await JsonYanitAlAsync<FiltreYaniti>(FiltreTalimati(), soru.Trim(), iptal);
        PoliceFiltresi filtre = FiltreyeCevir(yanit);
        if (filtre.BosMu)
        {
            throw new YapayZekaException(
                "Sorudan bir arama ölçütü çıkarılamadı. Örnek: \"30 gün içinde bitecek trafik poliçeleri\", " +
                "\"primi 20 bin liradan fazla olan kaskolar\", \"Ayşe Yıldız'ın poliçeleri\".");
        }

        return filtre;
    }

    public async Task<HatirlatmaMesaji> HatirlatmaMesajiOlusturAsync(Police police, CancellationToken iptal = default)
    {
        HatirlatmaYaniti yanit = await JsonYanitAlAsync<HatirlatmaYaniti>(HatirlatmaTalimati(), PoliceBilgisi(police), iptal);
        if (string.IsNullOrWhiteSpace(yanit.Sms) || string.IsNullOrWhiteSpace(yanit.EpostaKonusu) ||
            string.IsNullOrWhiteSpace(yanit.EpostaMetni))
        {
            throw new YapayZekaException("Yapay zeka eksik bir mesaj döndürdü. Lütfen tekrar deneyin.");
        }

        return new HatirlatmaMesaji
        {
            Sms = yanit.Sms.Trim(),
            EpostaKonusu = yanit.EpostaKonusu.Trim(),
            EpostaMetni = yanit.EpostaMetni.Trim()
        };
    }

    // ---- İstek ve hata yönetimi ----

    /// <summary>Sohbet isteğini gönderir ve modelin JSON yanıtını T türüne çevirir.</summary>
    private async Task<T> JsonYanitAlAsync<T>(string talimat, string mesaj, CancellationToken iptal) where T : class
    {
        if (!HazirMi)
        {
            throw new YapayZekaException(
                "Yapay zeka API anahtarı girilmemiş. appsettings.json dosyasındaki \"YapayZeka\" bölümünde " +
                "ApiAnahtari alanına Gemini anahtarınızı yazıp uygulamayı yeniden başlatın.");
        }

        if (!Uri.TryCreate(_ayarlar.BaseUrl, UriKind.Absolute, out Uri? adres) || string.IsNullOrWhiteSpace(_ayarlar.Model))
        {
            throw new YapayZekaException("appsettings.json dosyasında yapay zeka adresi (BaseUrl) ya da model adı (Model) eksik veya hatalı.");
        }

        var govde = new
        {
            model = _ayarlar.Model,
            temperature = 0.3,
            response_format = new { type = "json_object" },
            messages = new[]
            {
                new { role = "system", content = talimat },
                new { role = "user", content = mesaj }
            }
        };

        using var sure = CancellationTokenSource.CreateLinkedTokenSource(iptal);
        sure.CancelAfter(TimeSpan.FromSeconds(ZamanAsimiSaniye));

        string yanitMetni;
        try
        {
            for (int deneme = 1; ; deneme++)
            {
                using var istek = new HttpRequestMessage(HttpMethod.Post, adres) { Content = JsonContent.Create(govde) };
                istek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _ayarlar.ApiAnahtari);

                using HttpResponseMessage yanit = await Istemci.SendAsync(istek, sure.Token);
                yanitMetni = await yanit.Content.ReadAsStringAsync(sure.Token);
                if (yanit.IsSuccessStatusCode)
                {
                    break;
                }

                // Servis geçici olarak meşgulse (HTTP 5xx, örnek: 503) 2 saniye arayla 2 kez daha denenir.
                if (yanit.StatusCode >= HttpStatusCode.InternalServerError && deneme < EnFazlaDeneme)
                {
                    await Task.Delay(YenidenDenemeBeklemesi, sure.Token);
                    continue;
                }

                throw HttpHatasi(yanit.StatusCode, yanitMetni);
            }
        }
        catch (OperationCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new YapayZekaException(
                $"Yapay zeka {ZamanAsimiSaniye} saniye içinde yanıt vermedi (zaman aşımı). Biraz sonra tekrar deneyin.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new YapayZekaException(
                "Yapay zeka servisine bağlanılamadı. İnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
        }

        return JsonCoz<T>(MesajIcerigi(yanitMetni));
    }

    /// <summary>Başarısız HTTP yanıtını kullanıcının anlayacağı bir nedene çevirir.</summary>
    private YapayZekaException HttpHatasi(HttpStatusCode kod, string govde)
    {
        string servisMesaji = ServisHataMesaji(govde);
        bool anahtarHatasi = kod == HttpStatusCode.Unauthorized ||
            govde.Contains("API_KEY_INVALID", StringComparison.OrdinalIgnoreCase) ||
            govde.Contains("API key not valid", StringComparison.OrdinalIgnoreCase);
        bool faturaHatasi = govde.Contains("billing", StringComparison.OrdinalIgnoreCase);

        string mesaj = anahtarHatasi
            ? "Yapay zeka API anahtarı geçersiz. appsettings.json dosyasındaki ApiAnahtari değerini kontrol edin."
            : faturaHatasi
            ? "Bu API anahtarının bağlı olduğu Google projesinde Gemini kullanımı kapalı\n" +
              "(ücretsiz katman yok ya da faturalandırma ayarlanmamış).\n\n" +
              "Google AI Studio'dan faturalandırmayı açın ya da başka bir projenin anahtarını\n" +
              "appsettings.json dosyasındaki ApiAnahtari alanına yazın."
            : kod switch
            {
                HttpStatusCode.Forbidden =>
                    $"Yapay zeka erişimi reddedildi (HTTP 403). Anahtarın bu model için yetkisi olmayabilir. {servisMesaji}".Trim(),
                HttpStatusCode.TooManyRequests =>
                    "Yapay zeka kullanım kotası doldu ya da çok sık istek gönderildi. Bir süre bekleyip tekrar deneyin.",
                HttpStatusCode.NotFound =>
                    $"\"{_ayarlar.Model}\" modeli ya da yapay zeka adresi bulunamadı. appsettings.json dosyasındaki Model ve BaseUrl değerlerini kontrol edin.",
                >= HttpStatusCode.InternalServerError =>
                    $"Yapay zeka servisi şu anda yanıt veremiyor (HTTP {(int)kod}, {EnFazlaDeneme} kez denendi). " +
                    "Servis yoğun olabilir; biraz sonra tekrar deneyin.",
                _ => $"Yapay zeka isteği reddedildi (HTTP {(int)kod}). {servisMesaji}".Trim()
            };

        return new YapayZekaException(mesaj);
    }

    /// <summary>Hata gövdesindeki "error.message" alanı (Gemini bazen diziyle sarar).</summary>
    private static string ServisHataMesaji(string govde)
    {
        try
        {
            using JsonDocument belge = JsonDocument.Parse(govde);
            JsonElement kok = belge.RootElement.ValueKind == JsonValueKind.Array && belge.RootElement.GetArrayLength() > 0
                ? belge.RootElement[0]
                : belge.RootElement;
            return kok.TryGetProperty("error", out JsonElement hata) && hata.TryGetProperty("message", out JsonElement m)
                ? m.GetString() ?? string.Empty
                : string.Empty;
        }
        catch (JsonException)
        {
            return string.Empty;
        }
    }

    /// <summary>OpenAI biçimindeki yanıttan modelin yazdığı metni alır: choices[0].message.content.</summary>
    private static string MesajIcerigi(string yanitMetni)
    {
        try
        {
            using JsonDocument belge = JsonDocument.Parse(yanitMetni);
            string? icerik = belge.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return string.IsNullOrWhiteSpace(icerik)
                ? throw new YapayZekaException("Yapay zeka boş bir yanıt döndürdü. Lütfen tekrar deneyin.")
                : icerik;
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or IndexOutOfRangeException or InvalidOperationException)
        {
            throw new YapayZekaException("Yapay zeka servisinden beklenmeyen biçimde bir yanıt geldi. Lütfen tekrar deneyin.", ex);
        }
    }

    /// <summary>Modelin metnindeki JSON nesnesini çözer; ```json bloğu ya da baştaki/sondaki açıklamalar atlanır.</summary>
    private static T JsonCoz<T>(string icerik) where T : class
    {
        int bas = icerik.IndexOf('{');
        int son = icerik.LastIndexOf('}');
        try
        {
            if (bas < 0 || son <= bas)
            {
                throw new JsonException("Yanıtta JSON nesnesi yok.");
            }

            return JsonSerializer.Deserialize<T>(icerik[bas..(son + 1)], JsonSecenekleri)
                ?? throw new JsonException("Yanıt boş.");
        }
        catch (JsonException ex)
        {
            throw new YapayZekaException("Yapay zekanın yanıtı anlaşılamadı (bozuk JSON). Lütfen tekrar deneyin.", ex);
        }
    }

    // ---- Poliçe arama ----

    private static string FiltreTalimati()
    {
        // Göreli süreler kodda hesaplanıp talimata hazır sayı olarak yazılır; yapay zekanın tarih hesabına güvenilmez.
        DateTime bugun = DateTime.Today;
        int aySonunaKalan = DateTime.DaysInMonth(bugun.Year, bugun.Month) - bugun.Day;
        int haftaSonunaKalan = ((int)DayOfWeek.Sunday - (int)bugun.DayOfWeek + 7) % 7;
        return $$"""
            Sen bir sigorta acentesinin poliçe takip programında arama asistanısın.
            Kullanıcının Türkçe sorusunu aşağıdaki JSON nesnesine çevir. Yalnızca JSON döndür, açıklama yazma.
            Soruda geçmeyen alanları null bırak, tahmin etme.

            {
              "turler": [],
              "yenilemeDurumu": null,
              "gunIcindeBitenler": null,
              "suresiDolanlarDahil": false,
              "enAzPrim": null,
              "enCokPrim": null,
              "il": null,
              "musteriAdi": null
            }

            Kurallar:
            - turler: "Kasko", "Trafik", "Konut", "Saglik" değerlerinden oluşan dizi. "araç/araba sigortası" -> ["Kasko","Trafik"],
              "ev/konut/DASK" -> ["Konut"], "sağlık" -> ["Saglik"]. Tür belirtilmemişse boş dizi.
            - yenilemeDurumu: "SuresiDoldu" (süresi dolmuş, bitmiş, geçmiş), "Yaklasiyor" (yenilemesi yaklaşan),
              "Aktif" (bitişine 30 günden fazla olan, yürürlükte uzun süre devam eden), "Yenilendi" (yenilenmiş, yenilemesi
              yapılmış), "Iptal" (iptal edilmiş) ya da null.
              Yalnızca soruda bu durumlardan biri açıkça geçiyorsa doldur. Soruda bir süre ("bu ay", "15 gün içinde", "acil")
              verilmişse onu gunIcindeBitenler'e yaz ve yenilemeDurumu'nu null bırak.
            - gunIcindeBitenler: bitişine en fazla kaç gün kalmış poliçeler. Bugün {{bugun.ToString("d MMMM yyyy dddd", Turkce)}}.
              Şu ifadeleri tam olarak bu sayılara çevir:
                "X gün içinde biten/bitecek" -> X
                "acil", "acilen", "acil yenilenecek" -> {{AcilGun}} ve suresiDolanlarDahil = true
                "yakında bitecek", "yakında yenilenecek", "süresi bitmek üzere" -> {{AcilGun}}
                "bu hafta" -> {{haftaSonunaKalan}} (pazar gününe kadar)
                "bu ay" -> {{aySonunaKalan}} (ayın son gününe kadar)
                "2 hafta" -> 14, "önümüzdeki ay" / "1 ay" -> 30
              Sayı olarak yaz. Soruda süre yoksa null.
            - suresiDolanlarDahil: true yalnızca "acil" anlamındaki sorularda (süresi zaten dolmuş poliçeler en aciliyle
              birlikte listelensin diye). Diğer tüm durumlarda false.
            - enAzPrim / enCokPrim: Türk lirası tutar, sayı olarak ("10 bin" -> 10000, "fazla/üzeri" -> enAzPrim, "az/altı" -> enCokPrim).
            - Belirsiz ifadelerden sayı uydurma: "pahalı", "ucuz", "yüksek primli", "düşük primli", "büyük", "küçük",
              "eski", "yeni" gibi kelimelerde tutar ya da gün TAHMİN ETME; ilgili alanı null bırak.
              Yalnızca soruda açıkça yazan sayıları ve yukarıdaki listedeki ifadeleri kullan.
            - il: Türkiye'deki bir il adı, Türkçe karakterlerle ("izmir" -> "İzmir"). Yoksa null.
            - musteriAdi: soruda adı geçen kişinin adı ve/veya soyadı, ek almadan ("Ayşe'nin" -> "Ayşe"). Yoksa null.
            """;
    }

    private static PoliceFiltresi FiltreyeCevir(FiltreYaniti yanit)
    {
        var filtre = new PoliceFiltresi();

        foreach (string tur in yanit.Turler ?? [])
        {
            if (EnumBul<PoliceTuru>(tur) is PoliceTuru bulunan)
            {
                filtre.TurEkle(bulunan);
            }
        }

        filtre.YenilemeDurumu = EnumBul<YenilemeDurumu>(yanit.YenilemeDurumu);

        if (yanit.GunIcindeBitenler is decimal gun && gun >= 0 && gun <= PoliceFiltresi.EnFazlaGun)
        {
            filtre.GunIcindeBitenler = (int)Math.Round(gun);
            filtre.SuresiDolanlarDahil = yanit.SuresiDolanlarDahil == true;
        }

        // Yapay zekanın verdiği sınırlar doğrulanır: negatif olan atılır, ters verilmişse yer değiştirilir.
        decimal? enAz = yanit.EnAzPrim >= 0 ? yanit.EnAzPrim : null;
        decimal? enCok = yanit.EnCokPrim >= 0 ? yanit.EnCokPrim : null;
        if (enAz > enCok)
        {
            (enAz, enCok) = (enCok, enAz);
        }

        filtre.EnAzPrim = enAz;
        filtre.EnCokPrim = enCok;
        filtre.Il = yanit.Il;
        filtre.MusteriAdi = yanit.MusteriAdi;
        return filtre;
    }

    /// <summary>Metni enum değerine çevirir: kod adı ("Saglik") ya da Türkçe adı ("Sağlık") kabul edilir.</summary>
    private static TEnum? EnumBul<TEnum>(string? metin) where TEnum : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            return null;
        }

        string aranan = metin.Trim();
        foreach (TEnum deger in Enum.GetValues<TEnum>())
        {
            if (string.Equals(deger.ToString(), aranan, StringComparison.OrdinalIgnoreCase) ||
                string.Compare(deger.Metin(), aranan, Turkce, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) == 0)
            {
                return deger;
            }
        }

        return null;
    }

    // ---- Yenileme hatırlatması ----

    private static string HatirlatmaTalimati() =>
        """
        Sen bir sigorta acentesinde çalışan müşteri temsilcisisin. Müşteriye poliçe yenileme hatırlatması yazıyorsun.
        Kibar, sıcak ve kişisel ol; müşteriye adıyla ve "siz" diye hitap et. Türkçe ve doğru yazımla yaz.
        Türkçe karakterleri (ç, ğ, ı, İ, ö, ş, ü) mutlaka doğru kullan, hiçbir harfi ASCII karşılığına çevirme:
        "Sayın", "poliçeniz", "için", "Şahin" gibi yaz. SMS'te de aynı kural geçerlidir.
        Yalnızca verilen bilgileri kullan; fiyat, indirim ya da kampanya vaadi verme, bilgi uydurma.
        Süresi dolmuşsa poliçenin bittiğini ve teminatsız kalmamak için hemen yenilemeyi nazikçe hatırlat;
        bitmemişse kalan süreyi belirt ve yenileme için temsilciyle iletişime geçmeye davet et.

        Yalnızca şu JSON nesnesini döndür:
        {"sms": "...", "epostaKonusu": "...", "epostaMetni": "..."}

        - sms: en fazla 300 karakter, tek paragraf, sonunda temsilcinin adı ve telefonu.
        - epostaKonusu: kısa ve açık bir konu satırı.
        - epostaMetni: selamlama, 2-3 kısa paragraf ve imza (temsilcinin adı, telefonu, e-postası).
          Paragrafları \n\n ile ayır.
        """;

    /// <summary>Mesaj için gereken bilgiler. TC kimlik no, adres gibi gereksiz kişisel bilgiler gönderilmez.</summary>
    private static string PoliceBilgisi(Police police)
    {
        string kalan = police.KalanGun switch
        {
            < 0 => $"süresi {-police.KalanGun} gün önce doldu",
            0 => "bugün bitiyor",
            _ => $"bitişine {police.KalanGun} gün kaldı"
        };

        var bilgi = new StringBuilder();
        bilgi.AppendLine($"Bugünün tarihi: {DateTime.Today.ToString("d MMMM yyyy", Turkce)}");
        bilgi.AppendLine($"Müşteri: {police.Musteri?.TamAd ?? "Değerli müşterimiz"}");
        bilgi.AppendLine($"Poliçe: {police.TurAdi} poliçesi, numarası {police.PoliceNo}");
        bilgi.AppendLine($"Sigorta konusu: {police.OzetBilgi()}");
        bilgi.AppendLine($"Bitiş tarihi: {police.BitisTarihi.ToString("d MMMM yyyy", Turkce)} ({kalan})");
        bilgi.AppendLine($"Geçen dönemin primi: {police.Prim.ToString("n2", Turkce)} TL");
        if (police.Temsilci is Temsilci temsilci)
        {
            bilgi.AppendLine($"Temsilci: {temsilci.TamAd}, telefon {temsilci.TelefonBicimli}" +
                (temsilci.Eposta is null ? string.Empty : $", e-posta {temsilci.Eposta}"));
        }

        return bilgi.ToString();
    }
}
