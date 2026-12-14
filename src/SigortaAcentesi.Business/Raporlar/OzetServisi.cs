using SigortaAcentesi.Business.VarlikServisleri;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Business.Raporlar;

/// <summary>
/// Özet sayfasının sayılarını hesaplar. Poliçeler hasar ve taksitleriyle tek sorguda gelir; tüm hesaplar
/// bellekte, domain'deki hesaplanan özellikler (KalanGun, YenilemeDurumu, GecikmisMi) kullanılarak yapılır.
/// </summary>
public class OzetServisi
{
    public const int YakinYenilemeSayisi = 5;
    private const int AySayisi = 12;

    private readonly PoliceServisi _policeler;

    public OzetServisi(PoliceServisi policeler)
    {
        _policeler = policeler;
    }

    public async Task<OzetBilgisi> HazirlaAsync()
    {
        List<Police> tumu = await _policeler.TumunuGetirAsync();
        DateTime bugun = DateTime.Today;

        List<Police> gecerli = tumu.Where(p => p.Durum == PoliceDurumu.Aktif).ToList();
        List<Police> yururlukte = gecerli.Where(p => p.KalanGun >= 0).ToList();
        HashSet<int> yenilenmisler = _policeler.YenilenmisPoliceler(tumu);

        // Yenileme oranı: son 12 ayda süresi dolan poliçelerden kaçı yenilendi.
        DateTime yilOnce = bugun.AddMonths(-AySayisi);
        List<Police> suresiDolanlar = gecerli.Where(p => p.BitisTarihi < bugun && p.BitisTarihi >= yilOnce).ToList();

        // Tahsilat oranı: vadesi gelmiş taksitlerden ne kadarı ödendi (iptal poliçeler hariç).
        List<Taksit> vadesiGelenler = gecerli.SelectMany(p => p.Taksitler).Where(t => t.VadeTarihi.Date <= bugun).ToList();
        List<Taksit> gecikmisler = gecerli.SelectMany(p => p.Taksitler).Where(t => t.GecikmisMi).ToList();

        // Açık hasar: henüz karar verilmemiş ("İnceleniyor") dosyalar.
        List<HasarKaydi> acikHasarlar = tumu.SelectMany(p => p.Hasarlar).Where(h => h.Durum == HasarDurumu.Inceleniyor).ToList();

        return new OzetBilgisi
        {
            AktifPolice = yururlukte.Count,
            YenilenecekPolice = yururlukte.Count(p => p.KalanGun <= Police.YenilemeUyariGunu && !yenilenmisler.Contains(p.Id)),
            AcikHasar = acikHasarlar.Count,
            AcikHasarTutari = acikHasarlar.Sum(h => h.TalepEdilenTutar),
            GecikmisTaksit = gecikmisler.Count,
            GecikmisTutar = gecikmisler.Sum(t => t.Tutar),
            SuresiDolanPolice = suresiDolanlar.Count,
            YenilenenPolice = suresiDolanlar.Count(p => yenilenmisler.Contains(p.Id)),
            VadesiGelenTutar = vadesiGelenler.Sum(t => t.Tutar),
            TahsilEdilenTutar = vadesiGelenler.Where(t => t.OdendiMi).Sum(t => t.Tutar),
            AylikPrimUretimi = AylikPrimleriHesapla(gecerli, bugun),
            TureGoreDagilim = Enum.GetValues<PoliceTuru>()
                .ToDictionary(tur => tur, tur => yururlukte.Count(p => p.PoliceTuru == tur)),
            EnYakinYenilemeler = yururlukte
                .Where(p => !yenilenmisler.Contains(p.Id))
                .OrderBy(p => p.BitisTarihi)
                .Take(YakinYenilemeSayisi)
                .ToList()
        };
    }

    /// <summary>Bu ay dahil son 12 ay; poliçe başlamayan aylar da sıfırla listede yer alır.</summary>
    private static List<AylikPrim> AylikPrimleriHesapla(IReadOnlyCollection<Police> policeler, DateTime bugun)
    {
        DateTime buAy = new(bugun.Year, bugun.Month, 1);
        Dictionary<DateTime, List<Police>> aylaraGore = policeler
            .GroupBy(p => new DateTime(p.BaslangicTarihi.Year, p.BaslangicTarihi.Month, 1))
            .ToDictionary(g => g.Key, g => g.ToList());

        var sonuc = new List<AylikPrim>();
        for (int i = AySayisi - 1; i >= 0; i--)
        {
            DateTime ay = buAy.AddMonths(-i);
            List<Police> ayinPoliceleri = aylaraGore.GetValueOrDefault(ay) ?? [];
            sonuc.Add(new AylikPrim(ay, ayinPoliceleri.Sum(p => p.Prim), ayinPoliceleri.Count));
        }

        return sonuc;
    }
}
