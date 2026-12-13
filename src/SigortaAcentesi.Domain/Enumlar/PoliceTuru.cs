using System.ComponentModel.DataAnnotations;

namespace SigortaAcentesi.Domain.Enumlar;

/// <summary>Poliçe türleri. Her değer Police'in bir alt sınıfına karşılık gelir (bkz. PoliceFabrikasi).</summary>
public enum PoliceTuru
{
    [Display(Name = "Kasko")]
    Kasko,

    [Display(Name = "Trafik")]
    Trafik,

    [Display(Name = "Konut")]
    Konut,

    [Display(Name = "Sağlık")]
    Saglik
}
