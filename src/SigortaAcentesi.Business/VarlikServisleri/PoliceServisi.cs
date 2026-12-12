using SigortaAcentesi.Domain.Arayuzler;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Business.VarlikServisleri;

public class PoliceServisi : TemelServis<Police>
{
    public PoliceServisi(IRepository<Police> repository)
        : base(repository, "Poliçe")
    {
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
            throw new IsKuraliException($"{police.PoliceNo} numarası başka bir poliçede kullanılıyor.");
        }
    }
}
