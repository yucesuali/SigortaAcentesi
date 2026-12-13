using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using SigortaAcentesi.Business;

namespace SigortaAcentesi.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Yakalanmamış bir hata uygulamayı kapatmasın, kullanıcıya Türkçe gösterilsin.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Mesajlar.Hata(null, e.Exception);

        // Varsayılan görünüm: "The Bezier" teması, yeşil tonlu "Grasshopper" paleti.
        // Kullanıcı ana penceredeki tema/palet düğmelerinden değiştirebilir.
        UserLookAndFeel.Default.SetSkinStyle(SkinSvgPalette.Bezier.Grasshopper);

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
