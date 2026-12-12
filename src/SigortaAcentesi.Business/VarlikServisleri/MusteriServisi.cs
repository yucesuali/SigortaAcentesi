using SigortaAcentesi.Domain.Arayuzler;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Business.VarlikServisleri;

public class MusteriServisi : TemelServis<Musteri>
{
    private readonly IRepository<Police> _policeRepository;

    public MusteriServisi(IRepository<Musteri> repository, IRepository<Police> policeRepository)
        : base(repository, "Müşteri")
    {
        _policeRepository = policeRepository;
    }

    protected override async Task DogrulaAsync(Musteri musteri, bool yeniKayit)
    {
        int ayniTcSayisi = await Repository.SayAsync(m => m.TcKimlikNo == musteri.TcKimlikNo && m.Id != musteri.Id);
        if (ayniTcSayisi > 0)
        {
            throw new GecersizVeriException(nameof(Musteri.TcKimlikNo), "Bu TC kimlik numarasıyla kayıtlı başka bir müşteri var.");
        }
    }

    /// <summary>İş kuralı: poliçesi olan müşteri silinemez.</summary>
    protected override async Task SilmedenOnceKontrolAsync(int id)
    {
        int policeSayisi = await _policeRepository.SayAsync(p => p.MusteriId == id);
        if (policeSayisi > 0)
        {
            Musteri musteri = await GetirAsync(id);
            throw new IsKuraliException(
                $"{musteri.TamAd} adlı müşterinin {policeSayisi} poliçesi olduğu için silinemez. Önce poliçelerini silin.");
        }
    }
}
