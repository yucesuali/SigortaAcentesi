namespace SigortaAcentesi.UI.Sayfalar;

/// <summary>
/// Yenileme takviminde bir poliçenin bitiş gününü gösteren tüm gün süren randevu.
/// SchedulerDataStorage bu sınıfın listesine bağlanır; alanlar Mappings ile eşlenir.
/// Randevunun kimliği poliçenin Id'sidir, böylece çift tıklanan randevudan poliçe bulunur.
/// </summary>
public class TakvimRandevusu
{
    public required int PoliceId { get; init; }

    public required DateTime Baslangic { get; init; }

    public DateTime Bitis => Baslangic.AddDays(1);

    public bool TumGun => true;

    public required string Konu { get; init; }

    public required string Aciklama { get; init; }

    /// <summary>Randevu rengini belirleyen etiket (bkz. TakvimEtiketi).</summary>
    public required int EtiketId { get; init; }
}
