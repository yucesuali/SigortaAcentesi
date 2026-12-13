using SigortaAcentesi.Domain.Arayuzler;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Yardimcilar;

namespace SigortaAcentesi.Domain.Varliklar;

/// <summary>
/// Tüm poliçe türlerinin soyut temel sınıfı. Ortak alanları ve yenileme hesabını içerir;
/// primin nasıl hesaplanacağını ve özetin nasıl yazılacağını her alt sınıf kendisi belirler.
/// Veritabanında TPH ile tek tabloya ("PoliceTipi" discriminator) eşlenir.
/// </summary>
public abstract class Police : Varlik, IRaporlanabilir
{
    /// <summary>Bitişe bu kadar gün veya daha az kalan poliçe "Yaklaşıyor" sayılır.</summary>
    public const int YenilemeUyariGunu = 30;

    private string _policeNo = string.Empty;
    private DateTime _baslangicTarihi;
    private DateTime _bitisTarihi;
    private decimal _prim;

    public string PoliceNo
    {
        get => _policeNo;
        set => _policeNo = Kontrol.ZorunluMetin(value, nameof(PoliceNo), "Poliçe numarası", 20).ToUpperInvariant();
    }

    public DateTime BaslangicTarihi
    {
        get => _baslangicTarihi;
        set
        {
            if (_bitisTarihi != default && value.Date >= _bitisTarihi)
            {
                throw new GecersizVeriException(nameof(BaslangicTarihi), "Başlangıç tarihi bitiş tarihinden önce olmalıdır.");
            }

            _baslangicTarihi = value.Date;
        }
    }

    public DateTime BitisTarihi
    {
        get => _bitisTarihi;
        set
        {
            if (_baslangicTarihi != default && value.Date <= _baslangicTarihi)
            {
                throw new GecersizVeriException(nameof(BitisTarihi), "Bitiş tarihi başlangıç tarihinden sonra olmalıdır.");
            }

            _bitisTarihi = value.Date;
        }
    }

    public decimal Prim
    {
        get => _prim;
        set => _prim = Kontrol.Pozitif(value, nameof(Prim), "Prim");
    }

    public PoliceDurumu Durum { get; set; } = PoliceDurumu.Aktif;

    public int MusteriId { get; set; }

    public Musteri? Musteri { get; set; }

    public int TemsilciId { get; set; }

    public Temsilci? Temsilci { get; set; }

    public List<HasarKaydi> Hasarlar { get; set; } = [];

    public List<Taksit> Taksitler { get; set; } = [];

    /// <summary>Poliçenin türü. Her alt sınıf kendi türünü döndürür.</summary>
    public abstract PoliceTuru PoliceTuru { get; }

    /// <summary>Türün kullanıcıya gösterilen adı ("Kasko", "Sağlık" ...).</summary>
    public string TurAdi => PoliceTuru.Metin();

    /// <summary>Bitiş tarihine kalan gün; süresi geçmişse negatiftir.</summary>
    public int KalanGun => (BitisTarihi - DateTime.Today).Days;

    public YenilemeDurumu YenilemeDurumu =>
        KalanGun < 0 ? YenilemeDurumu.SuresiDoldu
        : KalanGun <= YenilemeUyariGunu ? YenilemeDurumu.Yaklasiyor
        : YenilemeDurumu.Aktif;

    /// <summary>Türe özgü kuralla primi hesaplar. Gerekli bilgi eksikse GecersizVeriException fırlatır.</summary>
    public abstract decimal PrimHesapla();

    /// <summary>Türe özgü kısa açıklama (plaka, adres, kapsam vb.).</summary>
    public abstract string OzetBilgi();

    /// <summary>
    /// Başlangıç ve bitişi birlikte değiştirir. Setter'lar tek tek kullanılırsa,
    /// dönemi ileri taşırken ara durum geçersiz olabileceği için bu metot tercih edilir.
    /// </summary>
    public void DonemBelirle(DateTime baslangic, DateTime bitis)
    {
        if (bitis.Date <= baslangic.Date)
        {
            throw new GecersizVeriException(nameof(BitisTarihi), "Bitiş tarihi başlangıç tarihinden sonra olmalıdır.");
        }

        _baslangicTarihi = baslangic.Date;
        _bitisTarihi = bitis.Date;
    }

    public void PrimiGuncelle() => Prim = PrimHesapla();

    public void IptalEt() => Durum = PoliceDurumu.Iptal;

    public virtual string RaporSatiri() =>
        $"{PoliceNo} | {TurAdi} | {Musteri?.TamAd ?? "-"} | {OzetBilgi()} | " +
        $"{BaslangicTarihi:dd.MM.yyyy} - {BitisTarihi:dd.MM.yyyy} | {Prim:N2} TL | " +
        $"{(Durum == PoliceDurumu.Iptal ? Durum.Metin() : YenilemeDurumu.Metin())}";

    public override string ToString() => $"{PoliceNo} ({TurAdi})";
}
