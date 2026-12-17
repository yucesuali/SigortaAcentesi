using System.Linq.Expressions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SigortaAcentesi.Domain.Arayuzler;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Data.Repositoryler;

/// <summary>
/// IRepository&lt;T&gt; arayüzünün EF Core ile generic uygulaması.
/// Her işlem için kısa ömürlü yeni bir DbContext açılır ve işlem bitince kapatılır.
/// Veritabanı hataları VeriErisimException'a çevrilir.
/// </summary>
public class EfRepository<T> : IRepository<T> where T : Varlik
{
    // SQL Server hata numaraları
    private const int BenzersizIndeksIhlali = 2601;
    private const int BenzersizKisitIhlali = 2627;
    private const int IliskiKisitIhlali = 547;

    private readonly Func<SigortaDbContext> _baglamUretici;

    public EfRepository(Func<SigortaDbContext> baglamUretici, string kayitAdi)
    {
        _baglamUretici = baglamUretici;
        KayitAdi = kayitAdi;
    }

    /// <summary>Hata mesajlarında kullanılan Türkçe kayıt adı ("Müşteri", "Poliçe" ...).</summary>
    protected string KayitAdi { get; }

    public Task<List<T>> TumunuGetirAsync() =>
        CalistirAsync(baglam => Sorgu(baglam).ToListAsync());

    public Task<T?> IdIleGetirAsync(int id) =>
        CalistirAsync(baglam => Sorgu(baglam).FirstOrDefaultAsync(v => v.Id == id));

    public Task<List<T>> BulAsync(Expression<Func<T, bool>> kosul) =>
        CalistirAsync(baglam => Sorgu(baglam).Where(kosul).ToListAsync());

    public Task<int> SayAsync(Expression<Func<T, bool>> kosul) =>
        CalistirAsync(baglam => baglam.Set<T>().CountAsync(kosul));

    public Task EkleAsync(T varlik) =>
        CalistirAsync(async baglam =>
        {
            GrafigiIzle(baglam, varlik, EntityState.Added);
            return await baglam.SaveChangesAsync();
        });

    public Task GuncelleAsync(T varlik) =>
        CalistirAsync(async baglam =>
        {
            GrafigiIzle(baglam, varlik, EntityState.Modified);
            return await baglam.SaveChangesAsync();
        });

    public Task SilAsync(int id) =>
        CalistirAsync(async baglam =>
        {
            T varlik = await baglam.Set<T>().FindAsync(id)
                ?? throw new KayitBulunamadiException(KayitAdi, id);

            baglam.Set<T>().Remove(varlik);
            return await baglam.SaveChangesAsync();
        });

    /// <summary>
    /// Okuma sorgularının başlangıç noktası. Alt sınıflar ilişkili kayıtları
    /// yüklemek için (Include) bu metodu ezer.
    /// </summary>
    protected virtual IQueryable<T> Sorgu(SigortaDbContext baglam) =>
        baglam.Set<T>().AsNoTracking();

    /// <summary>Yeni bir bağlam açar, işlemi çalıştırır ve veritabanı hatalarını Türkçe mesaja çevirir.</summary>
    protected async Task<TSonuc> CalistirAsync<TSonuc>(Func<SigortaDbContext, Task<TSonuc>> islem)
    {
        try
        {
            await using SigortaDbContext baglam = _baglamUretici();
            return await islem(baglam);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new VeriErisimException(
                $"{KayitAdi} kaydı bu arada değiştirilmiş veya silinmiş. Listeyi yenileyip tekrar deneyin.", ex);
        }
        catch (DbUpdateException ex)
        {
            throw new VeriErisimException(KayitHatasiMesaji(ex), ex);
        }
        catch (SqlException ex)
        {
            throw new VeriErisimException(
                "Veritabanına bağlanılamadı. LocalDB'nin çalıştığından emin olun.", ex);
        }
    }

    /// <summary>
    /// Kaydedilecek nesneyi ve ona bağlı nesneleri izlemeye alır: kökün durumu verilen durumdur;
    /// Id'si olan bağlı nesneler (örnek: poliçenin müşterisi) değiştirilmez,
    /// Id'si olmayanlar (örnek: yeni taksitler) eklenir. Var olan bağlı nesnenin ötesine geçilmez: müşterinin
    /// diğer poliçeleri gibi yalnızca okumak için yüklenmiş kayıtlar kaydetmeye karışmaz.
    /// </summary>
    private static void GrafigiIzle(SigortaDbContext baglam, T kok, EntityState kokDurumu)
    {
        // Durumlar burada açıkça verilir; otomatik tarama açık kalırsa EF atlanan kayıtları yine izlemeye alır.
        baglam.ChangeTracker.AutoDetectChangesEnabled = false;
        baglam.ChangeTracker.TrackGraph(kok, kokDurumu, dugum =>
        {
            if (dugum.Entry.State != EntityState.Detached)
            {
                return false; // Daha önce ulaşıldı (örnek: taksitten poliçeye geri dönüş).
            }

            bool kokMu = ReferenceEquals(dugum.Entry.Entity, kok);
            bool varOlanBagli = !kokMu && dugum.Entry.IsKeySet;
            dugum.Entry.State = kokMu ? dugum.NodeState
                : varOlanBagli ? EntityState.Unchanged
                : EntityState.Added;
            return !varOlanBagli;
        });
    }

    private string KayitHatasiMesaji(DbUpdateException ex)
    {
        if (ex.InnerException is SqlException sqlHatasi)
        {
            switch (sqlHatasi.Number)
            {
                case BenzersizIndeksIhlali:
                case BenzersizKisitIhlali:
                    return $"Aynı bilgilere sahip bir {KayitAdi.ToLower()} kaydı zaten var (numara benzersiz olmalı).";
                case IliskiKisitIhlali:
                    return $"{KayitAdi} kaydına bağlı başka kayıtlar olduğu için işlem tamamlanamadı.";
            }
        }

        return $"{KayitAdi} kaydı veritabanına yazılamadı.";
    }
}
