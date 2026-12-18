# Sigorta Acentesi Poliçe Takip Otomasyonu

Nesne Tabanlı Programlama dersi bireysel dönem projesi.

**Geliştirici:** Muhammed Ali Yücesu — 250541065 — [github.com/yucesuali](https://github.com/yucesuali)

Bir sigorta acentesinin müşterilerini, temsilcilerini, poliçelerini (kasko, trafik, konut, sağlık),
hasar dosyalarını ve prim taksitlerini yöneten Windows masaüstü uygulaması. Öne çıkan özellikleri,
yaklaşan poliçe yenilemelerinin takibi ve doğal dille arama yapılabilen yapay zeka desteğidir.

![Özet sayfası](docs/ekranlar/01-ozet-sayfasi.png)

## Özellikler

- **Özet sayfası:** aktif poliçe, 30 gün içinde yenilenecek poliçe, açık hasar ve gecikmiş taksit
  kartları; yenileme ve tahsilat oranı göstergeleri; son 12 ayın aylık prim grafiği, türe göre
  dağılım grafiği ve en yakın 5 yenileme.
- **Poliçeler:** türe göre gruplanan liste. Süresi dolanlar kırmızı, yaklaşanlar turuncu, yenilenmiş
  olanlar gri, iptaller üstü çizili gösterilir; kalan gün çubukla belirtilir. Liste filtrelenebilir,
  aranabilir ve aynı renklerle Excel'e aktarılabilir.
- **3 adımlı poliçe sihirbazı:** müşteri ve temsilci → poliçe türü ve türe özgü bilgiler → dönem,
  prim ve taksit sayısı. Her adım ayrı doğrulanır. "Primi Hesapla" türün kendi kuralını uygular.
  Sağdaki özet kartı girilen bilgilerle anında güncellenir.
- **Taksitler:** prim seçilen sayıda aylık taksite bölünür. Taksitler ödendi olarak işaretlenebilir,
  ödeme geri alınabilir ve plan yeniden kurulabilir. Prim sonradan değişirse ödenmemiş taksitler yeni
  prime göre yeniden dağıtılır.
- **Yenileme takvimi:** bitiş tarihleri takvimde türün rengiyle görünür; süresi dolanlar kırmızı,
  yenilenmiş olanlar gridir. Yanda yenilenecek poliçeler listelenir. Tek tıkla yenileme
  yapılır: yeni dönem, yeni numara ve yeniden hesaplanan prim (trafikte hasarsızlık kademesi değişir).
- **Hatırlatma mesajı:** yapay zeka, seçilen poliçe için müşteriye gönderilecek SMS ve e-posta
  metnini yazar.
- **Yapay zeka ile arama:** "İzmir'deki süresi dolmuş kaskolar" gibi bir cümle filtreye çevrilir.
  Kullanılan ölçütler silinebilir etiketler olarak gösterilir. Yenilenmiş poliçeler "süresi dolmuş"
  sayılmaz; "yenilenmiş poliçeler" diye ayrıca aranabilir.
- **Hasar dosyaları:** durum etiketli liste (İnceleniyor / Onaylandı / Reddedildi). Ödenen tutar,
  talep edilen tutarı aşamaz.
- **Müşteriler ve temsilciler:** kart ve liste görünümü. Müşteri detayında poliçeleri ve hasarları
  görünür. Poliçesi olan müşteri veya temsilci silinemez.
- **Poliçe belgesi:** XtraReport ile yazdırılabilir belge önizlemesi ve PDF'e aktarma.
- **Tema:** "The Bezier" teması ve renk paleti seçimi (açık, koyu ve erişilebilir paletler).
  Seçim kaydedilir.
- **Tamamen Türkçe arayüz:** DevExpress'in yerleşik metinleri (menüler, filtre penceresi, takvim,
  rapor önizlemesi vb.) Türkçe yerelleştiricilerle çevrilmiştir.

## Kullanılan teknolojiler

- C#, .NET 10, Windows Forms
- DevExpress WinForms 26.1:
  - FluentDesignForm, AccordionControl, GridControl / TileView, LayoutControl
  - StepProgressBar, SchedulerControl, ChartControl, GaugeControl, XtraReport
- SQL Server Express LocalDB, Entity Framework Core 10 (Code First, Migrations)
- Google Gemini (OpenAI uyumlu uç nokta, model `gemini-3.5-flash-lite`)

## Mimari

Çözüm dört katmandan oluşur. Bağımlılık tek yöne akar: **UI → Business → Data → Domain**

| Proje | İçerik |
|---|---|
| `SigortaAcentesi.Domain` | Varlık sınıfları, arayüzler, enum'lar, özel exception'lar, fabrika. Başka projeye bağımlı değildir. |
| `SigortaAcentesi.Data` | `SigortaDbContext`, EF Core yapılandırmaları, migration'lar, repository'ler, örnek veri. |
| `SigortaAcentesi.Business` | Servisler ve iş kuralları, özet hesapları, Gemini yapay zeka servisi. |
| `SigortaAcentesi.UI` | DevExpress formları ve sayfaları. SQL veya DbContext içermez; yalnızca servisleri kullanır. |

## OOP kavramlarının kullanıldığı yerler

| Kavram | Nerede |
|---|---|
| **Soyut sınıf ve kalıtım** | `Police` (soyut) → `KaskoPolice`, `TrafikPolice`, `KonutPolice`, `SaglikPolice` |
| **İkinci hiyerarşi** | `Kisi` (soyut) → `Musteri`, `Temsilci`. Tüm varlıklar soyut `Varlik` sınıfından türer. |
| **Çok biçimlilik** | Her poliçe türü `PrimHesapla()` ve `OzetBilgi()` metotlarını kendi kuralıyla ezer (aşağıda). `YenilemeyeHazirla()` trafikte hasarsızlık kademesini günceller. `RaporSatiri()` ve `Rol` de çok biçimlidir. |
| **Arayüz** | `IRaporlanabilir` (`Police`, `Kisi`, `HasarKaydi`), `IRepository<T>` (`EfRepository<T>`), `IYapayZekaServisi` (`GeminiYapayZekaServisi`; arayüz sağlayıcıyı bilmez) |
| **Generic yapı** | `IRepository<T>`, `EfRepository<T>`, `TemelServis<T>`, `KisiYapilandirmasi<T>`, arayüzde `TemelListeSayfasi<T>`, `KisiSayfasi<T>`, `TemelDuzenlemeFormu<T>` |
| **Kapsülleme** | Property setter'larında doğrulama `Kontrol` yardımcı sınıfıyla yapılır: TC 11 hane, prim > 0, bitiş > başlangıç (`Police.DonemBelirle`), taksit sayısı 1–12, ödeme tarihi gelecekte olamaz. Geçersiz değer atanamaz, `GecersizVeriException` fırlatılır. |
| **Koleksiyonlar** | `List<T>` (`Police.Taksitler`, `Police.Hasarlar`, `Musteri.Policeler`), `Dictionary<,>` (trafik taban primleri ve kademe katsayıları, sağlık kapsam çarpanları, `PoliceFabrikasi` üreticileri, poliçe numarası önekleri), `IEnumerable<T>` (`PoliceFabrikasi.Turler`) |
| **İstisna yönetimi** | Soyut `SigortaAcentesiException`'dan türeyenler: `GecersizVeriException`, `IsKuraliException`, `KayitBulunamadiException`, `VeriErisimException`, `YapayZekaException`. Servis ve UI katmanında try/catch ile Türkçe mesaja çevrilir. |
| **Hesaplanan özellikler** | `Police.KalanGun`, `Police.YenilemeDurumu` (Aktif / Yaklaşıyor ≤ 30 gün / Süresi Doldu / Yenilendi / İptal; tüm ekranlar, belge ve yapay zeka araması durumu buradan okur), `Kisi.TamAd`, `Taksit.GecikmisMi` |
| **Tasarım kalıpları** | Factory: `PoliceFabrikasi.Olustur(tur)`. Prototype: `Police.YenilemeOlustur()`. Template Method: `TemelServis<T>.DogrulaAsync`, `SihirbazAdimi`. |
| **Override ile davranış genişletme** | `PoliceServisi.GuncelleAsync` temel servisi ezer. Prim değişince ödeme planı yeni prime uydurulur. |

**Prim kuralları (`PrimHesapla()`):**

- **Kasko:** araç değeri × oran. Oran araç yaşıyla artar: ≤3 yaş %2, ≤7 yaş %2,5, ≤12 yaş %3,
  daha eski %3,5.
- **Trafik:** araç tipinin taban primi × hasarsızlık kademesi katsayısı. Kademe 0–7, katsayı
  1,35 → 0,60.
- **Konut:** bina değeri × binde 1,2. 30 yaşından eski binada %25 artış.
- **Sağlık:** taban prim (9.000 ₺) × yaş katsayısı (0,70 → 2,80) × kapsam çarpanı (yatarak,
  ayakta ve yatarak, tamamlayıcı).

## Veritabanı

LocalDB üzerinde `SigortaAcentesiDb` veritabanı, 5 tablo:

| Tablo | Alanlar |
|---|---|
| `Musteriler` | Id, Ad, Soyad, TcKimlikNo (11 hane, benzersiz), Telefon, Eposta, DogumTarihi, Il, Adres |
| `Temsilciler` | Id, Ad, Soyad, Telefon, Eposta, KomisyonOrani, IseBaslamaTarihi, AktifMi |
| `Policeler` | Id, PoliceNo (benzersiz), BaslangicTarihi, BitisTarihi, Prim, Durum (Aktif/Iptal), MusteriId, TemsilciId, `PoliceTipi` (discriminator) + türe özgü alanlar (plaka, araç değeri, hasarsızlık kademesi, bina değeri, sigortalı yaşı, kapsam ...) |
| `Hasarlar` | Id, PoliceId, HasarTarihi, Aciklama, TalepEdilenTutar, OdenenTutar, Durum (Inceleniyor/Onaylandi/Reddedildi) |
| `Taksitler` | Id, PoliceId, TaksitNo, VadeTarihi, Tutar, OdendiMi, OdemeTarihi |

`Police` hiyerarşisi EF Core'da **TPH** (table per hierarchy) ile tek tabloya, `PoliceTipi`
discriminator kolonuyla eşlenir.

**İlişkiler**

```
Musteri  1 ── N  Police   (Restrict: poliçesi olan müşteri silinemez)
Temsilci 1 ── N  Police   (Restrict: poliçesi olan temsilci silinemez)
Police   1 ── N  Hasar    (Cascade: poliçe silinince hasarları da silinir)
Police   1 ── N  Taksit   (Cascade: poliçe silinince taksitleri de silinir)
```

## Kurulum sihirbazı

`installer/SigortaAcentesi.iss`, Inno Setup 6 ile Türkçe bir kurulum dosyası üretir. Paket .NET
çalışma zamanını içerir, yönetici izni istemez. Sihirbaz kurulum klasörünü, isteğe bağlı Gemini API
anahtarını ve masaüstü kısayolunu sorar; `appsettings.json` dosyasını kurulum klasörüne kendisi yazar.
LocalDB kurulu değilse uyarı ve indirme bağlantısı gösterir. Kaldırma, program dosyalarını ve
`appsettings.json`'u siler; LocalDB'deki veriler korunur.

```
dotnet publish src/SigortaAcentesi.UI/SigortaAcentesi.UI.csproj -c Release -r win-x64 --self-contained true -o installer/yayin
ISCC.exe installer/SigortaAcentesi.iss
```

Çıktı `installer/cikti/` klasörüne yazılır ve depoya gönderilmez. Sihirbazın bütün ekranları
[docs/kurulum](docs/kurulum) klasöründedir.

## Kaynak koddan çalıştırma

**Gerekenler:**

- Windows 10/11 ve .NET 10 SDK (ya da Visual Studio 2026)
- SQL Server Express LocalDB (Visual Studio ile birlikte gelir)
- DevExpress WinForms 26.1 (lisans veya deneme sürümü; NuGet kaynağı tanımlı olmalı)
- Yapay zeka özellikleri için bir Google Gemini API anahtarı

**Adımlar:**

1. Depoyu klonlayın:
   ```
   git clone https://github.com/yucesuali/SigortaAcentesi.git
   ```
2. Kök klasördeki `appsettings.ornek.json` dosyasını aynı klasöre `appsettings.json` adıyla
   kopyalayın. `YapayZeka:ApiAnahtari` alanına kendi Gemini API anahtarınızı yazın.
   Bu dosya `.gitignore`'dadır, depoya gönderilmez.
3. Visual Studio'da `SigortaAcentesi.sln` dosyasını açın ve `SigortaAcentesi.UI` projesini
   başlangıç projesi yapın. Ya da komut satırından çalıştırın:
   ```
   dotnet run --project src/SigortaAcentesi.UI
   ```
4. İlk açılışta veritabanı migration'larla otomatik oluşturulur ve örnek verilerle doldurulur:
   6 müşteri, 3 temsilci, 20 poliçe, hasar dosyaları ve taksitler.
   LocalDB çalışmıyorsa uygulama `sqllocaldb start MSSQLLocalDB` ile başlatmayı dener.
   Olmazsa bu komutu terminalde siz çalıştırın.

## Proje Raporu

- [Proje raporu (PDF)](docs/rapor/SigortaAcentesi_Proje_Raporu.pdf)
- [Proje raporu (Word)](docs/rapor/SigortaAcentesi_Proje_Raporu.docx)

## Ekran görüntüleri

Tüm görüntüler [docs/ekranlar](docs/ekranlar) klasöründedir. Bütün formların açıklamalı listesi
[docs/rapor-ekranlar/LISTE.md](docs/rapor-ekranlar/LISTE.md) dosyasında, örnek poliçe belgesi (PDF)
[docs/ornek-ciktilar](docs/ornek-ciktilar) klasöründedir.

| | |
|---|---|
| ![Poliçe listesi](docs/ekranlar/02-police-listesi.png) Poliçe listesi | ![Yenileme takvimi](docs/ekranlar/08-yenileme-takvimi.png) Yenileme takvimi |
| ![Sihirbaz 2. adım](docs/ekranlar/03-police-sihirbazi-adim2.png) Sihirbaz – poliçe türü | ![Sihirbaz 3. adım](docs/ekranlar/04-police-sihirbazi-adim3.png) Sihirbaz – dönem ve prim |
| ![Doğrulama hatası](docs/ekranlar/05-dogrulama-hatasi.png) Doğrulama hatası | ![Taksitler](docs/ekranlar/10-taksitler.png) Ödeme planı |
| ![Yapay zeka araması](docs/ekranlar/11-yapay-zeka-aramasi.png) Yapay zeka araması ve ölçüt etiketleri | ![Hatırlatma mesajı](docs/ekranlar/12-hatirlatma-mesaji.png) Yapay zekanın yazdığı hatırlatma |
| ![Müşteri kartları](docs/ekranlar/06-musteri-kartlari.png) Müşteri kartları | ![Müşteri detayı](docs/ekranlar/07-musteri-detayi.png) Müşteri detayı |
| ![Hasar dosyaları](docs/ekranlar/09-hasar-dosyalari.png) Hasar dosyaları | ![Poliçe belgesi](docs/ekranlar/13-police-belgesi-onizleme.png) Poliçe belgesi önizlemesi |
| ![Koyu tema](docs/ekranlar/14-koyu-tema.png) Koyu tema | |

## Yapay zeka kullanımı

Geliştirme sürecinde Claude Code yapay zeka asistanından yararlanılmıştır. Adım adım kullanılan
istemler [docs/PROMPTLAR.md](docs/PROMPTLAR.md) dosyasındadır.
