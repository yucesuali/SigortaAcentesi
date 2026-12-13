using DevExpress.XtraEditors;
using SigortaAcentesi.Domain.Exceptions;

namespace SigortaAcentesi.UI;

/// <summary>Tüm formlarda aynı görünen Türkçe mesaj kutuları (XtraMessageBox).</summary>
public static class Mesajlar
{
    /// <summary>
    /// Uygulamanın kendi hatalarını (SigortaAcentesiException) uyarı olarak,
    /// beklenmeyen hataları ise hata olarak gösterir.
    /// </summary>
    public static void Hata(IWin32Window? sahip, Exception ex)
    {
        if (ex is SigortaAcentesiException)
        {
            XtraMessageBox.Show(sahip, ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        else
        {
            XtraMessageBox.Show(sahip, $"Beklenmeyen bir hata oluştu:\n{ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public static void Bilgi(IWin32Window? sahip, string mesaj) =>
        XtraMessageBox.Show(sahip, mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

    /// <summary>Bir iş kuralı işlemi engellediğinde (örnek: poliçesi olan müşteri silinemez) gösterilir.</summary>
    public static void IsKurali(IWin32Window? sahip, string mesaj, string baslik) =>
        XtraMessageBox.Show(sahip, mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

    public static void Uyari(IWin32Window? sahip, string mesaj) =>
        XtraMessageBox.Show(sahip, mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    /// <summary>Evet/Hayır sorar; varsayılan düğme "Hayır"dır.</summary>
    public static bool Onayla(IWin32Window? sahip, string mesaj, string baslik) =>
        XtraMessageBox.Show(sahip, mesaj, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;
}
