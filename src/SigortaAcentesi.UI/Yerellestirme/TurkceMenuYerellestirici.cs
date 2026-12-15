using DevExpress.XtraBars.Localization;

namespace SigortaAcentesi.UI.Yerellestirme;

/// <summary>
/// Menü/araç çubuğu bileşenlerinin (XtraBars) Türkçe metinleri: tema ve renk paleti menüsü,
/// pencere düğmeleri, araç çubuğu özelleştirme ve yan menü arama kutusu.
/// Tema adları (The Bezier, Office 2019 vb.) ürün adı olduğu için olduğu gibi bırakılır.
/// </summary>
public sealed class TurkceMenuYerellestirici : BarLocalizer
{
    private static readonly Dictionary<BarString, string> Metinler = new()
    {
        // Tema ve palet menüsü
        [BarString.SkinsMain] = "Standart temalar",
        [BarString.SkinsOffice] = "Office temaları",
        [BarString.SkinsTheme] = "Tematik temalar",
        [BarString.SkinsBonus] = "Ek temalar",
        [BarString.SkinsCustom] = "Özel temalar",
        [BarString.SkinCategorySVG] = "Vektörel",
        [BarString.SkinCategoryDefault] = "Varsayılan",
        [BarString.SkinCategoryLatestOfficeSkins] = "Güncel Office temaları",
        [BarString.SkinCategoryVisualStudio] = "Visual Studio",
        [BarString.SkinCategoryPreviousOfficeSkins] = "Eski Office temaları",
        [BarString.SkinCategoryThematicFlat] = "Tematik düz",
        [BarString.SkinCategorySeasonal] = "Mevsimlik",
        [BarString.SkinCategoryThematic] = "Tematik",
        [BarString.SkinCategoryRetroFlat] = "Retro düz",
        [BarString.SkinCategoryRetro3D] = "Retro 3B",
        [BarString.SkinCategoryCustom] = "Özel",
        [BarString.SkinPaletteGalleryDisabledItemCaption] = "Renk paletleri için vektörel bir tema seçin.",
        [BarString.SkinPaletteGalleryDisabledItemDescription] =
            "Renk paletleri temanın renk düzenini değiştirir. Yalnızca vektörel temalarda kullanılabilir.",
        [BarString.SkinTrackWindowsAppModeItemCaption] = "Windows uygulama modunu kullan",
        [BarString.SkinResetToOriginalPaletteItemCaption] = "Özgün palet",
        [BarString.SkinTrackWindowsAccentColorItemCaption] = "Sistem vurgu rengi",
        [BarString.SkinCustomAccentColorItemCaption] = "Özel renk",
        [BarString.SkinCustomAccentColorActionItemCaption] = "Özel renk...",
        [BarString.SkinCustomAccentColor2ItemCaption] = "Özel renk 2",
        [BarString.RibbonGalleryFilter] = "Tüm gruplar",
        [BarString.RibbonGalleryFilterNone] = "Yok",
        [BarString.RibbonSearchItemNullText] = "Ara",
        [BarString.RibbonSearchItemNoMatchesFound] = "Sonuç bulunamadı",
        [BarString.ColorAuto] = "Otomatik",
        [BarString.AccordionControlSearchBoxPromptText] = "Aramak için yazın",

        // Pencere düğmeleri
        [BarString.CloseButton] = "Kapat",
        [BarString.MinimizeButton] = "Simge durumuna küçült",
        [BarString.MaximizeButton] = "Ekranı kapla",
        [BarString.RestoreButton] = "Önceki boyut",
        [BarString.HelpButton] = "Yardım",

        // Araç çubuğu özelleştirme
        [BarString.PopupMenuEditor] = "Açılır menü düzenleyicisi",
        [BarString.AddOrRemove] = "Düğme &ekle veya kaldır",
        [BarString.Visible] = "Görünür",
        [BarString.ResetBar] = "'{0}' araç çubuğundaki değişiklikleri sıfırlamak istediğinize emin misiniz?",
        [BarString.ResetBarCaption] = "Özelleştir",
        [BarString.ResetButton] = "Araç çubuğunu &sıfırla",
        [BarString.CustomizeButton] = "Ö&zelleştir...",
        [BarString.CancelButton] = "İptal",
        [BarString.ToolbarNameCaption] = "&Araç çubuğu adı:",
        [BarString.NewToolbarCaption] = "Yeni araç çubuğu",
        [BarString.NewToolbarCustomNameFormat] = "Özel {0}",
        [BarString.RenameToolbarCaption] = "Araç çubuğunu yeniden adlandır",
        [BarString.CustomizeWindowCaption] = "Özelleştirme",
        [BarString.NewToolbarName] = "Araçlar",
        [BarString.NewMenuName] = "Ana menü",
        [BarString.NewStatusBarName] = "Durum çubuğu",
        [BarString.MoreCommands] = "&Diğer komutlar...",
        [BarString.CustomizeToolbarText] = "Araç çubuğunu özelleştir",
        [BarString.BarUnassignedItems] = "(Kategorisiz öğeler)",
        [BarString.BarAllItems] = "(Tüm öğeler)",
        [BarString.BarUnusedItems] = "(Kullanılmayan öğeler)",
        [BarString.ShowScreenTipsOnToolbarsName] = "Araç çubuklarında ipuçlarını göster",
        [BarString.ShowShortcutKeysOnScreenTipsName] = "İpuçlarında kısayol tuşlarını göster",
        [BarString.MenuAnimationSystem] = "(Sistem varsayılanı)",
        [BarString.MenuAnimationNone] = "Yok",
        [BarString.MenuAnimationSlide] = "Kaydır",
        [BarString.MenuAnimationFade] = "Soldur",
        [BarString.MenuAnimationUnfold] = "Aç",
        [BarString.MenuAnimationRandom] = "Rastgele",
        [BarString.MenuAnimationDefault] = "Varsayılan",
        [BarString.FormToolbar] = "Form araç çubuğu",
        [BarString.WorkspaceMenuItemReplaceMessage] = "{0} zaten var. Değiştirmek istiyor musunuz?",
        [BarString.WorkspaceMenuItemReplaceCaption] = "Farklı kaydetmeyi onayla",
    };

    public override string Language => "Türkçe";

    public override string GetLocalizedString(BarString id) =>
        Metinler.TryGetValue(id, out string? metin) ? metin : base.GetLocalizedString(id);
}
