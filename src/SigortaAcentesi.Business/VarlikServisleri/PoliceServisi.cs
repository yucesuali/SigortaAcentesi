using SigortaAcentesi.Domain.Arayuzler;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Business.VarlikServisleri;

public class PoliceServisi : TemelServis<Police>
{
    public PoliceServisi(IRepository<Police> repository)
        : base(repository, "Poliçe")
    {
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
