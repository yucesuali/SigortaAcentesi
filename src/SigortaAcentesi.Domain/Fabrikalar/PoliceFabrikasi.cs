using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Domain.Fabrikalar;

/// <summary>
/// Factory deseni: poliçe türünden doğru alt sınıfın nesnesini üretir. Çağıran kod
/// KaskoPolice, TrafikPolice ... sınıflarını tanımak zorunda kalmaz; yeni bir tür eklemek için
/// sözlüğe tek satır eklemek yeterlidir.
/// </summary>
public static class PoliceFabrikasi
{
    private static readonly Dictionary<PoliceTuru, Func<Police>> Ureticiler = new()
    {
        [PoliceTuru.Kasko] = () => new KaskoPolice(),
        [PoliceTuru.Trafik] = () => new TrafikPolice(),
        [PoliceTuru.Konut] = () => new KonutPolice(),
        [PoliceTuru.Saglik] = () => new SaglikPolice()
    };

    /// <summary>Fabrikanın üretebildiği türler.</summary>
    public static IEnumerable<PoliceTuru> Turler => Ureticiler.Keys;

    public static Police Olustur(PoliceTuru tur) =>
        Ureticiler.TryGetValue(tur, out Func<Police>? uretici)
            ? uretici()
            : throw new GecersizVeriException(nameof(Police.PoliceTuru), $"Tanımsız poliçe türü: {tur}");
}
