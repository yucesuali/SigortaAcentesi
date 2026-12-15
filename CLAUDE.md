# Sigorta Acentesi Poliçe Takip Otomasyonu

## Dil

- Kullanıcıya her zaman **Türkçe** cevap ver: ara açıklamalar, ilerleme notları, özetler ve
  commit mesajları dahil. Teknik terimler ve kod içindeki isimler olduğu gibi kalır.
- Türkçe metinlerde Türkçe karakterleri (ç, ğ, ı, İ, ö, ş, ü) doğru kullan.

Nesne Tabanlı Programlama dersi dönem projesi (bireysel).
Geliştirici: Muhammed Ali Yücesu (250541065) — GitHub: yucesuali

## GitHub hesabı (ÖNEMLİ)

Bu bilgisayarda iki GitHub hesabı var: `bakibasbay` (başka bir öğrencinin, başka proje) ve `yucesuali` (bu proje).
- Bu klasörde push, `gh repo create` veya GitHub işlemi yapmadan önce `gh auth status` ile aktif hesabı kontrol et.
  Aktif hesap `yucesuali` değilse `gh auth switch -u yucesuali` ile geç; hesap ekli değilse kullanıcıdan
  `gh auth login` ile giriş yapmasını iste.
- Bu klasörün git kimliği: user.name "Muhammed Ali Yücesu", user.email "250541065@firat.edu.tr" (--global DEĞİL, sadece bu repo).
- Remote adresi kullanıcı adını içerir: https://yucesuali@github.com/yucesuali/SigortaAcentesi.git
  (Windows kimlik yöneticisi böylece doğru hesabı seçer.)
- Commit atmadan önce `git config user.name` çıktısının "Muhammed Ali Yücesu" olduğunu doğrula.

## Proje

Bir sigorta acentesinin müşterilerini, temsilcilerini, poliçelerini (kasko, trafik, konut, sağlık),
poliçe yenileme tarihlerini, hasar dosyalarını ve prim taksitlerini takip eden masaüstü uygulama.
Öne çıkan özellik: yaklaşan yenilemelerin takibi ve yapay zeka desteği.

## Teknoloji kararları (değiştirme)

- C# / .NET 10, Windows Forms masaüstü uygulaması
- Arayüzde **sadece DevExpress** bileşenleri (FluentDesignForm, AccordionControl, GridControl, LayoutControl,
  DXValidationProvider, ChartControl, TileControl, LookUpEdit, DateEdit, SpinEdit)
- Veritabanı: **SQL Server LocalDB** + Entity Framework Core 10 (Code First). EF Core paketleri `10.*`
  sürümünde kalır (11.x .NET 11 ister, derlenmez).
- Bağlantı dizesi ve API anahtarı `appsettings.json` içinde, bu dosya .gitignore'da. Veritabanı adı
  `SigortaAcentesiDb` (aynı bilgisayardaki başka projelerle karışmasın).
- Yapay zeka: Google Gemini, OpenAI uyumlu uç nokta, model `gemini-3.5-flash-lite`

## Arayüz tasarımı (Ribbon YOK)

Aynı sınıftaki başka bir projeyle karışmaması için arayüz bilerek farklı tasarlanır:
- Ana pencere `FluentDesignForm`: solda `AccordionControl` yan menü, sağda `NavigationFrame` sayfaları. RibbonControl kullanılmaz.
- Her sayfanın üstünde kendi işlem çubuğu (ikonlu SimpleButton'lar + SearchControl).
- Varsayılan tema "The Bezier" ailesinden yeşil/turkuaz tonlu bir palet.
- Poliçe ekleme 3 adımlı sihirbaz (StepProgressBar); müşteri ve temsilciler kart görünümü (TileView);
  yenilemeler SchedulerControl takviminde; özet sayfasında GaugeControl göstergeler; poliçe belgesi XtraReport.

## Mimari: 4 katman, bağımlılık tek yöne akar

UI -> Business -> Data -> Domain

- `SigortaAcentesi.Domain`   : varlık sınıfları, interface'ler, enum'lar, exception'lar. Başka projeye referans vermez.
- `SigortaAcentesi.Data`     : DbContext, EF Core yapılandırması, Migrations, repository'ler, örnek veri
- `SigortaAcentesi.Business` : servisler, iş kuralları, yapay zeka servisi
- `SigortaAcentesi.UI`       : DevExpress formları. İçinde iş mantığı veya SQL OLMAZ.

## Veri modeli (5 tablo)

- `Musteriler`  : Ad, Soyad, TcKimlikNo (11 hane), Telefon, Eposta, DogumTarihi, Il, Adres
- `Temsilciler` : Ad, Soyad, Telefon, Eposta, KomisyonOrani, IseBaslamaTarihi, AktifMi
- `Policeler`   : TPH, discriminator `PoliceTipi`. Ortak: PoliceNo (benzersiz), BaslangicTarihi,
                  BitisTarihi, Prim, Durum (Aktif/Iptal), MusteriId, TemsilciId + türe özgü alanlar
- `Hasarlar`    : PoliceId, HasarTarihi, Aciklama, TalepEdilenTutar, OdenenTutar, Durum (Inceleniyor/Onaylandi/Reddedildi)
- `Taksitler`   : PoliceId, TaksitNo, VadeTarihi, Tutar, OdendiMi, OdemeTarihi

İlişkiler: Musteri 1-N Police, Temsilci 1-N Police, Police 1-N Hasar, Police 1-N Taksit.
Poliçesi olan müşteri/temsilci silinemez (Restrict); poliçe silinince hasar ve taksitleri de silinir (Cascade).

## OOP zorunlulukları — bunlar puanlanıyor, kaldırma

Bu bir OOP dersi projesi. Aşağıdakiler kodda **görünür** olmak zorunda:

1. **Soyut sınıf + kalıtım**: `Police` soyut sınıfı -> `KaskoPolice`, `TrafikPolice`, `KonutPolice`, `SaglikPolice`
2. **Çok biçimlilik**: her alt sınıf `PrimHesapla()` ve `OzetBilgi()` metodunu kendi kuralıyla uygular
   - Kasko: araç değeri × oran, araç yaşı arttıkça oran artar
   - Trafik: taban prim × hasarsızlık kademesi katsayısı (kademe 0-7)
   - Konut: bina değeri × oran, 30 yaşından eski binada artış
   - Sağlık: taban prim × sigortalının yaş katsayısı, kapsam türüne göre çarpan
3. **İkinci hiyerarşi**: `Kisi` soyut sınıfı -> `Musteri`, `Temsilci`
4. **Arayüz**: `IRaporlanabilir`, `IYapayZekaServisi`, `IRepository<T>`
5. **Generic yapı**: `IRepository<T>`, `EfRepository<T>`, generic temel servis
6. **Kapsülleme**: property setter'larında doğrulama (TC 11 hane, prim > 0, bitiş > başlangıç vb.),
   geçersiz veri atanamaz, özel exception fırlatılır
7. **Koleksiyonlar**: `List<T>`, `Dictionary<,>`, `IEnumerable<T>`
8. **İstisna yönetimi**: soyut temel exception'dan türeyen özel exception'lar + servis ve UI'da try/catch
9. Hesaplanan özellikler domain'de: `KalanGun`, `YenilemeDurumu` (Aktif / Yaklasiyor ≤30 gün / SuresiDoldu)

EF Core'da `Police` hiyerarşisi **TPH** ile tek tabloya, `PoliceTipi` discriminator kolonuyla eşlenir.

## Kodlama kuralları

- Sınıf, property ve metot isimleri Türkçe, ASCII harflerle: `Police`, `BitisTarihi`, `PrimHesapla()`
- Türkçe karakter sadece string ve yorumlarda
- Dosya başına bir sınıf, dosya adı sınıf adıyla aynı
- Asenkron metotlar `Async` ile biter ve `Task` döner
- Her dosya UTF-8 BOM ile kaydedilir

## Yasaklar

- Standart WinForms kontrolü kullanma (Button, DataGridView, TextBox) — DevExpress karşılığını kullan
- UI katmanında SQL veya DbContext kullanma, servis üzerinden geç
- API anahtarını, bağlantı dizesini koda gömme; appsettings.json'u asla commit etme
- `Console.WriteLine` bırakma
- Başka bir projenin klasöründen dosya kopyalama; bu projenin kodu bu projede yazılır

## Çalışma şekli

Her anlamlı adımdan sonra `dotnet build` ile derle, uygulamayı çalıştırıp kontrol et,
sonra tek bir commit at. Commit mesajı Türkçe ve açıklayıcı olsun.
Commit mesajlarına ve PR açıklamalarına **hiçbir** Claude imzası ekleme: "Co-Authored-By: Claude ...",
"Generated with Claude Code", "🤖" satırı veya benzeri olmasın. Mesaj sadece yapılan değişikliği anlatsın.
Her commit'ten sonra `git log -1 --format=%B` ile mesajda böyle bir satır kalmadığını kontrol et.

LocalDB:
- Test için açtığın programları düzgün kapat; işlem öldürme (kill, Stop-Process, taskkill) kullanma.
  LocalDB'nin sqlservr.exe süreci o programın altında açılır, öldürülürse örnek kilitli kalır.
- Bağlantı hatasında (0x89c5010a vb.) önce kullanıcıdan Terminal'de `sqllocaldb start MSSQLLocalDB`
  çalıştırmasını iste; olmazsa bilgisayarı yeniden başlatmasını öner.
- Uygulama açılışta LocalDB'ye bağlanamazsa `sqllocaldb start MSSQLLocalDB` çalıştırıp bir kez daha
  denesin (LocalDbBaslatici sınıfı).

## Sıradaki işler

docs/PROMPTLAR.md dosyasındaki adımlar sırayla yapılır. Tamamlanan adımı burada ✅ ile işaretle.

- ✅ Adım 1 — GitHub hesabı, git kurulumu ve ilk commit
- ✅ Adım 2 — Domain katmanı
- ✅ Adım 3 — Data katmanı
- ✅ Adım 4 — Business katmanı ve DevExpress ana form
- ✅ Adım 4B — Arayüz yeniden tasarımı: Fluent yan menü, sayfa işlem çubukları, Bezier "Grasshopper" paleti
- ✅ Adım 5 — Poliçe formu: 3 adımlı sihirbaz, PoliceFabrikasi, adım adım doğrulama
- ✅ Adım 6 — Yenileme renkleri (DXSkinColors), satır durum ikonu, tema ve palet kaydı
- ✅ Adım 7 — Müşteri/temsilci kart görünümü (TileView), generic temel liste sayfası, soyut düzenleme formu, müşteri detayı
- ✅ Adım 8 — Hasar Dosyaları sayfası ve HasarFormu, poliçe detayında taksitler (ödendi işaretleme, taksitlendirme), Yenileme Takvimi (SchedulerControl) ve poliçe yenileme
- ✅ Adım 9 — Yapay zeka: IYapayZekaServisi + Gemini (OpenAI uyumlu uç nokta), doğal dille poliçe arama (PoliceFiltresi + ölçüt etiketleri), yenileme hatırlatma SMS/e-posta penceresi, YapayZekaException ile Türkçe hata yönetimi
- ✅ Adım 10 — Sağlamlaştırma: Gemini 5xx/503'te 2 saniye arayla 2 yeniden deneme, aramada akıllı çıkarım ("acil" -> 15 gün, "bu ay" -> ay sonu, belirsiz ifadeden sayı yok), LocalDbBaslatici ile açılışta LocalDB'yi başlatıp yeniden deneme
- ✅ Adım 11 — Özet sayfası (açılış sayfası): 4 sayı kartı, GaugeControl ile yenileme ve tahsilat oranı, aylık prim (alan) ve türe göre dağılım (halka) grafikleri, en yakın 5 yenileme; XtraReport poliçe belgesi ("Belge Yazdır" önizleme + PDF); "acil" araması süresi dolmuşları da kapsar
- ✅ Adım 12 — Türkçe yerelleştirme: DevExpress Localizer sınıflarından türeyen Türkçe sınıflar (editör, grid, filtre, menü, önizleme, takvim, grafik, düzen), gömülü kaynaklı önizleme pencereleri için DiyalogCevirici, palet grubu adları; örnek veride yenilenmiş poliçe çiftleri (yenileme oranı ~%67), belgede acente adı "Yücesu Sigorta Aracılık Hizmetleri"
- ✅ Adım 13 — Son kontrol: tüm özellikler denendi; sihirbaz özetinde tarih hatalıyken primin gösterilmesi ve prim değişince ödenmemiş taksitlerin yeni prime göre yeniden dağıtılması düzeltildi; docs/ekranlar'a 14 ekran görüntüsü; README yeniden yazıldı
