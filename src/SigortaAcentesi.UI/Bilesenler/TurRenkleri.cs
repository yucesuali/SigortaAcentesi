using SigortaAcentesi.Domain.Enumlar;

namespace SigortaAcentesi.UI.Bilesenler;

/// <summary>
/// Poliçe türlerinin uygulama genelindeki sabit renkleri (takvim randevuları, özet sayfasındaki pasta grafiği).
/// Renkler açık ve koyu temada okunabilen, birbirinden kolay ayrılan tonlardır.
/// </summary>
public static class TurRenkleri
{
    private static readonly Dictionary<PoliceTuru, Color> Renkler = new()
    {
        [PoliceTuru.Kasko] = Color.FromArgb(66, 133, 244),
        [PoliceTuru.Trafik] = Color.FromArgb(142, 92, 214),
        [PoliceTuru.Konut] = Color.FromArgb(230, 150, 20),
        [PoliceTuru.Saglik] = Color.FromArgb(22, 161, 108)
    };

    public static Color Renk(PoliceTuru tur) => Renkler.GetValueOrDefault(tur, Color.Gray);
}
