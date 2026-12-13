using DevExpress.Utils;
using DevExpress.XtraEditors;

namespace SigortaAcentesi.UI.Sayfalar;

/// <summary>Henüz yazılmamış bölümler için yer tutucu sayfa.</summary>
public class YakindaSayfasi : TemelSayfa
{
    public YakindaSayfasi(string baslik, string simge)
        : base(baslik)
    {
        var etiket = new LabelControl
        {
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None,
            Text = $"{baslik}\n\nBu bölüm yakında eklenecek.",
            AllowHtmlString = false
        };
        etiket.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        etiket.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        etiket.Appearance.FontSizeDelta = 4;
        etiket.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;
        etiket.ImageOptions.SvgImage = Simgeler.Getir(simge);
        etiket.ImageOptions.SvgImageSize = new Size(96, 96);
        etiket.ImageAlignToText = ImageAlignToText.TopCenter;

        Controls.Add(etiket);
    }
}
