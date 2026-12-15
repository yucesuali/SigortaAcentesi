using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Data.OrnekVeri;

/// <summary>
/// Veritabanı boşsa Elazığ'daki bir acenteye ait örnek kayıtları ekler:
/// 3 temsilci, 6 müşteri, 20 poliçe (4 tanesi süresi dolup yenilenmiş poliçelerin yeni dönemi), 4 hasar kaydı ve taksitler.
/// Tarihler bugüne göre hesaplanır; böylece yaklaşan ve süresi dolmuş poliçeler her zaman bulunur.
/// </summary>
public class OrnekVeriEkleyici
{
    private readonly Func<SigortaDbContext> _baglamUretici;
    private readonly DateTime _bugun = DateTime.Today;
    private int _policeSirasi;

    public OrnekVeriEkleyici(Func<SigortaDbContext> baglamUretici)
    {
        _baglamUretici = baglamUretici;
    }

    /// <summary>Veritabanı boşsa örnek verileri ekler. Ekleme yapıldıysa true döner.</summary>
    public async Task<bool> EkleAsync()
    {
        try
        {
            await using SigortaDbContext baglam = _baglamUretici();
            if (await baglam.Musteriler.AnyAsync() || await baglam.Temsilciler.AnyAsync())
            {
                return false;
            }

            List<Temsilci> temsilciler = TemsilcileriOlustur();
            List<Musteri> musteriler = MusterileriOlustur();
            List<Police> policeler = PoliceleriOlustur(musteriler, temsilciler);
            HasarlariEkle(policeler);

            baglam.Temsilciler.AddRange(temsilciler);
            baglam.Musteriler.AddRange(musteriler);
            baglam.Policeler.AddRange(policeler);
            await baglam.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            throw new VeriErisimException("Örnek veriler veritabanına eklenemedi.", ex);
        }
        catch (SqlException ex)
        {
            throw new VeriErisimException("Örnek veriler eklenirken veritabanına bağlanılamadı.", ex);
        }
    }

    private static List<Temsilci> TemsilcileriOlustur() =>
    [
        new Temsilci
        {
            Ad = "Ahmet", Soyad = "Demir", Telefon = "0424 238 41 10", Eposta = "ahmet.demir@ornekacente.com.tr",
            KomisyonOrani = 12.5m, IseBaslamaTarihi = new DateTime(2014, 3, 3)
        },
        new Temsilci
        {
            Ad = "Elif", Soyad = "Aydın", Telefon = "0424 238 41 11", Eposta = "elif.aydin@ornekacente.com.tr",
            KomisyonOrani = 10m, IseBaslamaTarihi = new DateTime(2019, 9, 16)
        },
        new Temsilci
        {
            Ad = "Murat", Soyad = "Çelik", Telefon = "0424 238 41 12", Eposta = "murat.celik@ornekacente.com.tr",
            KomisyonOrani = 8m, IseBaslamaTarihi = new DateTime(2023, 2, 6)
        }
    ];

    private static List<Musteri> MusterileriOlustur() =>
    [
        new Musteri
        {
            Ad = "Ayşe", Soyad = "Yıldız", TcKimlikNo = "18452376902", Telefon = "0532 418 27 63",
            Eposta = "ayse.yildiz@ornekmail.com", DogumTarihi = new DateTime(1988, 4, 12), Il = "Elazığ",
            Adres = "Üniversite Mah. Doğukent Bulvarı No:58 D:4, Merkez/Elazığ"
        },
        new Musteri
        {
            Ad = "Mustafa", Soyad = "Arslan", TcKimlikNo = "27619384510", Telefon = "0544 216 93 07",
            Eposta = "mustafa.arslan@ornekmail.com", DogumTarihi = new DateTime(1979, 9, 3), Il = "Elazığ",
            Adres = "Sürsürü Mah. Şehit Polis Cad. No:21, Merkez/Elazığ"
        },
        new Musteri
        {
            Ad = "Zeynep", Soyad = "Koç", TcKimlikNo = "34870125638", Telefon = "0505 731 44 19",
            Eposta = "zeynep.koc@ornekmail.com", DogumTarihi = new DateTime(1992, 1, 27), Il = "Elazığ",
            Adres = "Cumhuriyet Mah. Gazi Cad. No:41 D:7, Merkez/Elazığ"
        },
        new Musteri
        {
            Ad = "Hasan", Soyad = "Şahin", TcKimlikNo = "41208657324", Telefon = "0533 690 12 85",
            DogumTarihi = new DateTime(1971, 11, 15), Il = "Elazığ",
            Adres = "Hilalkent Mah. Kalkan Sok. No:9, Merkez/Elazığ"
        },
        new Musteri
        {
            Ad = "Fatma", Soyad = "Kılıç", TcKimlikNo = "52396418706", Telefon = "0542 357 80 21",
            Eposta = "fatma.kilic@ornekmail.com", DogumTarihi = new DateTime(1967, 6, 30), Il = "Elazığ",
            Adres = "Rızaiye Mah. Hürriyet Cad. No:12 D:3, Merkez/Elazığ"
        },
        new Musteri
        {
            Ad = "Emre", Soyad = "Doğan", TcKimlikNo = "63185029474", Telefon = "0555 864 37 92",
            Eposta = "emre.dogan@ornekmail.com", DogumTarihi = new DateTime(1996, 8, 8), Il = "Elazığ",
            Adres = "Ataşehir Mah. Fırat Sok. No:5, Merkez/Elazığ"
        }
    ];

    private List<Police> PoliceleriOlustur(List<Musteri> m, List<Temsilci> t)
    {
        Musteri ayse = m[0], mustafa = m[1], zeynep = m[2], hasan = m[3], fatma = m[4], emre = m[5];
        Temsilci ahmet = t[0], elif = t[1], murat = t[2];
        int yil = _bugun.Year;

        // Hazirla(poliçe, müşteri, temsilci, bitişe kalan gün, taksit sayısı, ödenmemiş geciken taksit sayısı)
        return
        [
            Hazirla(new KaskoPolice { Plaka = "23 ABH 452", MarkaModel = "Toyota Corolla 1.5 Vision", ModelYili = yil - 3, AracDegeri = 1_450_000m },
                ayse, ahmet, kalanGun: 12, taksitSayisi: 6, gecikmisTaksit: 0),
            Hazirla(new KaskoPolice { Plaka = "23 AFT 118", MarkaModel = "Renault Clio 1.0 TCe Joy", ModelYili = yil - 5, AracDegeri = 950_000m },
                mustafa, elif, kalanGun: 200, taksitSayisi: 6, gecikmisTaksit: 1),
            Hazirla(new KaskoPolice { Plaka = "23 DE 7310", MarkaModel = "Fiat Egea 1.4 Fire Easy", ModelYili = yil - 8, AracDegeri = 780_000m },
                emre, ahmet, kalanGun: 25, taksitSayisi: 4, gecikmisTaksit: 1),
            Hazirla(new KaskoPolice { Plaka = "23 HK 905", MarkaModel = "Volkswagen Passat 1.6 TDI", ModelYili = yil - 13, AracDegeri = 1_100_000m },
                hasan, murat, kalanGun: -20, taksitSayisi: 4, gecikmisTaksit: 0),

            Hazirla(new TrafikPolice { Plaka = "23 ABH 452", AracTipi = AracTipi.Otomobil, HasarsizlikKademesi = 5 },
                ayse, ahmet, kalanGun: 5, taksitSayisi: 1, gecikmisTaksit: 0),
            Hazirla(new TrafikPolice { Plaka = "23 AFT 118", AracTipi = AracTipi.Otomobil, HasarsizlikKademesi = 3 },
                mustafa, elif, kalanGun: 150, taksitSayisi: 3, gecikmisTaksit: 0),
            Hazirla(new TrafikPolice { Plaka = "23 HK 906", AracTipi = AracTipi.Kamyonet, HasarsizlikKademesi = 1 },
                hasan, murat, kalanGun: -8, taksitSayisi: 1, gecikmisTaksit: 0),

            Hazirla(new KonutPolice { Adres = "Cumhuriyet Mah. Gazi Cad. No:41 D:7, Merkez/Elazığ", Metrekare = 135, YapiYili = 2012, BinaDegeri = 4_200_000m },
                zeynep, elif, kalanGun: 300, taksitSayisi: 2, gecikmisTaksit: 0),
            Hazirla(new KonutPolice { Adres = "Rızaiye Mah. Hürriyet Cad. No:12 D:3, Merkez/Elazığ", Metrekare = 110, YapiYili = 1988, BinaDegeri = 2_600_000m },
                fatma, murat, kalanGun: 28, taksitSayisi: 4, gecikmisTaksit: 1),
            Hazirla(new KonutPolice { Adres = "Ataşehir Mah. Fırat Sok. No:5, Merkez/Elazığ", Metrekare = 95, YapiYili = 2005, BinaDegeri = 2_100_000m },
                emre, ahmet, kalanGun: 90, taksitSayisi: 1, gecikmisTaksit: 0, durum: PoliceDurumu.Iptal),

            Hazirla(new SaglikPolice { SigortaliYasi = Yas(zeynep.DogumTarihi), KapsamTuru = KapsamTuru.AyaktaVeYatarak },
                zeynep, elif, kalanGun: 240, taksitSayisi: 6, gecikmisTaksit: 0),
            Hazirla(new SaglikPolice { SigortaliYasi = Yas(fatma.DogumTarihi), KapsamTuru = KapsamTuru.Yatarak },
                fatma, murat, kalanGun: 17, taksitSayisi: 6, gecikmisTaksit: 0),

            // Son 12 ayda süresi dolup yenilenmiş poliçeler (eski dönem + yeni dönem). Özet sayfasındaki
            // yenileme oranı bunlarla anlamlı olur: süresi dolan 6 poliçeden 4'ü yenilenmiş (yaklaşık %67).
            .. YenilenmisCift(
                new KaskoPolice { Plaka = "23 ZK 640", MarkaModel = "Honda Civic 1.5 Eco", ModelYili = yil - 4, AracDegeri = 1_250_000m },
                new KaskoPolice { Plaka = "23 ZK 640", MarkaModel = "Honda Civic 1.5 Eco", ModelYili = yil - 4, AracDegeri = 1_180_000m },
                zeynep, elif, eskiKalanGun: -45, taksitSayisi: 6),
            .. YenilenmisCift(
                new TrafikPolice { Plaka = "23 DE 7310", AracTipi = AracTipi.Otomobil, HasarsizlikKademesi = 3 },
                new TrafikPolice { Plaka = "23 DE 7310", AracTipi = AracTipi.Otomobil, HasarsizlikKademesi = 4 },
                emre, ahmet, eskiKalanGun: -100, taksitSayisi: 1),
            .. YenilenmisCift(
                new KonutPolice { Adres = "Sürsürü Mah. Şehit Polis Cad. No:21, Merkez/Elazığ", Metrekare = 120, YapiYili = 2015, BinaDegeri = 2_900_000m },
                new KonutPolice { Adres = "Sürsürü Mah. Şehit Polis Cad. No:21, Merkez/Elazığ", Metrekare = 120, YapiYili = 2015, BinaDegeri = 3_100_000m },
                mustafa, elif, eskiKalanGun: -170, taksitSayisi: 2),
            .. YenilenmisCift(
                new SaglikPolice { SigortaliYasi = Yas(ayse.DogumTarihi) - 1, KapsamTuru = KapsamTuru.AyaktaVeYatarak },
                new SaglikPolice { SigortaliYasi = Yas(ayse.DogumTarihi), KapsamTuru = KapsamTuru.AyaktaVeYatarak },
                ayse, ahmet, eskiKalanGun: -260, taksitSayisi: 4)
        ];
    }

    /// <summary>
    /// Süresi dolmuş bir poliçe ve onun yenilemesi: yeni dönem eskinin bitişinde başlar ve bir yıl sürer.
    /// Müşteri, tür ve sigorta konusu aynı olduğu için Police.YenilemesiMi bu çifti yenileme olarak tanır.
    /// </summary>
    private Police[] YenilenmisCift(Police eski, Police yeni, Musteri musteri, Temsilci temsilci,
        int eskiKalanGun, int taksitSayisi)
    {
        Hazirla(eski, musteri, temsilci, eskiKalanGun, taksitSayisi, gecikmisTaksit: 0);
        DonemeYerlestir(yeni, musteri, temsilci, eski.BitisTarihi, eski.BitisTarihi.AddYears(1),
            taksitSayisi, gecikmisTaksit: 0, PoliceDurumu.Aktif);
        return [eski, yeni];
    }

    /// <summary>Poliçeyi bitişine "kalanGun" kalan bir yıllık döneme yerleştirir.</summary>
    private Police Hazirla(Police police, Musteri musteri, Temsilci temsilci, int kalanGun,
        int taksitSayisi, int gecikmisTaksit, PoliceDurumu durum = PoliceDurumu.Aktif)
    {
        DateTime bitis = _bugun.AddDays(kalanGun);
        return DonemeYerlestir(police, musteri, temsilci, bitis.AddYears(-1), bitis, taksitSayisi, gecikmisTaksit, durum);
    }

    /// <summary>
    /// Poliçeyi verilen döneme yerleştirir, primini kendi kuralıyla hesaplar ve taksitlerini oluşturur.
    /// Vadesi geçen taksitler ödenmiş sayılır; yalnız sondaki "gecikmisTaksit" kadarı ödenmemiş kalır.
    /// </summary>
    private Police DonemeYerlestir(Police police, Musteri musteri, Temsilci temsilci, DateTime baslangic, DateTime bitis,
        int taksitSayisi, int gecikmisTaksit, PoliceDurumu durum)
    {
        police.DonemBelirle(baslangic, bitis);
        police.PoliceNo = $"{TurOneki(police)}-{baslangic.Year}-{++_policeSirasi:D4}";
        police.Musteri = musteri;
        police.Temsilci = temsilci;
        police.Durum = durum;
        police.PrimiGuncelle();

        police.Taksitlendir(taksitSayisi, baslangic);

        List<Taksit> vadesiGecenler = police.Taksitler.Where(t => t.VadeTarihi < _bugun).ToList();
        foreach (Taksit taksit in vadesiGecenler.Take(vadesiGecenler.Count - gecikmisTaksit))
        {
            taksit.OdendiOlarakIsaretle(taksit.VadeTarihi.AddDays(-2));
        }

        return police;
    }

    private void HasarlariEkle(List<Police> p)
    {
        p[0].Hasarlar.Add(new HasarKaydi
        {
            HasarTarihi = p[0].BaslangicTarihi.AddDays(140),
            Aciklama = "Otoparkta geri manevra sırasında arka tampon ve stop lambası hasarı",
            TalepEdilenTutar = 18_500m,
            OdenenTutar = 16_750m,
            Durum = HasarDurumu.Onaylandi
        });

        p[3].Hasarlar.Add(new HasarKaydi
        {
            HasarTarihi = p[3].BaslangicTarihi.AddDays(200),
            Aciklama = "Bakımsızlıktan kaynaklanan motor arızası (poliçe kapsamı dışında)",
            TalepEdilenTutar = 35_000m,
            OdenenTutar = 0m,
            Durum = HasarDurumu.Reddedildi
        });

        p[1].Hasarlar.Add(new HasarKaydi
        {
            HasarTarihi = _bugun.AddDays(-30),
            Aciklama = "Park halindeyken sol ön çamurluğa çarpılması, karşı taraf tespit edilemedi",
            TalepEdilenTutar = 24_000m,
            Durum = HasarDurumu.Inceleniyor
        });

        p[8].Hasarlar.Add(new HasarKaydi
        {
            HasarTarihi = _bugun.AddDays(-12),
            Aciklama = "Mutfakta su borusu patlaması; parke ve mutfak dolabı hasarı",
            TalepEdilenTutar = 42_000m,
            Durum = HasarDurumu.Inceleniyor
        });
    }

    private static string TurOneki(Police police) => police switch
    {
        KaskoPolice => "KS",
        TrafikPolice => "TR",
        KonutPolice => "KN",
        SaglikPolice => "SG",
        _ => "PL"
    };

    private int Yas(DateTime dogumTarihi)
    {
        int yas = _bugun.Year - dogumTarihi.Year;
        return dogumTarihi.Date > _bugun.AddYears(-yas) ? yas - 1 : yas;
    }
}
