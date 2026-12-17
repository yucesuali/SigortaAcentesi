using System.ComponentModel.DataAnnotations;

namespace SigortaAcentesi.Domain.Enumlar;

/// <summary>Poliçenin veritabanında saklanan kayıt durumu. Ekranda gösterilen durum Police.YenilemeDurumu'dur.</summary>
public enum PoliceDurumu
{
    [Display(Name = "Aktif")]
    Aktif,

    [Display(Name = "İptal")]
    Iptal
}
