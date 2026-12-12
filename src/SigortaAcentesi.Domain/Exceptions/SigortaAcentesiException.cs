namespace SigortaAcentesi.Domain.Exceptions;

/// <summary>
/// Uygulamaya özgü tüm hataların soyut temel sınıfı.
/// Arayüz bu türü yakalayıp mesajı kullanıcıya Türkçe olarak gösterir.
/// </summary>
public abstract class SigortaAcentesiException : Exception
{
    protected SigortaAcentesiException(string mesaj)
        : base(mesaj)
    {
    }

    protected SigortaAcentesiException(string mesaj, Exception? icHata)
        : base(mesaj, icHata)
    {
    }
}
