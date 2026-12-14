using DevExpress.LookAndFeel;
using DevExpress.Utils.Colors;

namespace SigortaAcentesi.UI.Bilesenler;

/// <summary>
/// DXSkinColors değerleri gerçek RGB değil, DevExpress kontrollerinin çizerken çözdüğü "tema rengi" işaretleridir.
/// Kendi çizdiğimiz yerlerde (gösterge fırçaları, HTML metin rengi, kart şeridi) bu işaretler etkin tema ve
/// palete göre gerçek renge çevrilir; böylece açık ve koyu temada doğru renk kullanılır.
/// </summary>
public static class TemaRengi
{
    public static Color Coz(Color temaRengi) =>
        DXSkinColorHelper.GetDXSkinColor(
            temaRengi,
            UserLookAndFeel.Default.ActiveSkinName,
            UserLookAndFeel.Default.ActiveSvgPaletteName);

    /// <summary>DevExpress HTML biçimlendirmesindeki &lt;color=...&gt; için #RRGGBB.</summary>
    public static string Html(Color temaRengi)
    {
        Color renk = Coz(temaRengi);
        return $"#{renk.R:X2}{renk.G:X2}{renk.B:X2}";
    }
}
