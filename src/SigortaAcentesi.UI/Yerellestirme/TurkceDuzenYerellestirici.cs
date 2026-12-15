using DevExpress.XtraLayout.Localization;

namespace SigortaAcentesi.UI.Yerellestirme;

/// <summary>
/// Formlardaki LayoutControl'ün Türkçe metinleri: sağ tık "Düzeni özelleştir" menüsü ve
/// özelleştirme penceresi.
/// </summary>
public sealed class TurkceDuzenYerellestirici : LayoutLocalizer
{
    private static readonly Dictionary<LayoutStringId, string> Metinler = new()
    {
        [LayoutStringId.CustomizationFormTitle] = "Özelleştirme",
        [LayoutStringId.DefaultItemText] = "Öğe",
        [LayoutStringId.DefaultEmptyText] = "yok",
        [LayoutStringId.HiddenItemsPageTitle] = "Gizli öğeler",
        [LayoutStringId.HiddenItemsNodeText] = "Gizli öğeler",
        [LayoutStringId.TreeViewPageTitle] = "Düzen ağacı",
        [LayoutStringId.TreeViewRootNodeName] = "Kök",
        [LayoutStringId.RenameSelected] = "Yeniden adlandır",
        [LayoutStringId.RenameMenuText] = "Yeniden adlandır",
        [LayoutStringId.HideItemMenutext] = "Öğeyi gizle",
        [LayoutStringId.LockItemSizeMenuText] = "Öğe boyutunu kilitle",
        [LayoutStringId.UnLockItemSizeMenuText] = "Öğe boyutunun kilidini aç",
        [LayoutStringId.GroupItemsMenuText] = "Grupla",
        [LayoutStringId.UnGroupItemsMenuText] = "Gruplamayı kaldır",
        [LayoutStringId.CreateTabbedGroupMenuText] = "Sekmeli grup oluştur",
        [LayoutStringId.AddTabMenuText] = "Sekme ekle",
        [LayoutStringId.UnGroupTabbedGroupMenuText] = "Sekmeli grubu dağıt",
        [LayoutStringId.ShowCustomizationFormMenuText] = "Düzeni özelleştir",
        [LayoutStringId.HideCustomizationFormMenuText] = "Özelleştirme penceresini gizle",
        [LayoutStringId.EmptySpaceItemDefaultText] = "Boş alan",
        [LayoutStringId.SplitterItemDefaultText] = "Ayırıcı",
        [LayoutStringId.SimpleLabelItemDefaultText] = "Etiket",
        [LayoutStringId.SimpleSeparatorItemDefaultText] = "Ayraç",
        [LayoutStringId.ControlGroupDefaultText] = "Grup",
        [LayoutStringId.EmptyRootGroupText] = "Denetimleri buraya bırakın",
        [LayoutStringId.EmptyTabbedGroupText] = "Grupları sekmeli grup alanına sürükleyin",
        [LayoutStringId.ResetLayoutMenuText] = "Düzeni sıfırla",
        [LayoutStringId.CreateTemplate] = "Şablon oluştur",
        [LayoutStringId.TextPositionMenuText] = "Metin konumu",
        [LayoutStringId.TextPositionLeftMenuText] = "Sol",
        [LayoutStringId.TextPositionRightMenuText] = "Sağ",
        [LayoutStringId.TextPositionTopMenuText] = "Üst",
        [LayoutStringId.TextPositionBottomMenuText] = "Alt",
        [LayoutStringId.ShowTextMenuItem] = "Metni göster",
        [LayoutStringId.HideTextMenuItem] = "Metni gizle",
        [LayoutStringId.ShowSpaceMenuItem] = "Metin alanını göster",
        [LayoutStringId.HideSpaceMenuItem] = "Metin alanını daralt",
        [LayoutStringId.LockSizeMenuItem] = "Boyutu kilitle",
        [LayoutStringId.LockWidthMenuItem] = "Genişliği kilitle",
        [LayoutStringId.LockHeightMenuItem] = "Yüksekliği kilitle",
        [LayoutStringId.LockMenuGroup] = "Boyut kısıtlamaları",
        [LayoutStringId.ResetConstraintsToDefaultsMenuItem] = "Varsayılana dön",
        [LayoutStringId.FreeSizingMenuItem] = "Serbest boyut",
        [LayoutStringId.CreateEmptySpaceItem] = "Boş alan ekle",
        [LayoutStringId.UndoHintCaption] = "Geri al (Ctrl+Z)",
        [LayoutStringId.RedoHintCaption] = "Yinele (Ctrl+Y)",
        [LayoutStringId.LoadHintCaption] = "Yükle (Ctrl+O)",
        [LayoutStringId.SaveHintCaption] = "Kaydet (Ctrl+S)",
        [LayoutStringId.UndoButtonHintText] = "Son işlemi geri al",
        [LayoutStringId.RedoButtonHintText] = "Son işlemi yinele",
        [LayoutStringId.SaveButtonHintText] = "Düzeni XML dosyasına kaydet",
        [LayoutStringId.LoadButtonHintText] = "Düzeni XML dosyasından yükle",
        [LayoutStringId.LayoutResetConfirmationText] =
            "Düzende yaptığınız özelleştirmeler sıfırlanacak. Devam etmek istiyor musunuz?",
        [LayoutStringId.LayoutResetConfirmationDialogCaption] = "Düzeni sıfırlama onayı",
        [LayoutStringId.BestFitMenuText] = "En uygun boyut",
        [LayoutStringId.ConvertToTableLayoutText] = "Tablo düzenine dönüştür",
        [LayoutStringId.ConvertToRegularLayoutText] = "Normal düzene dönüştür",
        [LayoutStringId.ConvertToText] = "Dönüştür",
        [LayoutStringId.FlowLayoutText] = "Akış düzeni",
        [LayoutStringId.RegularLayoutText] = "Normal düzen",
        [LayoutStringId.TableLayoutText] = "Tablo düzeni",
        [LayoutStringId.DeleteTemplateText] = "Sil",
        [LayoutStringId.EditRows] = "Satırları düzenle",
        [LayoutStringId.EditColumns] = "Sütunları düzenle",
        [LayoutStringId.AddItem] = "Öğe ekle",
        [LayoutStringId.GroupStyleMenuText] = "Grup stili",
        [LayoutStringId.GroupStyleInherited] = "Devralınan",
        [LayoutStringId.GroupStyleCard] = "Kart",
        [LayoutStringId.GroupStyleLight] = "Sade",
        [LayoutStringId.GroupStyleTitle] = "Başlık",
    };

    public override string Language => "Türkçe";

    public override string GetLocalizedString(LayoutStringId id) =>
        Metinler.TryGetValue(id, out string? metin) ? metin : base.GetLocalizedString(id);
}
