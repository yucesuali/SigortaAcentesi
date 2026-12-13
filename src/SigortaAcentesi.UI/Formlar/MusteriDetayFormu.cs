using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using SigortaAcentesi.Business;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.Domain.Yardimcilar;
using SigortaAcentesi.UI.Bilesenler;

namespace SigortaAcentesi.UI.Formlar;

/// <summary>
/// Müşteri detayı: üstte baş harf yuvarlağı ve müşteri bilgileri (Düzenle düğmesiyle),
/// altta XtraTabControl ile müşterinin poliçeleri ve bu poliçelere ait hasar dosyaları.
/// Salt okunurdur; veriye yalnızca Servisler üzerinden erişir.
/// </summary>
public class MusteriDetayFormu : XtraForm
{
    private readonly Servisler _servisler;
    private readonly int _musteriId;

    private readonly PictureEdit _avatar = new();
    private readonly LabelControl _bilgi = new();
    private readonly XtraTabControl _sekmeler = new();
    private readonly XtraTabPage _policeSekmesi = new();
    private readonly XtraTabPage _hasarSekmesi = new();
    private readonly GridControl _policeGrid = new();
    private readonly GridControl _hasarGrid = new();

    public MusteriDetayFormu(Servisler servisler, int musteriId)
    {
        _servisler = servisler;
        _musteriId = musteriId;

        Text = "Müşteri Detayı";
        IconOptions.SvgImage = Simgeler.Getir(Simgeler.Musteriler);
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(1000, 640);
        MinimumSize = new Size(820, 520);
        ShowInTaskbar = false;
        MinimizeBox = false;

        PanelControl ust = UstBilgiPaneliniKur();

        _policeSekmesi.Text = "Poliçeler";
        _policeSekmesi.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Policeler);
        _policeSekmesi.ImageOptions.SvgImageSize = new Size(16, 16);
        _hasarSekmesi.Text = "Hasarlar";
        _hasarSekmesi.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Hasarlar);
        _hasarSekmesi.ImageOptions.SvgImageSize = new Size(16, 16);
        _sekmeler.Dock = DockStyle.Fill;
        _sekmeler.TabPages.AddRange([_policeSekmesi, _hasarSekmesi]);

        PoliceTablosunuKur(SaltOkunurTablo(_policeGrid, _policeSekmesi));
        HasarTablosunuKur(SaltOkunurTablo(_hasarGrid, _hasarSekmesi));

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

    /// <summary>Müşteri bilgileri bu formdan düzenlendiyse true; liste yenilenmelidir.</summary>
    public bool MusteriDegisti { get; private set; }

    private async Task YukleAsync()
    {
        try
        {
            UseWaitCursor = true;

            Musteri musteri = await _servisler.Musteriler.GetirAsync(_musteriId);
            List<Police> policeler = await _servisler.Musteriler.PoliceleriniGetirAsync(_musteriId);
            List<HasarKaydi> hasarlar = policeler
                .SelectMany(p => p.Hasarlar)
                .OrderByDescending(h => h.HasarTarihi)
                .ToList();

            BilgileriYaz(musteri, policeler);
            _policeGrid.DataSource = policeler;
            _hasarGrid.DataSource = hasarlar;
            _policeSekmesi.Text = $"Poliçeler ({policeler.Count})";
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

    private void BilgileriYaz(Musteri m, List<Police> policeler)
    {
        Text = $"Müşteri Detayı - {m.TamAd}";
        _avatar.Image = Avatar.Getir(m.BasHarfler, m.Id);

        int aktif = policeler.Count(p => p.Durum == PoliceDurumu.Aktif && p.YenilemeDurumu != YenilemeDurumu.SuresiDoldu);
        decimal toplamPrim = policeler.Where(p => p.Durum == PoliceDurumu.Aktif).Sum(p => p.Prim);

        _bilgi.Text =
            $"<size=+6><b>{m.TamAd}</b></size><br>" +
            $"TC Kimlik No: {m.TcKimlikNo}     Doğum Tarihi: {m.DogumTarihi:dd.MM.yyyy} ({m.Yas} yaş)<br>" +
            $"Telefon: {m.TelefonBicimli}     E-posta: {m.Eposta ?? "-"}<br>" +
            $"{m.Il}{(m.Adres is null ? string.Empty : " — " + m.Adres)}<br>" +
            $"<b>{aktif}</b> aktif poliçe     Toplam prim (iptaller hariç): <b>{toplamPrim:n2} ₺</b>";
    }

    private async Task DuzenleAsync()
    {
        using var form = new MusteriFormu(_servisler.Musteriler, _musteriId);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            MusteriDegisti = true;
            await YukleAsync();
        }
    }

    private PanelControl UstBilgiPaneliniKur()
    {
        var panel = new PanelControl
        {
            Dock = DockStyle.Top,
            Height = 128,
            BorderStyle = BorderStyles.NoBorder,
            Padding = new Padding(16, 12, 16, 8)
        };

        _avatar.Dock = DockStyle.Left;
        _avatar.Width = 96;
        _avatar.Properties.SizeMode = PictureSizeMode.Squeeze;
        _avatar.Properties.ShowMenu = false;
        _avatar.Properties.BorderStyle = BorderStyles.NoBorder;
        _avatar.Properties.ReadOnly = true;
        _avatar.BackColor = Color.Transparent;

        _bilgi.Dock = DockStyle.Fill;
        _bilgi.AllowHtmlString = true;
        _bilgi.AutoSizeMode = LabelAutoSizeMode.None;
        _bilgi.Padding = new Padding(12, 0, 0, 0);
        _bilgi.Appearance.TextOptions.VAlignment = VertAlignment.Top;
        _bilgi.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

        var duzenle = new SimpleButton { Text = "Düzenle", Dock = DockStyle.Right, Width = 110 };
        duzenle.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Duzenle);
        duzenle.ImageOptions.SvgImageSize = new Size(18, 18);
        duzenle.Click += async (_, _) => await DuzenleAsync();
        var dugmeAlani = new PanelControl { Dock = DockStyle.Right, Width = 110, BorderStyle = BorderStyles.NoBorder };
        duzenle.Dock = DockStyle.Top;
        duzenle.Height = 34;
        dugmeAlani.Controls.Add(duzenle);

        panel.Controls.Add(_bilgi);
        panel.Controls.Add(dugmeAlani);
        panel.Controls.Add(_avatar);
        return panel;
    }

    private void PoliceTablosunuKur(GridView v)
    {
        GridColumn policeNo = Kolon(v, nameof(Police.PoliceNo), "Poliçe No", 105);
        Kolon(v, nameof(Police.TurAdi), "Tür", 65);
        GridColumn ozet = Kolon(v, "Ozet", "Özet", 260);
        ozet.UnboundType = UnboundColumnType.String;
        KolonBicimi.Tarih(Kolon(v, nameof(Police.BaslangicTarihi), "Başlangıç", 85));
        KolonBicimi.Tarih(Kolon(v, nameof(Police.BitisTarihi), "Bitiş", 85));
        GridColumn prim = Kolon(v, nameof(Police.Prim), "Prim", 100);
        KolonBicimi.Para(prim);
        Kolon(v, $"{nameof(Police.Temsilci)}.{nameof(Temsilci.TamAd)}", "Temsilci", 120);
        GridColumn durum = Kolon(v, "DurumMetni", "Durum", 90);
        durum.UnboundType = UnboundColumnType.String;

        policeNo.Summary.Add(SummaryItemType.Count, policeNo.FieldName, "{0} poliçe");
        prim.Summary.Add(SummaryItemType.Sum, prim.FieldName, "{0:n2} ₺");

        v.CustomUnboundColumnData += (_, e) =>
        {
            if (e.IsGetData && e.Row is Police p)
            {
                e.Value = e.Column.FieldName == "Ozet"
                    ? p.OzetBilgi()
                    : p.Durum == PoliceDurumu.Iptal ? p.Durum.Metin() : p.YenilemeDurumu.Metin();
            }
        };
    }

    private void HasarTablosunuKur(GridView v)
    {
        GridColumn policeNo = Kolon(v, $"{nameof(HasarKaydi.Police)}.{nameof(Police.PoliceNo)}", "Poliçe No", 105);
        KolonBicimi.Tarih(Kolon(v, nameof(HasarKaydi.HasarTarihi), "Hasar Tarihi", 90));
        Kolon(v, nameof(HasarKaydi.Aciklama), "Açıklama", 300);
        GridColumn talep = Kolon(v, nameof(HasarKaydi.TalepEdilenTutar), "Talep Edilen", 110);
        GridColumn odenen = Kolon(v, nameof(HasarKaydi.OdenenTutar), "Ödenen", 110);
        KolonBicimi.Para(talep);
        KolonBicimi.Para(odenen);
        GridColumn durum = Kolon(v, "DurumMetni", "Durum", 90);
        durum.UnboundType = UnboundColumnType.String;

        policeNo.Summary.Add(SummaryItemType.Count, policeNo.FieldName, "{0} hasar");
        talep.Summary.Add(SummaryItemType.Sum, talep.FieldName, "{0:n2} ₺");
        odenen.Summary.Add(SummaryItemType.Sum, odenen.FieldName, "{0:n2} ₺");

        v.CustomUnboundColumnData += (_, e) =>
        {
            if (e.IsGetData && e.Row is HasarKaydi h)
            {
                e.Value = h.Durum.Metin();
            }
        };
    }

    private static GridView SaltOkunurTablo(GridControl grid, XtraTabPage sekme)
    {
        var v = new GridView(grid);
        grid.Dock = DockStyle.Fill;
        grid.MainView = v;
        grid.ViewCollection.Add(v);
        v.OptionsBehavior.AutoPopulateColumns = false;
        v.OptionsBehavior.Editable = false;
        v.OptionsDetail.EnableMasterViewMode = false;
        v.OptionsView.ShowGroupPanel = false;
        v.OptionsView.ShowFooter = true;
        v.OptionsView.ShowIndicator = false;
        v.OptionsSelection.EnableAppearanceFocusedCell = false;
        v.FocusRectStyle = DrawFocusRectStyle.RowFullFocus;
        v.RowHeight = 26;
        sekme.Controls.Add(grid);
        return v;
    }

    private static GridColumn Kolon(GridView v, string alan, string baslik, int genislik)
    {
        GridColumn kolon = v.Columns.AddVisible(alan, baslik);
        kolon.Width = genislik;
        return kolon;
    }
}
