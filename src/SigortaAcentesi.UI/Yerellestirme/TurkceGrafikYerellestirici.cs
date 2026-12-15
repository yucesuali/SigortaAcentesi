using DevExpress.XtraCharts.Localization;

namespace SigortaAcentesi.UI.Yerellestirme;

/// <summary>
/// Özet sayfasındaki ChartControl'lerin Türkçe metinleri: boş grafik ve küçük grafik uyarıları,
/// varsayılan başlıklar, ipucu kalıpları ve "Diğer" dilimi.
/// </summary>
public sealed class TurkceGrafikYerellestirici : ChartLocalizer
{
    private static readonly Dictionary<ChartStringId, string> Metinler = new()
    {
        [ChartStringId.MsgEmptyChart] = "Grafikte gösterilecek veri yok.",
        [ChartStringId.DefaultSmallChartText] = "Grafiği görmek için\r\npencereyi büyütün.",
        [ChartStringId.LegendEmptyText] = "Boş açıklama",
        [ChartStringId.OthersArgument] = "Diğer",
        [ChartStringId.SeriesPrefix] = "Seri ",
        [ChartStringId.LegendPrefix] = "Açıklama ",
        [ChartStringId.ArgumentMember] = "Bağımsız değişken",
        [ChartStringId.ValueMember] = "Değer",
        [ChartStringId.DefaultChartTitle] = "Grafik başlığı",
        [ChartStringId.DefaultPaneTitle] = "Bölme başlığı",
        [ChartStringId.LegendDefaultTitle] = "Açıklama başlığı",
        [ChartStringId.DefaultLegend] = "Varsayılan açıklama",
        [ChartStringId.DefaultPaneName] = "Varsayılan bölme",
        [ChartStringId.DefaultMinValue] = "En küçük",
        [ChartStringId.DefaultMaxValue] = "En büyük",
        [ChartStringId.ArgumentPatternDescription] = "Bağımsız değişken",
        [ChartStringId.ValuePatternDescription] = "Değer",
        [ChartStringId.SeriesNamePatternDescription] = "Seri adı",
        [ChartStringId.PointHintPatternDescription] = "İpucu",
        [ChartStringId.TotalValuePatternDescription] = "Toplam değer",
        [ChartStringId.TotalSeriesLabelHeader] = "Toplam",
    };

    public override string Language => "Türkçe";

    public override string GetLocalizedString(ChartStringId id) =>
        Metinler.TryGetValue(id, out string? metin) ? metin : base.GetLocalizedString(id);
}
