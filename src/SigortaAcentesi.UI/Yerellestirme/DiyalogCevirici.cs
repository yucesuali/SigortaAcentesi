using System.Runtime.CompilerServices;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using DevExpress.XtraTab;

namespace SigortaAcentesi.UI.Yerellestirme;

/// <summary>
/// Rapor önizlemesinin bazı pencereleri (Sayfa yapısı, Yazdır, Filigran, dışa aktarma seçenekleri,
/// Sayfaya git, belge içinde arama) etiket ve düğme metinlerini Localizer'dan değil, DevExpress'in
/// gömülü kaynak dosyalarından alır; bu yüzden Localizer ile değişmezler. Bu süzgeç, DevExpress'e ait
/// bir pencere ilk kez çizilirken içindeki etiket, düğme, grup ve sekme başlıklarını sözlükten
/// Türkçeye çevirir. Kullanıcının yazdığı değerlere (TextEdit içeriği) dokunmaz.
/// </summary>
public sealed class DiyalogCevirici : IMessageFilter
{
    private const int WmPaint = 0x000F;

    // Sabit metinler: kaynak dosyalarındaki İngilizce metin -> Türkçe karşılık.
    private static readonly Dictionary<string, string> Ceviriler = new()
    {
        // Ortak düğmeler
        ["OK"] = "Tamam",
        ["Cancel"] = "İptal",
        ["Apply"] = "Uygula",
        ["Help"] = "Yardım",
        ["Close"] = "Kapat",

        // Sayfa yapısı
        ["Page Setup"] = "Sayfa yapısı",
        ["Paper"] = "Kâğıt",
        ["Page Margins"] = "Kenar boşlukları",
        ["Size:"] = "Boyut:",
        ["Unit:"] = "Birim:",
        ["Width:"] = "Genişlik:",
        ["Height:"] = "Yükseklik:",
        ["Portrait"] = "Dikey",
        ["Landscape"] = "Yatay",
        ["Left:"] = "Sol:",
        ["Right:"] = "Sağ:",
        ["Top:"] = "Üst:",
        ["Bottom:"] = "Alt:",
        ["Custom"] = "Özel",
        ["Millimeter"] = "Milimetre",
        ["Inch"] = "İnç",

        // Yazdır
        ["Print"] = "Yazdır",
        ["Print Options"] = "Yazdırma seçenekleri",
        ["Preferences"] = "Tercihler",
        ["Printer name:"] = "Yazıcı adı:",
        ["Status:"] = "Durum:",
        ["Location:"] = "Konum:",
        ["Comment:"] = "Açıklama:",
        ["Document(s) in queue:"] = "Kuyruktaki belge:",
        ["Print to file:"] = "Dosyaya yazdır:",
        ["File path:"] = "Dosya yolu:",
        ["Page range:"] = "Sayfa aralığı:",
        ["For example, 5-12"] = "Örneğin, 5-12",
        ["Number of copies:"] = "Kopya sayısı:",
        ["Paper source:"] = "Kâğıt kaynağı:",
        ["Print on both sides:"] = "İki taraflı yazdır:",
        ["Collate"] = "Harmanla",
        ["Current page"] = "Geçerli sayfa",
        ["Selection"] = "Seçim",
        ["Pages:"] = "Sayfalar:",
        ["Pixel"] = "Piksel",

        // Üst/alt bilgi ve sayfaya git
        ["Header and Footer"] = "Üst ve alt bilgi",
        ["Go to Page"] = "Sayfaya git",

        // Belge içinde arama
        ["Search"] = "Ara",
        ["Next"] = "Sonraki",
        ["Previous"] = "Önceki",
        ["Case Sensitive"] = "Büyük/küçük harf duyarlı",
        ["Whole Words Only"] = "Yalnızca tam sözcük",
        ["Finished searching throughout the document. No matches were found."] =
            "Belgenin tamamı arandı. Eşleşme bulunamadı.",

        // Filigran
        ["Watermarks"] = "Filigranlar",
        ["Text Settings"] = "Metin ayarları",
        ["Picture Settings"] = "Resim ayarları",
        ["Page range"] = "Sayfa aralığı",
        ["Id"] = "Kimlik",
        ["&Text:"] = "&Metin:",
        ["&Direction:"] = "&Yön:",
        ["&Font:"] = "&Yazı tipi:",
        ["&Size:"] = "&Boyut:",
        ["C&olor:"] = "&Renk:",
        ["&Transparency (0-255):"] = "&Saydamlık (0-255):",
        ["&Position:"] = "&Konum:",
        ["&Load image:"] = "&Resim yükle:",
        ["&Browse..."] = "&Gözat...",
        ["&Size mode:"] = "&Boyut modu:",
        ["&Horizontal alignment:"] = "&Yatay hizalama:",
        ["&Vertical alignment:"] = "&Dikey hizalama:",
        ["&Accessibility:"] = "&Erişilebilirlik:",
        ["&Description"] = "&Açıklama",
        ["&Description:"] = "&Açıklama:",
        ["&Role:"] = "&Rol:",
        ["Enter page numbers and/or page ranges separated by commas. For example: 1,3,5-12"] =
            "Sayfa numaralarını veya aralıklarını virgülle ayırarak girin. Örneğin: 1,3,5-12",
        ["Click the “Add” button to create a watermark"] = "Filigran oluşturmak için \"Ekle\" düğmesine tıklayın",
        ["Click the \"Add\" button to create a watermark"] = "Filigran oluşturmak için \"Ekle\" düğmesine tıklayın",
        ["In front"] = "Önde",
        ["Behind"] = "Arkada",
        ["Bold"] = "Kalın",
        ["Italic"] = "İtalik",
        ["Tiling"] = "Döşe",
        ["Default"] = "Varsayılan",
        ["Red"] = "Kırmızı",
        ["Black"] = "Siyah",
        ["White"] = "Beyaz",
        ["Gray"] = "Gri",
        ["Blue"] = "Mavi",
        ["Green"] = "Yeşil",
        ["Yellow"] = "Sarı",
        ["Orange"] = "Turuncu",
        ["Purple"] = "Mor",
        ["All"] = "Tümü",
        ["Pages"] = "Sayfalar",

        // PDF parola ve imza
        ["Password Security"] = "Parola güvenliği",
        ["Permissions"] = "İzinler",
        ["Document Open Pa&ssword:"] = "Belge açma pa&rolası:",
        ["Change &Permissions Password:"] = "İ&zin değiştirme parolası:",
        ["Printi&ng Allowed:"] = "&Yazdırma izni:",
        ["Changes Allo&wed:"] = "&Değişiklik izni:",
        ["Encryption &Level:"] = "Şifreleme &düzeyi:",
        ["Signature Options"] = "İmza seçenekleri",
        ["Certificate:"] = "Sertifika:",
        ["Reason:"] = "Neden:",
        ["Contact Information:"] = "İletişim bilgisi:",
        ["Image:"] = "Resim:",
        ["Accessible Description:"] = "Erişilebilir açıklama:",
        ["Load Image"] = "Resim yükle",
        ["Clear Image"] = "Resmi temizle",
    };

    // Çalışma anında biçimlenen metinler (ör. "Page number (1 - 3):") için önek değişimi.
    private static readonly List<(string Ingilizce, string Turkce)> Onekler =
    [
        ("Page number (", "Sayfa numarası ("),
    ];

    // Bir kez çevrilen denetimler tekrar dolaşılmaz; pencere kapanınca kayıt da kendiliğinden silinir.
    private readonly ConditionalWeakTable<Control, object> _islenenler = new();

    public bool PreFilterMessage(ref Message m)
    {
        if (m.Msg == WmPaint && Control.FromHandle(m.HWnd)?.FindForm() is Form pencere && DevExpressPenceresiMi(pencere))
        {
            Cevir(pencere);
        }

        return false; // Mesaj her zaman normal şekilde işlenmeye devam eder.
    }

    private static bool DevExpressPenceresiMi(Form pencere) =>
        pencere.GetType().Namespace?.StartsWith("DevExpress.", StringComparison.Ordinal) == true;

    private void Cevir(Control denetim)
    {
        if (!_islenenler.TryGetValue(denetim, out _))
        {
            _islenenler.Add(denetim, new object());
            MetniCevir(denetim);
        }

        foreach (Control alt in denetim.Controls)
        {
            Cevir(alt);
        }
    }

    private static void MetniCevir(Control denetim)
    {
        switch (denetim)
        {
            // Seçenek düğmeleri (Tümü / Sayfalar, Önde / Arkada) denetim değil, öğe olarak tutulur ve
            // pencere açıldıktan sonra yeniden doldurulabilir; bu yüzden her çizimde yeniden bakılır.
            case RadioGroup secenekler:
                SecenekleriCevir(secenekler);
                secenekler.Paint += (_, _) => SecenekleriCevir(secenekler);
                break;

            // Açılır kutuların öğeleri değiştirilmez, yalnızca görünen metin çevrilir.
            case ComboBoxEdit kutu:
                GorunenMetniCevir(kutu.Properties);
                kutu.Properties.CustomItemDisplayText += (_, e) =>
                {
                    if (Turkcesi(e.DisplayText) is string gorunen)
                    {
                        e.DisplayText = gorunen;
                    }
                };
                break;

            // Sayfa yapısındaki ölçü birimi listesi: kutu ve açılır liste hücreleri.
            case LookUpEdit liste:
                GorunenMetniCevir(liste.Properties);
                liste.Properties.CustomDrawCell += (_, e) =>
                {
                    if (Turkcesi(e.DisplayText) is string gorunen)
                    {
                        e.DisplayText = gorunen;
                    }
                };
                break;

            // Filigran rengi: kutuda renk adı (Red, Black...) yazar.
            case ColorEdit renk:
                GorunenMetniCevir(renk.Properties);
                break;

            // Bazı pencereler metni sonradan yeniden atar (ör. filigran seçilince); her değişimde tekrar çevrilir.
            // Türkçe metin sözlükte olmadığı için atama bir kez daha tetiklenmez.
            case Form or SimpleButton or LabelControl or CheckEdit or GroupControl or XtraTabPage:
                MetinCevir(denetim);
                denetim.TextChanged += (_, _) => MetinCevir(denetim);
                break;

            case LayoutControl duzen:
                foreach (BaseLayoutItem oge in duzen.Items)
                {
                    if (Turkcesi(oge.Text) is string ogeMetni)
                    {
                        oge.Text = ogeMetni;
                    }
                }
                break;

            case BarDockControl { Manager: BarManager yonetici }:
                foreach (BarItem oge in yonetici.Items)
                {
                    if (Turkcesi(oge.Caption) is string baslik)
                    {
                        oge.Caption = baslik;
                    }
                }
                break;
        }
    }

    private static void MetinCevir(Control denetim)
    {
        if (Turkcesi(denetim.Text) is string metin)
        {
            denetim.Text = metin;
        }
    }

    private static void SecenekleriCevir(RadioGroup secenekler)
    {
        foreach (RadioGroupItem oge in secenekler.Properties.Items)
        {
            if (Turkcesi(oge.Description) is string aciklama)
            {
                oge.Description = aciklama;
            }
        }
    }

    private static void GorunenMetniCevir(DevExpress.XtraEditors.Repository.RepositoryItem ozellikler) =>
        ozellikler.CustomDisplayText += (_, e) =>
        {
            if (Turkcesi(e.DisplayText) is string gorunen)
            {
                e.DisplayText = gorunen;
            }
        };

    private static string? Turkcesi(string? ingilizce)
    {
        if (string.IsNullOrEmpty(ingilizce))
        {
            return null;
        }

        if (Ceviriler.TryGetValue(ingilizce, out string? turkce))
        {
            return turkce;
        }

        // Kısayol işaretli metinler ("In &front", "&All"): işaret atılarak sözlükte aranır.
        if (ingilizce.Contains('&') && Ceviriler.TryGetValue(ingilizce.Replace("&", ""), out string? isaretsiz))
        {
            return isaretsiz;
        }

        foreach ((string onek, string turkceOnek) in Onekler)
        {
            if (ingilizce.StartsWith(onek, StringComparison.Ordinal))
            {
                return turkceOnek + ingilizce[onek.Length..];
            }
        }

        return null;
    }
}
