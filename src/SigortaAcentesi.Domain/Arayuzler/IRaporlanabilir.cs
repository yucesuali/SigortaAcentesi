namespace SigortaAcentesi.Domain.Arayuzler;

/// <summary>
/// Kendini tek satırlık rapor metni olarak ifade edebilen nesneler.
/// Her sınıf satırı kendi bilgileriyle oluşturur (çok biçimlilik).
/// </summary>
public interface IRaporlanabilir
{
    string RaporSatiri();
}
