using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;

namespace SigortaAcentesi.UI.Bilesenler;

/// <summary>
/// Özet sayfasının üstündeki büyük sayı kartı: solda simge ve renkli şerit, sağda büyük sayı, başlık ve kısa açıklama.
/// Vurgu rengi temanın paletinden (DXSkinColors) her çizimde yeniden okunur; tema değişince kart kendini günceller.
/// </summary>
public class OzetKarti : PanelControl
{
    private const int SeritGenisligi = 5;

    private readonly Func<Color> _vurguRengi;
    private readonly LabelControl _simge = new();
    private readonly LabelControl _metin = new();

    private string _sayi = "-";
    private string _baslik;
    private string _aciklama = string.Empty;

    public OzetKarti(string baslik, string simge, Func<Color> vurguRengi)
    {
        _baslik = baslik;
        _vurguRengi = vurguRengi;

        Dock = DockStyle.Fill;
        Margin = new Padding(6);
        Padding = new Padding(SeritGenisligi + 10, 6, 8, 6);

        _simge.Dock = DockStyle.Left;
        _simge.AutoSizeMode = LabelAutoSizeMode.None;
        _simge.Width = 46;
        _simge.ImageOptions.SvgImage = Simgeler.Getir(simge);
        _simge.ImageOptions.SvgImageSize = new Size(34, 34);
        _simge.ImageAlignToText = ImageAlignToText.LeftCenter;

        _metin.Dock = DockStyle.Fill;
        _metin.AutoSizeMode = LabelAutoSizeMode.None;
        _metin.AllowHtmlString = true;
        _metin.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        _metin.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

        Controls.Add(_metin);
        Controls.Add(_simge);

        Paint += (_, e) =>
        {
            using var firca = new SolidBrush(TemaRengi.Coz(_vurguRengi()));
            e.Graphics.FillRectangle(firca, 1, 1, SeritGenisligi, Height - 2);
        };
        UserLookAndFeel.Default.StyleChanged += TemaDegisti;
    }

    public void Goster(string sayi, string baslik, string aciklama)
    {
        _sayi = sayi;
        _baslik = baslik;
        _aciklama = aciklama;
        MetniYaz();
    }

    private void MetniYaz()
    {
        string vurgu = TemaRengi.Html(_vurguRengi());
        string soluk = TemaRengi.Html(DXSkinColors.ForeColors.DisabledText);
        _metin.Text =
            $"<size=+14><b><color={vurgu}>{_sayi}</color></b></size><br>" +
            $"<b>{_baslik}</b><br>" +
            $"<size=-1><color={soluk}>{_aciklama}</color></size>";
        Invalidate();
    }

    // Tema tamamen uygulandıktan sonra renkler yeniden okunsun diye yazım bir sonraki mesaja ertelenir.
    private void TemaDegisti(object? sender, EventArgs e)
    {
        if (IsHandleCreated)
        {
            BeginInvoke(MetniYaz);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            UserLookAndFeel.Default.StyleChanged -= TemaDegisti;
        }

        base.Dispose(disposing);
    }
}
