using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Layout;
using DevExpress.XtraEditors;
using SigortaAcentesi.Domain.Filtreler;

namespace SigortaAcentesi.UI.Bilesenler;

/// <summary>
/// Yapay zekanın sorudan anladığı arama ölçütlerini listenin üstünde etiketler (chip) halinde gösterir.
/// Her etiketin çarpısı o ölçütü kaldırır; "Aramayı temizle" tüm ölçütleri siler. Filtre boşken gizlenir.
/// </summary>
public class OlcutEtiketleri : PanelControl
{
    private const int EnFazlaSoruUzunlugu = 70;

    private readonly StackPanel _alan = new();
    private readonly LabelControl _soru = new();
    private readonly LabelControl _sonuc = new();
    private readonly HyperlinkLabelControl _temizle = new();
    private readonly List<SimpleButton> _etiketler = new();

    public OlcutEtiketleri()
    {
        Dock = DockStyle.Top;
        Height = 44;
        Visible = false;
        BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        Padding = new Padding(12, 4, 12, 6);

        _alan.Dock = DockStyle.Fill;
        _alan.LayoutDirection = StackPanelLayoutDirection.LeftToRight;

        _soru.AllowHtmlString = true;
        _soru.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.YapayZeka);
        _soru.ImageOptions.SvgImageSize = new Size(20, 20);
        _soru.ImageAlignToText = ImageAlignToText.LeftCenter;
        _soru.Margin = new Padding(0, 0, 12, 0);

        _sonuc.Margin = new Padding(6, 0, 12, 0);
        _sonuc.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;

        _temizle.Text = "Aramayı temizle";
        _temizle.Cursor = Cursors.Hand;
        _temizle.Click += (_, _) => Temizlendi?.Invoke(this, EventArgs.Empty);

        Controls.Add(_alan);
    }

    /// <summary>Kullanıcı bir etiketin çarpısına bastı.</summary>
    public event EventHandler<FiltreOlcutu>? OlcutKaldirildi;

    /// <summary>Kullanıcı "Aramayı temizle"ye bastı.</summary>
    public event EventHandler? Temizlendi;

    /// <summary>Etiketleri filtreye göre yeniden çizer; filtre yoksa ya da boşsa çubuk gizlenir.</summary>
    public void Goster(string soru, PoliceFiltresi? filtre, int eslesen, int toplam)
    {
        _alan.SuspendLayout();
        foreach (SimpleButton etiket in _etiketler)
        {
            etiket.Dispose();
        }

        _etiketler.Clear();
        _alan.Controls.Clear();

        if (filtre is null || filtre.BosMu)
        {
            Visible = false;
            _alan.ResumeLayout();
            return;
        }

        string kisaSoru = soru.Length > EnFazlaSoruUzunlugu ? soru[..EnFazlaSoruUzunlugu] + "…" : soru;
        // DevExpress HTML biçimi sayısal karakter kodlarını (&#231;) çözmez; yalnızca etiket açan işaretler değiştirilir,
        // Türkçe harfler olduğu gibi kalır.
        string guvenliSoru = kisaSoru.Replace('<', '‹').Replace('>', '›');
        _soru.Text = $"<b>Yapay zeka:</b> <i>“{guvenliSoru}”</i>";
        _soru.ToolTip = soru;
        _alan.Controls.Add(_soru);

        foreach ((FiltreOlcutu olcut, string metin) in filtre.Olcutler())
        {
            SimpleButton etiket = EtiketOlustur(olcut, metin);
            _etiketler.Add(etiket);
            _alan.Controls.Add(etiket);
        }

        _sonuc.Text = $"{eslesen} / {toplam} poliçe";
        _alan.Controls.Add(_sonuc);
        _alan.Controls.Add(_temizle);
        _alan.ResumeLayout();
        Visible = true;
    }

    private SimpleButton EtiketOlustur(FiltreOlcutu olcut, string metin)
    {
        var etiket = new SimpleButton
        {
            Text = metin,
            Height = 30,
            AllowFocus = false,
            Margin = new Padding(0, 0, 6, 0),
            ToolTip = $"{metin} — bu ölçütü kaldırmak için tıklayın"
        };
        etiket.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.OlcutKaldir);
        etiket.ImageOptions.SvgImageSize = new Size(14, 14);
        etiket.ImageOptions.ImageToTextAlignment = ImageAlignToText.RightCenter;
        etiket.ImageOptions.ImageToTextIndent = 8;
        etiket.Appearance.BackColor = DXSkinColors.FillColors.Primary;
        etiket.Appearance.ForeColor = Color.White;
        etiket.Appearance.Options.UseBackColor = true;
        etiket.Appearance.Options.UseForeColor = true;
        etiket.Width = etiket.CalcBestSize().Width + 12;
        // Etiket kendi Click olayı içinde yok edilmesin diye kaldırma işlemi olay bitince yapılır.
        etiket.Click += (_, _) => BeginInvoke(() => OlcutKaldirildi?.Invoke(this, olcut));
        return etiket;
    }
}
