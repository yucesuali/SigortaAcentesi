using System.ComponentModel.DataAnnotations;

namespace SigortaAcentesi.Domain.Enumlar;

/// <summary>Trafik sigortasında taban primi belirleyen araç tipi.</summary>
public enum AracTipi
{
    [Display(Name = "Otomobil")]
    Otomobil,

    [Display(Name = "Motosiklet")]
    Motosiklet,

    [Display(Name = "Kamyonet")]
    Kamyonet,

    [Display(Name = "Minibüs")]
    Minibus,

    [Display(Name = "Kamyon")]
    Kamyon,

    [Display(Name = "Otobüs")]
    Otobus
}
