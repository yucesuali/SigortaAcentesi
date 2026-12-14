using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGauges.Core.Base;
using DevExpress.XtraGauges.Core.Drawing;
using DevExpress.XtraGauges.Core.Model;
using DevExpress.XtraGauges.Win;
using DevExpress.XtraGauges.Win.Base;
using DevExpress.XtraGauges.Win.Gauges.Circular;

namespace SigortaAcentesi.UI.Bilesenler;

/// <summary>
/// Yüzde gösteren yarım daire gösterge (GaugeControl): gri iz üzerinde değere kadar dolan renkli yay, ortada
/// büyük yüzde, altında başlık ve ayrıntı. Yay rengi değere göre seçilir (iyi / orta / zayıf) ve tüm renkler
/// temanın paletinden okunur; tema değişince gösterge yeniden boyanır.
/// </summary>
public class OranGostergesi : XtraUserControl
{
    private const float Merkez = 125f;
    private const float Yaricap = 105f;
    private const float YayKalinligi = 18f;

    private readonly GaugeControl _gosterge = new();
    private readonly CircularGauge _daire;
    private readonly ArcScaleComponent _olcek;
    private readonly ArcScaleRangeBarComponent _iz;
    private readonly ArcScaleRangeBarComponent _yay;
    private readonly LabelComponent _yuzde;
    private readonly LabelControl _altYazi = new();
    private readonly string _baslik;

    private double? _oran;
    private string _ayrinti = string.Empty;

    public OranGostergesi(string baslik)
    {
        _baslik = baslik;
        Dock = DockStyle.Fill;

        _gosterge.Dock = DockStyle.Fill;
        _gosterge.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        _gosterge.BackColor = Color.Transparent;
        _gosterge.AutoLayout = true;

        _daire = _gosterge.AddCircularGauge();
        _daire.AutoSize = DefaultBoolean.True;

        _olcek = _daire.AddScale();
        _olcek.Center = new PointF2D(Merkez, Merkez);
        _olcek.RadiusX = Yaricap;
        _olcek.RadiusY = Yaricap;
        _olcek.StartAngle = 180f;
        _olcek.EndAngle = 360f;
        _olcek.MinValue = 0f;
        _olcek.MaxValue = 100f;
        _olcek.Value = 0f;
        _olcek.MajorTickCount = 0;
        _olcek.MinorTickCount = 0;
        _olcek.MajorTickmark.ShowTick = false;
        _olcek.MajorTickmark.ShowText = false;
        _olcek.MinorTickmark.ShowTick = false;
        _olcek.AppearanceScale.Width = 0f;

        // Arkadaki tam yay (iz) ve önde değere kadar dolan yay.
        _iz = YayEkle();
        _iz.AnchorValue = 0f;
        _iz.EndOffset = 0f;
        _yay = YayEkle();
        _yay.AnchorValue = 0f;

        _yuzde = _daire.AddLabel();
        _yuzde.Position = new PointF2D(Merkez, Merkez - 30f);
        _yuzde.Size = new SizeF(200f, 60f);
        _yuzde.AppearanceText.Font = new Font("Segoe UI", 26f, FontStyle.Bold);

        _altYazi.Dock = DockStyle.Bottom;
        _altYazi.AutoSizeMode = LabelAutoSizeMode.None;
        _altYazi.Height = 58;
        _altYazi.Appearance.TextOptions.VAlignment = VertAlignment.Top;
        _altYazi.AllowHtmlString = true;
        _altYazi.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        _altYazi.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        _altYazi.Padding = new Padding(6, 0, 6, 4);

        Controls.Add(_gosterge);
        Controls.Add(_altYazi);

        UserLookAndFeel.Default.StyleChanged += TemaDegisti;
        Boya();
    }

    /// <summary>Oranı (yüzde, 0-100) gösterir; null ise "veri yok" görünümü.</summary>
    public void Goster(double? oran, string ayrinti)
    {
        _oran = oran is double d ? Math.Clamp(d, 0, 100) : null;
        _ayrinti = ayrinti;
        Boya();
    }

    private ArcScaleRangeBarComponent YayEkle()
    {
        ArcScaleRangeBarComponent yay = _daire.AddRangeBar();
        yay.ArcScale = _olcek;
        yay.StartOffset = Yaricap - YayKalinligi;
        yay.EndOffset = 0f;
        yay.RoundedCaps = true;
        return yay;
    }

    private void Boya()
    {
        Color yazi = TemaRengi.Coz(DXSkinColors.ForeColors.ControlText);
        Color soluk = TemaRengi.Coz(DXSkinColors.ForeColors.DisabledText);
        Color vurgu = _oran switch
        {
            null => soluk,
            >= 80 => TemaRengi.Coz(DXSkinColors.FillColors.Success),
            >= 50 => TemaRengi.Coz(DXSkinColors.FillColors.Warning),
            _ => TemaRengi.Coz(DXSkinColors.FillColors.Danger)
        };

        _daire.BeginUpdate();
        _iz.Value = 100f;
        _iz.AppearanceRangeBar.ContentBrush = new SolidBrushObject(Color.FromArgb(60, soluk));
        _yay.Value = (float)(_oran ?? 0);
        _yay.AppearanceRangeBar.ContentBrush = new SolidBrushObject(_oran is > 0 ? vurgu : Color.Transparent);
        _yuzde.Text = _oran is double oran ? $"%{oran:0}" : "—";
        _yuzde.AppearanceText.TextBrush = new SolidBrushObject(_oran is null ? soluk : yazi);
        _daire.EndUpdate();

        _altYazi.Text = $"<b><size=+2>{_baslik}</size></b><br><color=#{soluk.R:X2}{soluk.G:X2}{soluk.B:X2}>{_ayrinti}</color>";
    }

    // Tema tamamen uygulandıktan sonra renkler yeniden okunsun diye boyama bir sonraki mesaja ertelenir.
    private void TemaDegisti(object? sender, EventArgs e)
    {
        if (IsHandleCreated)
        {
            BeginInvoke(Boya);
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
