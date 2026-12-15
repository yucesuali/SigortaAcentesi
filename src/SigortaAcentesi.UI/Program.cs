using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using SigortaAcentesi.Business;
using SigortaAcentesi.UI.Yerellestirme;

namespace SigortaAcentesi.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // DevExpress'in yerleşik metinleri (menüler, filtre pencereleri, mesaj kutusu düğmeleri,
        // takvim, rapor önizleme) Türkçe gösterilsin. Formlar oluşturulmadan önce yapılmalı.
        TurkceYerellestirme.Etkinlestir();

        // Yakalanmamış bir hata uygulamayı kapatmasın, kullanıcıya Türkçe gösterilsin.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Mesajlar.Hata(null, e.Exception);

        // Son kullanılan tema ve palet geri yüklenir; ilk açılışta "The Bezier" teması,
        // yeşil tonlu "Grasshopper" paleti gelir. Kullanıcı ana penceredeki tema/palet
        // düğmelerinden değiştirdiğinde seçim kaydedilir.
        GorunumAyarlari.YukleVeUygula();

        SplashScreenManager.ShowSkinSplashScreen(
            title: "Sigorta Acentesi",
            subtitle: "Poliçe Takip Otomasyonu",
            footer: "Nesne Tabanlı Programlama Dönem Projesi",
            loading: "Veritabanı hazırlanıyor...");

        Servisler servisler;
        try
        {
            servisler = Servisler.Olustur();

            // Migration'ları uygula, veritabanı boşsa örnek verileri ekle.
            // Arayüz iş parçacığını kilitlememek için iş havuzunda çalıştırılır.
            Task.Run(servisler.VeritabaniniHazirlaAsync).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            SplashScreenManager.CloseForm(false);
            string ayrinti = ex.InnerException is null ? string.Empty : $"\n\nAyrıntı: {ex.InnerException.Message}";
            XtraMessageBox.Show($"Uygulama başlatılamadı.\n\n{ex.Message}{ayrinti}", "Sigorta Acentesi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        SplashScreenManager.CloseForm(false);
        Application.Run(new AnaForm(servisler));
    }
}
