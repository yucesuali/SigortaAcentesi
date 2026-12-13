using SigortaAcentesi.Business.Raporlar;
using SigortaAcentesi.Domain.Arayuzler;
using SigortaAcentesi.Domain.Enumlar;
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

    /// <summary>
    /// Temsilci Id -> üretim özeti. İptal edilen poliçeler sayılmaz; prim toplamına yalnızca
    /// başlangıç tarihi verilen yıl içinde olan poliçeler girer.
    /// </summary>
    public async Task<Dictionary<int, TemsilciUretimi>> UretimBilgileriAsync(int yil)
    {
        List<Police> gecerliler = await _policeRepository.BulAsync(p => p.Durum == PoliceDurumu.Aktif);
        return gecerliler
            .GroupBy(p => p.TemsilciId)
            .ToDictionary(
                g => g.Key,
                g => new TemsilciUretimi(
                    g.Count(),
                    g.Where(p => p.BaslangicTarihi.Year == yil).Sum(p => p.Prim)));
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
