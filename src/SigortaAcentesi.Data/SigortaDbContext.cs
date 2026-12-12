using Microsoft.EntityFrameworkCore;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Data;

/// <summary>
/// Uygulamanın veritabanı bağlamı. Tablo eşlemeleri Yapilandirmalar klasöründeki
/// IEntityTypeConfiguration sınıflarındadır.
/// </summary>
public class SigortaDbContext : DbContext
{
    public SigortaDbContext(DbContextOptions<SigortaDbContext> secenekler)
        : base(secenekler)
    {
    }

    public DbSet<Musteri> Musteriler => Set<Musteri>();

    public DbSet<Temsilci> Temsilciler => Set<Temsilci>();

    public DbSet<Police> Policeler => Set<Police>();

    public DbSet<HasarKaydi> Hasarlar => Set<HasarKaydi>();

    public DbSet<Taksit> Taksitler => Set<Taksit>();

    /// <summary>Verilen bağlantı dizesiyle SQL Server'a bağlanan yeni bir bağlam oluşturur.</summary>
    public static SigortaDbContext Olustur(string baglantiDizesi)
    {
        DbContextOptions<SigortaDbContext> secenekler = new DbContextOptionsBuilder<SigortaDbContext>()
            .UseSqlServer(baglantiDizesi)
            .Options;

        return new SigortaDbContext(secenekler);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SigortaDbContext).Assembly);
    }
}
