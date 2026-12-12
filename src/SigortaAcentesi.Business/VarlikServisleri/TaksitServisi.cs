using SigortaAcentesi.Domain.Arayuzler;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Business.VarlikServisleri;

public class TaksitServisi : TemelServis<Taksit>
{
    public TaksitServisi(IRepository<Taksit> repository)
        : base(repository, "Taksit")
    {
    }

    protected override async Task DogrulaAsync(Taksit taksit, bool yeniKayit)
    {
        if (taksit.OdendiMi && taksit.OdemeTarihi is null)
        {
            throw new GecersizVeriException(nameof(Taksit.OdemeTarihi), "Ödenmiş taksitin ödeme tarihi girilmelidir.");
        }

        int ayniNumaraliSayisi = await Repository.SayAsync(
            t => t.PoliceId == taksit.PoliceId && t.TaksitNo == taksit.TaksitNo && t.Id != taksit.Id);
        if (ayniNumaraliSayisi > 0)
        {
            throw new GecersizVeriException(nameof(Taksit.TaksitNo), $"Bu poliçede {taksit.TaksitNo}. taksit zaten var.");
        }
    }
}
