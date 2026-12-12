using Microsoft.EntityFrameworkCore.Design;
using SigortaAcentesi.Data.Ayarlar;

namespace SigortaAcentesi.Data;

/// <summary>
/// "dotnet ef migrations add" gibi tasarım zamanı komutlarının bağlamı oluşturabilmesi için.
/// Bağlantı dizesini appsettings.json'dan okur.
/// </summary>
public class SigortaDbContextFactory : IDesignTimeDbContextFactory<SigortaDbContext>
{
    public SigortaDbContext CreateDbContext(string[] args) =>
        SigortaDbContext.Olustur(UygulamaAyarlari.Yukle().BaglantiDizesi);
}
