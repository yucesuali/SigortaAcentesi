using DevExpress.Images;
using DevExpress.Utils.Svg;

namespace SigortaAcentesi.UI;

/// <summary>
/// DevExpress simge galerisindeki SVG simgelerin yolları. SVG simgeler seçili temanın
/// paletine göre otomatik renklenir.
/// </summary>
public static class Simgeler
{
    public const string Uygulama = "svgimages/icon%20builder/weather_umbrella.svg";

    public const string Ozet = "svgimages/business%20objects/bo_dashboard.svg";
    public const string Policeler = "svgimages/business%20objects/bo_contract.svg";
    public const string Takvim = "svgimages/scheduling/calendar.svg";
    public const string Musteriler = "svgimages/business%20objects/bo_customer.svg";
    public const string Temsilciler = "svgimages/business%20objects/bo_employee.svg";
    public const string Hasarlar = "svgimages/icon%20builder/security_warning.svg";

    public const string Yeni = "svgimages/icon%20builder/actions_add.svg";
    public const string Duzenle = "svgimages/icon%20builder/actions_edit.svg";
    public const string Sil = "svgimages/icon%20builder/actions_delete.svg";
    public const string Yenile = "svgimages/icon%20builder/actions_refresh.svg";
    public const string Excel = "svgimages/export/exporttoxlsx.svg";
    public const string Yakinda = "svgimages/icon%20builder/actions_clock.svg";

    public static SvgImage Getir(string yol) => ImageResourceCache.Default.GetSvgImage(yol);
}
