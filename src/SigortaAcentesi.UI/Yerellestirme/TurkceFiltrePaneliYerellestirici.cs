using DevExpress.XtraEditors;

namespace SigortaAcentesi.UI.Yerellestirme;

/// <summary>
/// Grid'in altındaki filtre panelinde, uygulanan filtre okunur cümle olarak yazılırken kullanılan
/// bağlaçların Türkçe karşılıkları.
/// </summary>
public sealed class TurkceFiltrePaneliYerellestirici : FilterPanelLocalizer
{
    private static readonly Dictionary<FilterPanelLocalizerStringId, string> Metinler = new()
    {
        [FilterPanelLocalizerStringId.FromSeparator] = "başlangıç",
        [FilterPanelLocalizerStringId.ToSeparator] = "bitiş",
        [FilterPanelLocalizerStringId.AndSeparator] = "ve",
        [FilterPanelLocalizerStringId.EmptyFilterText] = "Filtre uygulanmadı",
    };

    public override string Language => "Türkçe";

    public override string GetLocalizedString(FilterPanelLocalizerStringId id) =>
        Metinler.TryGetValue(id, out string? metin) ? metin : base.GetLocalizedString(id);
}
