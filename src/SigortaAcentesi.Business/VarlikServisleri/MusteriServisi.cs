using SigortaAcentesi.Domain.Arayuzler;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Business.VarlikServisleri;

public class MusteriServisi : TemelServis<Musteri>
{
    private readonly IRepository<Police> _policeRepository;

    public MusteriServisi(IRepository<Musteri> repository, IRepository<Police> policeRepository)
        : base(repository, "Müşteri")
    {
        _policeRepository = policeRepository;
    }

    protected override async Task DogrulaAsync(Musteri musteri, bool yeniKayit)
    {
        int ayniTcSayisi = await Repository.SayAsync(m => m.TcKimlikNo == musteri.TcKimlikNo && m.Id != musteri.Id);
        if (ayniTcSayisi > 0)
        {
            throw new GecersizVeriException(nameof(Musteri.TcKimlikNo), "Bu TC kimlik numarasıyla kayıtlı başka bir müşteri var.");
        }
    }

    /// <summary>Müşteri Id -> aktif (iptal edilmemiş ve süresi dolmamış) poliçe sayısı. Poliçesi olmayan müşteri sözlükte yer almaz.</summary>
    public async Task<Dictionary<int, int>> AktifPoliceSayilariAsync()
    {
        List<Police> aktifler = await _policeRepository.BulAsync(
            p => p.Durum == PoliceDurumu.Aktif && p.BitisTarihi >= DateTime.Today);
        return aktifler.GroupBy(p => p.MusteriId).ToDictionary(g => g.Key, g => g.Count());
    }

    /// <summary>Müşterinin tüm poliçeleri (temsilci, hasar ve taksit bilgileriyle), en yeni başlangıç önce.</summary>
    public async Task<List<Police>> PoliceleriniGetirAsync(int musteriId) =>
        (await _policeRepository.BulAsync(p => p.MusteriId == musteriId))
            .OrderByDescending(p => p.BaslangicTarihi)
            .ToList();

    /// <summary>İş kuralı: poliçesi olan müşteri silinemez.</summary>
    protected override async Task SilmedenOnceKontrolAsync(int id)
    {
        int policeSayisi = await _policeRepository.SayAsync(p => p.MusteriId == id);
        if (policeSayisi > 0)
        {
            Musteri musteri = await GetirAsync(id);
            throw new IsKuraliException(
                $"{musteri.TamAd} adlı müşterinin {policeSayisi} poliçesi olduğu için silinemez. Önce poliçelerini silin.");
        }
    }
}
