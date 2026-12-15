using DevExpress.Utils.Filtering.Internal;

namespace SigortaAcentesi.UI.Yerellestirme;

/// <summary>
/// Excel tarzı filtre penceresindeki değer listesinin Türkçe metinleri: "(Tümü)", "(Boş olanlar)",
/// seçim menüsü ve filtre sıfırlama komutları.
/// </summary>
public sealed class TurkceFiltreDegerleriYerellestirici : FilteringLocalizer
{
    private static readonly Dictionary<FilteringLocalizerStringId, string> Metinler = new()
    {
        [FilteringLocalizerStringId.FromName] = "Başlangıç",
        [FilteringLocalizerStringId.ToName] = "Bitiş",
        [FilteringLocalizerStringId.TrueName] = "Evet",
        [FilteringLocalizerStringId.FalseName] = "Hayır",
        [FilteringLocalizerStringId.DefaultName] = "Varsayılan",
        [FilteringLocalizerStringId.SelectAllName] = "(Tümü)",
        [FilteringLocalizerStringId.NullName] = "(Değer yok)",
        [FilteringLocalizerStringId.EmptyName] = "(Boş)",
        [FilteringLocalizerStringId.BlanksName] = "(Boş olanlar)",
        [FilteringLocalizerStringId.NonBlanksName] = "(Dolu olanlar)",
        [FilteringLocalizerStringId.MenuSelectAllName] = "Tümünü seç",
        [FilteringLocalizerStringId.MenuClearSelectionName] = "Seçimi temizle",
        [FilteringLocalizerStringId.MenuInvertSelectionName] = "Seçimi tersine çevir",
        [FilteringLocalizerStringId.MenuResetFilter] = "Filtreyi sıfırla",
        [FilteringLocalizerStringId.MenuResetAllFilters] = "Tüm filtreleri sıfırla",
    };

    public override string Language => "Türkçe";

    public override string GetLocalizedString(FilteringLocalizerStringId id) =>
        Metinler.TryGetValue(id, out string? metin) ? metin : base.GetLocalizedString(id);
}
