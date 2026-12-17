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

    /// <summary>Bir poliçenin primi en fazla bu kadar taksite bölünebilir.</summary>
    public const int EnFazlaTaksit = 12;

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

    /// <summary>İptal edilmemiş ve süresi dolmamış poliçe (yenilenmiş olsa da bitişine kadar yürürlüktedir).</summary>
    public bool YururlukteMi => Durum == PoliceDurumu.Aktif && KalanGun >= 0;

    /// <summary>
    /// Poliçenin durumunu veren tek yer; liste, detay, belge, takvim, özet ve yapay zeka araması bunu kullanır.
    /// İptal her şeyden önce gelir; yenilenmiş poliçe süresi dolmuş ya da yaklaşıyor sayılmaz.
    /// </summary>
    public YenilemeDurumu YenilemeDurumu =>
        Durum == PoliceDurumu.Iptal ? YenilemeDurumu.Iptal
        : YenilemesiniBul() is not null ? YenilemeDurumu.Yenilendi
        : KalanGun < 0 ? YenilemeDurumu.SuresiDoldu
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

    /// <summary>
    /// Primi verilen sayıda eşit taksite böler; vadeler ilk vadeden başlayarak birer ay arayla gelir.
    /// Yuvarlama farkı son taksite eklenir, böylece taksitlerin toplamı her zaman prime eşittir.
    /// Ödenmiş taksiti olan poliçenin ödeme planı değiştirilemez.
    /// </summary>
    public void Taksitlendir(int taksitSayisi, DateTime ilkVade)
    {
        Kontrol.Aralikta(taksitSayisi, 1, EnFazlaTaksit, nameof(Taksitler), "Taksit sayısı");

        if (Taksitler.Any(t => t.OdendiMi))
        {
            throw new IsKuraliException(
                $"{PoliceNo} numaralı poliçenin ödenmiş taksiti olduğu için ödeme planı yeniden oluşturulamaz.");
        }

        if (Prim <= 0)
        {
            throw new GecersizVeriException(nameof(Prim), "Taksitlendirmek için önce prim girilmelidir.");
        }

        decimal taksitTutari = Math.Round(Prim / taksitSayisi, 2);
        Taksitler = Enumerable.Range(1, taksitSayisi)
            .Select(no => new Taksit
            {
                PoliceId = Id,
                TaksitNo = no,
                VadeTarihi = ilkVade.Date.AddMonths(no - 1),
                Tutar = no == taksitSayisi ? Prim - taksitTutari * (taksitSayisi - 1) : taksitTutari
            })
            .ToList();
    }

    /// <summary>
    /// Prim değiştiğinde ödeme planını yeni prime uydurur: ödenmiş taksitler olduğu gibi kalır, primin kalan
    /// kısmı ödenmemiş taksitlere eşit bölünür (yuvarlama farkı sonuncuya). Plan zaten prime eşitse ya da
    /// poliçenin ödeme planı yoksa bir şey yapılmaz. Tutarı değişen taksitleri döndürür.
    /// </summary>
    public List<Taksit> OdemePlaniniPrimeUydur()
    {
        if (Taksitler.Count == 0 || Taksitler.Sum(t => t.Tutar) == Prim)
        {
            return [];
        }

        decimal odenen = Taksitler.Where(t => t.OdendiMi).Sum(t => t.Tutar);
        List<Taksit> odenmemisler = Taksitler.Where(t => !t.OdendiMi).OrderBy(t => t.TaksitNo).ToList();

        if (odenmemisler.Count == 0)
        {
            throw new IsKuraliException(
                $"{PoliceNo} numaralı poliçenin tüm taksitleri ödendiği için primi değiştirilemez.");
        }

        decimal kalan = Prim - odenen;
        if (kalan <= 0)
        {
            throw new IsKuraliException(
                $"{PoliceNo} numaralı poliçede {odenen:n2} ₺ ödenmiş; prim bu tutarın üzerinde olmalıdır.");
        }

        decimal taksitTutari = Math.Round(kalan / odenmemisler.Count, 2);
        for (int i = 0; i < odenmemisler.Count; i++)
        {
            odenmemisler[i].Tutar = i == odenmemisler.Count - 1
                ? kalan - taksitTutari * (odenmemisler.Count - 1)
                : taksitTutari;
        }

        return odenmemisler;
    }

    /// <summary>
    /// Prototype: bu poliçenin müşterisi, temsilcisi ve sigorta konusuyla, verilen başlangıçtan itibaren
    /// bir yıllık yeni bir poliçe üretir. Türe özgü alanlar kopyalanır, alt sınıf yenilemeye özgü
    /// değişikliği <see cref="YenilemeyeHazirla"/> içinde yapar ve prim yeni bilgilere göre yeniden hesaplanır.
    /// Ödeme planı önceki poliçedeki taksit sayısıyla kurulur.
    /// </summary>
    public Police YenilemeOlustur(string yeniPoliceNo, DateTime baslangic)
    {
        if (Durum == PoliceDurumu.Iptal)
        {
            throw new IsKuraliException($"{PoliceNo} numaralı poliçe iptal edildiği için yenilenemez.");
        }

        // Yüzeysel kopya türe özgü alanları (plaka, bina değeri ...) taşır; ilişkiler ve kimlik sıfırlanır.
        var yeni = (Police)MemberwiseClone();
        yeni.Id = 0;
        yeni.Musteri = null;
        yeni.Temsilci = null;
        yeni.Hasarlar = [];
        yeni.Taksitler = [];
        yeni.Durum = PoliceDurumu.Aktif;
        yeni.PoliceNo = yeniPoliceNo;
        yeni.DonemBelirle(baslangic, baslangic.Date.AddYears(1));

        yeni.YenilemeyeHazirla(this);
        yeni.PrimiGuncelle();
        yeni.Taksitlendir(Math.Max(1, Taksitler.Count), yeni.BaslangicTarihi);
        return yeni;
    }

    /// <summary>Bu poliçe, verilen poliçenin yenilemesi mi? (aynı müşteri ve sigorta konusu, onun bitişinden sonra başlar)</summary>
    public bool YenilemesiMi(Police onceki) =>
        Id != onceki.Id
        && Durum == PoliceDurumu.Aktif
        && PoliceTuru == onceki.PoliceTuru
        && MusteriId == onceki.MusteriId
        && BaslangicTarihi >= onceki.BitisTarihi.AddDays(-YenilemeUyariGunu)
        && YenilemeAnahtari() == onceki.YenilemeAnahtari();

    /// <summary>
    /// Bu poliçenin yerine düzenlenmiş poliçe; yenilenmediyse null. Müşterinin diğer poliçelerine bakılır;
    /// PoliceRepository poliçeyi her zaman müşterisi ve onun poliçeleriyle birlikte getirir.
    /// </summary>
    public Police? YenilemesiniBul() => Musteri?.Policeler.Find(p => p.YenilemesiMi(this));

    /// <summary>
    /// Yenilemede değişmeyen sigorta konusu; iki poliçenin aynı şeyi sigortaladığını anlamak için kullanılır.
    /// Varsayılan özet bilgidir; özetinde yıldan yıla değişen bilgi olan türler bunu ezer.
    /// </summary>
    protected virtual string YenilemeAnahtari() => OzetBilgi();

    /// <summary>
    /// Yenileme kopyası oluşturulurken, prim hesaplanmadan önce çağrılır. Türe özgü yenileme kuralları
    /// (örnek: trafik hasarsızlık kademesinin değişmesi) burada uygulanır.
    /// </summary>
    protected virtual void YenilemeyeHazirla(Police onceki)
    {
    }

    public virtual string RaporSatiri() =>
        $"{PoliceNo} | {TurAdi} | {Musteri?.TamAd ?? "-"} | {OzetBilgi()} | " +
        $"{BaslangicTarihi:dd.MM.yyyy} - {BitisTarihi:dd.MM.yyyy} | {Prim:N2} TL | {YenilemeDurumu.Metin()}";

    public override string ToString() => $"{PoliceNo} ({TurAdi})";
}
