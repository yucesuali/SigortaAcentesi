using DevExpress.XtraGrid.Localization;

namespace SigortaAcentesi.UI.Yerellestirme;

/// <summary>
/// GridControl'ün Türkçe metinleri: sütun başlığı ve alt bilgi menüleri, bul paneli, gruplama,
/// filtre penceresi, kart görünümleri ve düzenleme formu.
/// </summary>
public sealed class TurkceGridYerellestirici : GridLocalizer
{
    private static readonly Dictionary<GridStringId, string> Metinler = new()
    {
        [GridStringId.FileIsNotFoundError] = "{0} dosyası bulunamadı",
        [GridStringId.ColumnViewExceptionMessage] = "Değeri düzeltmek ister misiniz?",
        [GridStringId.WindowErrorCaption] = "Hata",
        [GridStringId.WindowWarningCaption] = "Uyarı",
        [GridStringId.ServerRequestError] = "İstek işlenirken hata oluştu ({0}...)",
        [GridStringId.NoSearchResults] = "Sonuç bulunamadı.",
        [GridStringId.CheckboxSelectorColumnCaption] = "Seçim",

        // Sütun seçici
        [GridStringId.CustomizationCaption] = "Özelleştirme",
        [GridStringId.CustomizationColumns] = "Sütunlar",
        [GridStringId.CustomizationBands] = "Bantlar",
        [GridStringId.CustomizationFormColumnHint] = "Düzeni özelleştirmek için sütunları buraya sürükleyin",
        [GridStringId.CustomizationFormBandHint] = "Düzeni özelleştirmek için bantları buraya sürükleyin",
        [GridStringId.SearchForBand] = "Bant ara...",

        // Filtre açılır listesi ve özel filtre penceresi
        [GridStringId.FilterPanelCustomizeButton] = "Filtreyi düzenle",
        [GridStringId.PopupFilterAll] = "(Tümü)",
        [GridStringId.PopupFilterCustom] = "(Özel)",
        [GridStringId.PopupFilterBlanks] = "(Boş olanlar)",
        [GridStringId.PopupFilterNonBlanks] = "(Dolu olanlar)",
        [GridStringId.CustomFilterDialogFormCaption] = "Özel filtre",
        [GridStringId.CustomFilterDialogCaption] = "Şu koşula uyan satırları göster:",
        [GridStringId.CustomFilterDialogRadioAnd] = "&Ve",
        [GridStringId.CustomFilterDialogRadioOr] = "V&eya",
        [GridStringId.CustomFilterDialogOkButton] = "&Tamam",
        [GridStringId.CustomFilterDialogClearFilter] = "Filtreyi &temizle",
        [GridStringId.CustomFilterDialog2FieldCheck] = "Alan",
        [GridStringId.CustomFilterDialogCancelButton] = "&İptal",
        [GridStringId.CustomFilterDialogEmptyValue] = "(Bir değer girin)",
        [GridStringId.CustomFilterDialogEmptyOperator] = "(Bir işleç seçin)",
        [GridStringId.CustomFilterDialogHint] = "Tek bir karakter yerine _ kullanın#Birden çok karakter yerine % kullanın",
        [GridStringId.FilterBuilderOkButton] = "&Tamam",
        [GridStringId.FilterBuilderCancelButton] = "&İptal",
        [GridStringId.FilterBuilderApplyButton] = "&Uygula",
        [GridStringId.FilterBuilderCaption] = "Filtre düzenleyicisi",

        // Alt bilgi (özet) menüsü
        [GridStringId.MenuFooterSum] = "Toplam",
        [GridStringId.MenuFooterMin] = "En küçük",
        [GridStringId.MenuFooterMax] = "En büyük",
        [GridStringId.MenuFooterCount] = "Sayı",
        [GridStringId.MenuFooterAverage] = "Ortalama",
        [GridStringId.MenuFooterNone] = "Yok",
        [GridStringId.MenuFooterSumFormat] = "TOPLAM={0:0.##}",
        [GridStringId.MenuFooterMinFormat] = "EN KÜÇÜK={0}",
        [GridStringId.MenuFooterMaxFormat] = "EN BÜYÜK={0}",
        [GridStringId.MenuFooterAverageFormat] = "ORT={0:0.##}",
        [GridStringId.MenuFooterCustomFormat] = "Özel={0}",
        [GridStringId.MenuFooterCountGroupFormat] = "Sayı={0}",
        [GridStringId.MenuFooterAddSummaryItem] = "Yeni özet ekle",
        [GridStringId.MenuFooterClearSummaryItems] = "Özetleri temizle",
        [GridStringId.MenuFooterShow] = "Alt bilgiyi göster",
        [GridStringId.MenuFooterHide] = "Alt bilgiyi gizle",
        [GridStringId.MenuFooterMode] = "Mod",
        [GridStringId.MenuFooterAllRows] = "Tüm satırlar",
        [GridStringId.MenuFooterSelection] = "Seçim",
        [GridStringId.MenuFooterMixed] = "Karışık",

        // Sütun başlığı menüsü
        [GridStringId.MenuColumnSortAscending] = "Artan sırala",
        [GridStringId.MenuColumnSortDescending] = "Azalan sırala",
        [GridStringId.MenuColumnClearSorting] = "Sıralamayı temizle",
        [GridStringId.MenuColumnClearAllSorting] = "Tüm sıralamaları temizle",
        [GridStringId.MenuColumnShowColumn] = "Bu sütunu göster",
        [GridStringId.MenuColumnRemoveColumn] = "Bu sütunu gizle",
        [GridStringId.MenuColumnGroup] = "Bu sütuna göre grupla",
        [GridStringId.MenuColumnUnGroup] = "Gruplamayı kaldır",
        [GridStringId.MenuColumnColumnCustomization] = "Sütun seçici",
        [GridStringId.MenuColumnBandCustomization] = "Sütun/bant seçici",
        [GridStringId.MenuColumnBestFit] = "En uygun genişlik",
        [GridStringId.MenuColumnBestFitAllColumns] = "En uygun genişlik (tüm sütunlar)",
        [GridStringId.MenuColumnFilter] = "Filtrelenebilir",
        [GridStringId.MenuColumnShowAutoFilter] = "Sütun filtresini göster",
        [GridStringId.MenuColumnClearFilter] = "Filtreyi temizle",
        [GridStringId.MenuColumnFilterEditor] = "Filtre düzenleyicisi...",
        [GridStringId.MenuColumnAutoFilterRowHide] = "Otomatik filtre satırını gizle",
        [GridStringId.MenuColumnAutoFilterRowShow] = "Otomatik filtre satırını göster",
        [GridStringId.MenuColumnFindFilterHide] = "Bul panelini gizle",
        [GridStringId.MenuColumnFindFilterShow] = "Bul panelini göster",
        [GridStringId.MenuColumnGroupBox] = "Gruplama kutusu",
        [GridStringId.MenuColumnResetGroupSummarySort] = "Özete göre sıralamayı temizle",
        [GridStringId.MenuColumnGroupSummarySortFormat] = "{1} - '{0}' - {2}",
        [GridStringId.MenuColumnSumSummaryTypeDescription] = "Toplam",
        [GridStringId.MenuColumnMinSummaryTypeDescription] = "En küçük",
        [GridStringId.MenuColumnMaxSummaryTypeDescription] = "En büyük",
        [GridStringId.MenuColumnCountSummaryTypeDescription] = "Sayı",
        [GridStringId.MenuColumnAverageSummaryTypeDescription] = "Ortalama",
        [GridStringId.MenuColumnCustomSummaryTypeDescription] = "Özel",
        [GridStringId.MenuColumnSortGroupBySummaryMenu] = "Özete göre sırala",
        [GridStringId.MenuColumnGroupIntervalMenu] = "Gruplama aralığı",
        [GridStringId.MenuColumnGroupIntervalNone] = "Yok",
        [GridStringId.MenuColumnGroupIntervalDay] = "Gün",
        [GridStringId.MenuColumnGroupIntervalMonth] = "Ay",
        [GridStringId.MenuColumnGroupIntervalYear] = "Yıl",
        [GridStringId.MenuColumnGroupIntervalSmart] = "Akıllı",
        [GridStringId.MenuColumnGroupSummaryEditor] = "Grup özeti düzenleyicisi...",
        [GridStringId.MenuColumnExpressionEditor] = "İfade düzenleyicisi...",
        [GridStringId.MenuColumnConditionalFormatting] = "Koşullu biçimlendirme",
        [GridStringId.MenuColumnConditionalFiltering] = "Koşullu biçim filtreleri",
        [GridStringId.MenuColumnFilterMode] = "Filtre modu",
        [GridStringId.MenuColumnFilterModeValue] = "Değer",
        [GridStringId.MenuColumnFilterModeDisplayText] = "Görünen metin",
        [GridStringId.MenuShowSplitItem] = "Böl",
        [GridStringId.MenuHideSplitItem] = "Bölmeyi kaldır",

        // Grup satırı ve gruplama paneli
        [GridStringId.MenuGroupRowExpand] = "Genişlet",
        [GridStringId.MenuGroupRowCollapse] = "Daralt",
        [GridStringId.MenuGroupPanelFullExpand] = "Tümünü genişlet",
        [GridStringId.MenuGroupPanelFullCollapse] = "Tümünü daralt",
        [GridStringId.MenuGroupPanelClearGrouping] = "Gruplamayı temizle",
        [GridStringId.MenuGroupPanelShow] = "Gruplama kutusunu göster",
        [GridStringId.MenuGroupPanelHide] = "Gruplama kutusunu gizle",
        [GridStringId.GridGroupPanelText] = "Gruplamak için bir sütun başlığını buraya sürükleyin",
        [GridStringId.GridNewRowText] = "Yeni satır eklemek için tıklayın",
        [GridStringId.GridOutlookIntervals] =
            "Daha eski;Geçen ay;Bu ay daha önce;Üç hafta önce;İki hafta önce;Geçen hafta;;;;;;;;Dün;Bugün;Yarın;" +
            ";;;;;;;Gelecek hafta;İki hafta sonra;Üç hafta sonra;Bu ay daha sonra;Gelecek ay;Gelecek aydan sonra;",

        // Bul paneli
        [GridStringId.FindControlFindButton] = "Bul",
        [GridStringId.FindControlClearButton] = "Temizle",
        [GridStringId.FindControlNextButton] = "Sonraki",
        [GridStringId.FindControlPrevButton] = "Önceki",
        [GridStringId.FindNullPrompt] = "Aranacak metni yazın...",
        [GridStringId.SearchLookUpMissingRows] =
            "Tüm satırları görmek için ENTER'a basın veya Bul'a tıklayın.\r\n" +
            "Satır aramak için bir metin yazıp ENTER'a basın veya Bul'a tıklayın.",
        [GridStringId.SearchLookUpAddNewButton] = "Yeni ekle",

        // Kart görünümleri
        [GridStringId.CardViewNewCard] = "Yeni kart",
        [GridStringId.CardViewQuickCustomizationButton] = "Özelleştir",
        [GridStringId.CardViewQuickCustomizationButtonVisibility] = "Görünürlük",
        [GridStringId.CardViewQuickCustomizationButtonFilter] = "Filtre",
        [GridStringId.CardViewQuickCustomizationButtonSort] = "Sırala",
        [GridStringId.CardViewCaptionFormat] = "Kayıt {0}",
        [GridStringId.LayoutViewCardCaptionFormat] = "Kayıt [{0} / {1}]",
        [GridStringId.LayoutModifiedWarning] = "Düzen değiştirildi.\r\nDeğişiklikleri kaydetmek ister misiniz?",

        // Grup özeti düzenleyicisi
        [GridStringId.GroupSummaryEditorFormCaption] = "Grup özeti düzenleyicisi",
        [GridStringId.GroupSummaryEditorFormOkButton] = "Tamam",
        [GridStringId.GroupSummaryEditorFormCancelButton] = "İptal",
        [GridStringId.GroupSummaryEditorFormItemsTabCaption] = "Öğeler",
        [GridStringId.GroupSummaryEditorFormOrderTabCaption] = "Sıra",
        [GridStringId.GroupSummaryEditorSummaryMin] = "En küçük",
        [GridStringId.GroupSummaryEditorSummaryMax] = "En büyük",
        [GridStringId.GroupSummaryEditorSummaryAverage] = "Ortalama",
        [GridStringId.GroupSummaryEditorSummarySum] = "Toplam",
        [GridStringId.GroupSummaryEditorSummaryCount] = "Sayı",

        // Satır içi düzenleme formu
        [GridStringId.EditFormUpdateButton] = "Güncelle",
        [GridStringId.EditFormCancelButton] = "İptal",
        [GridStringId.EditFormCancelMessage] = "Düzenlemeyi iptal etmek ister misiniz?",
        [GridStringId.EditFormSaveMessage] = "Veriler değişti. Değişiklikleri kaydetmek ister misiniz?",
    };

    public override string Language => "Türkçe";

    public override string GetLocalizedString(GridStringId id) =>
        Metinler.TryGetValue(id, out string? metin) ? metin : base.GetLocalizedString(id);
}
