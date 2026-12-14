using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.Utils.Drawing;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Yardimcilar;

namespace SigortaAcentesi.UI.Bilesenler;

/// <summary>
/// Grid'de hasar durumu kolonunu düz metin yerine yuvarlak köşeli renkli etiket olarak çizer:
/// İnceleniyor turuncu, Onaylandı yeşil, Reddedildi kırmızı. Renkler DXSkinColors'tan alınır,
/// böylece açık ve koyu temada temanın kendi uyarı/başarı/tehlike tonları kullanılır.
/// Kolonun değeri HasarDurumu olmalıdır (veri kaynağındaki "Durum" alanı).
/// </summary>
public static class HasarDurumEtiketi
{
    private static readonly Dictionary<HasarDurumu, Func<Color>> Renkler = new()
    {
        [HasarDurumu.Inceleniyor] = () => DXSkinColors.FillColors.Warning,
        [HasarDurumu.Onaylandi] = () => DXSkinColors.FillColors.Success,
        [HasarDurumu.Reddedildi] = () => DXSkinColors.FillColors.Danger
    };

    public static void Uygula(GridView gorunum, GridColumn kolon)
    {
        // Sıralama ve otomatik filtre Türkçe metne göre çalışsın.
        kolon.OptionsColumn.AllowEdit = false;
        gorunum.CustomColumnDisplayText += (_, e) =>
        {
            if (e.Column == kolon && e.Value is HasarDurumu durum)
            {
                e.DisplayText = durum.Metin();
            }
        };

        gorunum.CustomDrawCell += (_, e) =>
        {
            if (e.Column == kolon && e.CellValue is HasarDurumu durum)
            {
                Ciz(gorunum, e, durum);
            }
        };
    }

    private static void Ciz(GridView gorunum, RowCellCustomDrawEventArgs e, HasarDurumu durum)
    {
        // Önce hücrenin kendi arka planı (seçili satır rengi dahil) metinsiz çizilir.
        string metin = durum.Metin();
        e.DisplayText = string.Empty;
        e.DefaultDraw();

        Font yazi = e.Appearance.GetFont();
        Size metinBoyutu = Size.Ceiling(e.Cache.CalcTextSize(metin, yazi));
        int yukseklik = Math.Min(e.Bounds.Height - 4, metinBoyutu.Height + 6);
        var etiket = new Rectangle(
            e.Bounds.X + 6,
            e.Bounds.Y + (e.Bounds.Height - yukseklik) / 2,
            Math.Min(e.Bounds.Width - 12, metinBoyutu.Width + 18),
            yukseklik);

        SmoothingMode onceki = e.Cache.SmoothingMode;
        e.Cache.SmoothingMode = SmoothingMode.AntiAlias;
        e.Cache.FillRoundedRectangle(Renkler[durum](), etiket, new CornerRadius(yukseklik / 2));

        // Seçili satırın arka planı etiketle aynı tonda olabilir; beyaz çerçeve etiketi ayırır.
        if (gorunum.IsRowSelected(e.RowHandle) || gorunum.FocusedRowHandle == e.RowHandle)
        {
            e.Cache.DrawRoundedRectangle(Color.White, 1, etiket, new CornerRadius(yukseklik / 2));
        }

        e.Cache.SmoothingMode = onceki;

        using var bicim = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter,
            FormatFlags = StringFormatFlags.NoWrap
        };
        e.Cache.DrawString(metin, yazi, Color.White, etiket, bicim);
        e.Handled = true;
    }
}
