using SigortaAcentesi.Business.VarlikServisleri;
using SigortaAcentesi.Data;
using SigortaAcentesi.Data.Ayarlar;
using SigortaAcentesi.Data.Repositoryler;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Business;

/// <summary>
/// Tüm servisleri tek yerde oluşturur ve birbirine bağlar.
/// Arayüz yalnızca bu sınıfı kullanır; repository ve DbContext ayrıntılarını bilmez.
/// </summary>
public class Servisler
{
    private readonly VeritabaniKurucu _veritabaniKurucu;

    public Servisler(UygulamaAyarlari ayarlar)
    {
        Ayarlar = ayarlar;

        // Her repository işlemi bu üreticiyle kendi kısa ömürlü bağlamını açar.
        Func<SigortaDbContext> baglamUretici = () => SigortaDbContext.Olustur(ayarlar.BaglantiDizesi);

        var policeRepository = new PoliceRepository(baglamUretici);

        Policeler = new PoliceServisi(policeRepository);
        Musteriler = new MusteriServisi(new EfRepository<Musteri>(baglamUretici, "Müşteri"), policeRepository);
        Temsilciler = new TemsilciServisi(new EfRepository<Temsilci>(baglamUretici, "Temsilci"), policeRepository);
        Hasarlar = new HasarServisi(new HasarRepository(baglamUretici), policeRepository);
        Taksitler = new TaksitServisi(new EfRepository<Taksit>(baglamUretici, "Taksit"), policeRepository);

        _veritabaniKurucu = new VeritabaniKurucu(baglamUretici);
    }

    public UygulamaAyarlari Ayarlar { get; }

    public PoliceServisi Policeler { get; }

    public MusteriServisi Musteriler { get; }

    public TemsilciServisi Temsilciler { get; }

    public HasarServisi Hasarlar { get; }

    public TaksitServisi Taksitler { get; }

    /// <summary>appsettings.json'u okuyarak servisleri oluşturur.</summary>
    public static Servisler Olustur() => new(UygulamaAyarlari.Yukle());

    /// <summary>Migration'ları uygular ve veritabanı boşsa örnek verileri ekler.</summary>
    public Task VeritabaniniHazirlaAsync() => _veritabaniKurucu.KurAsync();
}
