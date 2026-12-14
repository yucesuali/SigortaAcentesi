using SigortaAcentesi.Domain.Arayuzler;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Business.VarlikServisleri;

public class TaksitServisi : TemelServis<Taksit>
{
    private readonly IRepository<Police> _policeRepository;

    public TaksitServisi(IRepository<Taksit> repository, IRepository<Police> policeRepository)
        : base(repository, "Taksit")
    {
        _policeRepository = policeRepository;
    }

    /// <summary>Poliçenin taksitleri, taksit numarasına göre sıralı.</summary>
    public async Task<List<Taksit>> PoliceTaksitleriAsync(int policeId) =>
        (await Repository.BulAsync(t => t.PoliceId == policeId)).OrderBy(t => t.TaksitNo).ToList();

    /// <summary>Verilen taksitleri ödendi olarak işaretler; zaten ödenmiş olanlar atlanır. İşaretlenen taksit sayısını döndürür.</summary>
    public async Task<int> OdendiOlarakIsaretleAsync(IEnumerable<int> taksitIdleri, DateTime odemeTarihi)
    {
        int isaretlenen = 0;
        foreach (int id in taksitIdleri)
        {
            Taksit taksit = await GetirAsync(id);
            if (taksit.OdendiMi)
            {
                continue;
            }

            taksit.OdendiOlarakIsaretle(odemeTarihi);
            await GuncelleAsync(taksit);
            isaretlenen++;
        }

        return isaretlenen;
    }

    /// <summary>Yanlışlıkla ödendi işaretlenen taksiti yeniden ödenmemiş yapar.</summary>
    public async Task OdemeyiGeriAlAsync(int taksitId)
    {
        Taksit taksit = await GetirAsync(taksitId);
        if (!taksit.OdendiMi)
        {
            throw new IsKuraliException($"{taksit.TaksitNo}. taksit zaten ödenmemiş görünüyor.");
        }

        taksit.OdemeyiGeriAl();
        await GuncelleAsync(taksit);
    }

    /// <summary>
    /// Poliçenin ödeme planını yeniden kurar: prim verilen sayıda taksite bölünür, vadeler aylık olur.
    /// Kurallar: iptal edilen poliçe taksitlendirilemez; ödenmiş taksiti olan poliçenin planı değiştirilemez
    /// (bu kuralı Police.Taksitlendir uygular). Varsa ödenmemiş eski taksitler silinir.
    /// </summary>
    public async Task<List<Taksit>> TaksitlendirAsync(int policeId, int taksitSayisi, DateTime ilkVade)
    {
        Police police = await _policeRepository.IdIleGetirAsync(policeId)
            ?? throw new KayitBulunamadiException("Poliçe", policeId);

        if (police.Durum == PoliceDurumu.Iptal)
        {
            throw new IsKuraliException($"{police.PoliceNo} numaralı poliçe iptal edildiği için taksitlendirilemez.");
        }

        List<int> eskiTaksitler = police.Taksitler.Select(t => t.Id).ToList();
        police.Taksitlendir(taksitSayisi, ilkVade);

        foreach (int id in eskiTaksitler)
        {
            await Repository.SilAsync(id);
        }

        foreach (Taksit taksit in police.Taksitler)
        {
            await EkleAsync(taksit);
        }

        return police.Taksitler;
    }

    protected override async Task DogrulaAsync(Taksit taksit, bool yeniKayit)
    {
        if (taksit.OdendiMi && taksit.OdemeTarihi is null)
        {
            throw new GecersizVeriException(nameof(Taksit.OdemeTarihi), "Ödenmiş taksitin ödeme tarihi girilmelidir.");
        }

        int ayniNumaraliSayisi = await Repository.SayAsync(
            t => t.PoliceId == taksit.PoliceId && t.TaksitNo == taksit.TaksitNo && t.Id != taksit.Id);
        if (ayniNumaraliSayisi > 0)
        {
            throw new GecersizVeriException(nameof(Taksit.TaksitNo), $"Bu poliçede {taksit.TaksitNo}. taksit zaten var.");
        }
    }
}
