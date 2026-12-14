using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraTab;
using SigortaAcentesi.Domain.Modeller;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.UI.Bilesenler;

namespace SigortaAcentesi.UI.Formlar;

/// <summary>
/// Yapay zekanın yazdığı yenileme hatırlatması: "SMS" ve "E-posta" sekmeleri. Metinler gönderilmeden önce
/// elle düzeltilebilir; "Kopyala" açık sekmedeki metni (e-postada konu satırıyla birlikte) panoya kopyalar.
/// </summary>
public class HatirlatmaMesajiFormu : XtraForm
{
    private readonly XtraTabControl _sekmeler = new();
    private readonly XtraTabPage _smsSekmesi = new();
    private readonly XtraTabPage _epostaSekmesi = new();
    private readonly MemoEdit _sms = new();
    private readonly LabelControl _smsUzunlugu = new();
    private readonly TextEdit _konu = new();
    private readonly MemoEdit _eposta = new();
    private readonly LabelControl _durum = new();

    public HatirlatmaMesajiFormu(Police police, HatirlatmaMesaji mesaj)
    {
        Text = $"Yenileme Hatırlatması · {police.PoliceNo}";
        IconOptions.SvgImage = Simgeler.Getir(Simgeler.HatirlatmaMesaji);
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(680, 560);
        MinimumSize = new Size(520, 420);
        ShowInTaskbar = false;
        MinimizeBox = false;

        _smsSekmesi.Text = "SMS";
        _smsSekmesi.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Sms);
        _smsSekmesi.ImageOptions.SvgImageSize = new Size(16, 16);
        _epostaSekmesi.Text = "E-posta";
        _epostaSekmesi.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Eposta);
        _epostaSekmesi.ImageOptions.SvgImageSize = new Size(16, 16);
        _sekmeler.Dock = DockStyle.Fill;
        _sekmeler.TabPages.AddRange([_smsSekmesi, _epostaSekmesi]);
        _sekmeler.SelectedPageChanged += (_, _) => _durum.Text = string.Empty;

        SmsSekmesiniKur(mesaj.Sms);
        EpostaSekmesiniKur(mesaj);

        PanelControl alt = Editorler.DugmePaneli();
        SimpleButton kapat = Editorler.Dugme(new SimpleButton(), "Kapat", Simgeler.Iptal, DockStyle.Right, (_, _) => Close());
        kapat.DialogResult = DialogResult.Cancel;
        CancelButton = kapat;
        SimpleButton kopyala = Editorler.Dugme(new SimpleButton(), "Kopyala", Simgeler.Kopyala, DockStyle.Right, (_, _) => Kopyala());
        _durum.Dock = DockStyle.Fill;
        _durum.AutoSizeMode = LabelAutoSizeMode.None;
        _durum.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        _durum.Appearance.ForeColor = DXSkinColors.ForeColors.Information;
        alt.Controls.Add(_durum);
        alt.Controls.Add(kopyala);
        alt.Controls.Add(kapat);

        Controls.Add(_sekmeler);
        Controls.Add(AliciBilgisi(police));
        Controls.Add(alt);
    }

    /// <summary>Üstte kime gönderileceği: müşterinin adı, telefonu ve e-postası.</summary>
    private static LabelControl AliciBilgisi(Police police)
    {
        Musteri? musteri = police.Musteri;
        var bilgi = new LabelControl
        {
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            AllowHtmlString = true,
            Padding = new Padding(12, 10, 12, 10),
            Text = $"<size=+2><b>{musteri?.TamAd}</b></size>   <color=gray>{police.TurAdi} · {police.PoliceNo} · " +
                   $"bitiş {police.BitisTarihi:dd.MM.yyyy}</color><br>" +
                   $"Telefon: <b>{musteri?.TelefonBicimli ?? "-"}</b>     E-posta: <b>{musteri?.Eposta ?? "kayıtlı değil"}</b>"
        };
        return bilgi;
    }

    private void SmsSekmesiniKur(string metin)
    {
        _sms.Dock = DockStyle.Fill;
        _sms.Properties.WordWrap = true;
        _sms.Text = metin;
        _sms.EditValueChanged += (_, _) => SmsUzunlugunuYaz();

        _smsUzunlugu.Dock = DockStyle.Bottom;
        _smsUzunlugu.AutoSizeMode = LabelAutoSizeMode.None;
        _smsUzunlugu.Height = 26;
        _smsUzunlugu.Padding = new Padding(2, 4, 0, 0);
        _smsUzunlugu.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;
        SmsUzunlugunuYaz();

        _smsSekmesi.Padding = new Padding(10);
        _smsSekmesi.Controls.Add(_sms);
        _smsSekmesi.Controls.Add(_smsUzunlugu);
    }

    private void EpostaSekmesiniKur(HatirlatmaMesaji mesaj)
    {
        _konu.Dock = DockStyle.Top;
        _konu.Text = mesaj.EpostaKonusu;
        _konu.Properties.NullValuePrompt = "Konu";

        var konuEtiketi = new LabelControl
        {
            Text = "Konu",
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.None,
            Height = 22
        };
        var bosluk = new PanelControl { Dock = DockStyle.Top, Height = 8, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };

        _eposta.Dock = DockStyle.Fill;
        _eposta.Properties.WordWrap = true;
        _eposta.Text = mesaj.EpostaMetni.ReplaceLineEndings(Environment.NewLine);

        _epostaSekmesi.Padding = new Padding(10);
        _epostaSekmesi.Controls.Add(_eposta);
        _epostaSekmesi.Controls.Add(bosluk);
        _epostaSekmesi.Controls.Add(_konu);
        _epostaSekmesi.Controls.Add(konuEtiketi);
    }

    private void SmsUzunlugunuYaz()
    {
        int uzunluk = _sms.Text.Length;
        _smsUzunlugu.Text = $"{uzunluk} karakter";
    }

    private void Kopyala()
    {
        bool smsAcik = _sekmeler.SelectedTabPage == _smsSekmesi;
        string metin = smsAcik
            ? _sms.Text.Trim()
            : $"Konu: {_konu.Text.Trim()}{Environment.NewLine}{Environment.NewLine}{_eposta.Text.Trim()}";

        try
        {
            Clipboard.SetText(metin);
            _durum.Text = smsAcik ? "SMS metni panoya kopyalandı." : "E-posta (konu ve metin) panoya kopyalandı.";
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            Mesajlar.Uyari(this, "Pano şu anda başka bir program tarafından kullanılıyor. Lütfen tekrar deneyin.");
        }
    }
}
