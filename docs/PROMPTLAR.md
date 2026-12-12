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

## Adım 5 — Poliçe formu

```
Poliçe ekleme/düzenleme formu (XtraForm + LayoutControl):
- Tür seçimine göre sadece o türün alanları görünsün (kasko, trafik, konut, sağlık grupları).
- Türden nesne üreten PoliceFabrikasi sınıfı (Factory deseni, Dictionary<string, Func<Police>> ile).
- Müşteri ve temsilci LookUpEdit ile seçilsin, tarihler DateEdit, sayılar SpinEdit.
- "Primi Hesapla" düğmesi formdaki bilgilerle PrimHesapla() çağırıp prim alanını doldursun.
- DXValidationProvider ile boş alan kontrolü; domain'den gelen GecersizVeriException ilgili alanın yanında görünsün.
- Grid'de çift tıklama düzenlemeyi açsın.
Derle, dene, commit at.
```

## Adım 6 — Görünüm ve yenileme renkleri

```
- Ribbon'a "Görünüm" sayfası: SkinDropDownButtonItem ve SkinPaletteDropDownButtonItem; seçilen tema ve
  palet kaydedilsin, sonraki açılışta aynı gelsin.
- Poliçe listesinde koşullu biçimlendirme: süresi dolmuş satırlar kırmızı, 30 gün içinde bitecekler turuncu,
  iptal edilenler gri ve üstü çizili. Koyu temada da okunsun (DXSkinColors kullan).
Derle, dene, commit at.
```

## Adım 7 — Müşteri ve temsilci ekranları

```
- Ribbon'a "Müşteriler" ve "Temsilciler" sayfaları: liste, Yeni / Düzenle / Sil / Excel'e Aktar.
- Tekrarlanan kodu önlemek için ortak bir generic temel liste kontrolü ve soyut temel form sınıfı yaz
  (Template Method: doğrula -> alt sınıfın kaydetme adımı -> hatayı alanın yanında göster). Poliçe ekranı da bunlara geçsin.
- Müşteri formunda alt sekmelerde müşterinin poliçeleri ve hasar kayıtları listelensin.
- Poliçesi olan müşteri/temsilciyi silmeye çalışınca iş kuralı uyarısı çıksın.
Derle, dene, commit at.
```

## Adım 8 — Hasar, taksit ve yenileme takibi

```
- Poliçe formuna "Hasarlar" ve "Taksitler" sekmeleri: Ekle / Düzenle / Sil (HasarForm, TaksitForm).
  Taksitte "Ödendi olarak işaretle" düğmesi; gecikmiş taksitler kırmızı.
- Yeni poliçede "Taksitlendir" seçeneği: prim seçilen taksit sayısına bölünüp aylık vadelerle taksitler oluşsun.
- Ribbon'a "Yenileme Takibi" sayfası: sadece süresi dolmuş ve 30 gün içinde bitecek poliçeler, kalan güne göre sıralı.
  "Poliçeyi Yenile" düğmesi: aynı bilgilerle bir yıllık yeni poliçe oluştursun (yeni poliçe no, prim yeniden hesaplansın).
Derle, dene, commit at.
```

## Adım 9 — Yapay zeka

```
Business katmanında IYapayZekaServisi arayüzü ve Gemini'nin OpenAI uyumlu uç noktasını HttpClient ile
çağıran bir uygulaması (ayarlar appsettings.json YapayZeka bölümünden):
a) Doğal dille poliçe arama: kullanıcı cümlesi -> LLM -> JSON -> PoliceFiltresi nesnesi (tür, yenileme durumu,
   kaç gün içinde bitenler, min/max prim, il, müşteri adı). Eşleşme kararını PoliceFiltresi.Uyuyor(Police)
   metodu versin, yapay zeka değil. Örnekler: "bu ay bitecek kasko poliçeleri", "süresi dolmuş trafik
   sigortaları", "primi 10 bin üstü sağlık poliçeleri". Poliçeler sayfasında arama kutusu (Enter da arar),
   "Yapay Zeka ile Ara", "Filtreyi Temizle" ve anlaşılan ölçütleri gösteren bilgi çubuğu.
b) Yenileme hatırlatma mesajı: Yenileme Takibi sayfasında seçili poliçe için müşteriye kibar, kişisel
   bir SMS/e-posta metni yazdırsın (ad, poliçe türü, bitiş tarihi, temsilci adı); metin kopyalanabilir bir pencerede çıksın.
c) Hatalar (anahtar yok/geçersiz, kota, ağ, zaman aşımı, bozuk yanıt) YapayZekaException ile Türkçe uyarı olsun,
   uygulama çökmesin.
Gerçek API ile dene, commit at.
```

## Adım 10 — Sağlamlaştırma

```
- Gemini 503 (yoğunluk) dönerse 2 saniye arayla 2 kez otomatik yeniden denesin.
- Arama talimatına akıllı çıkarım ekle: "acil", "yakında bitecek" -> 15 gün içinde; "bu ay" -> ay sonuna kadar;
  "pahalı" gibi belirsiz ifadelerden sayı uydurmasın.
- LocalDbBaslatici: uygulama açılışta LocalDB'ye bağlanamazsa sqllocaldb start çalıştırıp bir kez daha denesin.
Derle, dene, commit at.
```

## Adım 11 — Özet (dashboard) sayfası

```
Ribbon'un ilk sayfası "Özet" olsun ve uygulama bununla açılsın:
- TileControl ile 4 sayaç: aktif poliçe, 30 gün içinde yenilenecek, açık hasar dosyası, gecikmiş taksit
  (alt yazılarda toplam prim, ödenmemiş taksit tutarı gibi bilgiler).
- ChartControl: türe göre poliçe dağılımı (halka), aylara göre prim üretimi (sütun).
- Altta en yakın 5 yenileme. Başka sayfadan dönünce yenilensin.
Açık ve koyu temada kontrol et, commit at.
```

## Adım 12 — Türkçeleştirme

```
DevExpress'in yerleşik metinleri (grid menüleri, filtre penceresi, arama paneli, editörler, mesaj kutusu
düğmeleri, Ribbon, grafikler) İngilizce görünüyor. Localizer sınıflarından türeyen Türkçe sınıflar yaz
ve Program.cs'te etkinleştir. Arayüzde İngilizce metin kalmasın. Commit at.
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
