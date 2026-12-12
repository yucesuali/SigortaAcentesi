using System.ComponentModel.DataAnnotations;

namespace SigortaAcentesi.Domain.Enumlar;

/// <summary>Poliçenin kayıt durumu (yenileme durumundan bağımsızdır).</summary>
public enum PoliceDurumu
{
    [Display(Name = "Aktif")]
    Aktif,

    [Display(Name = "İptal")]
    Iptal
}
