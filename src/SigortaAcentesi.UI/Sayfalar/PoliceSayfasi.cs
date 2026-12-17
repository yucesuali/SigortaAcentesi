using DevExpress.Data;
using DevExpress.Export;
using DevExpress.Export.Xl;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using SigortaAcentesi.Business;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Filtreler;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.Domain.Yardimcilar;
using SigortaAcentesi.UI.Bilesenler;
using SigortaAcentesi.UI.Formlar;
using SigortaAcentesi.UI.Raporlar;
using SigortaAcentesi.UI.Sihirbaz;

namespace SigortaAcentesi.UI.Sayfalar;

/// <summary>
/// Poliçe listesi: türe göre gruplu, grup satırında poliçe sayısı ve toplam prim,
/// kalan gün renkli veri çubuğuyla gösterilir. Satırlar yenileme durumuna göre renklenir
/// (süresi dolmuş kırmızı, 30 gün içinde bitecek turuncu, yenilenmiş gri, iptal gri ve üstü çizili) ve
/// solunda durum ikonu bulunur. İşlem çubuğu, yükleme, silme ve Excel'e aktarma ortak
/// TemelListeSayfasi'ndan gelir; ekleme/düzenleme 3 adımlı poliçe sihirbazıyla yapılır.
/// </summary>
public class PoliceSayfasi : TemelListeSayfasi<Police>
{
    private const string OzetAlani = "Ozet";
    private const string DurumAlani = "DurumMetni";
    private const string SatirDurumuAlani = "SatirDurumu";
    private const string YenilenmisCubukAlani = "YenilenmisKalanGun";

    // Satırın solundaki durum ikonları.
    private static readonly Dictionary<YenilemeDurumu, string> DurumSimgeleri = new()
    {
        [YenilemeDurumu.Aktif] = Simgeler.DurumAktif,
        [YenilemeDurumu.Yaklasiyor] = Simgeler.DurumYaklasiyor,
        [YenilemeDurumu.SuresiDoldu] = Simgeler.DurumSuresiDoldu,
        [YenilemeDurumu.Yenilendi] = Simgeler.DurumYenilendi,
        [YenilemeDurumu.Iptal] = Simgeler.DurumIptal
    };

    // Veri çubuğunun ölçeği: süresi 30 gün önce dolmuştan 6 ay sonrasına kadar.
    // 6 aydan uzun süresi olan poliçeler tam çubukla gösterilir (acil değil).
    private const decimal CubukEnAz = -30m;
    private const decimal CubukEnCok = 180m;

    private readonly Servisler _servisler;
    private readonly ButtonEdit _soruKutusu = new();
    private readonly OlcutEtiketleri _etiketler = new();

    // Kalan gün sütununun iki veri çubuğu: yürürlükteki/süresi dolmuş poliçeler ve yenilenmiş (gri) poliçeler.
    private readonly GridFormatRule _kalanGunCubugu = new() { Name = "KalanGunCubugu" };
    private readonly GridFormatRule _yenilenmisCubugu = new() { Name = "YenilenmisCubugu" };

    // Yapay zekanın son sorudan çıkardığı filtre; null ise tüm poliçeler görünür.
    private PoliceFiltresi? _filtre;
    private string _sorulanSoru = string.Empty;

    public PoliceSayfasi(Servisler servisler)
        : base("Poliçeler", servisler.Policeler, "Ara (poliçe no, müşteri, plaka...)")
    {
        _servisler = servisler;

        Cubuk.DugmeEkle("Detay", Simgeler.Detay, async (_, _) =>
        {
            if (SeciliKayit() is Police police)
            {
                await KayitAcAsync(police);
            }
            else
            {
                Mesajlar.Uyari(FindForm(), "Lütfen bir poliçe seçin.");
            }
        });

        Cubuk.DugmeEkle("Belge Yazdır", Simgeler.BelgeYazdir, async (_, _) => await BelgeYazdirAsync());

        KolonlariOlustur();
        YapayZekaAramasiniKur();
    }

    /// <summary>
    /// Seçili poliçenin belgesini (XtraReport) önizleme penceresinde açar. Önizlemeden yazdırılabilir ya da
    /// PDF olarak kaydedilebilir. Poliçe, taksitleri güncel olsun diye veritabanından yeniden okunur.
    /// </summary>
    private async Task BelgeYazdirAsync()
    {
        if (SeciliKayit() is not Police secili)
        {
            Mesajlar.Uyari(FindForm(), "Lütfen belgesi yazdırılacak poliçeyi seçin.");
            return;
        }

        try
        {
            UseWaitCursor = true;
            Police police = await _servisler.Policeler.GetirAsync(secili.Id);
            UseWaitCursor = false;

            using var belge = new PoliceBelgesi(police);
            using var arac = new ReportPrintTool(belge);
            arac.PreviewForm.Text = $"Poliçe Belgesi · {police.PoliceNo}";
            arac.PreviewForm.WindowState = FormWindowState.Maximized;
            arac.ShowPreviewDialog();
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

    protected override string ExcelDosyaAdi => "Policeler";

    /// <summary>
    /// Tablo aktarımı Excel'e sütun başına tek veri çubuğu kuralı yazabildiği için yenilenmiş poliçelerin gri çubuğu
    /// kaybolur. Bu yüzden tablonun kendi çubuğu aktarımda kapatılır; kurallar, satırın durumuna göre
    /// hücreleri paylaştırılarak dosyaya ayrı ayrı yazılır.
    /// </summary>
    protected override void ExceleYaz(string dosyaYolu)
    {
        var cubuklar = new Dictionary<(bool Yenilendi, decimal AltSinir), XlConditionalFormatting>();
        IXlSheet? sayfa = null;

        var secenekler = new XlsxExportOptionsEx();
        secenekler.CustomizeSheetSettings += e => sayfa = e.Sheet;
        secenekler.CustomizeCell += e =>
        {
            if (sayfa is not null && e.AreaType == SheetAreaType.DataArea && e.ColumnFieldName == nameof(Police.KalanGun) &&
                Liste.GetRow(e.RowHandle) is Police police)
            {
                // Ölçeğin altında kalan değerin çubuğu dosyada çizilmez. Ölçek o değere kadar büyütülür;
                // çubuk, ekrandaki gibi eksenin solunu tam doldurur.
                bool yenilendi = police.YenilemeDurumu == YenilemeDurumu.Yenilendi;
                decimal altSinir = Math.Min(CubukEnAz, police.KalanGun);

                if (!cubuklar.TryGetValue((yenilendi, altSinir), out XlConditionalFormatting? cubuk))
                {
                    GridFormatRule kural = yenilendi ? _yenilenmisCubugu : _kalanGunCubugu;
                    cubuk = ExcelVeriCubugu.Olustur((FormatConditionRuleDataBar)kural.Rule, altSinir);
                    cubuklar.Add((yenilendi, altSinir), cubuk);
                }

                cubuk.Ranges.Add(new XlCellRange(new XlCellPosition(sayfa.CurrentColumnIndex, e.DocumentRow)));
            }
        };
        secenekler.CustomizeSheetFooter += _ =>
        {
            foreach (XlConditionalFormatting cubuk in cubuklar.Values)
            {
                sayfa?.ConditionalFormattings.Add(cubuk);
            }
        };

        _kalanGunCubugu.Enabled = false;
        try
        {
            Liste.ExportToXlsx(dosyaYolu, secenekler);
        }
        finally
        {
            _kalanGunCubugu.Enabled = true;
        }
    }

    /// <summary>Satıra çift tıklamak poliçe detayını (taksitler ve hasarlar) açar; düzenleme "Düzenle" düğmesiyledir.</summary>
    protected override async Task KayitAcAsync(Police police)
    {
        using var detay = new PoliceDetayFormu(_servisler, police.Id);
        detay.ShowDialog(FindForm());
        if (detay.PoliceDegisti)
        {
            await YenileAsync(police.Id);
        }
    }

    /// <summary>Yeni poliçe ve düzenleme 3 adımlı sihirbazla yapılır.</summary>
    protected override Police? DuzenlemeFormunuAc(Police? police)
    {
        using var sihirbaz = new PoliceSihirbazi(_servisler, police?.Id);
        return sihirbaz.ShowDialog(FindForm()) == DialogResult.OK ? sihirbaz.KaydedilenPolice : null;
    }

    protected override string SilmeOnayMesaji(Police police) =>
        $"{police.PoliceNo} numaralı {police.TurAdi} poliçesi ({police.Musteri?.TamAd}) silinsin mi?\n\n" +
        $"Poliçeye bağlı {police.Hasarlar.Count} hasar kaydı ve {police.Taksitler.Count} taksit de silinecek. " +
        "Bu işlem geri alınamaz.";

    protected override void KayitlarYuklendi(IReadOnlyList<Police> policeler)
    {
        BilgiEtiketi.Text =
            $"30 gün içinde bitecek: {policeler.Count(p => p.YenilemeDurumu == YenilemeDurumu.Yaklasiyor)}     " +
            $"Süresi dolmuş: {policeler.Count(p => p.YenilemeDurumu == YenilemeDurumu.SuresiDoldu)}     " +
            $"İptal: {policeler.Count(p => p.YenilemeDurumu == YenilemeDurumu.Iptal)}";
        EtiketleriGuncelle();
    }

    // ---- Yapay zeka ile doğal dille arama ----

    /// <summary>
    /// İşlem çubuğuna "Yapay zekaya sor" kutusu, listenin üstüne ölçüt etiketleri eklenir. Yapay zeka cümleyi
    /// PoliceFiltresi'ne çevirir; hangi satırın görüneceğine PoliceFiltresi.Uyuyor karar verir.
    /// </summary>
    private void YapayZekaAramasiniKur()
    {
        _soruKutusu.Width = 360;
        _soruKutusu.Height = 34;
        _soruKutusu.Margin = new Padding(18, 0, 0, 0);
        _soruKutusu.Properties.AutoHeight = false;
        _soruKutusu.Properties.NullValuePrompt = "Yapay zekaya sor: İzmir'deki süresi dolmuş kaskolar...";
        _soruKutusu.Properties.Buttons.Clear();
        var sorDugmesi = new EditorButton(ButtonPredefines.Glyph) { ToolTip = "Sor (Enter)" };
        sorDugmesi.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Sor);
        sorDugmesi.ImageOptions.SvgImageSize = new Size(18, 18);
        _soruKutusu.Properties.Buttons.Add(sorDugmesi);
        _soruKutusu.ButtonClick += async (_, _) => await SorAsync();
        _soruKutusu.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await SorAsync();
            }
        };
        Cubuk.KontrolEkle(_soruKutusu);

        _etiketler.OlcutKaldirildi += (_, olcut) =>
        {
            _filtre?.Kaldir(olcut);
            FiltreyiUygula();
        };
        _etiketler.Temizlendi += (_, _) =>
        {
            _filtre = null;
            _soruKutusu.EditValue = null;
            FiltreyiUygula();
        };

        // Etiket çubuğu işlem çubuğunun hemen altına yerleşsin (dock sırası: Cubuk en üstte, sonra etiketler).
        Controls.Add(_etiketler);
        Controls.SetChildIndex(_etiketler, Controls.GetChildIndex(Cubuk));

        // Satır görünürlüğüne yalnızca filtre nesnesi karar verir.
        Liste.CustomRowFilter += (_, e) =>
        {
            if (_filtre is not null && Grid.DataSource is IList<Police> policeler && e.ListSourceRow < policeler.Count &&
                !_filtre.Uyuyor(policeler[e.ListSourceRow]))
            {
                e.Visible = false;
                e.Handled = true;
            }
        };
    }

    private async Task SorAsync()
    {
        string soru = _soruKutusu.Text.Trim();
        if (soru.Length == 0)
        {
            Mesajlar.Uyari(FindForm(), "Lütfen yapay zekaya bir soru yazın. Örnek: \"30 gün içinde bitecek trafik poliçeleri\"");
            return;
        }

        _soruKutusu.Enabled = false;
        try
        {
            _filtre = await Cubuk.BekleAsync("Soru yorumlanıyor...",
                () => _servisler.YapayZeka.PoliceFiltresiOlusturAsync(soru));
            _sorulanSoru = soru;
            FiltreyiUygula();
        }
        catch (YapayZekaException ex)
        {
            Mesajlar.IsKurali(FindForm(), ex.Message, "Yapay Zeka");
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(FindForm(), ex);
        }
        finally
        {
            _soruKutusu.Enabled = true;
            _soruKutusu.Focus();
        }
    }

    private void FiltreyiUygula()
    {
        if (_filtre?.BosMu == true)
        {
            _filtre = null;
        }

        Liste.RefreshData();
        EtiketleriGuncelle();
    }

    private void EtiketleriGuncelle()
    {
        List<Police> policeler = Grid.DataSource as List<Police> ?? new List<Police>();
        int eslesen = _filtre is null ? policeler.Count : policeler.Count(_filtre.Uyuyor);
        _etiketler.Goster(_sorulanSoru, _filtre, eslesen, policeler.Count);
    }

    private void KolonlariOlustur()
    {
        Liste.OptionsBehavior.AutoExpandAllGroups = true;

        GridColumn durumIkonu = DurumIkonuKolonunuEkle();
        GridColumn policeNo = Kolon(nameof(Police.PoliceNo), "Poliçe No", 110);
        GridColumn tur = Kolon(nameof(Police.TurAdi), "Tür", 70);
        Kolon($"{nameof(Police.Musteri)}.{nameof(Musteri.TamAd)}", "Müşteri", 140);

        // Özet ve Durum veritabanı alanı değil; her satır için poliçe nesnesinden hesaplanır.
        // OzetBilgi() çok biçimlidir: her poliçe türü kendi özetini yazar.
        HesaplananKolon(OzetAlani, "Özet", 300, UnboundColumnType.String, p => p.OzetBilgi());
        KolonBicimi.Tarih(Kolon(nameof(Police.BaslangicTarihi), "Başlangıç", 85));
        KolonBicimi.Tarih(Kolon(nameof(Police.BitisTarihi), "Bitiş", 85));
        GridColumn kalanGun = Kolon(nameof(Police.KalanGun), "Kalan Gün", 170);
        GridColumn prim = Kolon(nameof(Police.Prim), "Prim", 110);
        KolonBicimi.Para(prim);
        HesaplananKolon(DurumAlani, "Durum", 95, UnboundColumnType.String, p => p.YenilemeDurumu.Metin());

        // Türe göre gruplu açılır; grupta en az günü kalan poliçe en üstte.
        tur.GroupIndex = 0;
        kalanGun.SortOrder = ColumnSortOrder.Ascending;
        Liste.GroupFormat = "{1}   ({2})"; // örnek: "Kasko   (4 poliçe, toplam prim 114.650,00 ₺)"
        Liste.GroupSummary.Add(new GridGroupSummaryItem(SummaryItemType.Count, policeNo.FieldName, null, "{0} poliçe"));
        Liste.GroupSummary.Add(new GridGroupSummaryItem(SummaryItemType.Sum, prim.FieldName, null, "toplam prim {0:n2} ₺"));

        // Alt satırda genel toplamlar.
        policeNo.Summary.Add(SummaryItemType.Count, policeNo.FieldName, "{0} poliçe");
        prim.Summary.Add(SummaryItemType.Sum, prim.FieldName, "{0:n2} ₺");

        KalanGunCubugunuEkle(kalanGun);
        SatirRenkleriniEkle(durumIkonu);
    }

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

        foreach ((YenilemeDurumu durum, string simge) in DurumSimgeleri)
        {
            simgeler.Add(durum.ToString(), Simgeler.Getir(simge));
            ikonEditoru.Items.Add(new ImageComboBoxItem(durum.Metin(), durum, simgeler.Count - 1));
        }

        Grid.RepositoryItems.Add(ikonEditoru);

        GridColumn kolon = HesaplananKolon(SatirDurumuAlani, "Durum", 36, UnboundColumnType.Object, p => p.YenilemeDurumu);
        kolon.ColumnEdit = ikonEditoru;
        kolon.Fixed = FixedStyle.Left;
        kolon.ToolTip = "Poliçe durumu";
        kolon.OptionsColumn.ShowCaption = false;
        kolon.OptionsColumn.AllowSize = false;
        kolon.OptionsColumn.FixedWidth = true;
        kolon.OptionsColumn.AllowGroup = DefaultBoolean.False;

        var ipucu = new ToolTipController();
        Grid.ToolTipController = ipucu;
        ipucu.GetActiveObjectInfo += (_, e) =>
        {
            if (e.SelectedControl != Grid)
            {
                return;
            }

            GridHitInfo bilgi = Liste.CalcHitInfo(e.ControlMousePosition);
            if (bilgi.InRowCell && bilgi.Column == kolon &&
                Liste.GetRowCellValue(bilgi.RowHandle, kolon) is YenilemeDurumu durum)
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
        SatirKuraliEkle(durumKolonu, YenilemeDurumu.SuresiDoldu, DXSkinColors.ForeColors.Critical, FontStyle.Regular);
        SatirKuraliEkle(durumKolonu, YenilemeDurumu.Yaklasiyor, DXSkinColors.ForeColors.Warning, FontStyle.Regular);
        SatirKuraliEkle(durumKolonu, YenilemeDurumu.Yenilendi, DXSkinColors.ForeColors.DisabledText, FontStyle.Regular);
        SatirKuraliEkle(durumKolonu, YenilemeDurumu.Iptal, DXSkinColors.ForeColors.DisabledText, FontStyle.Strikeout);
    }

    private void SatirKuraliEkle(GridColumn durumKolonu, YenilemeDurumu durum, Color yaziRengi, FontStyle yaziStili)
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

        Liste.FormatRules.Add(new GridFormatRule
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
    /// Yenilenmiş poliçelerde çubuk gridir. Kesin tarih yandaki Bitiş sütunundadır.
    /// </summary>
    private void KalanGunCubugunuEkle(GridColumn kalanGun)
    {
        // Kalan gün: temanın yeşiliyle uyumlu yeşil; süresi dolmuş: kırmızı.
        FormatConditionRuleDataBar kural = CubukKurali();
        kural.Appearance.BackColor = Color.FromArgb(120, 200, 160);
        kural.Appearance.BackColor2 = Color.FromArgb(22, 161, 108);
        kural.Appearance.BorderColor = Color.FromArgb(22, 161, 108);
        kural.AppearanceNegative.BackColor = Color.FromArgb(234, 33, 65);
        kural.AppearanceNegative.BackColor2 = Color.FromArgb(245, 140, 150);
        kural.AppearanceNegative.BorderColor = Color.FromArgb(200, 30, 55);
        _kalanGunCubugu.Column = kalanGun;
        _kalanGunCubugu.Rule = kural;
        Liste.FormatRules.Add(_kalanGunCubugu);

        // Yenilenmiş poliçenin kalan günü artık takip edilmez: aynı çubuğun üstüne grisi çizilir. Değeri,
        // yalnızca yenilenmiş poliçelerde dolu olan gizli bir hesaplanan kolondan gelir.
        GridColumn yenilenmisKalanGun = HesaplananKolon(YenilenmisCubukAlani, kalanGun.Caption, 50, UnboundColumnType.Integer,
            p => p.YenilemeDurumu == YenilemeDurumu.Yenilendi ? p.KalanGun : null);
        yenilenmisKalanGun.Visible = false;
        yenilenmisKalanGun.OptionsColumn.ShowInCustomizationForm = false;

        FormatConditionRuleDataBar griKural = CubukKurali();
        foreach (AppearanceObject gorunum in new AppearanceObject[] { griKural.Appearance, griKural.AppearanceNegative })
        {
            gorunum.BackColor = Color.FromArgb(170, 170, 170);
            gorunum.BackColor2 = Color.FromArgb(205, 205, 205);
            gorunum.BorderColor = Color.FromArgb(150, 150, 150);
        }

        _yenilenmisCubugu.Column = yenilenmisKalanGun;
        _yenilenmisCubugu.ColumnApplyTo = kalanGun;
        _yenilenmisCubugu.Rule = griKural;
        Liste.FormatRules.Add(_yenilenmisCubugu);
    }

    /// <summary>Kalan gün çubuklarının ortak ölçeği ve ekseni; renkleri çağıran verir.</summary>
    private static FormatConditionRuleDataBar CubukKurali() => new()
    {
        MinimumType = FormatConditionValueType.Number,
        Minimum = CubukEnAz,
        MaximumType = FormatConditionValueType.Number,
        Maximum = CubukEnCok,
        AllowNegativeAxis = true,
        DrawAxis = true,
        ShowBarOnly = true,
        AxisColor = Color.Gray
    };
}
