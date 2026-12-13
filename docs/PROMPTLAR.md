# Claude Code Prompt Listesi — Sigorta Acentesi Poliçe Takip

Her adımda: promptu Claude Code'a yapıştır → bitince uygulamayı kendin aç ve dene →
sorun varsa Claude Code'a söyle → çalışıyorsa bir sonraki adıma geç.
Claude Code her adımın sonunda commit atar. Ne yaptığını okuyup anlamaya çalış; sunumda sorulacak.

---

## Adım 0 — Hazırlık (elle, bir kez)

1. `appsettings.ornek.json` dosyasını kopyalayıp adını `appsettings.json` yap ve içine **kendi** Gemini API
   anahtarını yaz (aistudio.google.com → Get API key). Bu dosya .gitignore'da, GitHub'a gitmez.
2. PowerShell'de bu klasöre gir ve Claude Code'u aç:

```
cd C:\Users\baki\source\repos\SigortaAcentesi
claude
```

---

## Adım 1 — GitHub hesabı, git kurulumu ve ilk commit

```
CLAUDE.md dosyasını oku, özellikle "GitHub hesabı" bölümünü.
1. `gh auth status` ile bu bilgisayarda hangi GitHub hesaplarının ekli olduğunu ve hangisinin aktif olduğunu
   göster. Aktif hesap yucesuali değilse `gh auth switch -u yucesuali` ile geç. yucesuali ekli değilse dur ve
   bana `gh auth login` ile giriş yapmamı söyle; ben giriş yapınca devam et.
2. Bu klasörde `git init` yap. Git kimliğini SADECE bu repo için ayarla (--global kullanma):
   user.name "Muhammed Ali Yücesu", user.email "250541065@firat.edu.tr". `git config user.name` ile doğrula.
3. `dotnet build` ile iskeletin derlendiğini kontrol et.
4. appsettings.json'un `git status` listesinde OLMADIĞINI doğrula, sonra ilk commit:
   "Proje iskeleti: 4 katmanlı çözüm yapısı ve ayar dosyaları".
5. `gh repo create yucesuali/SigortaAcentesi --public` ile repo oluştur. Remote'u
   https://yucesuali@github.com/yucesuali/SigortaAcentesi.git olarak ekle, main dalını push et.
6. Sonunda aktif gh hesabını, commit'in yazarını (`git log -1 --format="%an <%ae>"`), commit mesajının
   tamamını (`git log -1 --format=%B`; içinde Claude / Co-Authored-By satırı OLMAMALI) ve repo adresini göster.
```

> Proje bitince ya da Baki kendi projesinde çalışacağı zaman: `gh auth switch -u bakibasbay`

## Adım 2 — Domain katmanı

```
CLAUDE.md dosyasını oku. SigortaAcentesi.Domain projesini oluştur:
- Kisi soyut sınıfı (Ad, Soyad, Telefon; setter'larda doğrulama, TamAd, soyut Rol) ve ondan türeyen
  Musteri (TcKimlikNo 11 hane ve sadece rakam, DogumTarihi, Il, Adres, Eposta) ve Temsilci
  (KomisyonOrani 0-100, IseBaslamaTarihi, AktifMi).
- Police soyut sınıfı: PoliceNo, BaslangicTarihi, BitisTarihi (başlangıçtan sonra olmalı), Prim,
  Durum (PoliceDurumu enum: Aktif, Iptal), MusteriId/Musteri, TemsilciId/Temsilci, Hasarlar ve Taksitler
  koleksiyonları. Soyut PoliceTuru, PrimHesapla(), OzetBilgi(). Hesaplanan KalanGun ve YenilemeDurumu
  (enum: Aktif, Yaklasiyor (30 gün ve altı), SuresiDoldu).
- Alt sınıflar ve PrimHesapla kuralları CLAUDE.md'deki gibi: KaskoPolice (Plaka, MarkaModel, ModelYili,
  AracDegeri), TrafikPolice (Plaka, AracTipi, HasarsizlikKademesi 0-7), KonutPolice (Adres, Metrekare,
  YapiYili, BinaDegeri), SaglikPolice (SigortaliYasi, KapsamTuru enum).
- HasarKaydi (OdenenTutar talep edilenden büyük olamaz, Durum enum) ve Taksit (TaksitNo, VadeTarihi, Tutar,
  OdendiMi, OdemeTarihi, GecikmisMi hesaplanan).
- IRaporlanabilir arayüzü (RaporSatiri) — Kisi, Police, HasarKaydi uygulasın. IRepository<T> arayüzü.
- Exceptions klasörü: soyut SigortaAcentesiException; GecersizVeriException (AlanAdi bilgisiyle),
  KayitBulunamadiException, IsKuraliException, VeriErisimException, YapayZekaException.
dotnet build ile derle, sonra commit at.
```

## Adım 3 — Data katmanı

```
SigortaAcentesi.Data projesini oluştur:
- SigortaDbContext: Musteriler, Temsilciler, Policeler, Hasarlar, Taksitler.
- Her varlık için IEntityTypeConfiguration sınıfları. Police hiyerarşisi TPH, discriminator "PoliceTipi".
  PoliceNo benzersiz indeks, para alanları decimal(18,2), enum'lar string olarak saklansın.
  Silme davranışları CLAUDE.md'deki gibi (Musteri/Temsilci -> Police Restrict, Police -> Hasar/Taksit Cascade).
- EfRepository<T> generic repository (her işlemde kısa ömürlü DbContext, Func<SigortaDbContext> ile),
  DbUpdateException'ı VeriErisimException'a çevirsin. Police için ilişkileri Include eden PoliceRepository.
- UygulamaAyarlari: appsettings.json'u okusun (bağlantı dizesi + YapayZeka bölümü).
- SigortaDbContextFactory (dotnet ef için) ve IlkKurulum migration'ı.
- OrnekVeriEkleyici: veritabanı boşsa Elazığ'dan gerçekçi veriler: 3 temsilci, 6 müşteri, 12 poliçe
  (her türden en az 2; bazılarının bitişi önümüzdeki 30 gün içinde, 2 tanesinin süresi dolmuş),
  4 hasar kaydı, poliçelere taksitler (bazıları ödenmemiş ve gecikmiş).
dotnet build ile derle, sonra commit at.
```

## Adım 4 — Business katmanı ve DevExpress ana form

```
- SigortaAcentesi.Business: generic temel CRUD servisi (Dogrula kancasıyla), PoliceServisi, MusteriServisi,
  TemsilciServisi, HasarServisi, TaksitServisi ve hepsini tek yerde oluşturan bir Servisler sınıfı.
  İş kuralları: poliçesi olan müşteri ve temsilci silinemez (IsKuraliException, kaç poliçesi olduğunu söylesin);
  hasar tarihi poliçe dönemi içinde olmalı; iptal edilmiş poliçeye hasar eklenemez.
- UI: AnaForm'u RibbonForm'a çevir. Ribbon'da "Poliçeler" sayfası: Yenile, Yeni, Düzenle, Sil, Excel'e Aktar.
  GridControl ile poliçe listesi: Poliçe No, Tür, Müşteri, Özet, Başlangıç, Bitiş, Kalan Gün, Prim, Durum.
  Arama paneli ve otomatik filtre satırı açık. Silmede onay sor, hataları XtraMessageBox ile Türkçe göster.
- Program.cs açılışta migration'ları uygulasın ve örnek veriyi eklesin.
Derle, çalıştır, poliçelerin listelendiğini kontrol et, commit at.
```

## Adım 4B — Arayüzü yeniden tasarla (Ribbon yerine yan menü)

```
CLAUDE.md'deki "Arayüz tasarımı" bölümünü oku. Ana pencereyi Ribbon'dan çıkarıp yeniden tasarla:
- AnaForm, FluentDesignForm olsun: solda AccordionControl ile yan menü (Özet, Poliçeler, Yenileme Takvimi,
  Müşteriler, Temsilciler, Hasar Dosyaları), sağda NavigationFrame içinde sayfalar. Her menü öğesinin SVG ikonu olsun,
  menü daraltılabilsin (hamburger düğmesi). Üst başlık çubuğunda uygulama adı ve sağda tema seçimi.
- RibbonControl'ü tamamen kaldır. Her sayfanın üstünde kendi işlem çubuğu olsun: ikonlu SimpleButton'lar
  (Yeni, Düzenle, Sil, Yenile, Excel'e Aktar) ve sağda arama kutusu (SearchControl).
- Varsayılan tema "The Bezier" ailesinden yeşil/turkuaz tonlu bir palet olsun (sigorta = güven).
  Kullanılabilir paletleri listele, en uygun yeşil/turkuaz olanı seç, adını bana söyle.
- Poliçeler sayfası: GridView varsayılan olarak Tür'e göre gruplu açılsın, grup satırında poliçe sayısı
  ve toplam prim görünsün. Kalan Gün sütunu sayı yerine renkli bir veri çubuğu (DataBar) ile gösterilsin.
- Henüz yazılmamış sayfalar için "yakında" yazan boş bir sayfa göster.
Derle, çalıştır, ekran görüntüsünü bana göster, commit at.
```

## Adım 5 — Poliçe formu (adım adım sihirbaz)

```
Poliçe ekleme/düzenleme için tek uzun form yerine 3 adımlı bir sihirbaz yap (XtraForm içinde StepProgressBar
üstte, altında NavigationFrame ile sayfalar; Geri / İleri / Kaydet düğmeleri):
  1) Müşteri ve temsilci seçimi (SearchLookUpEdit, müşteri TC ve telefonla da aranabilsin)
  2) Poliçe türü ve türe özgü bilgiler: tür, ikonlu büyük kartlardan (TileControl) seçilsin; seçilen türün
     alanları LayoutControl ile görünsün
  3) Dönem, prim ve özet: "Primi Hesapla" PrimHesapla()'yı çağırsın; sağda poliçenin özet kartı görünsün
- Türden nesne üreten PoliceFabrikasi (Factory deseni, Dictionary<PoliceTuru, Func<Police>>).
- DXValidationProvider ile her adımda boş alan kontrolü; domain'den gelen GecersizVeriException ilgili
  adıma dönüp alanın yanında gösterilsin. Düzenlemede sihirbaz bilgilerle dolu açılsın.
- Grid'de çift tıklama düzenlemeyi açsın.
Derle, dene, commit at.
```

## Adım 6 — Yenileme renkleri ve tema kaydı

```
- Poliçe satırlarında koşullu biçim: süresi dolmuş kırmızı, 30 gün içinde bitecek turuncu, iptal gri ve üstü çizili.
  Satırın solunda durum ikonu (ImageComboBox / SVG). Koyu temada da okunsun (DXSkinColors).
- Seçilen tema ve palet kaydedilsin, sonraki açılışta aynı gelsin.
Derle, dene, commit at.
```

## Adım 7 — Müşteri ve temsilci ekranları (kart görünümü)

```
- Müşteriler sayfası GridView yerine TileView (kart görünümü) kullansın: her kartta baş harflerden oluşan renkli
  yuvarlak, ad soyad, telefon, il, aktif poliçe sayısı. Üstte "Kart / Liste" geçişi olsun (liste = GridView).
- Temsilciler sayfası da kart görünümünde: poliçe sayısı ve bu yıl üretilen toplam prim.
- Tekrarlanan kodu önlemek için ortak bir generic temel sayfa (işlem çubuğu + grid + Excel aktarma) ve
  soyut temel düzenleme formu yaz (Template Method: doğrula -> alt sınıfın kaydetme adımı -> hatayı alanın yanında göster).
- Müşteri detay formu: üstte müşteri bilgileri, altta XtraTabControl ile Poliçeleri ve Hasarları.
- Poliçesi olan müşteri/temsilciyi silmede iş kuralı uyarısı (XtraMessageBox).
Derle, dene, commit at.
```

## Adım 8 — Hasar, taksit ve yenileme takvimi

```
- "Hasar Dosyaları" sayfası: tüm hasarlar, duruma göre renkli etiket; HasarForm ile ekle/düzenle/sil.
- Poliçe detayında "Taksitler" sekmesi: "Ödendi olarak işaretle", gecikmiş taksitler kırmızı. Yeni poliçede
  "Taksitlendir": prim seçilen taksit sayısına bölünüp aylık vadeler oluşsun.
- "Yenileme Takvimi" sayfası: DevExpress SchedulerControl ay görünümünde poliçe bitiş tarihleri randevu olarak
  görünsün (kasko/trafik/konut/sağlık farklı renk, süresi dolmuş kırmızı). Takvim salt okunur; randevuya çift tıklayınca
  poliçe açılsın. Yanında süresi dolmuş ve 30 gün içinde bitecek poliçelerin listesi, "Poliçeyi Yenile" düğmesiyle
  (aynı bilgilerle bir yıllık yeni poliçe, yeni numara, prim yeniden hesaplanır).
Derle, dene, commit at.
```

## Adım 9 — Yapay zeka

```
Business katmanında IYapayZekaServisi arayüzü ve Gemini'nin OpenAI uyumlu uç noktasını HttpClient ile
çağıran bir uygulaması (ayarlar appsettings.json YapayZeka bölümünden):
a) Doğal dille poliçe arama: cümle -> LLM -> JSON -> PoliceFiltresi nesnesi (tür, yenileme durumu, kaç gün içinde
   bitenler, min/max prim, il, müşteri adı). Eşleşme kararını PoliceFiltresi.Uyuyor(Police) versin, yapay zeka değil.
   Poliçeler sayfasının işlem çubuğunda "Yapay zekaya sor" kutusu; anlaşılan ölçütler grid üstünde etiketler
   (chip) halinde görünsün, her etiketin çarpısıyla o ölçüt kaldırılabilsin.
b) Yenileme hatırlatma mesajı: Yenileme Takvimi'nde seçili poliçe için müşteriye kibar, kişisel SMS ve e-posta
   metni; iki sekmeli bir pencerede, "Kopyala" düğmesiyle.
c) Hatalar (anahtar yok/geçersiz, kota, ağ, zaman aşımı, bozuk yanıt) YapayZekaException ile Türkçe uyarı,
   uygulama çökmesin. Beklerken işlem çubuğunda ilerleme göstergesi (ProgressPanel) dönsün.
Gerçek API ile dene, commit at.
```

## Adım 10 — Sağlamlaştırma

```
- Gemini 503 (yoğunluk) dönerse 2 saniye arayla 2 kez otomatik yeniden denesin.
- Arama talimatına akıllı çıkarım ekle: "acil", "yakında bitecek" -> 15 gün içinde; "bu ay" -> ay sonuna kadar;
  belirsiz ifadelerden sayı uydurmasın.
- LocalDbBaslatici: açılışta LocalDB'ye bağlanamazsa sqllocaldb start çalıştırıp bir kez daha denesin.
Derle, dene, commit at.
```

## Adım 11 — Özet sayfası ve poliçe belgesi

```
- Özet sayfası (uygulama bununla açılsın): üstte 4 büyük sayı kartı (aktif poliçe, 30 gün içinde yenilenecek,
  açık hasar dosyası, gecikmiş taksit). Ortada GaugeControl ile iki gösterge: yenileme oranı ve taksit tahsilat oranı.
  ChartControl: aylara göre prim üretimi (çizgi/alan) ve türe göre poliçe dağılımı (pasta). Altta en yakın 5 yenileme.
- Poliçe belgesi: XtraReport ile yazdırılabilir poliçe belgesi (acente başlığı, müşteri, poliçe bilgileri, prim,
  taksit tablosu). Poliçeler sayfasında "Belge Yazdır" düğmesi önizleme açsın, PDF'e kaydedilebilsin.
Açık ve koyu temada kontrol et, commit at.
```

## Adım 12 — Türkçeleştirme

```
DevExpress'in yerleşik metinleri (grid menüleri, filtre penceresi, arama kutusu, editörler, mesaj kutusu
düğmeleri, takvim, rapor önizleme, grafikler) İngilizce görünüyor. Localizer sınıflarından türeyen Türkçe sınıflar
yaz ve Program.cs'te etkinleştir. Arayüzde İngilizce metin kalmasın. Commit at.
```

## Adım 13 — Son kontrol ve README

```
Tüm ekranları baştan sona dene, hataları düzelt. README.md'yi güncelle: proje tanıtımı, özellikler,
OOP kavramlarının nerede kullanıldığı, veritabanı tabloları, kurulum adımları. appsettings.json'un
commit edilmediğini kontrol et. Commit at ve push et.
```

---

Sonrasında: ekran görüntüleri alınır, yazılı rapor (PDF) ve sunum hazırlanır.
Raporda ve sunumda yapay zeka (Claude Code) kullanıldığı belirtilir — föy bunu istiyor.
