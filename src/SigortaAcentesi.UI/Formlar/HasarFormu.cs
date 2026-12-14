using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using SigortaAcentesi.Business;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.UI.Bilesenler;

namespace SigortaAcentesi.UI.Formlar;

/// <summary>
/// Hasar dosyası ekleme/düzenleme formu. Tutar kuralları (talep > 0, ödenen ≤ talep, tarih gelecekte olamaz)
/// HasarKaydi'nın setter'larında; "hasar tarihi poliçe dönemi içinde olmalı", "iptal poliçeye hasar eklenemez"
/// ve "yalnızca onaylanan dosyaya ödeme yapılır" kuralları HasarServisi'ndedir. Hepsinin hatası ilgili alanın
/// yanında gösterilir.
/// </summary>
public class HasarFormu : TemelDuzenlemeFormu<HasarKaydi>
{
    private readonly Servisler _servisler;
    private readonly int? _varsayilanPoliceId;

    private readonly SearchLookUpEdit _police = new();
    private readonly LabelControl _policeBilgisi = new();
    private readonly DateEdit _hasarTarihi = Editorler.TarihKutusu();
    private readonly ImageComboBoxEdit _durum = Editorler.SecimKutusu<HasarDurumu>();
    private readonly SpinEdit _talep = Editorler.ParaKutusu();
    private readonly SpinEdit _odenen = Editorler.ParaKutusu();
    private readonly MemoEdit _aciklama = Editorler.CokSatirliKutu(500);

    /// <param name="hasarId">Düzenlenecek hasar dosyası; null ise yeni dosya açılır.</param>
    /// <param name="policeId">Yeni dosyada önceden seçili gelecek poliçe (poliçe detayından açılırken).</param>
    public HasarFormu(Servisler servisler, int? hasarId = null, int? policeId = null)
        : base(servisler.Hasarlar, hasarId, "Hasar Dosyası", Simgeler.Hasarlar, new Size(660, 600))
    {
        _servisler = servisler;
        _varsayilanPoliceId = policeId;

        PoliceKutusunuHazirla();
        Dogrulayici.Alan(_police, nameof(HasarKaydi.PoliceId), "Hasar dosyası için poliçe seçilmelidir.");
        Dogrulayici.Alan(_hasarTarihi, nameof(HasarKaydi.HasarTarihi), "Hasar tarihi girilmelidir.");
        Dogrulayici.Alan(_durum, nameof(HasarKaydi.Durum), "Dosyanın durumu seçilmelidir.");
        Dogrulayici.Alan(_talep, nameof(HasarKaydi.TalepEdilenTutar), "Talep edilen tutar girilmelidir.");
        Dogrulayici.Alan(_odenen, nameof(HasarKaydi.OdenenTutar));
        Dogrulayici.Alan(_aciklama, nameof(HasarKaydi.Aciklama), "Hasarın nasıl oluştuğunu kısaca yazın.");

        _hasarTarihi.Properties.MaxValue = DateTime.Today;
        _odenen.Properties.NullValuePrompt = "Yalnızca onaylanan dosyada";
        _aciklama.Properties.NullValuePrompt = "Örnek: Kavşakta arkadan çarpma, arka tampon ve bagaj kapağı hasarı";

        _police.EditValueChanged += (_, _) => PoliceBilgisiniYaz();
        _durum.EditValueChanged += (_, _) => OdemeAlaniniAyarla();

        AlanEkle("Poliçe", _police);
        LayoutControlItem bilgi = Yerlesim.Root.AddItem(string.Empty, _policeBilgisi);
        bilgi.TextVisible = false;
        LayoutControlItem tarih = AlanEkle("Hasar Tarihi", _hasarTarihi);
        AlanEkle("Durum", _durum, tarih);
        LayoutControlItem talep = AlanEkle("Talep Edilen Tutar (₺)", _talep);
        AlanEkle("Ödenen Tutar (₺)", _odenen, talep);
        LayoutControlItem aciklama = AlanEkle("Açıklama", _aciklama);
        aciklama.SizeConstraintsType = SizeConstraintsType.Custom;
        aciklama.MinSize = new Size(100, 110);
        aciklama.MaxSize = Size.Empty;
    }

    protected override HasarKaydi YeniKayitOlustur() => new();

    /// <summary>Poliçe listesi: yeni dosyada yalnızca iptal edilmemiş poliçeler, düzenlemede hepsi.</summary>
    protected override async Task HazirlanAsync()
    {
        List<Police> policeler = await _servisler.Policeler.TumunuGetirAsync();
        _police.Properties.DataSource = policeler
            .Where(p => !YeniKayit || p.Durum == PoliceDurumu.Aktif)
            .OrderBy(p => p.PoliceNo)
            .ToList();
    }

    protected override void VarsayilanlariDoldur()
    {
        _police.EditValue = _varsayilanPoliceId;
        _police.Properties.ReadOnly = _varsayilanPoliceId is not null;
        _hasarTarihi.EditValue = DateTime.Today;
        _durum.EditValue = HasarDurumu.Inceleniyor;
        PoliceBilgisiniYaz();
        OdemeAlaniniAyarla();
    }

    protected override void FormuDoldur(HasarKaydi hasar)
    {
        Text = $"Hasar Dosyası Düzenle - {hasar.Police?.PoliceNo}";
        _police.EditValue = hasar.PoliceId;
        _hasarTarihi.EditValue = hasar.HasarTarihi;
        _durum.EditValue = hasar.Durum;
        _talep.EditValue = hasar.TalepEdilenTutar;
        _odenen.EditValue = hasar.OdenenTutar;
        _aciklama.EditValue = hasar.Aciklama;
        PoliceBilgisiniYaz();
        OdemeAlaniniAyarla();
    }

    protected override async Task KaydetmeAdimiAsync(HasarKaydi hasar)
    {
        if (_police.EditValue is not int policeId)
        {
            throw new GecersizVeriException(nameof(HasarKaydi.PoliceId), "Hasar dosyası için poliçe seçilmelidir.");
        }

        // Yalnızca yabancı anahtar atanır; eski poliçe nesnesi kalırsa EF onu esas alırdı.
        hasar.Police = null;
        hasar.PoliceId = policeId;
        hasar.HasarTarihi = Editorler.Tarih(_hasarTarihi)
            ?? throw new GecersizVeriException(nameof(HasarKaydi.HasarTarihi), "Hasar tarihi girilmelidir.");
        hasar.Aciklama = Editorler.Metin(_aciklama);
        hasar.Durum = (HasarDurumu)_durum.EditValue;

        // Ödenen önce sıfırlanır: talep küçültülürken "ödenen > talep" ara durumu oluşmasın.
        hasar.OdenenTutar = 0;
        hasar.TalepEdilenTutar = Editorler.Para(_talep);
        hasar.OdenenTutar = Editorler.Para(_odenen);

        await ServisteKaydetAsync(hasar);
    }

    private Police? SeciliPolice => _police.GetSelectedDataRow() as Police;

    /// <summary>Ödeme yalnızca onaylanan dosyaya girilebilir; diğer durumlarda alan kapanır ve sıfırlanır.</summary>
    private void OdemeAlaniniAyarla()
    {
        bool onaylandi = _durum.EditValue is HasarDurumu.Onaylandi;
        _odenen.Enabled = onaylandi;
        if (!onaylandi)
        {
            _odenen.EditValue = 0m;
        }
    }

    private void PoliceBilgisiniYaz()
    {
        _policeBilgisi.Text = SeciliPolice is Police p
            ? $"<b>{p.TurAdi}</b> · {p.Musteri?.TamAd} · {p.OzetBilgi()}<br>" +
              $"<color=gray>Poliçe dönemi: {p.BaslangicTarihi:dd.MM.yyyy} - {p.BitisTarihi:dd.MM.yyyy}. " +
              "Hasar tarihi bu dönem içinde olmalıdır.</color>"
            : "<color=gray>Listeyi açıp poliçe numarası veya müşteri adıyla arayabilirsiniz.</color>";
    }

    private void PoliceKutusunuHazirla()
    {
        _policeBilgisi.AllowHtmlString = true;
        _policeBilgisi.AutoSizeMode = LabelAutoSizeMode.Vertical;
        _policeBilgisi.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        _policeBilgisi.Padding = new Padding(2, 0, 2, 6);

        var p = _police.Properties;
        p.DisplayMember = nameof(Police.PoliceNo);
        p.ValueMember = nameof(Varlik.Id);
        p.NullText = "Poliçe seçin";
        p.PopupFormSize = new Size(620, 340);
        p.ShowClearButton = false;

        var gorunum = (GridView)p.PopupView;
        gorunum.OptionsBehavior.AutoPopulateColumns = false;
        gorunum.OptionsView.ShowIndicator = false;
        gorunum.Columns.AddVisible(nameof(Police.PoliceNo), "Poliçe No").Width = 110;
        gorunum.Columns.AddVisible(nameof(Police.TurAdi), "Tür").Width = 70;
        gorunum.Columns.AddVisible($"{nameof(Police.Musteri)}.{nameof(Musteri.TamAd)}", "Müşteri").Width = 150;
        KolonBicimi.Tarih(gorunum.Columns.AddVisible(nameof(Police.BaslangicTarihi), "Başlangıç")).Width = 85;
        KolonBicimi.Tarih(gorunum.Columns.AddVisible(nameof(Police.BitisTarihi), "Bitiş")).Width = 85;
    }
}
