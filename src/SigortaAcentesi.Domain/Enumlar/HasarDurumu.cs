using System.ComponentModel.DataAnnotations;

namespace SigortaAcentesi.Domain.Enumlar;

/// <summary>Hasar dosyasının değerlendirme durumu.</summary>
public enum HasarDurumu
{
    [Display(Name = "İnceleniyor")]
    Inceleniyor,

    [Display(Name = "Onaylandı")]
    Onaylandi,

    [Display(Name = "Reddedildi")]
    Reddedildi
}
