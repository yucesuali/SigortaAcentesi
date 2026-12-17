using DevExpress.Data;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using SigortaAcentesi.Business;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.Domain.Yardimcilar;
using SigortaAcentesi.UI.Bilesenler;
using SigortaAcentesi.UI.Sihirbaz;

namespace SigortaAcentesi.UI.Formlar;

/// <summary>
/// Poliçe detayı: üstte türün simgesi ve poliçe bilgileri (Düzenle düğmesiyle sihirbaz açılır),
/// altta iki sekme:
/// <list type="bullet">
/// <item>Taksitler: ödeme planı; seçili taksitler "ödendi" işaretlenir, yanlış işaret geri alınır,
/// "Taksitlendir" ile prim seçilen sayıda aylık taksite bölünür. Gecikmiş taksitler kırmızıdır.</item>
/// <item>Hasarlar: poliçenin hasar dosyaları; buradan yeni dosya açılıp düzenlenebilir.</item>
/// </list>
/// İş kuralları servislerdedir; form yalnızca sonucu ve hatayı gösterir.
/// </summary>
public class PoliceDetayFormu : XtraForm
{
    private const string TaksitDurumAlani = "DurumMetni";

    private readonly Servisler _servisler;
    private readonly int _policeId;
    private Police? _police;

    private readonly PictureEdit _turSimgesi = new();
    private readonly LabelControl _bilgi = new();
    private readonly XtraTabControl _sekmeler = new();
    private readonly XtraTabPage _taksitSekmesi = new();
    private readonly XtraTabPage _hasarSekmesi = new();
    private readonly GridControl _taksitGrid = new();
    private readonly GridControl _hasarGrid = new();
    private readonly GridView _taksitler;
    private readonly GridView _hasarlar;
    private readonly LabelControl _odemeOzeti = new();

    public PoliceDetayFormu(Servisler servisler, int policeId)
    {
        _servisler = servisler;
        _policeId = policeId;

        Text = "Poliçe Detayı";
        IconOptions.SvgImage = Simgeler.Getir(Simgeler.Policeler);
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(1000, 660);
        MinimumSize = new Size(840, 540);
        ShowInTaskbar = false;
        MinimizeBox = false;

        PanelControl ust = UstBilgiPaneliniKur();

        _taksitSekmesi.Text = "Taksitler";
        _taksitSekmesi.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Taksitler);
        _taksitSekmesi.ImageOptions.SvgImageSize = new Size(16, 16);
        _hasarSekmesi.Text = "Hasarlar";
        _hasarSekmesi.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Hasarlar);
        _hasarSekmesi.ImageOptions.SvgImageSize = new Size(16, 16);
        _sekmeler.Dock = DockStyle.Fill;
        _sekmeler.TabPages.AddRange([_taksitSekmesi, _hasarSekmesi]);

        _taksitler = TaksitSekmesiniKur();
        _hasarlar = HasarSekmesiniKur();

        PanelControl alt = Editorler.DugmePaneli();
        SimpleButton kapat = Editorler.Dugme(new SimpleButton(), "Kapat", Simgeler.Iptal, DockStyle.Right, (_, _) => Close());
        kapat.DialogResult = DialogResult.Cancel;
        CancelButton = kapat;
        alt.Controls.Add(kapat);

        Controls.Add(_sekmeler);
        Controls.Add(alt);
        Controls.Add(ust);

        Load += async (_, _) => await YukleAsync();
    }

    /// <summary>Poliçe, taksitleri veya hasarları bu formdan değiştirildiyse true; liste yenilenmelidir.</summary>
    public bool PoliceDegisti { get; private set; }

    /// <summary>Formu Taksitler yerine Hasarlar sekmesiyle açar.</summary>
    public void HasarSekmesiniGoster() => _sekmeler.SelectedTabPage = _hasarSekmesi;

    // ---- Yükleme ----

    private async Task YukleAsync()
    {
        try
        {
            UseWaitCursor = true;

            Police police = await _servisler.Policeler.GetirAsync(_policeId);
            _police = police;
            List<Taksit> taksitler = police.Taksitler.OrderBy(t => t.TaksitNo).ToList();
            List<HasarKaydi> hasarlar = police.Hasarlar.OrderByDescending(h => h.HasarTarihi).ToList();

            BilgileriYaz(police);
            OdemeOzetiniYaz(taksitler);
            _taksitGrid.DataSource = taksitler;
            _hasarGrid.DataSource = hasarlar;
            _taksitSekmesi.Text = $"Taksitler ({taksitler.Count})";
            _hasarSekmesi.Text = $"Hasarlar ({hasarlar.Count})";
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void BilgileriYaz(Police p)
    {
        Text = $"Poliçe Detayı - {p.PoliceNo} ({p.TurAdi})";
        _turSimgesi.SvgImage = Simgeler.Getir(Simgeler.Tur(p.PoliceTuru));

        string durum = p.YenilemeDurumu switch
        {
            YenilemeDurumu.Iptal => "<color=gray><s>İptal edildi</s></color>",
            YenilemeDurumu.Yenilendi => $"<color=gray><b>Yenilendi</b> (yeni poliçe: {p.YenilemesiniBul()?.PoliceNo})</color>",
            YenilemeDurumu.SuresiDoldu => $"<color=red><b>Süresi doldu</b> ({-p.KalanGun} gün önce)</color>",
            YenilemeDurumu.Yaklasiyor => $"<color=darkorange><b>Yenileme yaklaşıyor</b> ({p.KalanGun} gün kaldı)</color>",
            _ => $"Aktif ({p.KalanGun} gün kaldı)"
        };

        _bilgi.Text =
            $"<size=+6><b>{p.PoliceNo}</b></size>   <size=+2>{p.TurAdi} Poliçesi</size><br>" +
            $"Müşteri: <b>{p.Musteri?.TamAd}</b>     Temsilci: {p.Temsilci?.TamAd}<br>" +
            $"Sigorta konusu: {p.OzetBilgi()}<br>" +
            $"Dönem: {p.BaslangicTarihi:dd.MM.yyyy} - {p.BitisTarihi:dd.MM.yyyy}     Durum: {durum}<br>" +
            $"Prim: <b>{p.Prim:n2} ₺</b>";
    }

    private void OdemeOzetiniYaz(List<Taksit> taksitler)
    {
        if (taksitler.Count == 0)
        {
            _odemeOzeti.Text = "<color=gray>Bu poliçenin ödeme planı yok. \"Taksitlendir\" ile oluşturabilirsiniz.</color>";
            return;
        }

        decimal odenen = taksitler.Where(t => t.OdendiMi).Sum(t => t.Tutar);
        decimal kalan = taksitler.Where(t => !t.OdendiMi).Sum(t => t.Tutar);
        List<Taksit> gecikmisler = taksitler.Where(t => t.GecikmisMi).ToList();
        string gecikme = gecikmisler.Count == 0
            ? "Gecikmiş taksit yok"
            : $"<color=red><b>{gecikmisler.Count} gecikmiş taksit ({gecikmisler.Sum(t => t.Tutar):n2} ₺)</b></color>";

        _odemeOzeti.Text = $"Ödenen: <b>{odenen:n2} ₺</b>     Kalan: <b>{kalan:n2} ₺</b>     {gecikme}";
    }

    // ---- Taksit işlemleri ----

    private List<Taksit> SeciliTaksitler() =>
        _taksitler.GetSelectedRows()
            .Where(satir => satir >= 0)
            .Select(satir => _taksitler.GetRow(satir))
            .OfType<Taksit>()
            .ToList();

    private async Task OdendiIsaretleAsync()
    {
        List<Taksit> odenmemisler = SeciliTaksitler().Where(t => !t.OdendiMi).ToList();
        if (odenmemisler.Count == 0)
        {
            Mesajlar.Uyari(this, "Lütfen ödenmemiş bir veya daha fazla taksit seçin (satır başındaki kutularla birden fazla taksit seçebilirsiniz).");
            return;
        }

        string numaralar = string.Join(", ", odenmemisler.Select(t => $"{t.TaksitNo}."));
        if (!Mesajlar.Onayla(this,
                $"{numaralar} taksit (toplam {odenmemisler.Sum(t => t.Tutar):n2} ₺) bugünün tarihiyle ödendi olarak işaretlensin mi?",
                "Ödeme Kaydı"))
        {
            return;
        }

        await IslemYapAsync(() => _servisler.Taksitler.OdendiOlarakIsaretleAsync(odenmemisler.Select(t => t.Id), DateTime.Today));
    }

    private async Task OdemeyiGeriAlAsync()
    {
        if (_taksitler.GetFocusedRow() is not Taksit { OdendiMi: true } taksit)
        {
            Mesajlar.Uyari(this, "Lütfen ödendi olarak işaretlenmiş bir taksit seçin.");
            return;
        }

        if (Mesajlar.Onayla(this,
                $"{taksit.TaksitNo}. taksitin ödeme kaydı ({taksit.OdemeTarihi:dd.MM.yyyy}) geri alınsın mı?\n" +
                "Taksit yeniden ödenmemiş görünecek.",
                "Ödemeyi Geri Al"))
        {
            await IslemYapAsync(() => _servisler.Taksitler.OdemeyiGeriAlAsync(taksit.Id));
        }
    }

    /// <summary>Taksit sayısını sorar ve primi o kadar aylık taksite bölen yeni ödeme planı kurar.</summary>
    private async Task TaksitlendirAsync()
    {
        if (_police is not Police police)
        {
            return;
        }

        if (police.Taksitler.Any(t => t.OdendiMi))
        {
            Mesajlar.IsKurali(this,
                "Bu poliçenin ödenmiş taksiti olduğu için ödeme planı yeniden oluşturulamaz.\n" +
                "Önce ödeme kayıtlarını geri almanız gerekir.", "Taksitlendirilemez");
            return;
        }

        SpinEdit sayiKutusu = Editorler.TamSayiKutusu(1, Police.EnFazlaTaksit);
        DateTime ilkVade = police.BaslangicTarihi > DateTime.Today ? police.BaslangicTarihi : DateTime.Today;
        var soru = new XtraInputBoxArgs
        {
            Owner = this,
            Caption = "Taksitlendir",
            Prompt = $"Prim ({police.Prim:n2} ₺) kaç taksite bölünsün? (1-{Police.EnFazlaTaksit})\n" +
                     $"İlk vade {ilkVade:dd.MM.yyyy}, sonrakiler birer ay arayla.",
            DefaultResponse = Math.Max(1, police.Taksitler.Count),
            Editor = sayiKutusu
        };

        if (XtraInputBox.Show(soru) is not object cevap)
        {
            return;
        }

        int taksitSayisi = Convert.ToInt32(cevap);
        if (police.Taksitler.Count > 0 &&
            !Mesajlar.Onayla(this,
                $"Mevcut {police.Taksitler.Count} taksit silinip {taksitSayisi} taksitlik yeni plan oluşturulacak. Devam edilsin mi?",
                "Taksitlendir"))
        {
            return;
        }

        await IslemYapAsync(() => _servisler.Taksitler.TaksitlendirAsync(police.Id, taksitSayisi, ilkVade));
    }

    // ---- Hasar işlemleri ----

    private async Task HasarAcAsync(HasarKaydi? hasar)
    {
        using var form = new HasarFormu(_servisler, hasar?.Id, _policeId);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            PoliceDegisti = true;
            await YukleAsync();
        }
    }

    private async Task DuzenleAsync()
    {
        using var sihirbaz = new PoliceSihirbazi(_servisler, _policeId);
        if (sihirbaz.ShowDialog(this) == DialogResult.OK)
        {
            PoliceDegisti = true;
            await YukleAsync();
        }
    }

    /// <summary>Servis işlemini çalıştırır, hatayı gösterir, başarılıysa formu tazeler.</summary>
    private async Task IslemYapAsync(Func<Task> islem)
    {
        try
        {
            UseWaitCursor = true;
            await islem();
            PoliceDegisti = true;
            await YukleAsync();
        }
        catch (IsKuraliException ex)
        {
            Mesajlar.IsKurali(this, ex.Message, "İşlem Yapılamadı");
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    // ---- Arayüz kurulumu ----

    private PanelControl UstBilgiPaneliniKur()
    {
        var panel = new PanelControl
        {
            Dock = DockStyle.Top,
            Height = 136,
            BorderStyle = BorderStyles.NoBorder,
            Padding = new Padding(16, 12, 16, 8)
        };

        _turSimgesi.Dock = DockStyle.Left;
        _turSimgesi.Width = 80;
        _turSimgesi.Properties.SizeMode = PictureSizeMode.Squeeze;
        _turSimgesi.Properties.ShowMenu = false;
        _turSimgesi.Properties.BorderStyle = BorderStyles.NoBorder;
        _turSimgesi.Properties.ReadOnly = true;
        _turSimgesi.BackColor = Color.Transparent;

        _bilgi.Dock = DockStyle.Fill;
        _bilgi.AllowHtmlString = true;
        _bilgi.AutoSizeMode = LabelAutoSizeMode.None;
        _bilgi.Padding = new Padding(16, 0, 0, 0);
        _bilgi.Appearance.TextOptions.VAlignment = VertAlignment.Top;
        _bilgi.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

        var duzenle = new SimpleButton { Text = "Düzenle", Dock = DockStyle.Top, Height = 34 };
        duzenle.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Duzenle);
        duzenle.ImageOptions.SvgImageSize = new Size(18, 18);
        duzenle.Click += async (_, _) => await DuzenleAsync();
        var dugmeAlani = new PanelControl { Dock = DockStyle.Right, Width = 110, BorderStyle = BorderStyles.NoBorder };
        dugmeAlani.Controls.Add(duzenle);

        panel.Controls.Add(_bilgi);
        panel.Controls.Add(dugmeAlani);
        panel.Controls.Add(_turSimgesi);
        return panel;
    }

    private GridView TaksitSekmesiniKur()
    {
        var cubuk = new IslemCubugu("Ödeme Planı");
        cubuk.DugmeEkle("Ödendi Olarak İşaretle", Simgeler.OdendiIsaretle, async (_, _) => await OdendiIsaretleAsync());
        cubuk.DugmeEkle("Ödemeyi Geri Al", Simgeler.OdemeyiGeriAl, async (_, _) => await OdemeyiGeriAlAsync());
        cubuk.DugmeEkle("Taksitlendir", Simgeler.Taksitlendir, async (_, _) => await TaksitlendirAsync());
        cubuk.Arama.Visible = false;

        _odemeOzeti.Dock = DockStyle.Bottom;
        _odemeOzeti.AllowHtmlString = true;
        _odemeOzeti.AutoSizeMode = LabelAutoSizeMode.None;
        _odemeOzeti.Height = 30;
        _odemeOzeti.Padding = new Padding(12, 0, 12, 0);
        _odemeOzeti.Appearance.TextOptions.VAlignment = VertAlignment.Center;

        GridView v = Tablolar.SaltOkunur(_taksitGrid, _taksitSekmesi);
        _taksitSekmesi.Controls.Add(_odemeOzeti);
        _taksitSekmesi.Controls.Add(cubuk);

        v.OptionsSelection.MultiSelect = true;
        v.OptionsSelection.MultiSelectMode = GridMultiSelectMode.CheckBoxRowSelect;

        GridColumn no = Tablolar.Kolon(v, nameof(Taksit.TaksitNo), "Taksit", 70);
        KolonBicimi.Tarih(Tablolar.Kolon(v, nameof(Taksit.VadeTarihi), "Vade Tarihi", 110));
        GridColumn tutar = KolonBicimi.Para(Tablolar.Kolon(v, nameof(Taksit.Tutar), "Tutar", 130));
        GridColumn durum = Tablolar.Kolon(v, TaksitDurumAlani, "Durum", 160);
        durum.UnboundType = UnboundColumnType.String;
        KolonBicimi.Tarih(Tablolar.Kolon(v, nameof(Taksit.OdemeTarihi), "Ödeme Tarihi", 110));

        // Satır rengi için görünmeyen "gecikmiş mi" kolonu (domain'deki hesaplanan özellik).
        GridColumn gecikmis = v.Columns.AddField(nameof(Taksit.GecikmisMi));
        gecikmis.Visible = false;

        no.Summary.Add(SummaryItemType.Count, no.FieldName, "{0} taksit");
        tutar.Summary.Add(SummaryItemType.Sum, tutar.FieldName, "{0:n2} ₺");

        v.CustomUnboundColumnData += (_, e) =>
        {
            if (e.IsGetData && e.Row is Taksit t && e.Column == durum)
            {
                e.Value = t.OdendiMi ? "Ödendi"
                    : t.GecikmisMi ? $"Gecikti ({(DateTime.Today - t.VadeTarihi.Date).Days} gün)"
                    : "Bekliyor";
            }
        };

        // Gecikmiş taksitler kırmızı ve kalın; renk temanın "kritik" tonundan gelir.
        var kural = new FormatConditionRuleValue { Condition = FormatCondition.Equal, Value1 = true };
        kural.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;
        kural.Appearance.FontStyleDelta = FontStyle.Bold;
        kural.Appearance.Options.UseForeColor = true;
        kural.Appearance.Options.UseFont = true;
        v.FormatRules.Add(new GridFormatRule { Name = "GecikmisTaksit", Column = gecikmis, ApplyToRow = true, Rule = kural });

        return v;
    }

    private GridView HasarSekmesiniKur()
    {
        var cubuk = new IslemCubugu("Hasar Dosyaları");
        cubuk.DugmeEkle("Yeni Hasar Dosyası", Simgeler.Yeni, async (_, _) => await HasarAcAsync(null));
        cubuk.DugmeEkle("Düzenle", Simgeler.Duzenle, async (_, _) =>
        {
            if (_hasarlar.GetFocusedRow() is HasarKaydi hasar)
            {
                await HasarAcAsync(hasar);
            }
            else
            {
                Mesajlar.Uyari(this, "Lütfen bir hasar dosyası seçin.");
            }
        });
        cubuk.Arama.Visible = false;

        GridView v = Tablolar.SaltOkunur(_hasarGrid, _hasarSekmesi);
        _hasarSekmesi.Controls.Add(cubuk);
        HasarTablosu.KolonlariKur(v, policeNoGoster: false);

        v.DoubleClick += async (_, e) =>
        {
            if (e is DXMouseEventArgs fare && v.CalcHitInfo(fare.Location).InDataRow && v.GetFocusedRow() is HasarKaydi hasar)
            {
                await HasarAcAsync(hasar);
            }
        };

        return v;
    }
}
