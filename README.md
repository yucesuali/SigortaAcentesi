# Sigorta Acentesi Poliçe Takip Otomasyonu

Nesne Tabanlı Programlama dersi bireysel dönem projesi.

**Geliştirici:** Muhammed Ali Yücesu — 250541065 — [github.com/yucesuali](https://github.com/yucesuali)

Bir sigorta acentesinin müşteri, temsilci, poliçe (kasko, trafik, konut, sağlık), hasar ve taksit
kayıtlarını yöneten; yaklaşan poliçe yenilemelerini takip eden, yapay zeka destekli Windows masaüstü
uygulaması.

## Kullanılan teknolojiler

- Visual Studio 2026, C#, .NET 10, Windows Forms
- DevExpress WinForms 26.1
- SQL Server Express LocalDB + Entity Framework Core 10 (Code First)
- Google Gemini API (yapay zeka)

## Kurulum ve çalıştırma

1. Depoyu klonlayın.
2. `appsettings.ornek.json` dosyasını `appsettings.json` adıyla kopyalayın ve Gemini API anahtarınızı yazın.
3. Visual Studio'da `SigortaAcentesi.sln` dosyasını açın, `SigortaAcentesi.UI` projesini başlangıç projesi yapın.
4. Çalıştırın. Veritabanı ilk açılışta otomatik oluşturulur ve örnek verilerle doldurulur.

> Not: DevExpress bileşenlerinin kurulu olması gerekir.
