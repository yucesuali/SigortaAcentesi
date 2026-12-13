using System.Diagnostics;
using System.IO;
using DevExpress.Data;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using SigortaAcentesi.Business;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.Domain.Yardimcilar;
using SigortaAcentesi.UI.Bilesenler;
using SigortaAcentesi.UI.Sihirbaz;

namespace SigortaAcentesi.UI.Sayfalar;

/// <summary>
/// Poliçe listesi: türe göre gruplu, grup satırında poliçe sayısı ve toplam prim,
/// kalan gün renkli veri çubuğuyla gösterilir. Satırlar yenileme durumuna göre renklenir
/// (süresi dolmuş kırmızı, 30 gün içinde bitecek turuncu, iptal gri ve üstü çizili) ve
/// solunda durum ikonu bulunur. Veriye yalnızca Servisler üzerinden erişir.
/// </summary>
public class PoliceSayfasi : TemelSayfa
{
    private const string OzetAlani = "Ozet";
    private const string DurumAlani = "DurumMetni";
    private const string SatirDurumuAlani = "SatirDurumu";

    // Satırın solundaki durum ikonları.
    private static readonly Dictionary<PoliceSatirDurumu, string> DurumSimgeleri = new()
    {
        [PoliceSatirDurumu.Aktif] = Simgeler.DurumAktif,
        [PoliceSatirDurumu.Yaklasiyor] = Simgeler.DurumYaklasiyor,
        [PoliceSatirDurumu.SuresiDoldu] = Simgeler.DurumSuresiDoldu,
        [PoliceSatirDurumu.Iptal] = Simgeler.DurumIptal
    };

    // Veri çubuğunun ölçeği: süresi 30 gün önce dolmuştan 6 ay sonrasına kadar.
    // 6 aydan uzun süresi olan poliçeler tam çubukla gösterilir (acil değil).
    private const decimal CubukEnAz = -30m;
    private const decimal CubukEnCok = 180m;

    private readonly Servisler _servisler;
    private readonly GridControl _grid = new();
    private readonly GridView _gorunum;
    private readonly LabelControl _bilgiEtiketi = new();
    private bool _yuklendi;

    public PoliceSayfasi(Servisler servisler)
        : base("Poliçeler")
    {
        _servisler = servisler;
        _gorunum = new GridView(_grid);

        var cubuk = new IslemCubugu(Baslik);
        cubuk.DugmeEkle("Yeni", Simgeler.Yeni, async (_, _) => await SihirbaziAcAsync(null));
        cubuk.DugmeEkle("Düzenle", Simgeler.Duzenle, async (_, _) => await PoliceDuzenleAsync());
        cubuk.DugmeEkle("Sil", Simgeler.Sil, async (_, _) => await PoliceSilAsync());
        cubuk.DugmeEkle("Yenile", Simgeler.Yenile, async (_, _) => await YenileAsync());
        cubuk.DugmeEkle("Excel'e Aktar", Simgeler.Excel, (_, _) => ExceleAktar());

        GridiOlustur();
        cubuk.Arama.Client = _grid;

        _bilgiEtiketi.Dock = DockStyle.Bottom;
        _bilgiEtiketi.AutoSizeMode = LabelAutoSizeMode.None;
        _bilgiEtiketi.Height = 30;
        _bilgiEtiketi.Padding = new Padding(12, 0, 12, 0);
        _bilgiEtiketi.Appearance.TextOptions.VAlignment = VertAlignment.Center;

        // Dock sırası: önce eklenen en son yerleşir; grid kalan alanı doldurur.
        Controls.Add(_grid);
        Controls.Add(_bilgiEtiketi);
        Controls.Add(cubuk);
    }

    public override async Task SayfaAcildiAsync()
    {
        if (!_yuklendi)
        {
            await YenileAsync();
        }
    }

    private void GridiOlustur()
    {
        _grid.Dock = DockStyle.Fill;
        _grid.MainView = _gorunum;
        _grid.ViewCollection.Add(_gorunum);

        GridView v = _gorunum;
        v.OptionsBehavior.AutoPopulateColumns = false;
        v.OptionsBehavior.Editable = false;
        v.OptionsBehavior.ReadOnly = true;
        v.OptionsBehavior.AutoExpandAllGroups = true;
        v.OptionsDetail.EnableMasterViewMode = false; // Hasarlar/Taksitler alt tablo olarak açılmasın
        v.OptionsView.ShowAutoFilterRow = true;
        v.OptionsView.ShowGroupPanel = false;
        v.OptionsView.ShowFooter = true;
        v.OptionsSelection.EnableAppearanceFocusedCell = false;
        v.FocusRectStyle = DrawFocusRectStyle.RowFullFocus;
        v.RowHeight = 28;

        // Bir poliçe satırına çift tıklamak düzenleme sihirbazını açar (grup satırları hariç).
        v.DoubleClick += async (_, e) =>
        {
            if (e is DXMouseEventArgs fare && v.CalcHitInfo(fare.Location).InDataRow)
            {
                await PoliceDuzenleAsync();
            }
        };

        GridColumn durumIkonu = DurumIkonuKolonunuEkle();
        GridColumn policeNo = Kolon(nameof(Police.PoliceNo), "Poliçe No", 110);
        GridColumn tur = Kolon(nameof(Police.TurAdi), "Tür", 70);
        Kolon($"{nameof(Police.Musteri)}.{nameof(Musteri.TamAd)}", "Müşteri", 140);
        Kolon(OzetAlani, "Özet", 300, UnboundColumnType.String);
        TarihBicimi(Kolon(nameof(Police.BaslangicTarihi), "Başlangıç", 85));
        TarihBicimi(Kolon(nameof(Police.BitisTarihi), "Bitiş", 85));
        GridColumn kalanGun = Kolon(nameof(Police.KalanGun), "Kalan Gün", 170);
        GridColumn prim = Kolon(nameof(Police.Prim), "Prim", 110);
        prim.DisplayFormat.FormatType = FormatType.Numeric;
        prim.DisplayFormat.FormatString = "{0:n2} ₺";
        Kolon(DurumAlani, "Durum", 95, UnboundColumnType.String);

        // Türe göre gruplu açılır; grupta en az günü kalan poliçe en üstte.
        tur.GroupIndex = 0;
        kalanGun.SortOrder = ColumnSortOrder.Ascending;
        v.GroupFormat = "{1}   ({2})"; // örnek: "Kasko   (4 poliçe, toplam prim 114.650,00 ₺)"
        v.GroupSummary.Add(new GridGroupSummaryItem(SummaryItemType.Count, policeNo.FieldName, null, "{0} poliçe"));
        v.GroupSummary.Add(new GridGroupSummaryItem(SummaryItemType.Sum, prim.FieldName, null, "toplam prim {0:n2} ₺"));

        // Alt satırda genel toplamlar.
        policeNo.Summary.Add(SummaryItemType.Count, policeNo.FieldName, "{0} poliçe");
        prim.Summary.Add(SummaryItemType.Sum, prim.FieldName, "{0:n2} ₺");

        KalanGunCubugunuEkle(kalanGun);
        SatirRenkleriniEkle(durumIkonu);

        // Özet ve Durum veritabanı alanı değil; her satır için poliçe nesnesinden hesaplanır.
        // OzetBilgi() çok biçimlidir: her poliçe türü kendi özetini yazar.
        v.CustomUnboundColumnData += (_, e) =>
        {
            if (!e.IsGetData || e.Row is not Police police)
            {
                return;
            }

            e.Value = e.Column.FieldName switch
            {
                OzetAlani => police.OzetBilgi(),
                DurumAlani => police.Durum == PoliceDurumu.Iptal ? police.Durum.Metin() : police.YenilemeDurumu.Metin(),
                SatirDurumuAlani => SatirDurumu(police),
                _ => null
            };
        };
    }

    /// <summary>İptal edilmiş poliçe, yenileme durumundan bağımsız olarak "İptal" sayılır.</summary>
    private static PoliceSatirDurumu SatirDurumu(Police police) =>
        police.Durum == PoliceDurumu.Iptal
            ? PoliceSatirDurumu.Iptal
            : police.YenilemeDurumu switch
            {
                YenilemeDurumu.SuresiDoldu => PoliceSatirDurumu.SuresiDoldu,
                YenilemeDurumu.Yaklasiyor => PoliceSatirDurumu.Yaklasiyor,
                _ => PoliceSatirDurumu.Aktif
            };

    /// <summary>
    /// Satırın en solunda, yatay kaydırmada da yerinde kalan dar bir ikon sütunu (ImageComboBox + SVG).
    /// İkonun üzerine gelince durumun adı ipucu olarak görünür; otomatik filtre satırından duruma göre süzülebilir.
    /// </summary>
    private GridColumn DurumIkonuKolonunuEkle()
    {
        var simgeler = new SvgImageCollection { ImageSize = new Size(16, 16) };
        var ikonEditoru = new RepositoryItemImageComboBox
        {
            SmallImages = simgeler,
            GlyphAlignment = HorzAlignment.Center
        };

        foreach ((PoliceSatirDurumu durum, string simge) in DurumSimgeleri)
        {
            simgeler.Add(durum.ToString(), Simgeler.Getir(simge));
            ikonEditoru.Items.Add(new ImageComboBoxItem(durum.Metin(), durum, simgeler.Count - 1));
        }

        _grid.RepositoryItems.Add(ikonEditoru);

        GridColumn kolon = Kolon(SatirDurumuAlani, "Durum", 36, UnboundColumnType.Object);
        kolon.ColumnEdit = ikonEditoru;
        kolon.Fixed = FixedStyle.Left;
        kolon.ToolTip = "Poliçe durumu";
        kolon.OptionsColumn.ShowCaption = false;
        kolon.OptionsColumn.AllowSize = false;
        kolon.OptionsColumn.FixedWidth = true;
        kolon.OptionsColumn.AllowGroup = DefaultBoolean.False;

        var ipucu = new ToolTipController();
        _grid.ToolTipController = ipucu;
        ipucu.GetActiveObjectInfo += (_, e) =>
        {
            if (e.SelectedControl != _grid)
            {
                return;
            }

            GridHitInfo bilgi = _gorunum.CalcHitInfo(e.ControlMousePosition);
            if (bilgi.InRowCell && bilgi.Column == kolon &&
                _gorunum.GetRowCellValue(bilgi.RowHandle, kolon) is PoliceSatirDurumu durum)
            {
                e.Info = new ToolTipControlInfo($"durum{bilgi.RowHandle}", durum.Metin());
            }
        };

        return kolon;
    }

    /// <summary>
    /// Tüm satırı yenileme durumuna göre renklendiren koşullu biçim kuralları.
    /// Renkler sabit değil, DXSkinColors'tan gelir: seçili tema ve palet (açık ya da koyu)
    /// hangisiyse ona uygun kırmızı/turuncu/gri tonu kullanılır, böylece koyu temada da okunur.
    /// </summary>
    private void SatirRenkleriniEkle(GridColumn durumKolonu)
    {
        SatirKuraliEkle(durumKolonu, PoliceSatirDurumu.SuresiDoldu, DXSkinColors.ForeColors.Critical, FontStyle.Regular);
        SatirKuraliEkle(durumKolonu, PoliceSatirDurumu.Yaklasiyor, DXSkinColors.ForeColors.Warning, FontStyle.Regular);
        SatirKuraliEkle(durumKolonu, PoliceSatirDurumu.Iptal, DXSkinColors.ForeColors.DisabledText, FontStyle.Strikeout);
    }

    private void SatirKuraliEkle(GridColumn durumKolonu, PoliceSatirDurumu durum, Color yaziRengi, FontStyle yaziStili)
    {
        var kural = new FormatConditionRuleValue
        {
            Condition = FormatCondition.Equal,
            Value1 = durum
        };
        kural.Appearance.ForeColor = yaziRengi;
        kural.Appearance.Options.UseForeColor = true;
        if (yaziStili != FontStyle.Regular)
        {
            kural.Appearance.FontStyleDelta = yaziStili;
            kural.Appearance.Options.UseFont = true;
        }

        _gorunum.FormatRules.Add(new GridFormatRule
        {
            Name = $"Satir{durum}",
            Column = durumKolonu,
            ApplyToRow = true,
            Rule = kural
        });
    }

    /// <summary>
    /// Kalan gün sayı yerine renkli veri çubuğuyla gösterilir: çubuk ne kadar uzunsa bitişe o kadar
    /// çok gün vardır; süresi dolmuş poliçelerde çubuk eksen çizgisinin soluna (kırmızı) uzanır.
    /// Kesin tarih yandaki Bitiş sütunundadır.
    /// </summary>
    private void KalanGunCubugunuEkle(GridColumn kalanGun)
    {
        var kural = new FormatConditionRuleDataBar
        {
            MinimumType = FormatConditionValueType.Number,
            Minimum = CubukEnAz,
            MaximumType = FormatConditionValueType.Number,
            Maximum = CubukEnCok,
            AllowNegativeAxis = true,
            DrawAxis = true,
            ShowBarOnly = true
        };

        // Kalan gün: temanın yeşiliyle uyumlu yeşil; süresi dolmuş: kırmızı.
        kural.Appearance.BackColor = Color.FromArgb(120, 200, 160);
        kural.Appearance.BackColor2 = Color.FromArgb(22, 161, 108);
        kural.Appearance.BorderColor = Color.FromArgb(22, 161, 108);
        kural.AppearanceNegative.BackColor = Color.FromArgb(234, 33, 65);
        kural.AppearanceNegative.BackColor2 = Color.FromArgb(245, 140, 150);
        kural.AppearanceNegative.BorderColor = Color.FromArgb(200, 30, 55);
        kural.AxisColor = Color.Gray;

        _gorunum.FormatRules.Add(new GridFormatRule
        {
            Name = "KalanGunCubugu",
            Column = kalanGun,
            Rule = kural
        });
    }

    private GridColumn Kolon(string alan, string baslik, int genislik, UnboundColumnType bagimsizTur = UnboundColumnType.Bound)
    {
        GridColumn kolon = _gorunum.Columns.AddVisible(alan, baslik);
        kolon.Width = genislik;
        kolon.UnboundType = bagimsizTur;
        return kolon;
    }

    private static void TarihBicimi(GridColumn kolon)
    {
        kolon.DisplayFormat.FormatType = FormatType.DateTime;
        kolon.DisplayFormat.FormatString = "dd.MM.yyyy";
    }

    private Police? SeciliPolice() => _gorunum.GetFocusedRow() as Police;

    private async Task YenileAsync()
    {
        try
        {
            _gorunum.ShowLoadingPanel();
            List<Police> policeler = await _servisler.Policeler.TumunuGetirAsync();
            _grid.DataSource = policeler;
            _yuklendi = true;

            List<Police> aktifler = policeler.Where(p => p.Durum == PoliceDurumu.Aktif).ToList();
            _bilgiEtiketi.Text =
                $"30 gün içinde bitecek: {aktifler.Count(p => p.YenilemeDurumu == YenilemeDurumu.Yaklasiyor)}     " +
                $"Süresi dolmuş: {aktifler.Count(p => p.YenilemeDurumu == YenilemeDurumu.SuresiDoldu)}     " +
                $"İptal: {policeler.Count(p => p.Durum == PoliceDurumu.Iptal)}";
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(FindForm(), ex);
        }
        finally
        {
            _gorunum.HideLoadingPanel();
        }
    }

    private async Task PoliceDuzenleAsync()
    {
        if (SeciliPolice() is not Police police)
        {
            Mesajlar.Uyari(FindForm(), "Lütfen listeden bir poliçe seçin.");
            return;
        }

        await SihirbaziAcAsync(police.Id);
    }

    /// <summary>Poliçe sihirbazını açar (policeId null ise yeni poliçe); kaydedilirse listeyi yenileyip o poliçeyi seçer.</summary>
    private async Task SihirbaziAcAsync(int? policeId)
    {
        using var sihirbaz = new PoliceSihirbazi(_servisler, policeId);
        if (sihirbaz.ShowDialog(FindForm()) != DialogResult.OK)
        {
            return;
        }

        await YenileAsync();
        if (sihirbaz.KaydedilenPolice is Police kaydedilen)
        {
            int satir = _gorunum.LocateByValue(nameof(Police.PoliceNo), kaydedilen.PoliceNo);
            if (satir != GridControl.InvalidRowHandle)
            {
                _gorunum.FocusedRowHandle = satir;
                _gorunum.MakeRowVisible(satir);
            }
        }
    }

    private async Task PoliceSilAsync()
    {
        if (SeciliPolice() is not Police police)
        {
            Mesajlar.Uyari(FindForm(), "Lütfen listeden bir poliçe seçin.");
            return;
        }

        string mesaj = $"{police.PoliceNo} numaralı {police.TurAdi} poliçesi ({police.Musteri?.TamAd}) silinsin mi?\n\n" +
                       $"Poliçeye bağlı {police.Hasarlar.Count} hasar kaydı ve {police.Taksitler.Count} taksit de silinecek. " +
                       "Bu işlem geri alınamaz.";
        if (!Mesajlar.Onayla(FindForm(), mesaj, "Silme Onayı"))
        {
            return;
        }

        try
        {
            await _servisler.Policeler.SilAsync(police.Id);
            await YenileAsync();
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(FindForm(), ex);
        }
    }

    private void ExceleAktar()
    {
        using var dialog = new XtraSaveFileDialog
        {
            Title = "Excel'e Aktar",
            Filter = "Excel dosyası (*.xlsx)|*.xlsx",
            FileName = $"Policeler_{DateTime.Today:yyyy-MM-dd}.xlsx"
        };

        if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _grid.ExportToXlsx(dialog.FileName);
            if (Mesajlar.Onayla(FindForm(), "Liste Excel dosyasına aktarıldı. Dosya şimdi açılsın mı?", "Excel'e Aktar"))
            {
                Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
            }
        }
        catch (IOException ex)
        {
            Mesajlar.Uyari(FindForm(), $"Dosya kaydedilemedi. Dosya başka bir programda açık olabilir.\n{ex.Message}");
        }
    }
}
