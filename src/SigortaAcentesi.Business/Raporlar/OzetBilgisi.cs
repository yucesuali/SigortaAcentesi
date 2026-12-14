using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Business.Raporlar;

/// <summary>Özet sayfasındaki tüm sayılar. OzetServisi tek bir poliçe sorgusundan hesaplar.</summary>
public class OzetBilgisi
{
    /// <summary>İptal edilmemiş ve süresi dolmamış poliçe sayısı.</summary>
    public required int AktifPolice { get; init; }

    /// <summary>Bitişine 0-30 gün kalmış, henüz yenilenmemiş poliçe sayısı.</summary>
    public required int YenilenecekPolice { get; init; }

    /// <summary>Durumu "İnceleniyor" olan hasar dosyası sayısı ve talep edilen toplam tutar.</summary>
    public required int AcikHasar { get; init; }

    public required decimal AcikHasarTutari { get; init; }

    /// <summary>Vadesi geçmiş, ödenmemiş taksit sayısı ve toplam tutarı.</summary>
    public required int GecikmisTaksit { get; init; }

    public required decimal GecikmisTutar { get; init; }

    /// <summary>Son 12 ayda süresi dolan poliçelerden yenilenenlerin sayısı.</summary>
    public required int YenilenenPolice { get; init; }

    /// <summary>Son 12 ayda süresi dolan (iptal edilmemiş) poliçe sayısı.</summary>
    public required int SuresiDolanPolice { get; init; }

    /// <summary>Yenilenen / süresi dolan, yüzde olarak; süresi dolan yoksa null.</summary>
    public double? YenilemeOrani => SuresiDolanPolice == 0 ? null : 100.0 * YenilenenPolice / SuresiDolanPolice;

    /// <summary>Vadesi gelmiş taksitlerden tahsil edilen tutar.</summary>
    public required decimal TahsilEdilenTutar { get; init; }

    /// <summary>Vadesi gelmiş taksitlerin toplam tutarı.</summary>
    public required decimal VadesiGelenTutar { get; init; }

    /// <summary>Tahsil edilen / vadesi gelen, yüzde olarak; vadesi gelen taksit yoksa null.</summary>
    public double? TahsilatOrani => VadesiGelenTutar == 0 ? null : (double)(100m * TahsilEdilenTutar / VadesiGelenTutar);

    /// <summary>Son 12 ayın her biri için o ay başlayan poliçelerin primi (eskiden yeniye).</summary>
    public required IReadOnlyList<AylikPrim> AylikPrimUretimi { get; init; }

    /// <summary>Türe göre yürürlükteki (iptal edilmemiş, süresi dolmamış) poliçe sayısı; her tür listede bulunur.</summary>
    public required IReadOnlyDictionary<PoliceTuru, int> TureGoreDagilim { get; init; }

    /// <summary>Bitişi en yakın, henüz yenilenmemiş 5 poliçe.</summary>
    public required IReadOnlyList<Police> EnYakinYenilemeler { get; init; }
}
