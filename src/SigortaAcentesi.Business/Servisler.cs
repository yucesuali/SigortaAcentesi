using SigortaAcentesi.Business.Raporlar;
using SigortaAcentesi.Business.VarlikServisleri;
using SigortaAcentesi.Business.YapayZeka;
using SigortaAcentesi.Data;
using SigortaAcentesi.Data.Ayarlar;
using SigortaAcentesi.Data.Repositoryler;
using SigortaAcentesi.Domain.Arayuzler;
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
        var taksitRepository = new EfRepository<Taksit>(baglamUretici, "Taksit");

        Policeler = new PoliceServisi(policeRepository, taksitRepository);
        Musteriler = new MusteriServisi(new EfRepository<Musteri>(baglamUretici, "Müşteri"), policeRepository);
        Temsilciler = new TemsilciServisi(new EfRepository<Temsilci>(baglamUretici, "Temsilci"), policeRepository);
        Hasarlar = new HasarServisi(new HasarRepository(baglamUretici), policeRepository);
        Taksitler = new TaksitServisi(taksitRepository, policeRepository);
        YapayZeka = new GeminiYapayZekaServisi(ayarlar.YapayZeka);
        Ozet = new OzetServisi(Policeler);

        _veritabaniKurucu = new VeritabaniKurucu(baglamUretici, ayarlar.BaglantiDizesi);
    }

    public UygulamaAyarlari Ayarlar { get; }

    public PoliceServisi Policeler { get; }

    public MusteriServisi Musteriler { get; }

    public TemsilciServisi Temsilciler { get; }

    public HasarServisi Hasarlar { get; }

    public TaksitServisi Taksitler { get; }

    /// <summary>Özet sayfasının sayıları (kartlar, göstergeler, grafikler).</summary>
    public OzetServisi Ozet { get; }

    /// <summary>Yapay zeka desteği. Arayüz yalnızca IYapayZekaServisi arayüzünü bilir, sağlayıcıyı bilmez.</summary>
    public IYapayZekaServisi YapayZeka { get; }

    /// <summary>appsettings.json'u okuyarak servisleri oluşturur.</summary>
    public static Servisler Olustur() => new(UygulamaAyarlari.Yukle());

    /// <summary>Migration'ları uygular ve veritabanı boşsa örnek verileri ekler.</summary>
    public Task VeritabaniniHazirlaAsync() => _veritabaniKurucu.KurAsync();
}
