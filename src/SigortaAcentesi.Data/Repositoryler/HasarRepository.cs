using Microsoft.EntityFrameworkCore;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Data.Repositoryler;

/// <summary>
/// Hasar dosyalarını bağlı oldukları poliçe ve o poliçenin müşterisiyle birlikte getiren repository.
/// Hasar listesinde poliçe numarası ve müşteri adı gösterilebilsin diye Include kullanılır.
/// </summary>
public class HasarRepository : EfRepository<HasarKaydi>
{
    public HasarRepository(Func<SigortaDbContext> baglamUretici)
        : base(baglamUretici, "Hasar")
    {
    }

    protected override IQueryable<HasarKaydi> Sorgu(SigortaDbContext baglam) =>
        baglam.Hasarlar
            .AsNoTrackingWithIdentityResolution()
            .Include(h => h.Police)
            .ThenInclude(p => p!.Musteri);
}
