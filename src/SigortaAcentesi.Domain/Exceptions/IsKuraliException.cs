namespace SigortaAcentesi.Domain.Exceptions;

/// <summary>
/// Veri tek başına geçerli olsa da bir iş kuralı ihlal edildiğinde fırlatılır
/// (örnek: poliçesi olan müşteriyi silmek).
/// </summary>
public class IsKuraliException : SigortaAcentesiException
{
    public IsKuraliException(string mesaj)
        : base(mesaj)
    {
    }
}
