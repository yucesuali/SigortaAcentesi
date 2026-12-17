using System.ComponentModel.DataAnnotations;

namespace SigortaAcentesi.UI.Sayfalar;

/// <summary>
/// Poliçe listesindeki bir satırın görünüm durumu: kayıt durumu (İptal), yenilemesinin yapılmış
/// olması (Yenilendi) ve yenileme durumunun birleşimi. Satır rengi ve satırın solundaki durum ikonu bu değere göre seçilir.
/// </summary>
public enum PoliceSatirDurumu
{
    [Display(Name = "Aktif")]
    Aktif,

    [Display(Name = "30 gün içinde bitiyor")]
    Yaklasiyor,

    [Display(Name = "Süresi doldu")]
    SuresiDoldu,

    [Display(Name = "Yenilendi")]
    Yenilendi,

    [Display(Name = "İptal edildi")]
    Iptal
}
