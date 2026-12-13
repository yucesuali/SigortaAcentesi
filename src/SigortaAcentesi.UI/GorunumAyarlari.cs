using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using DevExpress.LookAndFeel;
using DevExpress.Skins;

namespace SigortaAcentesi.UI;

/// <summary>
/// Kullanıcının seçtiği tema ve renk paletini kullanıcının yerel uygulama verisi klasörüne
/// (%LOCALAPPDATA%\SigortaAcentesi\gorunum.json) kaydeder ve sonraki açılışta aynısını uygular.
/// Dosya yoksa, bozuksa veya kayıtlı tema artık yoksa varsayılan görünüm kullanılır:
/// "The Bezier" teması, yeşil tonlu "Grasshopper" paleti.
/// </summary>
public static class GorunumAyarlari
{
    private const string TemaAnahtari = "Tema";
    private const string PaletAnahtari = "Palet";

    private static readonly string DosyaYolu = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SigortaAcentesi",
        "gorunum.json");

    /// <summary>
    /// Kayıtlı görünümü uygular, ardından tema veya palet her değiştiğinde yeni seçimi kaydeder.
    /// Uygulama açılırken, ilk form gösterilmeden önce bir kez çağrılır.
    /// </summary>
    public static void YukleVeUygula()
    {
        if (!KayitliGorunumuUygula())
        {
            VarsayilaniUygula();
        }

        UserLookAndFeel.Default.StyleChanged += (_, _) => Kaydet();
    }

    private static void VarsayilaniUygula() =>
        UserLookAndFeel.Default.SetSkinStyle(SkinSvgPalette.Bezier.Grasshopper);

    private static bool KayitliGorunumuUygula()
    {
        try
        {
            if (!File.Exists(DosyaYolu))
            {
                return false;
            }

            JsonNode? kok = JsonNode.Parse(File.ReadAllText(DosyaYolu));
            string? tema = kok?[TemaAnahtari]?.GetValue<string>();
            string? palet = kok?[PaletAnahtari]?.GetValue<string>();

            // Tema adı geçerli değilse (ör. DevExpress sürümü değişti) varsayılana dönülür.
            if (string.IsNullOrWhiteSpace(tema) || SkinManager.Default.Skins[tema] is null)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(palet))
            {
                UserLookAndFeel.Default.SetSkinStyle(tema);
            }
            else
            {
                UserLookAndFeel.Default.SetSkinStyle(tema, palet);
            }

            return UserLookAndFeel.Default.ActiveSkinName == tema;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException)
        {
            // Görünüm tercihi kritik değil: okunamazsa varsayılan görünümle devam edilir.
            return false;
        }
    }

    private static void Kaydet()
    {
        var kok = new JsonObject
        {
            [TemaAnahtari] = UserLookAndFeel.Default.ActiveSkinName,
            [PaletAnahtari] = UserLookAndFeel.Default.ActiveSvgPaletteName
        };

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu)!);
            File.WriteAllText(DosyaYolu, kok.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Kaydedilemezse uygulama çalışmaya devam eder; bir sonraki açılış varsayılan görünümle gelir.
        }
    }
}
