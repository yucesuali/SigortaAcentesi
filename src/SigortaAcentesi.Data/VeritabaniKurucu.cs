using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SigortaAcentesi.Data.OrnekVeri;
using SigortaAcentesi.Domain.Exceptions;

namespace SigortaAcentesi.Data;

/// <summary>
/// Uygulama açılışında veritabanını hazırlar: bekleyen migration'ları uygular
/// (veritabanı yoksa oluşturur) ve veritabanı boşsa örnek verileri ekler.
/// LocalDB'ye bağlanılamazsa örneği "sqllocaldb start" ile başlatıp bir kez daha dener.
/// </summary>
public class VeritabaniKurucu
{
    // Sunucuya hiç ulaşılamadığını gösteren SqlException numaraları (zaman aşımı, ağ yolu bulunamadı,
    // bağlantı kesildi/reddedildi, 50: LocalDB çalışma zamanı hatası vb.). Bunlar dışındaki SQL hataları
    // LocalDB'yi yeniden başlatmakla düzelmez.
    private static readonly HashSet<int> BaglantiHataNumaralari = [-2, -1, 2, 26, 40, 50, 53, 233, 10053, 10054, 10060, 10061, 11001];

    private readonly Func<SigortaDbContext> _baglamUretici;
    private readonly LocalDbBaslatici? _localDb;

    public VeritabaniKurucu(Func<SigortaDbContext> baglamUretici, string baglantiDizesi)
    {
        _baglamUretici = baglamUretici;
        _localDb = LocalDbBaslatici.BaglantiDizesindenOlustur(baglantiDizesi);
    }

    public async Task KurAsync()
    {
        try
        {
            await HazirlaAsync();
        }
        catch (SqlException ilkHata) when (_localDb is not null && BaglantiHatasiMi(ilkHata))
        {
            // LocalDB örneği durmuş ya da takılmış olabilir: başlatıp bir kez daha denenir.
            bool basladi = await _localDb.BaslatAsync();
            try
            {
                await HazirlaAsync();
            }
            catch (SqlException ikinciHata)
            {
                string neden = basladi
                    ? "LocalDB yeniden başlatıldı ama bağlantı yine kurulamadı."
                    : "LocalDB otomatik olarak başlatılamadı.";
                throw new VeriErisimException(
                    $"Veritabanına bağlanılamadı. {neden}\n\n" +
                    $"PowerShell'de şu komutu yazın:\n    {_localDb.BaslatmaKomutu}\n" +
                    "veya bilgisayarı yeniden başlatın.", ikinciHata);
            }
        }
        catch (SqlException ex)
        {
            throw new VeriErisimException(
                "Veritabanına bağlanılamadı. LocalDB'nin kurulu ve çalışır durumda olduğundan emin olun.", ex);
        }
    }

    private async Task HazirlaAsync()
    {
        await using (SigortaDbContext baglam = _baglamUretici())
        {
            await baglam.Database.MigrateAsync();
        }

        await new OrnekVeriEkleyici(_baglamUretici).EkleAsync();
    }

    private static bool BaglantiHatasiMi(SqlException hata) =>
        BaglantiHataNumaralari.Contains(hata.Number) ||
        hata.Errors.Cast<SqlError>().Any(e => BaglantiHataNumaralari.Contains(e.Number));
}
