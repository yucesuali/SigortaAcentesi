using System.ComponentModel.DataAnnotations;

namespace SigortaAcentesi.Domain.Filtreler;

/// <summary>PoliceFiltresi'nin tek tek kaldırılabilen ölçütleri (arayüzde her biri bir etiket olur).</summary>
public enum FiltreOlcutu
{
    [Display(Name = "Tür")]
    Tur,

    [Display(Name = "Yenileme durumu")]
    YenilemeDurumu,

    [Display(Name = "Bitişe kalan gün")]
    GunIcindeBitenler,

    [Display(Name = "En az prim")]
    EnAzPrim,

    [Display(Name = "En çok prim")]
    EnCokPrim,

    [Display(Name = "İl")]
    Il,

    [Display(Name = "Müşteri")]
    MusteriAdi
}
