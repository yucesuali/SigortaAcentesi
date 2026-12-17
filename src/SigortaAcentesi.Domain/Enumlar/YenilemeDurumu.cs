using System.ComponentModel.DataAnnotations;

namespace SigortaAcentesi.Domain.Enumlar;

/// <summary>
/// Poliçenin ekranlarda, belgede ve aramada gösterilen tek durumu. Kayıtta tutulmaz;
/// Police.YenilemeDurumu her okunduğunda hesaplar.
/// </summary>
public enum YenilemeDurumu
{
    /// <summary>Bitişe 30 günden fazla var.</summary>
    [Display(Name = "Aktif")]
    Aktif,

    /// <summary>Bitişe 30 gün veya daha az kaldı.</summary>
    [Display(Name = "Yaklaşıyor")]
    Yaklasiyor,

    /// <summary>Bitiş tarihi geçti ve poliçe yenilenmedi.</summary>
    [Display(Name = "Süresi Doldu")]
    SuresiDoldu,

    /// <summary>Yerine yeni dönem poliçesi düzenlendi; artık takip edilmez.</summary>
    [Display(Name = "Yenilendi")]
    Yenilendi,

    /// <summary>Poliçe iptal edildi.</summary>
    [Display(Name = "İptal")]
    Iptal
}
