using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;

namespace SigortaAcentesi.UI.Yerellestirme;

/// <summary>
/// Renk paleti menüsündeki grup başlıkları (General, Light, Dark...) temanın kendi palet kategorilerinden
/// gelir ve BarLocalizer'da bulunmaz. Menü her açıldığında galeri yeniden doldurulduğu için başlıklar
/// açılış anında Türkçeye çevrilir. Palet adları (Grasshopper vb.) özel ad olduğu için değişmez.
/// </summary>
public static class PaletGrubuAdlari
{
    private static readonly Dictionary<string, string> Ceviriler = new(StringComparer.OrdinalIgnoreCase)
    {
        ["General"] = "Genel",
        ["Inspired"] = "Esinlenilmiş",
        ["Light"] = "Açık",
        ["Dark"] = "Koyu",
        ["Accessibility"] = "Erişilebilirlik",
        ["Default"] = "Varsayılan",
        ["Custom"] = "Özel",
        ["Colorful"] = "Renkli",
        ["High Contrast"] = "Yüksek karşıtlık",
    };

    public static void Bagla(SkinPaletteDropDownButtonItem paletSecimi)
    {
        // Açılır galeri düğme başlık çubuğuna yerleşince oluşturulur; o ana kadar beklenir.
        void Dene(object? gonderen, EventArgs e)
        {
            if (paletSecimi.DropDownControl is GalleryDropDown acilir)
            {
                Application.Idle -= Dene;
                acilir.BeforePopup += (_, _) => Cevir(acilir);
                acilir.Popup += (_, _) => Cevir(acilir);
            }
        }

        Application.Idle += Dene;
    }

    private static void Cevir(GalleryDropDown acilir)
    {
        foreach (GalleryItemGroup grup in acilir.Gallery.Groups)
        {
            if (Ceviriler.TryGetValue(grup.Caption, out string? turkce))
            {
                grup.Caption = turkce;
            }
        }
    }
}
