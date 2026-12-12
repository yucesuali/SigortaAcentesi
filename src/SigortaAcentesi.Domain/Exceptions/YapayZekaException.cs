namespace SigortaAcentesi.Domain.Exceptions;

/// <summary>
/// Yapay zeka servisine ulaşılamadığında veya yanıt kullanılamadığında fırlatılır
/// (anahtar eksik, kota dolu, ağ hatası, zaman aşımı, bozuk yanıt).
/// </summary>
public class YapayZekaException : SigortaAcentesiException
{
    public YapayZekaException(string mesaj, Exception? icHata = null)
        : base(mesaj, icHata)
    {
    }
}
