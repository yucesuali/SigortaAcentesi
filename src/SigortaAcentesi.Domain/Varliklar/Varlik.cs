namespace SigortaAcentesi.Domain.Varliklar;

/// <summary>
/// Veritabanında saklanan tüm kayıtların soyut temeli: her kaydın bir Id'si vardır.
/// IRepository&lt;T&gt; bu sınıftan türeyen türlerle çalışır.
/// </summary>
public abstract class Varlik
{
    public int Id { get; set; }
}
