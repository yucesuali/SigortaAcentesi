using DevExpress.XtraEditors;

namespace SigortaAcentesi.UI;

// Geçici ana pencere: iskeletin derlendiğini görmek için.
// Adım 3'te Ribbon'lu ana forma dönüştürülecek.
public class AnaForm : XtraForm
{
    public AnaForm()
    {
        Text = "Sigorta Acentesi Poliçe Takip Otomasyonu";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1100, 700);
    }
}
