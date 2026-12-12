using System.ComponentModel.DataAnnotations;

namespace SigortaAcentesi.Domain.Enumlar;

/// <summary>Sağlık poliçesinin teminat kapsamı.</summary>
public enum KapsamTuru
{
    [Display(Name = "Yatarak")]
    Yatarak,

    [Display(Name = "Ayakta ve Yatarak")]
    AyaktaVeYatarak,

    [Display(Name = "Tamamlayıcı")]
    Tamamlayici
}
