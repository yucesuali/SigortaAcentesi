namespace SigortaAcentesi.Business.Raporlar;

/// <summary>Bir ayda başlayan (iptal edilmemiş) poliçelerin prim toplamı ve sayısı.</summary>
/// <param name="Ay">Ayın ilk günü.</param>
/// <param name="Prim">O ay başlayan poliçelerin prim toplamı.</param>
/// <param name="PoliceSayisi">O ay başlayan poliçe sayısı.</param>
public record AylikPrim(DateTime Ay, decimal Prim, int PoliceSayisi);
