using System.Text.Json;
using System.Text.Json.Serialization;
using SigortaAcentesi.Domain.Exceptions;

namespace SigortaAcentesi.Data.Ayarlar;

/// <summary>
/// appsettings.json dosyasını okur: veritabanı bağlantı dizesi ve yapay zeka ayarları.
/// Bu dosya gizli bilgi içerdiği için .gitignore'dadır; şablonu appsettings.ornek.json'dur.
/// </summary>
public class UygulamaAyarlari
{
    public const string DosyaAdi = "appsettings.json";

    private static readonly JsonSerializerOptions JsonSecenekleri = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    public string BaglantiDizesi { get; private init; } = string.Empty;

    public YapayZekaAyarlari YapayZeka { get; private init; } = new();

    /// <summary>
    /// appsettings.json'u programın klasöründe, bulunamazsa çalışma klasöründe ve üst klasörlerinde arar.
    /// </summary>
    public static UygulamaAyarlari Yukle()
    {
        string yol = DosyayiBul()
            ?? throw new VeriErisimException(
                $"{DosyaAdi} bulunamadı. appsettings.ornek.json dosyasını {DosyaAdi} adıyla kopyalayıp düzenleyin.");

        try
        {
            using JsonDocument belge = JsonDocument.Parse(
                File.ReadAllText(yol),
                new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });

            JsonElement kok = belge.RootElement;
            string? baglantiDizesi = kok.GetProperty("ConnectionStrings").GetProperty("SigortaDb").GetString();
            if (string.IsNullOrWhiteSpace(baglantiDizesi))
            {
                throw new VeriErisimException($"{DosyaAdi} içinde ConnectionStrings:SigortaDb boş.");
            }

            YapayZekaAyarlari yapayZeka = kok.TryGetProperty("YapayZeka", out JsonElement yzBolumu)
                ? yzBolumu.Deserialize<YapayZekaAyarlari>(JsonSecenekleri) ?? new YapayZekaAyarlari()
                : new YapayZekaAyarlari();

            return new UygulamaAyarlari { BaglantiDizesi = baglantiDizesi, YapayZeka = yapayZeka };
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or IOException)
        {
            throw new VeriErisimException($"{DosyaAdi} okunamadı: {ex.Message}", ex);
        }
    }

    private static string? DosyayiBul()
    {
        foreach (string baslangicKlasoru in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            DirectoryInfo? klasor = new(baslangicKlasoru);
            while (klasor is not null)
            {
                string aday = Path.Combine(klasor.FullName, DosyaAdi);
                if (File.Exists(aday))
                {
                    return aday;
                }

                klasor = klasor.Parent;
            }
        }

        return null;
    }
}
