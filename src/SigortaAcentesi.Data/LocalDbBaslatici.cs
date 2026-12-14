using System.ComponentModel;
using System.Diagnostics;
using Microsoft.Data.SqlClient;

namespace SigortaAcentesi.Data;

/// <summary>
/// SQL Server LocalDB örneğini "sqllocaldb start" komutuyla başlatır. LocalDB örneği durmuş ya da takılmışsa
/// uygulama açılışta bağlanamaz; VeritabaniKurucu bu durumda örneği başlatıp bağlantıyı bir kez daha dener.
/// Süreç hiçbir durumda zorla sonlandırılmaz: LocalDB'nin sqlservr.exe süreci öldürülürse örnek kilitli kalır.
/// </summary>
public class LocalDbBaslatici
{
    private const string LocalDbOneki = "(localdb)\\";
    private static readonly TimeSpan BeklemeSuresi = TimeSpan.FromSeconds(30);

    public LocalDbBaslatici(string ornekAdi)
    {
        OrnekAdi = ornekAdi;
    }

    /// <summary>LocalDB örneğinin adı (örnek: MSSQLLocalDB).</summary>
    public string OrnekAdi { get; }

    /// <summary>Kullanıcının elle çalıştırabileceği komut.</summary>
    public string BaslatmaKomutu => $"sqllocaldb start {OrnekAdi}";

    /// <summary>Bağlantı dizesi bir LocalDB örneğini gösteriyorsa başlatıcıyı, göstermiyorsa null döndürür.</summary>
    public static LocalDbBaslatici? BaglantiDizesindenOlustur(string baglantiDizesi)
    {
        string sunucu;
        try
        {
            sunucu = new SqlConnectionStringBuilder(baglantiDizesi).DataSource;
        }
        catch (ArgumentException)
        {
            return null;
        }

        if (!sunucu.StartsWith(LocalDbOneki, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        string ornek = sunucu[LocalDbOneki.Length..].Trim();
        return ornek.Length == 0 ? null : new LocalDbBaslatici(ornek);
    }

    /// <summary>
    /// "sqllocaldb start" komutunu çalıştırır. Örnek başladıysa (ya da zaten çalışıyorsa) true döndürür.
    /// sqllocaldb bulunamazsa ya da komut 30 saniyede bitmezse false döner; komut kendi işini sürdürür.
    /// </summary>
    public async Task<bool> BaslatAsync()
    {
        var bilgi = new ProcessStartInfo("sqllocaldb")
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        bilgi.ArgumentList.Add("start");
        bilgi.ArgumentList.Add(OrnekAdi);

        try
        {
            using Process? surec = Process.Start(bilgi);
            if (surec is null)
            {
                return false;
            }

            // Çıktılar okunmazsa tampon dolup komut beklemede kalabilir.
            Task<string> cikti = surec.StandardOutput.ReadToEndAsync();
            Task<string> hata = surec.StandardError.ReadToEndAsync();

            using var sure = new CancellationTokenSource(BeklemeSuresi);
            await surec.WaitForExitAsync(sure.Token);
            await Task.WhenAll(cikti, hata);
            return surec.ExitCode == 0;
        }
        catch (Win32Exception)
        {
            // sqllocaldb.exe bulunamadı: LocalDB kurulu değil ya da PATH'te yok.
            return false;
        }
        catch (OperationCanceledException)
        {
            // Komut süresinde bitmedi. Süreç öldürülmez; yalnızca beklemekten vazgeçilir.
            return false;
        }
    }
}
