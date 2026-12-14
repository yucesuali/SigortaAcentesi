using System.Globalization;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Layout;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using SigortaAcentesi.Business;
using SigortaAcentesi.Business.Raporlar;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.Domain.Yardimcilar;
using SigortaAcentesi.UI.Bilesenler;
using SigortaAcentesi.UI.Formlar;

namespace SigortaAcentesi.UI.Sayfalar;

/// <summary>
/// Uygulamanın açılış sayfası. Üstte 4 sayı kartı (aktif poliçe, 30 gün içinde yenilenecek, açık hasar, gecikmiş
/// taksit); ortada yenileme ve tahsilat oranı göstergeleri (GaugeControl), aylık prim üretimi (alan grafiği) ve
/// türe göre dağılım (halka grafik); altta bitişi en yakın 5 poliçe. Sayılar OzetServisi'nden gelir.
/// </summary>
public class OzetSayfasi : TemelSayfa
{
    private const string OzetAlani = "OzetMetni";
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    private readonly Servisler _servisler;
    private readonly IslemCubugu _cubuk;

    private readonly OzetKarti _aktifKarti;
    private readonly OzetKarti _yenilenecekKarti;
    private readonly OzetKarti _hasarKarti;
    private readonly OzetKarti _taksitKarti;
    private readonly OranGostergesi _yenilemeGostergesi = new("Yenileme oranı");
    private readonly OranGostergesi _tahsilatGostergesi = new("Taksit tahsilat oranı");
    private readonly ChartControl _primGrafigi = new();
    private readonly ChartControl _dagilimGrafigi = new();
    private readonly GridControl _yakinGrid = new();
    private readonly GridView _yakinListe;

    public OzetSayfasi(Servisler servisler)
        : base("Özet")
    {
        _servisler = servisler;

        _cubuk = new IslemCubugu(Baslik);
        _cubuk.Arama.Visible = false;
        _cubuk.DugmeEkle("Yenile", Simgeler.Yenile, async (_, _) => await YukleAsync());

        _aktifKarti = new OzetKarti("Aktif poliçe", Simgeler.Policeler, () => DXSkinColors.FillColors.Success);
        _yenilenecekKarti = new OzetKarti("30 gün içinde yenilenecek", Simgeler.Takvim, () => DXSkinColors.FillColors.Warning);
        _hasarKarti = new OzetKarti("Açık hasar dosyası", Simgeler.Hasarlar, () => DXSkinColors.FillColors.Question);
        _taksitKarti = new OzetKarti("Gecikmiş taksit", Simgeler.Taksitler, () => DXSkinColors.FillColors.Danger);

        PrimGrafiginiKur();
        DagilimGrafiginiKur();
        _yakinListe = YakinListeyiKur();

        Controls.Add(YerlesimiOlustur());
        Controls.Add(_cubuk);
    }

    /// <summary>Sayfa her açılışta tazelenir; başka sayfalarda yapılan değişiklikler sayılara hemen yansısın.</summary>
    public override Task SayfaAcildiAsync() => YukleAsync();

    // ---- Yerleşim ----

    /// <summary>
    /// Izgara: 1. satır 4 kart; 2. satır göstergeler | aylık prim | dağılım; 3. satır en yakın yenilemeler.
    /// </summary>
    private TablePanel YerlesimiOlustur()
    {
        var izgara = new TablePanel { Dock = DockStyle.Fill, Padding = new Padding(6) };
        izgara.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, 24f));
        izgara.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, 46f));
        izgara.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, 30f));
        izgara.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Absolute, 128f));
        izgara.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Relative, 1f));
        izgara.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Absolute, 232f));

        var kartlar = new TablePanel { Dock = DockStyle.Fill, Margin = new Padding(0) };
        for (int i = 0; i < 4; i++)
        {
            kartlar.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, 25f));
        }

        kartlar.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Relative, 100f));
        OzetKarti[] kartDizisi = [_aktifKarti, _yenilenecekKarti, _hasarKarti, _taksitKarti];
        for (int i = 0; i < kartDizisi.Length; i++)
        {
            kartlar.Controls.Add(kartDizisi[i]);
            kartlar.SetCell(kartDizisi[i], 0, i);
        }

        var gostergeler = new TablePanel { Dock = DockStyle.Fill };
        gostergeler.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, 100f));
        gostergeler.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Relative, 50f));
        gostergeler.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Relative, 50f));
        gostergeler.Controls.Add(_yenilemeGostergesi);
        gostergeler.Controls.Add(_tahsilatGostergesi);
        gostergeler.SetCell(_yenilemeGostergesi, 0, 0);
        gostergeler.SetCell(_tahsilatGostergesi, 1, 0);

        Yerlestir(izgara, kartlar, 0, 0, 3);
        Yerlestir(izgara, Grup("Oranlar", gostergeler), 1, 0);
        Yerlestir(izgara, Grup("Aylık Prim Üretimi (son 12 ay)", _primGrafigi), 1, 1);
        Yerlestir(izgara, Grup("Türe Göre Yürürlükteki Poliçeler", _dagilimGrafigi), 1, 2);
        Yerlestir(izgara, Grup($"En Yakın {OzetServisi.YakinYenilemeSayisi} Yenileme", _yakinGrid), 2, 0, 3);
        return izgara;
    }

    private static void Yerlestir(TablePanel izgara, Control kontrol, int satir, int sutun, int sutunSayisi = 1)
    {
        kontrol.Dock = DockStyle.Fill;
        kontrol.Margin = new Padding(6);
        izgara.Controls.Add(kontrol);
        izgara.SetCell(kontrol, satir, sutun);
        izgara.SetColumnSpan(kontrol, sutunSayisi);
    }

    private static GroupControl Grup(string baslik, Control icerik)
    {
        var grup = new GroupControl { Text = baslik };
        grup.AppearanceCaption.FontStyleDelta = FontStyle.Bold;
        icerik.Dock = DockStyle.Fill;
        grup.Controls.Add(icerik);
        return grup;
    }

    private void PrimGrafiginiKur()
    {
        _primGrafigi.BorderOptions.Visibility = DefaultBoolean.False;
        _primGrafigi.Legend.Visibility = DefaultBoolean.False;
        _primGrafigi.ToolTipEnabled = DefaultBoolean.True;
        _primGrafigi.CrosshairEnabled = DefaultBoolean.False;

        var seri = new Series("Prim", ViewType.Area)
        {
            ArgumentScaleType = ScaleType.Qualitative,
            ValueScaleType = ScaleType.Numerical,
            LabelsVisibility = DefaultBoolean.False,
            ToolTipPointPattern = "{A}: {V:n2} ₺"
        };
        var gorunum = (AreaSeriesView)seri.View;
        gorunum.Transparency = 110;
        gorunum.MarkerVisibility = DefaultBoolean.True;
        _primGrafigi.Series.Add(seri);

        var diyagram = (XYDiagram)_primGrafigi.Diagram;
        diyagram.AxisY.Label.TextPattern = "{V:#,0} ₺";
        diyagram.AxisY.WholeRange.AlwaysShowZeroLevel = true;
        diyagram.AxisX.Label.ResolveOverlappingOptions.AllowHide = false;
    }

    private void DagilimGrafiginiKur()
    {
        _dagilimGrafigi.BorderOptions.Visibility = DefaultBoolean.False;
        _dagilimGrafigi.ToolTipEnabled = DefaultBoolean.True;
        _dagilimGrafigi.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
        _dagilimGrafigi.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
        _dagilimGrafigi.Legend.Direction = LegendDirection.LeftToRight;

        var seri = new Series("Dağılım", ViewType.Doughnut)
        {
            ArgumentScaleType = ScaleType.Qualitative,
            LegendTextPattern = "{A}: {V}",
            ToolTipPointPattern = "{A}: {V} poliçe ({VP:p0})"
        };
        seri.Label.TextPattern = "{VP:p0}";
        ((DoughnutSeriesLabel)seri.Label).Position = PieSeriesLabelPosition.Inside;
        ((DoughnutSeriesView)seri.View).HoleRadiusPercent = 55;
        _dagilimGrafigi.Series.Add(seri);
    }

    private GridView YakinListeyiKur()
    {
        var gecici = new PanelControl();
        GridView v = Tablolar.SaltOkunur(_yakinGrid, gecici, altBilgi: false);
        gecici.Controls.Remove(_yakinGrid);
        gecici.Dispose();

        Tablolar.Kolon(v, nameof(Police.PoliceNo), "Poliçe No", 110);
        Tablolar.Kolon(v, nameof(Police.TurAdi), "Tür", 70);
        Tablolar.Kolon(v, $"{nameof(Police.Musteri)}.{nameof(Musteri.TamAd)}", "Müşteri", 140);
        GridColumn ozet = v.Columns.AddVisible(OzetAlani, "Özet");
        ozet.UnboundDataType = typeof(string);
        ozet.Width = 300;
        KolonBicimi.Tarih(Tablolar.Kolon(v, nameof(Police.BitisTarihi), "Bitiş", 90));
        Tablolar.Kolon(v, nameof(Police.KalanGun), "Kalan Gün", 80);
        KolonBicimi.Para(Tablolar.Kolon(v, nameof(Police.Prim), "Prim", 110));
        v.OptionsView.ColumnAutoWidth = true;

        // Özet türe özgü bilgidir (çok biçimli OzetBilgi()); bağlı olmayan kolonda hesaplanır.
        v.CustomUnboundColumnData += (_, e) =>
        {
            if (e.IsGetData && e.Column == ozet && e.Row is Police p)
            {
                e.Value = p.OzetBilgi();
            }
        };

        // 10 gün ve daha az kalanlar uyarı renginde.
        v.RowCellStyle += (_, e) =>
        {
            if (v.GetRow(e.RowHandle) is Police { KalanGun: <= 10 })
            {
                e.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;
            }
        };

        v.DoubleClick += (_, _) =>
        {
            if (v.GetFocusedRow() is Police p)
            {
                PoliceyiAc(p);
            }
        };
        return v;
    }

    // ---- Veri ----

    private async Task YukleAsync()
    {
        try
        {
            UseWaitCursor = true;
            OzetBilgisi ozet = await _servisler.Ozet.HazirlaAsync();
            Goster(ozet);
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(FindForm(), ex);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void Goster(OzetBilgisi ozet)
    {
        _aktifKarti.Goster(ozet.AktifPolice.ToString(Turkce), "Aktif poliçe", "Yürürlükteki, iptal edilmemiş poliçeler");
        _yenilenecekKarti.Goster(ozet.YenilenecekPolice.ToString(Turkce), "30 gün içinde yenilenecek",
            "Bitişi yaklaşan, henüz yenilenmemiş");
        _hasarKarti.Goster(ozet.AcikHasar.ToString(Turkce), "Açık hasar dosyası",
            $"İncelenen talep: {Para(ozet.AcikHasarTutari)}");
        _taksitKarti.Goster(ozet.GecikmisTaksit.ToString(Turkce), "Gecikmiş taksit",
            $"Vadesi geçen tutar: {Para(ozet.GecikmisTutar)}");

        _yenilemeGostergesi.Goster(ozet.YenilemeOrani,
            ozet.SuresiDolanPolice == 0
                ? "Son 12 ayda süresi dolan poliçe yok"
                : $"Son 12 ayda süresi dolan {ozet.SuresiDolanPolice} poliçeden {ozet.YenilenenPolice} tanesi yenilendi");
        _tahsilatGostergesi.Goster(ozet.TahsilatOrani,
            ozet.VadesiGelenTutar == 0
                ? "Vadesi gelmiş taksit yok"
                : $"Vadesi gelen {Para(ozet.VadesiGelenTutar)} tutarın {Para(ozet.TahsilEdilenTutar)} kadarı tahsil edildi");

        Series primSerisi = _primGrafigi.Series[0];
        primSerisi.Points.BeginUpdate();
        primSerisi.Points.Clear();
        foreach (AylikPrim ay in ozet.AylikPrimUretimi)
        {
            primSerisi.Points.Add(new SeriesPoint(ay.Ay.ToString("MMM yy", Turkce), (double)ay.Prim));
        }

        primSerisi.Points.EndUpdate();

        Series dagilimSerisi = _dagilimGrafigi.Series[0];
        dagilimSerisi.Points.BeginUpdate();
        dagilimSerisi.Points.Clear();
        foreach ((PoliceTuru tur, int sayi) in ozet.TureGoreDagilim.Where(d => d.Value > 0))
        {
            dagilimSerisi.Points.Add(new SeriesPoint(tur.Metin(), sayi) { Color = TurRenkleri.Renk(tur) });
        }

        dagilimSerisi.Points.EndUpdate();

        _yakinGrid.DataSource = ozet.EnYakinYenilemeler;
    }

    private void PoliceyiAc(Police police)
    {
        using var detay = new PoliceDetayFormu(_servisler, police.Id);
        detay.ShowDialog(FindForm());
        if (detay.PoliceDegisti)
        {
            _ = YukleAsync();
        }
    }

    private static string Para(decimal tutar) => tutar.ToString("n2", Turkce) + " ₺";
}
