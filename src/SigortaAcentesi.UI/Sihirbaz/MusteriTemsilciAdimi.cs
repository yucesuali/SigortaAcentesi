using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.UI.Sihirbaz;

/// <summary>1. adım: müşteri ve temsilci seçimi. Müşteri adı, TC kimlik no veya telefonla aranabilir.</summary>
public class MusteriTemsilciAdimi : SihirbazAdimi
{
    private readonly SearchLookUpEdit _musteri = new();
    private readonly SearchLookUpEdit _temsilci = new();
    private readonly LabelControl _musteriBilgisi = new();
    private readonly LabelControl _temsilciBilgisi = new();

    public MusteriTemsilciAdimi()
        : base("Müşteri ve Temsilci", "Poliçe kime ve kim tarafından yapılıyor?")
    {
        AramaKutusunuHazirla(_musteri, "Müşteri seçin (ad, TC kimlik no veya telefonla arayın)",
            (nameof(Kisi.TamAd), "Ad Soyad", 150),
            (nameof(Musteri.TcKimlikNo), "TC Kimlik No", 110),
            (nameof(Kisi.Telefon), "Telefon", 100),
            (nameof(Musteri.Il), "İl", 80));
        AramaKutusunuHazirla(_temsilci, "Temsilci seçin",
            (nameof(Kisi.TamAd), "Ad Soyad", 150),
            (nameof(Kisi.Telefon), "Telefon", 100),
            (nameof(Temsilci.KomisyonOrani), "Komisyon %", 80));

        Alan(_musteri, nameof(Police.MusteriId), "Poliçe için bir müşteri seçilmelidir.");
        Alan(_temsilci, nameof(Police.TemsilciId), "Poliçeyi yapan temsilci seçilmelidir.");

        _musteri.EditValueChanged += (_, _) => BilgileriYaz();
        _temsilci.EditValueChanged += (_, _) => BilgileriYaz();

        LayoutControlGroup musteriGrubu = Yerlesim.Root.AddGroup("Müşteri");
        musteriGrubu.AddItem("Müşteri", _musteri);
        BilgiEtiketiEkle(musteriGrubu, _musteriBilgisi);

        LayoutControlGroup temsilciGrubu = Yerlesim.Root.AddGroup("Temsilci");
        temsilciGrubu.AddItem("Temsilci", _temsilci);
        BilgiEtiketiEkle(temsilciGrubu, _temsilciBilgisi);

        Yerlesim.Root.AddItem(new EmptySpaceItem());
    }

    public Musteri? SeciliMusteri => _musteri.GetSelectedDataRow() as Musteri;

    public Temsilci? SeciliTemsilci => _temsilci.GetSelectedDataRow() as Temsilci;

    /// <summary>Seçim listelerini doldurur. Pasif temsilciler, düzenlenen poliçenin temsilcisi değilse listelenmez.</summary>
    public void ListeleriYukle(List<Musteri> musteriler, List<Temsilci> temsilciler, int? mevcutTemsilciId)
    {
        _musteri.Properties.DataSource = musteriler.OrderBy(m => m.Ad).ThenBy(m => m.Soyad).ToList();
        _temsilci.Properties.DataSource = temsilciler
            .Where(t => t.AktifMi || t.Id == mevcutTemsilciId)
            .OrderBy(t => t.Ad).ThenBy(t => t.Soyad)
            .ToList();
    }

    public override void PoliceyeAktar(Police police)
    {
        // Seçim yoksa değer atanmaz; servis "müşteri seçilmelidir" hatası verir ve bu adıma dönülür.
        if (SeciliMusteri is Musteri musteri)
        {
            police.MusteriId = musteri.Id;
            police.Musteri = musteri;
        }

        if (SeciliTemsilci is Temsilci temsilci)
        {
            police.TemsilciId = temsilci.Id;
            police.Temsilci = temsilci;
        }
    }

    public override void PolicedenDoldur(Police police)
    {
        _musteri.EditValue = police.MusteriId;
        _temsilci.EditValue = police.TemsilciId;
    }

    private static void AramaKutusunuHazirla(SearchLookUpEdit editor, string bosMetin, params (string Alan, string Baslik, int Genislik)[] kolonlar)
    {
        editor.Properties.DisplayMember = nameof(Kisi.TamAd);
        editor.Properties.ValueMember = nameof(Varlik.Id);
        editor.Properties.NullText = bosMetin;
        editor.Properties.PopupFormSize = new Size(560, 320);
        editor.Properties.ShowClearButton = false;

        var gorunum = (GridView)editor.Properties.PopupView;
        gorunum.OptionsBehavior.AutoPopulateColumns = false;
        gorunum.OptionsView.ShowIndicator = false;
        foreach ((string alan, string baslik, int genislik) in kolonlar)
        {
            gorunum.Columns.AddVisible(alan, baslik).Width = genislik;
        }
    }

    private static void BilgiEtiketiEkle(LayoutControlGroup grup, LabelControl etiket)
    {
        etiket.AllowHtmlString = true;
        etiket.AutoSizeMode = LabelAutoSizeMode.Vertical;
        etiket.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        LayoutControlItem oge = grup.AddItem(string.Empty, etiket);
        oge.TextVisible = false;
        oge.Padding = new DevExpress.XtraLayout.Utils.Padding(4, 4, 8, 4);
    }

    private void BilgileriYaz()
    {
        _musteriBilgisi.Text = SeciliMusteri is Musteri m
            ? $"<b>TC:</b> {m.TcKimlikNo}    <b>Telefon:</b> {m.Telefon}    <b>Yaş:</b> {m.Yas}    <b>İl:</b> {m.Il}"
            : "<color=gray>Listeyi açıp yazmaya başlayın; ad, TC kimlik no ve telefona göre süzülür.</color>";

        _temsilciBilgisi.Text = SeciliTemsilci is Temsilci t
            ? $"<b>Telefon:</b> {t.Telefon}    <b>Komisyon oranı:</b> %{t.KomisyonOrani:0.##}" +
              (t.AktifMi ? string.Empty : "    <color=red>(pasif temsilci)</color>")
            : "<color=gray>Yalnızca aktif temsilciler listelenir.</color>";
    }

    public override void Gosteriliyor() => BilgileriYaz();
}
