using SigortaAcentesi.Domain.Arayuzler;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Business.VarlikServisleri;

public class TemsilciServisi : TemelServis<Temsilci>
{
    private readonly IRepository<Police> _policeRepository;

    public TemsilciServisi(IRepository<Temsilci> repository, IRepository<Police> policeRepository)
        : base(repository, "Temsilci")
    {
        _policeRepository = policeRepository;
    }

    /// <summary>İş kuralı: poliçesi olan temsilci silinemez.</summary>
    protected override async Task SilmedenOnceKontrolAsync(int id)
    {
        int policeSayisi = await _policeRepository.SayAsync(p => p.TemsilciId == id);
        if (policeSayisi > 0)
        {
            Temsilci temsilci = await GetirAsync(id);
            throw new IsKuraliException(
                $"{temsilci.TamAd} adlı temsilcinin {policeSayisi} poliçesi olduğu için silinemez. " +
                "Temsilciyi silmek yerine pasif yapabilirsiniz.");
        }
    }
}
