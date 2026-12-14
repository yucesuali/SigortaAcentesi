using SigortaAcentesi.Domain.Arayuzler;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Business.VarlikServisleri;

public class HasarServisi : TemelServis<HasarKaydi>
{
    private readonly IRepository<Police> _policeRepository;

    public HasarServisi(IRepository<HasarKaydi> repository, IRepository<Police> policeRepository)
        : base(repository, "Hasar")
    {
        _policeRepository = policeRepository;
    }

    /// <summary>Hasar dosyaları poliçe ve müşteri bilgisiyle, en yeni hasar önce.</summary>
    public override async Task<List<HasarKaydi>> TumunuGetirAsync() =>
        (await Repository.TumunuGetirAsync()).OrderByDescending(h => h.HasarTarihi).ToList();

    /// <summary>Hasar durumu -> dosya sayısı (her durum sözlükte yer alır, dosyası olmayanlar 0).</summary>
    public static Dictionary<HasarDurumu, int> DurumaGoreSayilar(IEnumerable<HasarKaydi> hasarlar)
    {
        Dictionary<HasarDurumu, int> sayilar = Enum.GetValues<HasarDurumu>().ToDictionary(d => d, _ => 0);
        foreach (HasarKaydi hasar in hasarlar)
        {
            sayilar[hasar.Durum]++;
        }

        return sayilar;
    }

    /// <summary>
    /// İş kuralları: iptal edilmiş poliçeye yeni hasar eklenemez; hasar tarihi poliçenin başlangıç ve
    /// bitiş tarihleri arasında olmalıdır; yalnızca onaylanmış hasar dosyasına ödeme yapılabilir.
    /// </summary>
    protected override async Task DogrulaAsync(HasarKaydi hasar, bool yeniKayit)
    {
        int policeId = hasar.PoliceId > 0 ? hasar.PoliceId : hasar.Police?.Id ?? 0;
        Police police = await _policeRepository.IdIleGetirAsync(policeId)
            ?? throw new KayitBulunamadiException("Poliçe", policeId);

        if (yeniKayit && police.Durum == PoliceDurumu.Iptal)
        {
            throw new IsKuraliException($"{police.PoliceNo} numaralı poliçe iptal edildiği için hasar kaydı eklenemez.");
        }

        if (hasar.HasarTarihi < police.BaslangicTarihi || hasar.HasarTarihi > police.BitisTarihi)
        {
            throw new GecersizVeriException(
                nameof(HasarKaydi.HasarTarihi),
                $"Hasar tarihi poliçe dönemi içinde olmalıdır ({police.BaslangicTarihi:dd.MM.yyyy} - {police.BitisTarihi:dd.MM.yyyy}).");
        }

        if (hasar.OdenenTutar > 0 && hasar.Durum != HasarDurumu.Onaylandi)
        {
            throw new GecersizVeriException(
                nameof(HasarKaydi.OdenenTutar),
                hasar.Durum == HasarDurumu.Reddedildi
                    ? "Reddedilen hasar dosyasına ödeme yapılamaz."
                    : "Ödeme girilebilmesi için hasar dosyasının durumu \"Onaylandı\" olmalıdır.");
        }
    }
}
