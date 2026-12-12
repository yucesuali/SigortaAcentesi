namespace SigortaAcentesi.Domain.Exceptions;

/// <summary>
/// Veritabanı işlemi başarısız olduğunda fırlatılır.
/// Asıl hata (DbUpdateException, SqlException vb.) InnerException içinde saklanır.
/// </summary>
public class VeriErisimException : SigortaAcentesiException
{
    public VeriErisimException(string mesaj, Exception? icHata = null)
        : base(mesaj, icHata)
    {
    }
}
