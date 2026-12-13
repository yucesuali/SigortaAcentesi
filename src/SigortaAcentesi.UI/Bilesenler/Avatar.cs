using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace SigortaAcentesi.UI.Bilesenler;

/// <summary>
/// Kişi kartlarındaki baş harfli renkli yuvarlak resmi üretir. Renk kişinin Id'sine göre sabit
/// bir paletten seçilir; aynı kişi her zaman aynı renkte görünür. Üretilen resimler önbellekte tutulur.
/// Yuvarlak dolu ve yazı beyaz olduğu için açık ve koyu temada aynı şekilde okunur.
/// </summary>
public static class Avatar
{
    private const int Boyut = 96; // kartta 48 piksel gösterilir; yüksek DPI'da da keskin kalsın diye iki katı

    private static readonly Color[] Renkler =
    [
        Color.FromArgb(22, 161, 108),  // yeşil
        Color.FromArgb(0, 137, 167),   // turkuaz
        Color.FromArgb(52, 101, 196),  // mavi
        Color.FromArgb(124, 77, 196),  // mor
        Color.FromArgb(196, 69, 125),  // pembe
        Color.FromArgb(214, 95, 38),   // turuncu
        Color.FromArgb(171, 129, 0),   // hardal
        Color.FromArgb(84, 110, 122)   // gri-mavi
    ];

    private static readonly Dictionary<(string BasHarfler, int Renk), Image> Onbellek = new();

    public static Image Getir(string basHarfler, int anahtar)
    {
        int renk = Math.Abs(anahtar) % Renkler.Length;
        if (!Onbellek.TryGetValue((basHarfler, renk), out Image? resim))
        {
            resim = Ciz(basHarfler, Renkler[renk]);
            Onbellek[(basHarfler, renk)] = resim;
        }

        return resim;
    }

    private static Bitmap Ciz(string basHarfler, Color renk)
    {
        var resim = new Bitmap(Boyut, Boyut);
        using Graphics g = Graphics.FromImage(resim);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

        using var firca = new SolidBrush(renk);
        g.FillEllipse(firca, 1, 1, Boyut - 2, Boyut - 2);

        using var yazi = new Font("Segoe UI Semibold", Boyut * 0.34f, FontStyle.Regular, GraphicsUnit.Pixel);
        using var hizalama = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(basHarfler, yazi, Brushes.White, new RectangleF(0, 0, Boyut, Boyut + 2), hizalama);

        return resim;
    }
}
