using System.ComponentModel;
using DevExpress.XtraBars;
using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraBars.Navigation;
using SigortaAcentesi.Business;
using SigortaAcentesi.UI.Sayfalar;
using SigortaAcentesi.UI.Yerellestirme;

namespace SigortaAcentesi.UI;

/// <summary>
/// Uygulamanın ana penceresi (Fluent Design): solda daraltılabilir yan menü (AccordionControl),
/// sağda sayfaları taşıyan NavigationFrame, üstte uygulama adı ve tema seçimi.
/// Veriye yalnızca Servisler üzerinden erişilir; iş kuralı sayfalarda da yoktur.
/// </summary>
public class AnaForm : FluentDesignForm
{
    private readonly FluentDesignFormControl _baslikCubugu = new();
    private readonly FluentDesignFormContainer _icerik = new();
    private readonly AccordionControl _menu = new();
    private readonly NavigationFrame _cerceve = new();

    // Menü öğesi -> o öğenin açtığı sayfa.
    private readonly Dictionary<AccordionControlElement, TemelSayfa> _sayfalar = new();

    public AnaForm(Servisler servisler)
    {
        ((ISupportInitialize)_baslikCubugu).BeginInit();
        ((ISupportInitialize)_menu).BeginInit();
        ((ISupportInitialize)_cerceve).BeginInit();
        _icerik.SuspendLayout();
        SuspendLayout();

        Text = "Sigorta Acentesi · Poliçe Takip";
        IconOptions.SvgImage = Simgeler.Getir(Simgeler.Uygulama);
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1360, 820);
        MinimumSize = new Size(980, 600);

        BaslikCubugunuOlustur();
        MenuyuOlustur();

        _cerceve.Dock = DockStyle.Fill;
        _cerceve.TransitionType = DevExpress.Utils.Animation.Transitions.Fade;
        _icerik.Dock = DockStyle.Fill;
        _icerik.Controls.Add(_cerceve);

        AccordionControlElement ozetOgesi = SayfaEkle("Özet", Simgeler.Ozet, new OzetSayfasi(servisler));
        SayfaEkle("Poliçeler", Simgeler.Policeler, new PoliceSayfasi(servisler));
        SayfaEkle("Yenileme Takvimi", Simgeler.Takvim, new YenilemeTakvimiSayfasi(servisler));
        SayfaEkle("Müşteriler", Simgeler.Musteriler, new MusteriSayfasi(servisler));
        SayfaEkle("Temsilciler", Simgeler.Temsilciler, new TemsilciSayfasi(servisler));
        SayfaEkle("Hasar Dosyaları", Simgeler.Hasarlar, new HasarSayfasi(servisler));

        // Dock sırası önemli: içerik kalan alanı doldurur, menü solda, başlık en üstte.
        Controls.Add(_icerik);
        Controls.Add(_menu);
        Controls.Add(_baslikCubugu);
        ControlContainer = _icerik;
        NavigationControl = _menu;
        FluentDesignFormControl = _baslikCubugu;

        ((ISupportInitialize)_cerceve).EndInit();
        ((ISupportInitialize)_menu).EndInit();
        ((ISupportInitialize)_baslikCubugu).EndInit();
        _icerik.ResumeLayout(false);
        ResumeLayout(false);

        // Uygulama Özet sayfasıyla açılır.
        Shown += async (_, _) => await SayfayaGitAsync(ozetOgesi);
    }

    private void BaslikCubugunuOlustur()
    {
        _baslikCubugu.FluentDesignForm = this;

        // Sağ üstte tema ve renk paleti seçimi.
        var temaSecimi = new SkinDropDownButtonItem { Caption = "Tema", Alignment = BarItemLinkAlignment.Right };
        var paletSecimi = new SkinPaletteDropDownButtonItem { Caption = "Renk Paleti", Alignment = BarItemLinkAlignment.Right };
        _baslikCubugu.Items.AddRange(new BarItem[] { temaSecimi, paletSecimi });
        _baslikCubugu.TitleItemLinks.Add(temaSecimi);
        _baslikCubugu.TitleItemLinks.Add(paletSecimi);
        PaletGrubuAdlari.Bagla(paletSecimi);
    }

    private void MenuyuOlustur()
    {
        _menu.Dock = DockStyle.Left;
        _menu.Width = 260;
        _menu.ViewType = AccordionControlViewType.HamburgerMenu;
        _menu.OptionsHamburgerMenu.DisplayMode = AccordionControlDisplayMode.Inline;
        _menu.ScrollBarMode = ScrollBarMode.Touch;
        _menu.AllowItemSelection = true;
        _menu.ElementClick += async (_, e) =>
        {
            if (e.Element.Style == ElementStyle.Item)
            {
                await SayfayaGitAsync(e.Element);
            }
        };
    }

    private AccordionControlElement SayfaEkle(string baslik, string simge, TemelSayfa sayfa)
    {
        var oge = new AccordionControlElement(ElementStyle.Item) { Text = baslik, Hint = baslik };
        oge.ImageOptions.SvgImage = Simgeler.Getir(simge);
        oge.ImageOptions.SvgImageSize = new Size(24, 24);
        _menu.Elements.Add(oge);

        var navigasyonSayfasi = new NavigationPage { Caption = baslik };
        navigasyonSayfasi.Controls.Add(sayfa);
        _cerceve.Pages.Add(navigasyonSayfasi);

        _sayfalar.Add(oge, sayfa);
        return oge;
    }

    private async Task SayfayaGitAsync(AccordionControlElement oge)
    {
        TemelSayfa sayfa = _sayfalar[oge];
        _menu.SelectedElement = oge;
        _cerceve.SelectedPage = (NavigationPage)sayfa.Parent!;
        await sayfa.SayfaAcildiAsync();
    }
}
