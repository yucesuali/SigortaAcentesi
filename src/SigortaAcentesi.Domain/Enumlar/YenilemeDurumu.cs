using System.ComponentModel.DataAnnotations;

namespace SigortaAcentesi.Domain.Enumlar;

/// <summary>Poliçenin bitiş tarihine göre hesaplanan yenileme durumu.</summary>
public enum YenilemeDurumu
{
    /// <summary>Bitişe 30 günden fazla var.</summary>
    [Display(Name = "Aktif")]
    Aktif,

    /// <summary>Bitişe 30 gün veya daha az kaldı.</summary>
    [Display(Name = "Yaklaşıyor")]
    Yaklasiyor,

    /// <summary>Bitiş tarihi geçti.</summary>
    [Display(Name = "Süresi Doldu")]
    SuresiDoldu
}
