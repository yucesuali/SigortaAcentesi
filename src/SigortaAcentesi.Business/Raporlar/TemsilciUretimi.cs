namespace SigortaAcentesi.Business.Raporlar;

/// <summary>Bir temsilcinin üretim özeti: iptal edilmemiş poliçe sayısı ve verilen yıl içinde başlayan poliçelerin toplam primi.</summary>
/// <param name="PoliceSayisi">İptal edilmemiş poliçe sayısı (tüm yıllar).</param>
/// <param name="YilPrimi">Başlangıç tarihi verilen yıl içinde olan, iptal edilmemiş poliçelerin prim toplamı.</param>
public record TemsilciUretimi(int PoliceSayisi, decimal YilPrimi)
{
    public static TemsilciUretimi Bos { get; } = new(0, 0m);
}
