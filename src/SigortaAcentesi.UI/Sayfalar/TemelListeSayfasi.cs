using System.Diagnostics;
using System.IO;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Tile;
using SigortaAcentesi.Business.VarlikServisleri;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.UI.Bilesenler;

namespace SigortaAcentesi.UI.Sayfalar;

/// <summary>
/// Kayıt listesi gösteren sayfaların generic temeli: üstte işlem çubuğu (Yeni, Düzenle, Sil, Yenile,
/// Excel'e Aktar + arama), ortada GridControl, altta bilgi satırı. İsteğe bağlı olarak kart görünümü
/// (TileView) ve "Kart / Liste" geçişi eklenir.
///
/// Ortak akışlar burada bir kez yazılır (Template Method): yükleme, seçili kaydı bulma, kaydettikten
/// sonra yenileyip o kayda odaklanma, silmeden önce iş kuralını denetleyip onay sorma, Excel'e aktarma.
/// Alt sınıflar yalnızca kendine özgü adımları verir: kolonlar, düzenleme formu, silme mesajı.
/// </summary>
/// <typeparam name="T">Listelenen kayıt türü; servisi de aynı türle çalışır.</typeparam>
public abstract class TemelListeSayfasi<T> : TemelSayfa where T : Varlik
{
    private const int GorunumGrubu = 1;

    // Veritabanı alanı olmayan, her kayıt için koddan hesaplanan alanlar (alan adı -> hesaplama).
    // Hem liste hem kart görünümü aynı sözlüğü kullanır.
    private readonly Dictionary<string, Func<T, object?>> _hesaplananAlanlar = new();
    private List<T> _kayitlar = new();

    protected TemelListeSayfasi(string baslik, TemelServis<T> servis, string aramaIpucu)
        : base(baslik)
    {
        Servis = servis;

        Cubuk = new IslemCubugu(Baslik);
        Cubuk.Arama.Properties.NullValuePrompt = aramaIpucu;
        Cubuk.DugmeEkle("Yeni", Simgeler.Yeni, async (_, _) => await DuzenleVeYenileAsync(null));
        Cubuk.DugmeEkle("Düzenle", Simgeler.Duzenle, async (_, _) => await SeciliKaydiDuzenleAsync());
        Cubuk.DugmeEkle("Sil", Simgeler.Sil, async (_, _) => await SilAsync());
        Cubuk.DugmeEkle("Yenile", Simgeler.Yenile, async (_, _) => await YenileAsync());
        Cubuk.DugmeEkle("Excel'e Aktar", Simgeler.Excel, (_, _) => ExceleAktar());

        Grid = new GridControl { Dock = DockStyle.Fill };
        Liste = new GridView(Grid);
        Grid.MainView = Liste;
        Grid.ViewCollection.Add(Liste);
        ListeyiHazirla();
        Cubuk.Arama.Client = Grid;

        BilgiEtiketi = new LabelControl
        {
            Dock = DockStyle.Bottom,
            AutoSizeMode = LabelAutoSizeMode.None,
            Height = 30,
            Padding = new Padding(12, 0, 12, 0)
        };
        BilgiEtiketi.Appearance.TextOptions.VAlignment = VertAlignment.Center;

        // Dock sırası: önce eklenen en son yerleşir; grid kalan alanı doldurur.
        Controls.Add(Grid);
        Controls.Add(BilgiEtiketi);
        Controls.Add(Cubuk);
    }

    protected TemelServis<T> Servis { get; }

    protected IslemCubugu Cubuk { get; }

    protected GridControl Grid { get; }

    /// <summary>Tablo görünümü (GridView). Excel'e aktarma her zaman bu görünümden yapılır.</summary>
    protected GridView Liste { get; }

    /// <summary>Kart görünümü; alt sınıf KartGorunumuEkle çağırmadıysa null.</summary>
    protected TileView? Kartlar { get; private set; }

    protected LabelControl BilgiEtiketi { get; }

    /// <summary>Excel'e aktarılan dosyanın ad öneki (örnek: "Musteriler").</summary>
    protected virtual string ExcelDosyaAdi => GetType().Name.Replace("Sayfasi", string.Empty);

    private ColumnView AktifGorunum => (ColumnView)Grid.MainView;

    /// <summary>
    /// Sayfa her açıldığında liste tazelenir (seçili kayıt korunur): başka bir sayfada yapılan değişiklik
    /// (örnek: takvimden yenilenen poliçe, poliçe detayından eklenen hasar) hemen görünsün.
    /// </summary>
    public override Task SayfaAcildiAsync() => YenileAsync();

    // ---- Alt sınıfların doldurduğu adımlar ----

    /// <summary>Düzenleme formunu açar (kayit null ise yeni kayıt). Kaydedilen kaydı, vazgeçilirse null döndürür.</summary>
    protected abstract T? DuzenlemeFormunuAc(T? kayit);

    /// <summary>Silme onayında sorulacak soru.</summary>
    protected abstract string SilmeOnayMesaji(T kayit);

    /// <summary>Listelenecek kayıtlar; ek bilgi (istatistik vb.) gereken sayfalar bunu ezer.</summary>
    protected virtual Task<List<T>> KayitlariGetirAsync() => Servis.TumunuGetirAsync();

    /// <summary>Kayıtlar yüklendikten sonra çağrılır (örnek: alt bilgi satırını yazmak için).</summary>
    protected virtual void KayitlarYuklendi(IReadOnlyList<T> kayitlar)
    {
        BilgiEtiketi.Text = $"{kayitlar.Count} kayıt";
    }

    /// <summary>Bir satıra/karta çift tıklanınca ne olacağı; varsayılan düzenlemedir.</summary>
    protected virtual Task KayitAcAsync(T kayit) => DuzenleVeYenileAsync(kayit);

    // ---- Kolon ve görünüm yardımcıları ----

    /// <summary>Liste görünümüne veri kaynağındaki bir alanı kolon olarak ekler.</summary>
    protected GridColumn Kolon(string alan, string baslik, int genislik)
    {
        GridColumn kolon = Liste.Columns.AddVisible(alan, baslik);
        kolon.Width = genislik;
        return kolon;
    }

    /// <summary>Liste görünümüne koddan hesaplanan bir kolon ekler.</summary>
    protected GridColumn HesaplananKolon(string alan, string baslik, int genislik, UnboundColumnType tur, Func<T, object?> hesapla)
    {
        HesaplananAlan(alan, hesapla);
        GridColumn kolon = Kolon(alan, baslik, genislik);
        kolon.UnboundType = tur;
        return kolon;
    }

    /// <summary>Hesaplanan alanı kaydeder; kolonu ayrıca eklenir (listeye ya da karta).</summary>
    protected void HesaplananAlan(string alan, Func<T, object?> hesapla) => _hesaplananAlanlar[alan] = hesapla;

    /// <summary>
    /// Kart görünümünü (TileView) oluşturur, işlem çubuğuna "Kart / Liste" geçişini ekler ve
    /// sayfayı kart görünümüyle açar. Kartın şablonunu alt sınıf doldurur.
    /// </summary>
    protected TileView KartGorunumuEkle()
    {
        var kartlar = new TileView(Grid);
        Grid.ViewCollection.Add(kartlar);
        kartlar.OptionsBehavior.Editable = false;
        kartlar.OptionsBehavior.AllowSmoothScrolling = true;
        kartlar.OptionsTiles.Orientation = Orientation.Vertical;
        kartlar.OptionsTiles.RowCount = 0;
        kartlar.OptionsTiles.ItemSize = new Size(320, 104);
        kartlar.OptionsTiles.Padding = new Padding(16);
        kartlar.OptionsTiles.IndentBetweenItems = 12;
        kartlar.OptionsTiles.ItemPadding = new Padding(12, 10, 12, 10);
        kartlar.OptionsTiles.HighlightFocusedTileStyle = HighlightFocusedTileStyle.Border;
        kartlar.CustomUnboundColumnData += HesaplananAlaniDoldur;
        kartlar.ItemDoubleClick += async (_, e) =>
        {
            if (kartlar.GetRow(e.Item.RowHandle) is T kayit)
            {
                await KayitAcAsync(kayit);
            }
        };

        Kartlar = kartlar;
        Grid.MainView = kartlar;

        CheckButton kartDugmesi = Cubuk.SecimDugmesiEkle("Kart", Simgeler.KartGorunumu, GorunumGrubu, grubunIlki: true,
            () => GorunumeGec(kartlar));
        Cubuk.SecimDugmesiEkle("Liste", Simgeler.ListeGorunumu, GorunumGrubu, grubunIlki: false,
            () => GorunumeGec(Liste));
        kartDugmesi.Checked = true;

        return kartlar;
    }

    /// <summary>Kart görünümüne veri kaynağındaki ya da hesaplanan bir alanı kolon olarak ekler (görünmez; kart öğeleri bağlanır).</summary>
    protected GridColumn KartKolonu(string alan, UnboundColumnType tur = UnboundColumnType.Bound)
    {
        TileView kartlar = Kartlar ?? throw new InvalidOperationException("Önce KartGorunumuEkle çağrılmalı.");
        GridColumn kolon = kartlar.Columns.AddField(alan);
        kolon.UnboundType = tur;
        kolon.Visible = true;
        return kolon;
    }

    // ---- Ortak akışlar ----

    protected T? SeciliKayit() => AktifGorunum.GetFocusedRow() as T;

    protected async Task YenileAsync(int? odaklanilacakId = null)
    {
        try
        {
            YukleniyorGoster(true);
            int? seciliId = odaklanilacakId ?? SeciliKayit()?.Id;

            _kayitlar = await KayitlariGetirAsync();
            Grid.DataSource = _kayitlar;
            KayitlarYuklendi(_kayitlar);

            if (seciliId is int id)
            {
                KayitaOdaklan(id);
            }
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(FindForm(), ex);
        }
        finally
        {
            YukleniyorGoster(false);
        }
    }

    /// <summary>Liste görünümünde yükleme paneli, kart görünümünde bekleme imleci gösterir.</summary>
    private void YukleniyorGoster(bool goster)
    {
        if (Grid.MainView == Liste)
        {
            if (goster)
            {
                Liste.ShowLoadingPanel();
            }
            else
            {
                Liste.HideLoadingPanel();
            }
        }

        Grid.UseWaitCursor = goster;
    }

    /// <summary>Formu açar; kayıt kaydedilirse listeyi yeniler ve kaydedilen kayda odaklanır.</summary>
    protected async Task DuzenleVeYenileAsync(T? kayit)
    {
        if (DuzenlemeFormunuAc(kayit) is T kaydedilen)
        {
            await YenileAsync(kaydedilen.Id);
        }
    }

    private async Task SeciliKaydiDuzenleAsync()
    {
        if (SeciliKayit() is not T kayit)
        {
            Mesajlar.Uyari(FindForm(), "Lütfen listeden bir kayıt seçin.");
            return;
        }

        await DuzenleVeYenileAsync(kayit);
    }

    /// <summary>
    /// Silme akışı: önce servisin silme kuralı denetlenir (örnek: poliçesi olan müşteri silinemez);
    /// kural engellerse kullanıcıya nedeni gösterilir ve onay bile sorulmaz. Engel yoksa onay alınıp silinir.
    /// </summary>
    private async Task SilAsync()
    {
        if (SeciliKayit() is not T kayit)
        {
            Mesajlar.Uyari(FindForm(), "Lütfen listeden bir kayıt seçin.");
            return;
        }

        try
        {
            await Servis.SilmeyiDenetleAsync(kayit.Id);
            if (!Mesajlar.Onayla(FindForm(), SilmeOnayMesaji(kayit), "Silme Onayı"))
            {
                return;
            }

            await Servis.SilAsync(kayit.Id);
            await YenileAsync();
        }
        catch (IsKuraliException ex)
        {
            Mesajlar.IsKurali(FindForm(), ex.Message, "Silinemez");
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(FindForm(), ex);
        }
    }

    /// <summary>Tabloyu dosyaya yazar. Dosyada tabloya özgü düzeltme gereken sayfalar ezer.</summary>
    protected virtual void ExceleYaz(string dosyaYolu) => Liste.ExportToXlsx(dosyaYolu);

    private void ExceleAktar()
    {
        using var dialog = new XtraSaveFileDialog
        {
            Title = "Excel'e Aktar",
            Filter = "Excel dosyası (*.xlsx)|*.xlsx",
            FileName = $"{ExcelDosyaAdi}_{DateTime.Today:yyyy-MM-dd}.xlsx"
        };

        if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
        {
            return;
        }

        // Kart görünümündeyken de tablo olarak aktarılır; ekrandaki görünüm aktarım bitince geri gelir.
        BaseView oncekiGorunum = Grid.MainView;
        try
        {
            if (oncekiGorunum != Liste)
            {
                Grid.MainView = Liste;
            }

            ExceleYaz(dialog.FileName);
            if (Mesajlar.Onayla(FindForm(), "Liste Excel dosyasına aktarıldı. Dosya şimdi açılsın mı?", "Excel'e Aktar"))
            {
                Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
            }
        }
        catch (IOException ex)
        {
            Mesajlar.Uyari(FindForm(), $"Dosya kaydedilemedi. Dosya başka bir programda açık olabilir.\n{ex.Message}");
        }
        finally
        {
            Grid.MainView = oncekiGorunum;
        }
    }

    private void ListeyiHazirla()
    {
        GridView v = Liste;
        v.OptionsBehavior.AutoPopulateColumns = false;
        v.OptionsBehavior.Editable = false;
        v.OptionsBehavior.ReadOnly = true;
        v.OptionsDetail.EnableMasterViewMode = false; // ilişkili listeler alt tablo olarak açılmasın
        v.OptionsView.ShowAutoFilterRow = true;
        v.OptionsView.ShowGroupPanel = false;
        v.OptionsView.ShowFooter = true;
        v.OptionsSelection.EnableAppearanceFocusedCell = false;
        v.FocusRectStyle = DrawFocusRectStyle.RowFullFocus;
        v.RowHeight = 28;
        v.CustomUnboundColumnData += HesaplananAlaniDoldur;

        // Bir satıra çift tıklamak kaydı açar (grup satırları hariç).
        v.DoubleClick += async (_, e) =>
        {
            if (e is DXMouseEventArgs fare && v.CalcHitInfo(fare.Location).InDataRow && SeciliKayit() is T kayit)
            {
                await KayitAcAsync(kayit);
            }
        };
    }

    private void HesaplananAlaniDoldur(object? sender, CustomColumnDataEventArgs e)
    {
        if (e.IsGetData && e.Row is T kayit && _hesaplananAlanlar.TryGetValue(e.Column.FieldName, out Func<T, object?>? hesapla))
        {
            e.Value = hesapla(kayit);
        }
    }

    private void GorunumeGec(ColumnView gorunum)
    {
        if (Grid.MainView == gorunum)
        {
            return;
        }

        int? seciliId = SeciliKayit()?.Id;
        Grid.MainView = gorunum;

        // Arama metni yeni görünüme de uygulansın.
        Cubuk.Arama.Client = null;
        Cubuk.Arama.Client = Grid;

        if (seciliId is int id)
        {
            KayitaOdaklan(id);
        }
    }

    private void KayitaOdaklan(int id)
    {
        int indeks = _kayitlar.FindIndex(k => k.Id == id);
        if (indeks < 0)
        {
            return;
        }

        ColumnView gorunum = AktifGorunum;
        int satir = gorunum.GetRowHandle(indeks);
        if (satir == GridControl.InvalidRowHandle)
        {
            return;
        }

        gorunum.FocusedRowHandle = satir;
        switch (gorunum)
        {
            case GridView liste:
                liste.MakeRowVisible(satir);
                break;
            case TileView kartlar:
                kartlar.MakeRowVisible(satir);
                break;
        }
    }
}
