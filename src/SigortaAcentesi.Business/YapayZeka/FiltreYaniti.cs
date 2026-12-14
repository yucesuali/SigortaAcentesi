namespace SigortaAcentesi.Business.YapayZeka;

/// <summary>
/// Yapay zekanın poliçe aramasında döndürdüğü JSON'un ham hali. Değerler henüz doğrulanmamıştır;
/// GeminiYapayZekaServisi bunları PoliceFiltresi'ne çevirirken geçersiz olanları atar.
/// </summary>
internal class FiltreYaniti
{
    public List<string>? Turler { get; set; }

    public string? YenilemeDurumu { get; set; }

    public decimal? GunIcindeBitenler { get; set; }

    public bool? SuresiDolanlarDahil { get; set; }

    public decimal? EnAzPrim { get; set; }

    public decimal? EnCokPrim { get; set; }

    public string? Il { get; set; }

    public string? MusteriAdi { get; set; }
}
