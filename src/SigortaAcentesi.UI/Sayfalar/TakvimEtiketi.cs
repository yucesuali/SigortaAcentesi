using System.ComponentModel.DataAnnotations;

namespace SigortaAcentesi.UI.Sayfalar;

/// <summary>
/// Yenileme takvimindeki randevu renkleri. Süresi dolmamış poliçeler türüne göre renklenir;
/// süresi dolmuş (ve yenilenmemiş) poliçe hangi türde olursa olsun kırmızıdır, yenilenmiş olan gridir.
/// </summary>
public enum TakvimEtiketi
{
    [Display(Name = "Kasko")]
    Kasko,

    [Display(Name = "Trafik")]
    Trafik,

    [Display(Name = "Konut")]
    Konut,

    [Display(Name = "Sağlık")]
    Saglik,

    [Display(Name = "Süresi doldu")]
    SuresiDoldu,

    [Display(Name = "Yenilendi")]
    Yenilendi
}
