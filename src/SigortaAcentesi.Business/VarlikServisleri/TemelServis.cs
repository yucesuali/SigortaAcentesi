using SigortaAcentesi.Domain.Arayuzler;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Business.VarlikServisleri;

/// <summary>
/// Tüm varlık servislerinin generic temel sınıfı: ortak CRUD işlemlerini yapar.
/// Alt sınıflar iş kurallarını DogrulaAsync ve SilmedenOnceKontrolAsync kancalarını ezerek ekler
/// (Template Method). Kural ihlalinde kayıt yapılmaz, özel exception fırlatılır.
/// </summary>
public abstract class TemelServis<T> where T : Varlik
{
    protected TemelServis(IRepository<T> repository, string kayitAdi)
    {
        Repository = repository;
        KayitAdi = kayitAdi;
    }

    protected IRepository<T> Repository { get; }

    /// <summary>Mesajlarda kullanılan Türkçe kayıt adı ("Müşteri", "Poliçe" ...).</summary>
    protected string KayitAdi { get; }

    public virtual Task<List<T>> TumunuGetirAsync() => Repository.TumunuGetirAsync();

    public async Task<T> GetirAsync(int id) =>
        await Repository.IdIleGetirAsync(id) ?? throw new KayitBulunamadiException(KayitAdi, id);

    public async Task EkleAsync(T varlik)
    {
        await DogrulaAsync(varlik, yeniKayit: true);
        await Repository.EkleAsync(varlik);
    }

    public virtual async Task GuncelleAsync(T varlik)
    {
        await DogrulaAsync(varlik, yeniKayit: false);
        await Repository.GuncelleAsync(varlik);
    }

    public async Task SilAsync(int id)
    {
        await SilmedenOnceKontrolAsync(id);
        await Repository.SilAsync(id);
    }

    /// <summary>
    /// Kaydı silmeden yalnızca silme kurallarını denetler. Arayüz, kullanıcıya "silinsin mi?" diye
    /// sormadan önce bunu çağırır; silinemeyecek kayıt için IsKuraliException fırlatılır.
    /// </summary>
    public Task SilmeyiDenetleAsync(int id) => SilmedenOnceKontrolAsync(id);

    /// <summary>Kaydetmeden önce çağrılır. Kural ihlalinde exception fırlatmalıdır.</summary>
    protected virtual Task DogrulaAsync(T varlik, bool yeniKayit) => Task.CompletedTask;

    /// <summary>Silmeden önce çağrılır. Silme engellenecekse IsKuraliException fırlatmalıdır.</summary>
    protected virtual Task SilmedenOnceKontrolAsync(int id) => Task.CompletedTask;
}
