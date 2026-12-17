using System.Globalization;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.Domain.Yardimcilar;

namespace SigortaAcentesi.Domain.Filtreler;

/// <summary>
/// Poliçe listesinde arama ölçütleri. Yapay zeka yalnızca kullanıcının cümlesini bu nesneye çevirir;
/// bir poliçenin ölçütlere uyup uymadığına <see cref="Uyuyor"/> karar verir (kurallar kodda, tahmin yok).
/// Boş bırakılan (null) ölçüt filtrelemeye katılmaz. Setter'lar geçersiz değeri kabul etmez.
/// </summary>
public class PoliceFiltresi
{
    public const int EnFazlaGun = 3650;

    private static readonly CompareInfo Turkce = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;

    private readonly HashSet<PoliceTuru> _turler = [];
    private int? _gunIcindeBitenler;
    private decimal? _enAzPrim;
    private decimal? _enCokPrim;
    private string? _il;
    private string? _musteriAdi;

    /// <summary>İstenen poliçe türleri; boşsa tüm türler.</summary>
    public IReadOnlyCollection<PoliceTuru> Turler => _turler;

    /// <summary>İstenen durum (Police.YenilemeDurumu); "süresi dolmuş" yenilenmiş poliçeleri kapsamaz.</summary>
    public YenilemeDurumu? YenilemeDurumu { get; set; }

    /// <summary>Bitişine en fazla bu kadar gün kalmış poliçeler (süresi dolmuşlar yalnızca SuresiDolanlarDahil ise).</summary>
    public int? GunIcindeBitenler
    {
        get => _gunIcindeBitenler;
        set => _gunIcindeBitenler = value is int gun
            ? Kontrol.Aralikta(gun, 0, EnFazlaGun, nameof(GunIcindeBitenler), "Gün sayısı")
            : null;
    }

    /// <summary>
    /// true ise GunIcindeBitenler'e ek olarak süresi dolmuş poliçeler de uyar ("acil": süresi dolmuş ya da
    /// birkaç gün içinde bitecek). GunIcindeBitenler boşsa etkisizdir.
    /// </summary>
    public bool SuresiDolanlarDahil { get; set; }

    public decimal? EnAzPrim
    {
        get => _enAzPrim;
        set
        {
            PrimAraliginiDenetle(value, _enCokPrim, nameof(EnAzPrim));
            _enAzPrim = value;
        }
    }

    public decimal? EnCokPrim
    {
        get => _enCokPrim;
        set
        {
            PrimAraliginiDenetle(_enAzPrim, value, nameof(EnCokPrim));
            _enCokPrim = value;
        }
    }

    public string? Il
    {
        get => _il;
        set => _il = Temizle(value);
    }

    /// <summary>Müşterinin adının ya da soyadının bir kısmı.</summary>
    public string? MusteriAdi
    {
        get => _musteriAdi;
        set => _musteriAdi = Temizle(value);
    }

    /// <summary>Hiç ölçüt yoksa true; boş filtre tüm poliçelere uyar.</summary>
    public bool BosMu => Olcutler().Count == 0;

    public void TurEkle(PoliceTuru tur) => _turler.Add(tur);

    /// <summary>Poliçe tüm ölçütlere uyuyorsa true.</summary>
    public bool Uyuyor(Police police)
    {
        // "Kaç gün içinde biten" ve "acil" soruları takip edilen poliçeler içindir; soruda o durum açıkça
        // istenmedikçe iptal edilmiş ve yenilenmiş poliçeler getirilmez.
        bool takipDisi = police.YenilemeDurumu is Enumlar.YenilemeDurumu.Iptal or Enumlar.YenilemeDurumu.Yenilendi;
        if (GunIcindeBitenler is not null && YenilemeDurumu is null && takipDisi)
        {
            return false;
        }

        return (_turler.Count == 0 || _turler.Contains(police.PoliceTuru))
            && (YenilemeDurumu is not { } durum || police.YenilemeDurumu == durum)
            && (GunIcindeBitenler is not { } gun || ((police.KalanGun >= 0 || SuresiDolanlarDahil) && police.KalanGun <= gun))
            && (EnAzPrim is not { } enAz || police.Prim >= enAz)
            && (EnCokPrim is not { } enCok || police.Prim <= enCok)
            && (Il is null || Iceriyor(police.Musteri?.Il, Il))
            && (MusteriAdi is null || Iceriyor(police.Musteri?.TamAd, MusteriAdi));
    }

    /// <summary>Dolu ölçütlerin Türkçe açıklamaları (arayüzdeki etiketler bunlardan oluşur).</summary>
    public Dictionary<FiltreOlcutu, string> Olcutler()
    {
        var olcutler = new Dictionary<FiltreOlcutu, string>();
        if (_turler.Count > 0)
        {
            olcutler[FiltreOlcutu.Tur] = string.Join(", ", _turler.Order().Select(t => t.Metin()));
        }

        if (YenilemeDurumu is { } durum)
        {
            olcutler[FiltreOlcutu.YenilemeDurumu] = durum.Metin();
        }

        if (GunIcindeBitenler is { } gun)
        {
            olcutler[FiltreOlcutu.GunIcindeBitenler] = SuresiDolanlarDahil
                ? $"Süresi dolmuş veya {gun} gün içinde bitecek"
                : $"{gun} gün içinde bitecek";
        }

        if (EnAzPrim is { } enAz)
        {
            olcutler[FiltreOlcutu.EnAzPrim] = $"Prim ≥ {enAz:n0} ₺";
        }

        if (EnCokPrim is { } enCok)
        {
            olcutler[FiltreOlcutu.EnCokPrim] = $"Prim ≤ {enCok:n0} ₺";
        }

        if (Il is not null)
        {
            olcutler[FiltreOlcutu.Il] = $"İl: {Il}";
        }

        if (MusteriAdi is not null)
        {
            olcutler[FiltreOlcutu.MusteriAdi] = $"Müşteri: {MusteriAdi}";
        }

        return olcutler;
    }

    /// <summary>Tek bir ölçütü kaldırır (arayüzdeki etiketin çarpısı).</summary>
    public void Kaldir(FiltreOlcutu olcut)
    {
        switch (olcut)
        {
            case FiltreOlcutu.Tur:
                _turler.Clear();
                break;
            case FiltreOlcutu.YenilemeDurumu:
                YenilemeDurumu = null;
                break;
            case FiltreOlcutu.GunIcindeBitenler:
                _gunIcindeBitenler = null;
                SuresiDolanlarDahil = false;
                break;
            case FiltreOlcutu.EnAzPrim:
                _enAzPrim = null;
                break;
            case FiltreOlcutu.EnCokPrim:
                _enCokPrim = null;
                break;
            case FiltreOlcutu.Il:
                _il = null;
                break;
            case FiltreOlcutu.MusteriAdi:
                _musteriAdi = null;
                break;
        }
    }

    private static void PrimAraliginiDenetle(decimal? enAz, decimal? enCok, string alanAdi)
    {
        if (enAz < 0 || enCok < 0)
        {
            throw new GecersizVeriException(alanAdi, "Prim sınırı negatif olamaz.");
        }

        if (enAz is { } alt && enCok is { } ust && alt > ust)
        {
            throw new GecersizVeriException(alanAdi, "En az prim, en çok primden büyük olamaz.");
        }
    }

    private static string? Temizle(string? metin) => string.IsNullOrWhiteSpace(metin) ? null : metin.Trim();

    /// <summary>Türkçe kurallarıyla, büyük/küçük harf ve şapka/nokta farkı gözetmeden "içerir" karşılaştırması.</summary>
    private static bool Iceriyor(string? metin, string aranan) =>
        metin is not null &&
        Turkce.IndexOf(metin, aranan, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
}
