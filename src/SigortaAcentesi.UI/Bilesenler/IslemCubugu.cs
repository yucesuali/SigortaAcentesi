using DevExpress.Utils;
using DevExpress.Utils.Layout;
using DevExpress.XtraEditors;

namespace SigortaAcentesi.UI.Bilesenler;

/// <summary>
/// Her sayfanın üstündeki işlem çubuğu: solda sayfa başlığı ve ikonlu düğmeler,
/// sağda arama kutusu (SearchControl).
/// </summary>
public class IslemCubugu : PanelControl
{
    private readonly StackPanel _dugmeAlani = new();

    public IslemCubugu(string baslik)
    {
        Dock = DockStyle.Top;
        Height = 56;
        BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        Padding = new Padding(12, 10, 12, 10);

        Arama = new SearchControl { Dock = DockStyle.Right, Width = 300 };
        Arama.Properties.NullValuePrompt = "Ara (poliçe no, müşteri, plaka...)";
        Arama.Properties.ShowClearButton = true;

        _dugmeAlani.Dock = DockStyle.Fill;
        _dugmeAlani.LayoutDirection = StackPanelLayoutDirection.LeftToRight;

        var baslikEtiketi = new LabelControl { Text = baslik, Margin = new Padding(0, 0, 24, 0) };
        baslikEtiketi.Appearance.FontSizeDelta = 6;
        baslikEtiketi.Appearance.FontStyleDelta = FontStyle.Bold;
        _dugmeAlani.Controls.Add(baslikEtiketi);

        Controls.Add(_dugmeAlani);
        Controls.Add(Arama);
    }

    public SearchControl Arama { get; }

    public SimpleButton DugmeEkle(string metin, string simge, EventHandler tiklandi)
    {
        var dugme = new SimpleButton
        {
            Text = metin,
            Height = 34,
            AutoWidthInLayoutControl = true,
            Margin = new Padding(0, 0, 6, 0)
        };
        dugme.ImageOptions.SvgImage = Simgeler.Getir(simge);
        dugme.ImageOptions.SvgImageSize = new Size(20, 20);
        dugme.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
        dugme.Width = dugme.CalcBestSize().Width + 16;
        dugme.Click += tiklandi;
        _dugmeAlani.Controls.Add(dugme);
        return dugme;
    }

    /// <summary>
    /// Aynı gruptaki düğmelerden yalnızca birinin basılı kalabildiği seçim düğmesi
    /// (örnek: Kart / Liste görünüm geçişi). Grubun ilk düğmesinin solunda boşluk bırakılır.
    /// </summary>
    public CheckButton SecimDugmesiEkle(string metin, string simge, int grup, bool grubunIlki, Action secildi)
    {
        var dugme = new CheckButton
        {
            Text = metin,
            Height = 34,
            GroupIndex = grup,
            Margin = new Padding(grubunIlki ? 18 : 0, 0, 0, 0)
        };
        dugme.ImageOptions.SvgImage = Simgeler.Getir(simge);
        dugme.ImageOptions.SvgImageSize = new Size(20, 20);
        dugme.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
        dugme.Width = dugme.CalcBestSize().Width + 16;
        dugme.CheckedChanged += (_, _) =>
        {
            if (dugme.Checked)
            {
                secildi();
            }
        };
        _dugmeAlani.Controls.Add(dugme);
        return dugme;
    }
}
