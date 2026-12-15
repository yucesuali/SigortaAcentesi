using SigortaAcentesi.Domain.Arayuzler;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Business.VarlikServisleri;

public class PoliceServisi : TemelServis<Police>
{
    private readonly IRepository<Taksit> _taksitRepository;

    public PoliceServisi(IRepository<Police> repository, IRepository<Taksit> taksitRepository)
        : base(repository, "Poliçe")
    {
        _taksitRepository = taksitRepository;
    }

    /// <summary>
    /// Poliçeyi günceller. Prim değiştiyse ödeme planı yeni prime uydurulur (ödenmiş taksitlere dokunulmaz)
    /// ve tutarı değişen taksitler de kaydedilir; böylece taksitlerin toplamı her zaman prime eşit kalır.
    /// </summary>
    public override async Task GuncelleAsync(Police police)
    {
        List<Taksit> degisenTaksitler = police.OdemePlaniniPrimeUydur();
        await base.GuncelleAsync(police);

        foreach (Taksit taksit in degisenTaksitler)
        {
            await _taksitRepository.GuncelleAsync(taksit);
        }
    }

    // Poliçe numarası biçimi: ÖNEK-YIL-SIRA, örnek KS-2026-0013. Sıra tüm türlerde ortaktır.
    private static readonly Dictionary<PoliceTuru, string> NumaraOnekleri = new()
    {
        [PoliceTuru.Kasko] = "KS",
        [PoliceTuru.Trafik] = "TR",
        [PoliceTuru.Konut] = "KN",
        [PoliceTuru.Saglik] = "SG"
    };

    /// <summary>Verilen tür için kullanılmamış bir sonraki poliçe numarasını önerir.</summary>
    public async Task<string> SiradakiPoliceNoAsync(PoliceTuru tur)
    {
        List<Police> policeler = await Repository.TumunuGetirAsync();
        int enBuyukSira = policeler.Select(p => SiraNumarasi(p.PoliceNo)).DefaultIfEmpty(0).Max();
        return $"{NumaraOnekleri[tur]}-{DateTime.Today.Year}-{enBuyukSira + 1:D4}";
    }

    private static int SiraNumarasi(string policeNo)
    {
        int tire = policeNo.LastIndexOf('-');
        return tire >= 0 && int.TryParse(policeNo[(tire + 1)..], out int sira) ? sira : 0;
    }

    /// <summary>Poliçeleri bitiş tarihine göre (en yakın önce) sıralı getirir.</summary>
    public override async Task<List<Police>> TumunuGetirAsync() =>
        (await Repository.TumunuGetirAsync()).OrderBy(p => p.BitisTarihi).ToList();

    /// <summary>Verilen poliçelerden yenilemesi yapılmış olanların Id'leri (yenilemesi de listede olmalı).</summary>
    public HashSet<int> YenilenmisPoliceler(IReadOnlyCollection<Police> policeler) =>
        policeler
            .Where(eski => policeler.Any(yeni => yeni.YenilemesiMi(eski)))
            .Select(p => p.Id)
            .ToHashSet();

    /// <summary>
    /// Yenilenmesi gereken poliçeler: iptal edilmemiş, süresi dolmuş ya da 30 gün içinde bitecek ve
    /// henüz yenilenmemiş olanlar; bitişi en yakın önce.
    /// </summary>
    public List<Police> YenilenecekPoliceler(IReadOnlyCollection<Police> policeler)
    {
        HashSet<int> yenilenmisler = YenilenmisPoliceler(policeler);
        return policeler
            .Where(p => p.Durum == PoliceDurumu.Aktif
                        && p.YenilemeDurumu != YenilemeDurumu.Aktif
                        && !yenilenmisler.Contains(p.Id))
            .OrderBy(p => p.BitisTarihi)
            .ToList();
    }

    /// <summary>
    /// Poliçeyi yeniler: aynı müşteri, temsilci ve sigorta konusuyla bir yıllık yeni poliçe oluşturur.
    /// Yeni dönem eski poliçenin bitişinde (süresi dolmuşsa bugün) başlar, yeni numara verilir,
    /// prim türün kuralıyla yeniden hesaplanır ve aynı taksit sayısıyla ödeme planı kurulur.
    /// Kurallar: iptal edilmiş, bitişine 30 günden fazla olan ya da zaten yenilenmiş poliçe yenilenemez.
    /// </summary>
    /// <returns>Oluşturulan yeni poliçe.</returns>
    public async Task<Police> YenileAsync(int policeId)
    {
        Police eski = await GetirAsync(policeId);

        if (eski.Durum == PoliceDurumu.Aktif && eski.YenilemeDurumu == YenilemeDurumu.Aktif)
        {
            throw new IsKuraliException(
                $"{eski.PoliceNo} numaralı poliçenin bitişine {eski.KalanGun} gün var. " +
                $"Yenileme, bitişe {Police.YenilemeUyariGunu} gün kala yapılabilir.");
        }

        List<Police> tumu = await Repository.TumunuGetirAsync();
        if (tumu.FirstOrDefault(p => p.YenilemesiMi(eski)) is Police yenilemesi)
        {
            throw new IsKuraliException(
                $"{eski.PoliceNo} numaralı poliçe zaten yenilenmiş: {yenilemesi.PoliceNo} " +
                $"({yenilemesi.BaslangicTarihi:dd.MM.yyyy} - {yenilemesi.BitisTarihi:dd.MM.yyyy}).");
        }

        DateTime baslangic = eski.BitisTarihi > DateTime.Today ? eski.BitisTarihi : DateTime.Today;
        string yeniNo = await SiradakiPoliceNoAsync(eski.PoliceTuru);

        // İptal kuralını ve türe özgü yenileme kurallarını domain uygular.
        Police yeni = eski.YenilemeOlustur(yeniNo, baslangic);
        await EkleAsync(yeni);
        return yeni;
    }

    protected override async Task DogrulaAsync(Police police, bool yeniKayit)
    {
        if (police.MusteriId <= 0 && police.Musteri is null)
        {
            throw new GecersizVeriException(nameof(Police.MusteriId), "Poliçe için müşteri seçilmelidir.");
        }

        if (police.TemsilciId <= 0 && police.Temsilci is null)
        {
            throw new GecersizVeriException(nameof(Police.TemsilciId), "Poliçe için temsilci seçilmelidir.");
        }

        if (police.BaslangicTarihi == default || police.BitisTarihi == default)
        {
            throw new GecersizVeriException(nameof(Police.BitisTarihi), "Poliçenin başlangıç ve bitiş tarihi girilmelidir.");
        }

        if (police.Prim <= 0)
        {
            throw new GecersizVeriException(nameof(Police.Prim), "Prim girilmeli veya hesaplanmalıdır.");
        }

        int ayniNumaraliSayisi = await Repository.SayAsync(p => p.PoliceNo == police.PoliceNo && p.Id != police.Id);
        if (ayniNumaraliSayisi > 0)
        {
            // Alan adıyla fırlatılır ki form hatayı poliçe numarası kutusunun yanında gösterebilsin.
            throw new GecersizVeriException(nameof(Police.PoliceNo), $"{police.PoliceNo} numarası başka bir poliçede kullanılıyor.");
        }
    }
}
