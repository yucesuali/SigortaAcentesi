using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SigortaAcentesi.Data.OrnekVeri;
using SigortaAcentesi.Domain.Exceptions;

namespace SigortaAcentesi.Data;

/// <summary>
/// Uygulama açılışında veritabanını hazırlar: bekleyen migration'ları uygular
/// (veritabanı yoksa oluşturur) ve veritabanı boşsa örnek verileri ekler.
/// </summary>
public class VeritabaniKurucu
{
    private readonly Func<SigortaDbContext> _baglamUretici;

    public VeritabaniKurucu(Func<SigortaDbContext> baglamUretici)
    {
        _baglamUretici = baglamUretici;
    }

    public async Task KurAsync()
    {
        try
        {
            await using (SigortaDbContext baglam = _baglamUretici())
            {
                await baglam.Database.MigrateAsync();
            }

            await new OrnekVeriEkleyici(_baglamUretici).EkleAsync();
        }
        catch (SqlException ex)
        {
            throw new VeriErisimException(
                "Veritabanına bağlanılamadı. LocalDB'nin kurulu ve çalışır durumda olduğundan emin olun.", ex);
        }
    }
}
