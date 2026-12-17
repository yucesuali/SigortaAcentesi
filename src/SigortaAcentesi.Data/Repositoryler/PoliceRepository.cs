using Microsoft.EntityFrameworkCore;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Data.Repositoryler;

/// <summary>
/// Poliçeleri müşteri, temsilci, hasar ve taksit bilgileriyle birlikte getiren repository.
/// Sorgu dönen nesneler alt sınıf türündedir (KaskoPolice, TrafikPolice ...).
/// Müşterinin diğer poliçeleri de yüklenir; Police.YenilemeDurumu "Yenilendi" durumunu bunlardan bulur.
/// </summary>
public class PoliceRepository : EfRepository<Police>
{
    public PoliceRepository(Func<SigortaDbContext> baglamUretici)
        : base(baglamUretici, "Poliçe")
    {
    }

    protected override IQueryable<Police> Sorgu(SigortaDbContext baglam) =>
        baglam.Policeler
            .AsNoTrackingWithIdentityResolution()
            .Include(p => p.Musteri)
            .ThenInclude(m => m!.Policeler)
            .Include(p => p.Temsilci)
            .Include(p => p.Hasarlar)
            .Include(p => p.Taksitler)
            .AsSplitQuery();
}
