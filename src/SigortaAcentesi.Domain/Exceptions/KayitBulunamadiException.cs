namespace SigortaAcentesi.Domain.Exceptions;

/// <summary>
/// Id ile aranan kayıt veritabanında bulunamadığında fırlatılır.
/// </summary>
public class KayitBulunamadiException : SigortaAcentesiException
{
    public KayitBulunamadiException(string kayitTuru, int id)
        : base($"{kayitTuru} kaydı bulunamadı (Id: {id}). Kayıt silinmiş olabilir.")
    {
        KayitTuru = kayitTuru;
        Id = id;
    }

    public string KayitTuru { get; }

    public int Id { get; }
}
