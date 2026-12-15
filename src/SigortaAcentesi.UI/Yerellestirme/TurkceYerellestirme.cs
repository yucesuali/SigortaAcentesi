using DevExpress.Utils.Filtering.Internal;
using DevExpress.XtraBars.Localization;
using DevExpress.XtraCharts.Localization;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraLayout.Localization;
using DevExpress.XtraPrinting.Localization;
using DevExpress.XtraScheduler.Localization;

namespace SigortaAcentesi.UI.Yerellestirme;

/// <summary>
/// DevExpress bileşenlerinin yerleşik metinlerini Türkçeye çevirir. Her bileşen ailesinin kendi
/// Localizer sınıfı vardır; uygulama açılırken, hiçbir form oluşturulmadan önce bir kez çağrılır.
/// </summary>
public static class TurkceYerellestirme
{
    public static void Etkinlestir()
    {
        Localizer.Active = new TurkceEditorYerellestirici();
        GridLocalizer.Active = new TurkceGridYerellestirici();
        FilterUIElementLocalizer.Active = new TurkceFiltreYerellestirici();
        FilteringLocalizer.Active = new TurkceFiltreDegerleriYerellestirici();
        FilterPanelLocalizer.Active = new TurkceFiltrePaneliYerellestirici();
        BarLocalizer.Active = new TurkceMenuYerellestirici();
        PreviewLocalizer.Active = new TurkceOnizlemeYerellestirici();
        SchedulerLocalizer.Active = new TurkceTakvimYerellestirici();
        ChartLocalizer.Active = new TurkceGrafikYerellestirici();
        LayoutLocalizer.Active = new TurkceDuzenYerellestirici();

        // Metinlerini Localizer yerine gömülü kaynaklardan alan önizleme pencereleri için.
        Application.AddMessageFilter(new DiyalogCevirici());
    }
}
