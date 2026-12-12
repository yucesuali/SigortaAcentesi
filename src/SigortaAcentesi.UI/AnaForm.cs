using System.Diagnostics;
using System.IO;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using SigortaAcentesi.Business;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.Domain.Yardimcilar;

namespace SigortaAcentesi.UI;

/// <summary>
/// Uygulamanın ana penceresi: Ribbon menüsü ve poliçe listesi.
/// Veriye yalnızca Servisler üzerinden erişir; iş kuralı içermez.
/// </summary>
public class AnaForm : RibbonForm
{
    private const string OzetAlani = "Ozet";
    private const string DurumAlani = "DurumMetni";

    private readonly Servisler _servisler;
    private readonly RibbonControl _ribbon = new();
    private readonly RibbonStatusBar _durumCubugu = new();
    private readonly BarStaticItem _ozetEtiketi = new();
    private readonly GridControl _policeGrid = new();
    private readonly GridView _policeGorunumu;

    public AnaForm(Servisler servisler)
    {
        _servisler = servisler;
        _policeGorunumu = new GridView(_policeGrid);

        Text = "Sigorta Acentesi Poliçe Takip Otomasyonu";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1280, 760);
        MinimumSize = new Size(900, 500);

        RibbonuOlustur();
        PoliceGridiniOlustur();

        // Dock sırası: önce eklenen en son yerleşir; grid kalan alanı doldurur.
        Controls.Add(_policeGrid);
        Controls.Add(_durumCubugu);
        Controls.Add(_ribbon);

        Load += async (_, _) => await PoliceleriYukleAsync();
    }

    private void RibbonuOlustur()
    {
        _ribbon.RibbonStyle = RibbonControlStyle.Office2019;
        _ribbon.ShowApplicationButton = DefaultBoolean.False;
        _ribbon.ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden;
        _ribbon.ShowPageHeadersMode = ShowPageHeadersMode.Show;

        BarButtonItem yenile = Dugme("Yenile", "Refresh", async (_, _) => await PoliceleriYukleAsync(), Keys.F5);
        BarButtonItem yeni = Dugme("Yeni", "Add", (_, _) => YeniPolice(), Keys.Control | Keys.N);
        BarButtonItem duzenle = Dugme("Düzenle", "Edit", (_, _) => PoliceDuzenle(), null);
        BarButtonItem sil = Dugme("Sil", "Delete", async (_, _) => await PoliceSilAsync(), null);
        BarButtonItem excel = Dugme("Excel'e Aktar", "ExportToXLSX", (_, _) => ExceleAktar(), null);

        var islemGrubu = new RibbonPageGroup("Poliçe İşlemleri") { AllowTextClipping = false };
        islemGrubu.ItemLinks.Add(yenile);
        islemGrubu.ItemLinks.Add(yeni, beginGroup: true);
        islemGrubu.ItemLinks.Add(duzenle);
        islemGrubu.ItemLinks.Add(sil);

        var aktarGrubu = new RibbonPageGroup("Dışa Aktar") { AllowTextClipping = false };
        aktarGrubu.ItemLinks.Add(excel);

        var policeSayfasi = new RibbonPage("Poliçeler");
        policeSayfasi.Groups.Add(islemGrubu);
        policeSayfasi.Groups.Add(aktarGrubu);
        _ribbon.Pages.Add(policeSayfasi);

        _ribbon.Items.Add(_ozetEtiketi);
        _durumCubugu.Ribbon = _ribbon;
        _durumCubugu.ItemLinks.Add(_ozetEtiketi);

        Ribbon = _ribbon;
        StatusBar = _durumCubugu;
    }

    private BarButtonItem Dugme(string baslik, string simge, ItemClickEventHandler tiklandi, Keys? kisayol)
    {
        var dugme = new BarButtonItem { Caption = baslik, RibbonStyle = RibbonItemStyles.Large };
        dugme.ImageOptions.ImageUri.Uri = simge;
        if (kisayol is not null)
        {
            dugme.ItemShortcut = new BarShortcut(kisayol.Value);
        }

        dugme.ItemClick += tiklandi;
        _ribbon.Items.Add(dugme);
        return dugme;
    }

    private void PoliceGridiniOlustur()
    {
        _policeGrid.Dock = DockStyle.Fill;
        _policeGrid.MainView = _policeGorunumu;
        _policeGrid.ViewCollection.Add(_policeGorunumu);

        GridView v = _policeGorunumu;
        v.OptionsBehavior.AutoPopulateColumns = false;
        v.OptionsBehavior.Editable = false;
        v.OptionsBehavior.ReadOnly = true;
        v.OptionsDetail.EnableMasterViewMode = false; // Hasarlar/Taksitler alt tablo olarak açılmasın
        v.OptionsFind.AlwaysVisible = true;
        v.OptionsFind.FindNullPrompt = "Aramak için yazın (poliçe no, müşteri, plaka...)";
        v.OptionsView.ShowAutoFilterRow = true;
        v.OptionsView.ShowGroupPanel = false;
        v.OptionsSelection.EnableAppearanceFocusedCell = false;
        v.FocusRectStyle = DrawFocusRectStyle.RowFullFocus;

        Kolon(nameof(Police.PoliceNo), "Poliçe No", 110);
        Kolon(nameof(Police.PoliceTuru), "Tür", 70);
        Kolon($"{nameof(Police.Musteri)}.{nameof(Musteri.TamAd)}", "Müşteri", 140);
        Kolon(OzetAlani, "Özet", 300, UnboundColumnType.String);
        Kolon(nameof(Police.BaslangicTarihi), "Başlangıç", 85).DisplayFormat
            .Assign(new FormatInfo { FormatType = FormatType.DateTime, FormatString = "dd.MM.yyyy" });
        Kolon(nameof(Police.BitisTarihi), "Bitiş", 85).DisplayFormat
            .Assign(new FormatInfo { FormatType = FormatType.DateTime, FormatString = "dd.MM.yyyy" });
        Kolon(nameof(Police.KalanGun), "Kalan Gün", 75);
        Kolon(nameof(Police.Prim), "Prim", 100).DisplayFormat
            .Assign(new FormatInfo { FormatType = FormatType.Numeric, FormatString = "{0:n2} ₺" });
        Kolon(DurumAlani, "Durum", 95, UnboundColumnType.String);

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
                _ => null
            };
        };
    }

    private GridColumn Kolon(string alan, string baslik, int genislik, UnboundColumnType bagimsizTur = UnboundColumnType.Bound)
    {
        GridColumn kolon = _policeGorunumu.Columns.AddVisible(alan, baslik);
        kolon.Width = genislik;
        kolon.UnboundType = bagimsizTur;
        return kolon;
    }

    private Police? SeciliPolice() => _policeGorunumu.GetFocusedRow() as Police;

    private async Task PoliceleriYukleAsync()
    {
        try
        {
            _policeGorunumu.ShowLoadingPanel();
            List<Police> policeler = await _servisler.Policeler.TumunuGetirAsync();
            _policeGrid.DataSource = policeler;

            List<Police> aktifler = policeler.Where(p => p.Durum == PoliceDurumu.Aktif).ToList();
            _ozetEtiketi.Caption =
                $"Toplam {policeler.Count} poliçe   |   " +
                $"30 gün içinde bitecek: {aktifler.Count(p => p.YenilemeDurumu == YenilemeDurumu.Yaklasiyor)}   |   " +
                $"Süresi dolmuş: {aktifler.Count(p => p.YenilemeDurumu == YenilemeDurumu.SuresiDoldu)}";
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
        finally
        {
            _policeGorunumu.HideLoadingPanel();
        }
    }

    private void YeniPolice() =>
        Mesajlar.Bilgi(this, "Poliçe ekleme formu bir sonraki adımda eklenecek.");

    private void PoliceDuzenle()
    {
        if (SeciliPolice() is null)
        {
            Mesajlar.Uyari(this, "Lütfen listeden bir poliçe seçin.");
            return;
        }

        Mesajlar.Bilgi(this, "Poliçe düzenleme formu bir sonraki adımda eklenecek.");
    }

    private async Task PoliceSilAsync()
    {
        if (SeciliPolice() is not Police police)
        {
            Mesajlar.Uyari(this, "Lütfen listeden bir poliçe seçin.");
            return;
        }

        string mesaj = $"{police.PoliceNo} numaralı {police.PoliceTuru} poliçesi ({police.Musteri?.TamAd}) silinsin mi?\n\n" +
                       $"Poliçeye bağlı {police.Hasarlar.Count} hasar kaydı ve {police.Taksitler.Count} taksit de silinecek. " +
                       "Bu işlem geri alınamaz.";
        if (!Mesajlar.Onayla(this, mesaj, "Silme Onayı"))
        {
            return;
        }

        try
        {
            await _servisler.Policeler.SilAsync(police.Id);
            await PoliceleriYukleAsync();
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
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

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _policeGrid.ExportToXlsx(dialog.FileName);
            if (Mesajlar.Onayla(this, "Liste Excel dosyasına aktarıldı. Dosya şimdi açılsın mı?", "Excel'e Aktar"))
            {
                Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
            }
        }
        catch (IOException ex)
        {
            Mesajlar.Uyari(this, $"Dosya kaydedilemedi. Dosya başka bir programda açık olabilir.\n{ex.Message}");
        }
    }
}
