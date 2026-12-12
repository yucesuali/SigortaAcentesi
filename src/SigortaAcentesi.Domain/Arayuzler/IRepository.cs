using System.Linq.Expressions;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Domain.Arayuzler;

/// <summary>
/// Her varlık türü için ortak veri erişim sözleşmesi (generic repository).
/// Uygulaması Data katmanındadır; Business katmanı yalnızca bu arayüzü bilir.
/// </summary>
/// <typeparam name="T">Varlik sınıfından türeyen kayıt türü.</typeparam>
public interface IRepository<T> where T : Varlik
{
    Task<List<T>> TumunuGetirAsync();

    /// <summary>Kaydı getirir; bulunamazsa null döner.</summary>
    Task<T?> IdIleGetirAsync(int id);

    Task<List<T>> BulAsync(Expression<Func<T, bool>> kosul);

    Task<int> SayAsync(Expression<Func<T, bool>> kosul);

    Task EkleAsync(T varlik);

    Task GuncelleAsync(T varlik);

    /// <summary>Kaydı siler; bulunamazsa KayitBulunamadiException fırlatır.</summary>
    Task SilAsync(int id);
}
