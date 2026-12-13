using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Fabrikalar;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.Domain.Yardimcilar;
using SigortaAcentesi.UI.Bilesenler;

namespace SigortaAcentesi.UI.Sihirbaz;

/// <summary>
/// 2. adım: poliçe türü ikonlu kartlardan seçilir, altında yalnızca o türün alanları görünür.
/// </summary>
public class PoliceTuruAdimi : SihirbazAdimi
{
    private static readonly Dictionary<PoliceTuru, (string Simge, string Aciklama)> TurKartlari = new()
    {
        [PoliceTuru.Kasko] = (Simgeler.Kasko, "Aracın kendisi"),
        [PoliceTuru.Trafik] = (Simgeler.Trafik, "Zorunlu trafik"),
        [PoliceTuru.Konut] = (Simgeler.Konut, "Ev ve eşya"),
        [PoliceTuru.Saglik] = (Simgeler.Saglik, "Özel sağlık")
    };

    private readonly TileControl _kartlar = new();
    private readonly Dictionary<PoliceTuru, TileItem> _turKartlari = new();
    private readonly Dictionary<PoliceTuru, LayoutControlGroup> _turGruplari = new();
    private readonly Dictionary<PoliceTuru, Dictionary<string, BaseEdit>> _turAlanlari = new();
    private readonly LabelControl _ipucu = new();
    private readonly LayoutControlItem _ipucuOgesi;

    // Kasko
    private readonly TextEdit _kaskoPlaka = Editorler.MetinKutusu(12, buyukHarf: true);
    private readonly TextEdit _markaModel = Editorler.MetinKutusu(60);
    private readonly SpinEdit _modelYili = Editorler.TamSayiKutusu(1950, DateTime.Today.Year + 1);
    private readonly SpinEdit _aracDegeri = Editorler.ParaKutusu();

    // Trafik
    private readonly TextEdit _trafikPlaka = Editorler.MetinKutusu(12, buyukHarf: true);
    private readonly ImageComboBoxEdit _aracTipi = Editorler.SecimKutusu<AracTipi>();
    private readonly SpinEdit _kademe = Editorler.TamSayiKutusu(TrafikPolice.EnDusukKademe, TrafikPolice.EnYuksekKademe);

    // Konut
    private readonly MemoEdit _adres = new();
    private readonly SpinEdit _metrekare = Editorler.TamSayiKutusu(10, 10_000);
    private readonly SpinEdit _yapiYili = Editorler.TamSayiKutusu(1900, DateTime.Today.Year);
    private readonly SpinEdit _binaDegeri = Editorler.ParaKutusu();

    // Sağlık
    private readonly SpinEdit _sigortaliYasi = Editorler.TamSayiKutusu(0, 100);
    private readonly ImageComboBoxEdit _kapsam = Editorler.SecimKutusu<KapsamTuru>();

    public PoliceTuruAdimi()
        : base("Poliçe Türü", "Türü seçin ve türe özgü bilgileri girin.")
    {
        KartlariOlustur();

        TurGrubu(PoliceTuru.Kasko, "Araç Bilgileri (Kasko)",
            ("Plaka", nameof(KaskoPolice.Plaka), _kaskoPlaka, "Plaka girilmelidir."),
            ("Marka / Model", nameof(KaskoPolice.MarkaModel), _markaModel, "Marka ve model girilmelidir."),
            ("Model Yılı", nameof(KaskoPolice.ModelYili), _modelYili, "Model yılı girilmelidir."),
            ("Araç Değeri (₺)", nameof(KaskoPolice.AracDegeri), _aracDegeri, "Aracın piyasa değeri girilmelidir."));

        TurGrubu(PoliceTuru.Trafik, "Araç Bilgileri (Trafik)",
            ("Plaka", nameof(TrafikPolice.Plaka), _trafikPlaka, "Plaka girilmelidir."),
            ("Araç Tipi", nameof(TrafikPolice.AracTipi), _aracTipi, "Araç tipi seçilmelidir."),
            ("Hasarsızlık Kademesi (0-7)", nameof(TrafikPolice.HasarsizlikKademesi), _kademe, "Hasarsızlık kademesi girilmelidir."));

        TurGrubu(PoliceTuru.Konut, "Konut Bilgileri",
            ("Adres", nameof(KonutPolice.Adres), _adres, "Konutun adresi girilmelidir."),
            ("Metrekare", nameof(KonutPolice.Metrekare), _metrekare, "Metrekare girilmelidir."),
            ("Yapı Yılı", nameof(KonutPolice.YapiYili), _yapiYili, "Binanın yapım yılı girilmelidir."),
            ("Bina Değeri (₺)", nameof(KonutPolice.BinaDegeri), _binaDegeri, "Bina değeri girilmelidir."));

        TurGrubu(PoliceTuru.Saglik, "Sigortalı Bilgileri (Sağlık)",
            ("Sigortalının Yaşı", nameof(SaglikPolice.SigortaliYasi), _sigortaliYasi, "Sigortalının yaşı girilmelidir."),
            ("Kapsam", nameof(SaglikPolice.KapsamTuru), _kapsam, "Kapsam türü seçilmelidir."));

        _adres.Height = 60;
        _aracTipi.EditValue = AracTipi.Otomobil;
        _kademe.EditValue = 3;
        _kapsam.EditValue = KapsamTuru.Yatarak;

        _ipucu.Text = "Yukarıdaki kartlardan poliçe türünü seçin.";
        _ipucu.Appearance.FontSizeDelta = 2;
        _ipucu.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;
        _ipucuOgesi = Yerlesim.Root.AddItem(string.Empty, _ipucu);
        _ipucuOgesi.TextVisible = false;

        Yerlesim.Root.AddItem(new EmptySpaceItem());
        GruplariGoster();
    }

    /// <summary>Kullanıcı başka bir tür kartını seçtiğinde tetiklenir.</summary>
    public event EventHandler<PoliceTuru>? TurDegisti;

    public PoliceTuru? SeciliTur { get; private set; }

    /// <summary>Sağlık poliçesinde sigortalı yaşı boşsa önerilecek yaş (seçilen müşterinin yaşı).</summary>
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public int? OnerilenYas { get; set; }

    /// <summary>Düzenlemede poliçenin türü değiştirilemez; diğer kartlar pasifleşir.</summary>
    public void TuruKilitle(PoliceTuru tur)
    {
        TurSec(tur, bildir: false);
        foreach ((PoliceTuru kartTuru, TileItem kart) in _turKartlari)
        {
            kart.Enabled = kartTuru == tur;
        }
    }

    public bool TurSeciliMi()
    {
        if (SeciliTur is not null)
        {
            return true;
        }

        _ipucu.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.Critical;
        _ipucu.Text = "Devam etmek için bir poliçe türü seçmelisiniz.";
        return false;
    }

    public override void Gosteriliyor()
    {
        if (SeciliTur == PoliceTuru.Saglik && _sigortaliYasi.EditValue is null && OnerilenYas is int yas)
        {
            _sigortaliYasi.EditValue = yas;
        }
    }

    public override void PoliceyeAktar(Police police)
    {
        // Çok biçimlilik: aynı Police referansının gerçek türüne göre doğru alanlar aktarılır.
        switch (police)
        {
            case KaskoPolice kasko:
                kasko.Plaka = _kaskoPlaka.Text;
                kasko.MarkaModel = _markaModel.Text;
                kasko.ModelYili = Editorler.TamSayi(_modelYili);
                kasko.AracDegeri = Editorler.Para(_aracDegeri);
                break;
            case TrafikPolice trafik:
                trafik.Plaka = _trafikPlaka.Text;
                trafik.AracTipi = (AracTipi)_aracTipi.EditValue;
                trafik.HasarsizlikKademesi = Editorler.TamSayi(_kademe);
                break;
            case KonutPolice konut:
                konut.Adres = _adres.Text;
                konut.Metrekare = Editorler.TamSayi(_metrekare);
                konut.YapiYili = Editorler.TamSayi(_yapiYili);
                konut.BinaDegeri = Editorler.Para(_binaDegeri);
                break;
            case SaglikPolice saglik:
                saglik.SigortaliYasi = Editorler.TamSayi(_sigortaliYasi);
                saglik.KapsamTuru = (KapsamTuru)_kapsam.EditValue;
                break;
            default:
                throw new GecersizVeriException(nameof(Police.PoliceTuru), $"{police.TurAdi} türü için form tanımlı değil.");
        }
    }

    public override void PolicedenDoldur(Police police)
    {
        TuruKilitle(police.PoliceTuru);
        switch (police)
        {
            case KaskoPolice kasko:
                _kaskoPlaka.Text = kasko.Plaka;
                _markaModel.Text = kasko.MarkaModel;
                _modelYili.EditValue = kasko.ModelYili;
                _aracDegeri.EditValue = kasko.AracDegeri;
                break;
            case TrafikPolice trafik:
                _trafikPlaka.Text = trafik.Plaka;
                _aracTipi.EditValue = trafik.AracTipi;
                _kademe.EditValue = trafik.HasarsizlikKademesi;
                break;
            case KonutPolice konut:
                _adres.Text = konut.Adres;
                _metrekare.EditValue = konut.Metrekare;
                _yapiYili.EditValue = konut.YapiYili;
                _binaDegeri.EditValue = konut.BinaDegeri;
                break;
            case SaglikPolice saglik:
                _sigortaliYasi.EditValue = saglik.SigortaliYasi;
                _kapsam.EditValue = saglik.KapsamTuru;
                break;
        }
    }

    /// <summary>Plaka hem kaskoda hem trafikte var; hata hangi türdeyse o türün editörü döner.</summary>
    public override BaseEdit? AlanEditoru(string alanAdi) =>
        SeciliTur is PoliceTuru tur ? _turAlanlari[tur].GetValueOrDefault(alanAdi) : null;

    protected override bool DogrulanmaliMi(BaseEdit editor) =>
        SeciliTur is PoliceTuru tur && _turAlanlari[tur].ContainsValue(editor);

    private void KartlariOlustur()
    {
        _kartlar.Dock = DockStyle.Top;
        _kartlar.Height = 170;
        _kartlar.AllowDrag = false;
        _kartlar.AllowSelectedItem = true;
        _kartlar.ItemCheckMode = TileItemCheckMode.Single;
        _kartlar.ItemSize = 130;
        _kartlar.IndentBetweenItems = 16;
        _kartlar.Padding = new System.Windows.Forms.Padding(12, 12, 12, 0);
        _kartlar.HorizontalContentAlignment = DevExpress.Utils.HorzAlignment.Near;
        _kartlar.VerticalContentAlignment = DevExpress.Utils.VertAlignment.Top;

        var grup = new TileGroup();
        _kartlar.Groups.Add(grup);

        // Fabrikanın üretebildiği her tür için bir kart.
        foreach (PoliceTuru tur in PoliceFabrikasi.Turler)
        {
            (string simge, string aciklama) = TurKartlari[tur];
            // Simgeler kartın yazı rengiyle (beyaz) boyanır; renkli simgeler yeşil zeminde soluk kalıyordu.
            var kart = new TileItem { ItemSize = TileItemSize.Medium, Tag = tur, AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True };

            var resim = new TileItemElement { ImageAlignment = TileItemContentAlignment.TopCenter };
            resim.ImageOptions.SvgImage = Simgeler.Getir(simge);
            resim.ImageOptions.SvgImageSize = new Size(56, 56);

            var ad = new TileItemElement { Text = tur.Metin(), TextAlignment = TileItemContentAlignment.BottomCenter };
            ad.Appearance.Normal.FontSizeDelta = 3;
            ad.Appearance.Normal.FontStyleDelta = FontStyle.Bold;
            ad.TextLocation = new Point(0, -18);

            var alt = new TileItemElement { Text = aciklama, TextAlignment = TileItemContentAlignment.BottomCenter };
            alt.Appearance.Normal.FontSizeDelta = -1;

            kart.Elements.Add(resim);
            kart.Elements.Add(ad);
            kart.Elements.Add(alt);
            grup.Items.Add(kart);
            _turKartlari.Add(tur, kart);
        }

        _kartlar.ItemClick += (_, e) =>
        {
            if (e.Item.Enabled && e.Item.Tag is PoliceTuru tur)
            {
                TurSec(tur, bildir: true);
            }
        };

        Controls.Add(_kartlar);
    }

    private void TurSec(PoliceTuru tur, bool bildir)
    {
        bool degisti = SeciliTur != tur;
        SeciliTur = tur;
        foreach ((PoliceTuru kartTuru, TileItem kart) in _turKartlari)
        {
            kart.Checked = kartTuru == tur;
        }

        _kartlar.SelectedItem = _turKartlari[tur];
        HatalariTemizle();
        GruplariGoster();
        Gosteriliyor();

        if (degisti && bildir)
        {
            TurDegisti?.Invoke(this, tur);
        }
    }

    private void GruplariGoster()
    {
        Yerlesim.BeginUpdate();
        foreach ((PoliceTuru tur, LayoutControlGroup grup) in _turGruplari)
        {
            grup.Visibility = tur == SeciliTur ? LayoutVisibility.Always : LayoutVisibility.Never;
        }

        _ipucuOgesi.Visibility = SeciliTur is null ? LayoutVisibility.Always : LayoutVisibility.Never;
        Yerlesim.EndUpdate();
    }

    private void TurGrubu(PoliceTuru tur, string baslik, params (string Etiket, string AlanAdi, BaseEdit Editor, string BosMesaji)[] alanlar)
    {
        LayoutControlGroup grup = Yerlesim.Root.AddGroup(baslik);
        var sozluk = new Dictionary<string, BaseEdit>();
        foreach ((string etiket, string alanAdi, BaseEdit editor, string bosMesaji) in alanlar)
        {
            grup.AddItem(etiket, editor);
            Zorunlu(editor, bosMesaji);
            sozluk.Add(alanAdi, editor);
        }

        _turGruplari.Add(tur, grup);
        _turAlanlari.Add(tur, sozluk);
    }
}
