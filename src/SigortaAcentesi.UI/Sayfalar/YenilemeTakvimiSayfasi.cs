using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraScheduler;
using DevExpress.XtraScheduler.Drawing;
using SigortaAcentesi.Business;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Modeller;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.Domain.Yardimcilar;
using SigortaAcentesi.UI.Bilesenler;
using SigortaAcentesi.UI.Formlar;

namespace SigortaAcentesi.UI.Sayfalar;

/// <summary>
/// Yenileme takvimi: solda SchedulerControl ay görünümünde her poliçenin bitiş günü tüm gün süren bir randevu
/// olarak görünür (türüne göre renkli, süresi dolmuş kırmızı, yenilenmiş gri). Takvim salt okunurdur;
/// randevuya çift tıklamak poliçe detayını açar. Sağda süresi dolmuş ve 30 gün içinde bitecek, henüz
/// yenilenmemiş poliçelerin listesi vardır; "Poliçeyi Yenile" seçili poliçeyi bir yıllığına yeniler.
/// </summary>
public class YenilemeTakvimiSayfasi : TemelSayfa
{
    private const string KalanAlani = "KalanMetni";

    // Etiket -> randevu rengi. Türler sabit, ayırt edilebilir tonlarda; süresi dolmuş kırmızı, yenilenmiş gri.
    private static readonly Dictionary<TakvimEtiketi, Color> EtiketRenkleri = new()
    {
        [TakvimEtiketi.Kasko] = TurRenkleri.Renk(PoliceTuru.Kasko),
        [TakvimEtiketi.Trafik] = TurRenkleri.Renk(PoliceTuru.Trafik),
        [TakvimEtiketi.Konut] = TurRenkleri.Renk(PoliceTuru.Konut),
        [TakvimEtiketi.Saglik] = TurRenkleri.Renk(PoliceTuru.Saglik),
        [TakvimEtiketi.SuresiDoldu] = Color.FromArgb(234, 33, 65),
        [TakvimEtiketi.Yenilendi] = Color.FromArgb(150, 150, 150)
    };

    private readonly Servisler _servisler;
    private readonly IslemCubugu _cubuk;
    private readonly SchedulerControl _takvim = new();
    private readonly SchedulerDataStorage _depo = new();
    private readonly GridControl _listeGrid = new();
    private readonly GridView _liste;
    private readonly LabelControl _listeBasligi = new();
    private readonly LabelControl _aciklama = new();

    private List<Police> _policeler = new();
    private int? _seciliPoliceId;
    private bool _listeYukleniyor;

    public YenilemeTakvimiSayfasi(Servisler servisler)
        : base("Yenileme Takvimi")
    {
        _servisler = servisler;

        _cubuk = new IslemCubugu(Baslik);
        _cubuk.Arama.Properties.NullValuePrompt = "Listede ara (poliçe no, müşteri...)";
        _cubuk.DugmeEkle("Poliçeyi Yenile", Simgeler.PoliceYenile, async (_, _) => await PoliceyiYenileAsync());
        _cubuk.DugmeEkle("Poliçeyi Aç", Simgeler.Detay, async (_, _) => await SeciliPoliceyiAcAsync());
        _cubuk.DugmeEkle("Hatırlatma Mesajı", Simgeler.HatirlatmaMesaji, async (_, _) => await HatirlatmaYazAsync());
        _cubuk.DugmeEkle("Yenile", Simgeler.Yenile, async (_, _) => await YukleAsync());

        TakvimiKur();
        _liste = ListeyiKur();
        AciklamayiKur();

        var bolme = new SplitContainerControl
        {
            Dock = DockStyle.Fill,
            FixedPanel = SplitFixedPanel.Panel2,
            SplitterPosition = 500
        };
        bolme.Panel1.Controls.Add(_takvim);
        bolme.Panel2.Controls.Add(_listeGrid);
        bolme.Panel2.Controls.Add(_listeBasligi);
        bolme.Panel2.Padding = new Padding(8, 0, 0, 0);

        Controls.Add(bolme);
        Controls.Add(_aciklama);
        Controls.Add(_cubuk);
    }

    /// <summary>Takvim her açılışta tazelenir; başka sayfalarda eklenen ya da değişen poliçeler hemen görünsün.</summary>
    public override Task SayfaAcildiAsync() => YukleAsync();

    // ---- Veri ----

    private async Task YukleAsync()
    {
        try
        {
            UseWaitCursor = true;
            int? seciliId = _seciliPoliceId;

            _policeler = await _servisler.Policeler.TumunuGetirAsync();
            HashSet<int> yenilenmisler = _servisler.Policeler.YenilenmisPoliceler(_policeler);
            List<Police> yenilenecekler = _servisler.Policeler.YenilenecekPoliceler(_policeler);

            // İptal edilen poliçeler takvimde gösterilmez.
            _depo.Appointments.DataSource = _policeler
                .Where(p => p.Durum == PoliceDurumu.Aktif)
                .Select(p => Randevu(p, yenilenmisler.Contains(p.Id)))
                .ToList();

            // Liste yüklenirken odaklanan satır takvimi kaydırmasın; takvim kullanıcının baktığı ayda kalır.
            _listeYukleniyor = true;
            _listeGrid.DataSource = yenilenecekler;
            int dolmus = yenilenecekler.Count(p => p.YenilemeDurumu == YenilemeDurumu.SuresiDoldu);
            _listeBasligi.Text =
                $"<size=+3><b>Yenilenecek Poliçeler</b></size><br>" +
                $"<color=gray>Süresi dolmuş: {dolmus}     30 gün içinde bitecek: {yenilenecekler.Count - dolmus}</color>";

            if (seciliId is int id && yenilenecekler.FindIndex(p => p.Id == id) is int indeks and >= 0)
            {
                _liste.FocusedRowHandle = _liste.GetRowHandle(indeks);
            }
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(FindForm(), ex);
        }
        finally
        {
            _listeYukleniyor = false;
            UseWaitCursor = false;
        }
    }

    private static TakvimRandevusu Randevu(Police p, bool yenilendi)
    {
        TakvimEtiketi etiket = yenilendi ? TakvimEtiketi.Yenilendi
            : p.YenilemeDurumu == YenilemeDurumu.SuresiDoldu ? TakvimEtiketi.SuresiDoldu
            : p.PoliceTuru switch
            {
                PoliceTuru.Kasko => TakvimEtiketi.Kasko,
                PoliceTuru.Trafik => TakvimEtiketi.Trafik,
                PoliceTuru.Konut => TakvimEtiketi.Konut,
                _ => TakvimEtiketi.Saglik
            };

        string durum = yenilendi ? "Yenilendi"
            : p.KalanGun < 0 ? $"Süresi {-p.KalanGun} gün önce doldu"
            : p.KalanGun == 0 ? "Bugün bitiyor"
            : $"Bitişe {p.KalanGun} gün var";

        return new TakvimRandevusu
        {
            PoliceId = p.Id,
            Baslangic = p.BitisTarihi,
            Konu = $"{p.PoliceNo} · {p.Musteri?.TamAd}",
            Aciklama = $"{p.TurAdi}: {p.OzetBilgi()}\nPrim: {p.Prim:n2} ₺\n{durum}",
            EtiketId = (int)etiket
        };
    }

    // ---- İşlemler ----

    private Police? SeciliPolice() =>
        _seciliPoliceId is int id ? _policeler.Find(p => p.Id == id) : null;

    private async Task SeciliPoliceyiAcAsync()
    {
        if (SeciliPolice() is Police police)
        {
            await PoliceyiAcAsync(police.Id);
        }
        else
        {
            Mesajlar.Uyari(FindForm(), "Lütfen listeden ya da takvimden bir poliçe seçin.");
        }
    }

    /// <summary>
    /// Seçili poliçenin müşterisi için yapay zekaya kişisel SMS ve e-posta hatırlatması yazdırır.
    /// Beklerken işlem çubuğunda ilerleme göstergesi döner; hata olursa Türkçe uyarı gösterilir.
    /// </summary>
    private async Task HatirlatmaYazAsync()
    {
        if (SeciliPolice() is not Police police)
        {
            Mesajlar.Uyari(FindForm(), "Lütfen hatırlatma yazılacak poliçeyi sağdaki listeden ya da takvimden seçin.");
            return;
        }

        try
        {
            HatirlatmaMesaji mesaj = await _cubuk.BekleAsync("Hatırlatma mesajı yazılıyor...",
                () => _servisler.YapayZeka.HatirlatmaMesajiOlusturAsync(police));
            using var pencere = new HatirlatmaMesajiFormu(police, mesaj);
            pencere.ShowDialog(FindForm());
        }
        catch (YapayZekaException ex)
        {
            Mesajlar.IsKurali(FindForm(), ex.Message, "Yapay Zeka");
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(FindForm(), ex);
        }
    }

    private async Task PoliceyiAcAsync(int policeId)
    {
        _seciliPoliceId = policeId;
        using var detay = new PoliceDetayFormu(_servisler, policeId);
        detay.ShowDialog(FindForm());
        if (detay.PoliceDegisti)
        {
            await YukleAsync();
        }
    }

    /// <summary>
    /// Seçili poliçeyi onay alarak yeniler. Kurallar (iptal, 30 günden uzun süre, zaten yenilenmiş)
    /// PoliceServisi'nde denetlenir; engel varsa nedeni gösterilir.
    /// </summary>
    private async Task PoliceyiYenileAsync()
    {
        if (SeciliPolice() is not Police eski)
        {
            Mesajlar.Uyari(FindForm(), "Lütfen yenilenecek poliçeyi sağdaki listeden ya da takvimden seçin.");
            return;
        }

        DateTime baslangic = eski.BitisTarihi > DateTime.Today ? eski.BitisTarihi : DateTime.Today;
        if (!Mesajlar.Onayla(FindForm(),
                $"{eski.PoliceNo} numaralı {eski.TurAdi} poliçesi ({eski.Musteri?.TamAd}) yenilensin mi?\n\n" +
                $"Yeni dönem: {baslangic:dd.MM.yyyy} - {baslangic.AddYears(1):dd.MM.yyyy}\n" +
                "Aynı müşteri, temsilci ve sigorta konusuyla yeni numaralı bir poliçe oluşturulur; " +
                "prim güncel bilgilere göre yeniden hesaplanır.",
                "Poliçeyi Yenile"))
        {
            return;
        }

        try
        {
            UseWaitCursor = true;
            Police yeni = await _servisler.Policeler.YenileAsync(eski.Id);
            _seciliPoliceId = yeni.Id;
            await YukleAsync();

            decimal fark = yeni.Prim - eski.Prim;
            Mesajlar.Bilgi(FindForm(),
                $"Poliçe yenilendi.\n\nYeni poliçe: {yeni.PoliceNo}\n" +
                $"Dönem: {yeni.BaslangicTarihi:dd.MM.yyyy} - {yeni.BitisTarihi:dd.MM.yyyy}\n" +
                $"Prim: {yeni.Prim:n2} ₺ (önceki {eski.Prim:n2} ₺, {(fark >= 0 ? "+" : "")}{fark:n2} ₺)\n" +
                $"Ödeme planı: {yeni.Taksitler.Count} taksit\n" +
                $"Sigorta konusu: {yeni.OzetBilgi()}");
        }
        catch (IsKuraliException ex)
        {
            Mesajlar.IsKurali(FindForm(), ex.Message, "Yenilenemez");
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

    // ---- Arayüz kurulumu ----

    private void TakvimiKur()
    {
        _takvim.Dock = DockStyle.Fill;
        _takvim.DataStorage = _depo;
        _takvim.ActiveViewType = SchedulerViewType.Month;
        _takvim.MonthView.WeekCount = 6;
        _takvim.MonthView.CompressWeekend = false;
        _takvim.DateNavigationBar.Visible = true;
        _takvim.DateNavigationBar.ShowViewSelectorButton = false;
        _takvim.Start = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        // Salt okunur: randevu eklenemez, taşınamaz, silinemez, yerinde düzenlenemez.
        SchedulerOptionsCustomization izin = _takvim.OptionsCustomization;
        izin.AllowAppointmentCreate = UsedAppointmentType.None;
        izin.AllowAppointmentEdit = UsedAppointmentType.None;
        izin.AllowAppointmentDelete = UsedAppointmentType.None;
        izin.AllowAppointmentDrag = UsedAppointmentType.None;
        izin.AllowAppointmentDragBetweenResources = UsedAppointmentType.None;
        izin.AllowAppointmentResize = UsedAppointmentType.None;
        izin.AllowAppointmentCopy = UsedAppointmentType.None;
        izin.AllowInplaceEditor = UsedAppointmentType.None;
        izin.AllowAppointmentMultiSelect = false;

        AppointmentMappingInfo eslesme = _depo.Appointments.Mappings;
        eslesme.AppointmentId = nameof(TakvimRandevusu.PoliceId);
        eslesme.Start = nameof(TakvimRandevusu.Baslangic);
        eslesme.End = nameof(TakvimRandevusu.Bitis);
        eslesme.AllDay = nameof(TakvimRandevusu.TumGun);
        eslesme.Subject = nameof(TakvimRandevusu.Konu);
        eslesme.Description = nameof(TakvimRandevusu.Aciklama);
        eslesme.Label = nameof(TakvimRandevusu.EtiketId);

        _depo.Appointments.Labels.Clear();
        foreach ((TakvimEtiketi etiket, Color renk) in EtiketRenkleri)
        {
            _depo.Appointments.Labels.Add((int)etiket, etiket.Metin(), etiket.Metin(), renk);
        }

        // Randevu düzenleme penceresi ve İngilizce bilgi balonu yerine: çift tıklama poliçe detayını açar,
        // üzerine gelince Türkçe ipucu görünür. Sağ tık menüsü gösterilmez.
        izin.AllowDisplayAppointmentFlyout = false;
        _takvim.EditAppointmentFormShowing += (_, e) => e.Handled = true;
        _takvim.PopupMenuShowing += (_, e) => e.Allow = false;
        _takvim.MouseDoubleClick += async (_, e) =>
        {
            if (RandevuBul(e.Location)?.Id is int policeId)
            {
                await PoliceyiAcAsync(policeId);
            }
        };

        var ipucu = new ToolTipController();
        _takvim.ToolTipController = ipucu;
        ipucu.GetActiveObjectInfo += (_, e) =>
        {
            if (e.SelectedControl == _takvim && RandevuBul(e.ControlMousePosition) is Appointment randevu)
            {
                e.Info = new ToolTipControlInfo($"randevu{randevu.Id}", randevu.Description, randevu.Subject);
            }
        };
        _takvim.SelectionChanged += (_, _) =>
        {
            if (_takvim.SelectedAppointments.Count > 0 && _takvim.SelectedAppointments[0].Id is int policeId)
            {
                _seciliPoliceId = policeId;
            }
        };
    }

    /// <summary>Takvimde verilen noktadaki randevu; nokta bir randevunun üzerinde değilse null.</summary>
    private Appointment? RandevuBul(Point nokta)
    {
        SchedulerHitInfo bilgi = _takvim.ActiveView.ViewInfo.CalcHitInfo(nokta, false);
        return bilgi.FindHitInfo(SchedulerHitTest.AppointmentContent).ViewInfo is AppointmentViewInfo randevu
            ? randevu.Appointment
            : null;
    }

    private GridView ListeyiKur()
    {
        _listeBasligi.Dock = DockStyle.Top;
        _listeBasligi.AllowHtmlString = true;
        _listeBasligi.AutoSizeMode = LabelAutoSizeMode.None;
        _listeBasligi.Height = 52;
        _listeBasligi.Padding = new Padding(4, 4, 4, 8);
        _listeBasligi.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        _listeBasligi.Appearance.TextOptions.VAlignment = VertAlignment.Top;

        var v = new GridView(_listeGrid);
        _listeGrid.Dock = DockStyle.Fill;
        _listeGrid.MainView = v;
        _listeGrid.ViewCollection.Add(v);
        v.OptionsBehavior.AutoPopulateColumns = false;
        v.OptionsBehavior.Editable = false;
        v.OptionsBehavior.ReadOnly = true;
        v.OptionsDetail.EnableMasterViewMode = false;
        v.OptionsView.ShowGroupPanel = false;
        v.OptionsView.ShowIndicator = false;
        v.OptionsSelection.EnableAppearanceFocusedCell = false;
        v.FocusRectStyle = DrawFocusRectStyle.RowFullFocus;
        v.RowHeight = 28;
        _cubuk.Arama.Client = _listeGrid;

        Tablolar.Kolon(v, nameof(Police.PoliceNo), "Poliçe No", 100);
        Tablolar.Kolon(v, $"{nameof(Police.Musteri)}.{nameof(Musteri.TamAd)}", "Müşteri", 120);
        Tablolar.Kolon(v, nameof(Police.TurAdi), "Tür", 60);
        KolonBicimi.Tarih(Tablolar.Kolon(v, nameof(Police.BitisTarihi), "Bitiş", 80));
        GridColumn kalan = Tablolar.Kolon(v, KalanAlani, "Kalan", 80);
        kalan.UnboundType = DevExpress.Data.UnboundColumnType.String;
        GridColumn kalanGun = v.Columns.AddField(nameof(Police.KalanGun));
        kalanGun.Visible = false;

        v.CustomUnboundColumnData += (_, e) =>
        {
            if (e.IsGetData && e.Row is Police p)
            {
                e.Value = p.KalanGun < 0 ? $"{-p.KalanGun} gün geçti"
                    : p.KalanGun == 0 ? "Bugün"
                    : $"{p.KalanGun} gün";
            }
        };

        // Süresi dolmuş satırlar kırmızı, yaklaşanlar turuncu (temanın renkleriyle).
        SatirKuraliEkle(v, kalanGun, FormatCondition.Less, 0, DXSkinColors.ForeColors.Critical);
        SatirKuraliEkle(v, kalanGun, FormatCondition.GreaterOrEqual, 0, DXSkinColors.ForeColors.Warning);

        // Listede bir poliçe seçilince takvim o poliçenin bitiş ayına gider.
        v.FocusedRowChanged += (_, e) =>
        {
            if (v.GetRow(e.FocusedRowHandle) is Police p)
            {
                _seciliPoliceId = p.Id;
                if (!_listeYukleniyor)
                {
                    _takvim.GoToDate(p.BitisTarihi);
                }
            }
        };
        // Zaten odaktaki satıra tıklamak FocusedRowChanged tetiklemez; takvimden başka bir poliçe seçildiyse
        // listedeki satıra tıklamak seçimi yine listeye almalı.
        v.RowClick += (_, e) =>
        {
            if (v.GetRow(e.RowHandle) is Police p)
            {
                _seciliPoliceId = p.Id;
                _takvim.GoToDate(p.BitisTarihi);
            }
        };
        v.DoubleClick += async (_, e) =>
        {
            if (e is DXMouseEventArgs fare && v.CalcHitInfo(fare.Location).InDataRow && v.GetFocusedRow() is Police p)
            {
                await PoliceyiAcAsync(p.Id);
            }
        };

        return v;
    }

    private static void SatirKuraliEkle(GridView v, GridColumn kolon, FormatCondition kosul, int deger, Color renk)
    {
        var kural = new FormatConditionRuleValue { Condition = kosul, Value1 = deger };
        kural.Appearance.ForeColor = renk;
        kural.Appearance.Options.UseForeColor = true;
        v.FormatRules.Add(new GridFormatRule { Column = kolon, ApplyToRow = true, Rule = kural });
    }

    /// <summary>Alttaki renk açıklaması: her etiketin rengi küçük bir kare olarak gösterilir.</summary>
    private void AciklamayiKur()
    {
        _aciklama.Dock = DockStyle.Bottom;
        _aciklama.AllowHtmlString = true;
        _aciklama.AutoSizeMode = LabelAutoSizeMode.None;
        _aciklama.Height = 30;
        _aciklama.Padding = new Padding(12, 0, 12, 0);
        _aciklama.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        _aciklama.Text = string.Join("     ", EtiketRenkleri.Select(r =>
            $"<color={r.Value.R},{r.Value.G},{r.Value.B}>■</color> {r.Key.Metin()}")) +
            "     <color=gray>Randevuya çift tıklayınca poliçe açılır.</color>";
    }
}
