using DevExpress.Images;
using DevExpress.Utils.Svg;
using SigortaAcentesi.Domain.Enumlar;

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
    public const string Detay = "svgimages/business%20objects/bo_mydetails.svg";
    public const string KartGorunumu = "svgimages/layout/flowlayout.svg";
    public const string ListeGorunumu = "svgimages/icon%20builder/actions_list.svg";

    public const string Kasko = "svgimages/icon%20builder/travel_car.svg";
    public const string Trafik = "svgimages/icon%20builder/travel_handwheel.svg";
    public const string Konut = "svgimages/icon%20builder/actions_home.svg";
    public const string Saglik = "svgimages/icon%20builder/shopping_favorites.svg";

    public const string Geri = "svgimages/icon%20builder/actions_arrow2left.svg";
    public const string Ileri = "svgimages/icon%20builder/actions_arrow2right.svg";
    public const string Kaydet = "svgimages/icon%20builder/actions_check.svg";
    public const string Iptal = "svgimages/icon%20builder/actions_remove.svg";
    public const string Hesapla = "svgimages/icon%20builder/business_calculator.svg";

    public const string Taksitler = "svgimages/icon%20builder/business_money.svg";
    public const string OdendiIsaretle = "svgimages/outlook%20inspired/paymentpaid.svg";
    public const string OdemeyiGeriAl = "svgimages/outlook%20inspired/paymentunpaid.svg";
    public const string Taksitlendir = "svgimages/outlook%20inspired/payment.svg";
    public const string PoliceYenile = "svgimages/icon%20builder/actions_reload.svg";

    public const string YapayZeka = "svgimages/miscellaneous/ai.svg";
    public const string Sor = "svgimages/icon%20builder/actions_send.svg";
    public const string OlcutKaldir = "svgimages/outlook%20inspired/close.svg";
    public const string HatirlatmaMesaji = "svgimages/outlook%20inspired/glyph_message.svg";
    public const string Sms = "svgimages/outlook%20inspired/glyph_message.svg";
    public const string Eposta = "svgimages/outlook%20inspired/glyph_mail.svg";
    public const string Kopyala = "svgimages/icon%20builder/actions_copy.svg";
    public const string BelgeYazdir = "svgimages/icon%20builder/actions_print.svg";

    // Poliçe satırı durum ikonları (yeşil / sarı / kırmızı / gri; renkler temanın paletinden gelir).
    public const string DurumAktif = "svgimages/xaf/state_validation_valid.svg";
    public const string DurumYaklasiyor = "svgimages/xaf/state_validation_warning.svg";
    public const string DurumSuresiDoldu = "svgimages/xaf/state_validation_invalid.svg";
    public const string DurumYenilendi = "svgimages/scheduling/recurrence.svg";
    public const string DurumIptal = "svgimages/xaf/state_validation_skipped.svg";

    public static SvgImage Getir(string yol) => ImageResourceCache.Default.GetSvgImage(yol);

    /// <summary>Poliçe türünün simgesi.</summary>
    public static string Tur(PoliceTuru tur) => tur switch
    {
        PoliceTuru.Kasko => Kasko,
        PoliceTuru.Trafik => Trafik,
        PoliceTuru.Konut => Konut,
        PoliceTuru.Saglik => Saglik,
        _ => Policeler
    };
}
