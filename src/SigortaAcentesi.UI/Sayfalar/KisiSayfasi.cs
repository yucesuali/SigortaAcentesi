using DevExpress.Data;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.TableLayout;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Tile;
using SigortaAcentesi.Business.VarlikServisleri;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.UI.Bilesenler;

namespace SigortaAcentesi.UI.Sayfalar;

/// <summary>
/// Müşteri ve temsilci gibi kişileri kart görünümünde listeleyen sayfaların ortak temeli.
/// Her kartta solda baş harflerden oluşan renkli yuvarlak, sağda ad soyad ve üç bilgi alanı bulunur:
/// <code>
/// [AY]  Ayşe Yıldız
///       (bilgi satırı)
///       (sol alt)              (sağ alt)
/// </code>
/// Bilgi alanlarının içeriğini alt sınıf belirler.
/// </summary>
public abstract class KisiSayfasi<T> : TemelListeSayfasi<T> where T : Kisi
{
    private const string AvatarAlani = "KartAvatar";
    private const string BilgiAlani = "KartBilgi";
    private const string SolAltAlani = "KartSolAlt";
    private const string SagAltAlani = "KartSagAlt";

    protected KisiSayfasi(string baslik, TemelServis<T> servis, string aramaIpucu)
        : base(baslik, servis, aramaIpucu)
    {
        HesaplananAlan(AvatarAlani, k => Avatar.Getir(k.BasHarfler, k.Id));
        HesaplananAlan(BilgiAlani, KartBilgiSatiri);
        HesaplananAlan(SolAltAlani, KartSolAlt);
        HesaplananAlan(SagAltAlani, KartSagAlt);
    }

    /// <summary>Ad soyadın altındaki satır (örnek: telefon).</summary>
    protected abstract string KartBilgiSatiri(T kisi);

    /// <summary>Kartın sol alt köşesi (örnek: il).</summary>
    protected abstract string KartSolAlt(T kisi);

    /// <summary>Kartın sağ alt köşesi, vurgulu (örnek: aktif poliçe sayısı).</summary>
    protected abstract string KartSagAlt(T kisi);

    /// <summary>Kart soluk (gri) gösterilsin mi? Örnek: pasif temsilci.</summary>
    protected virtual bool KartSolukMu(T kisi) => false;

    /// <summary>
    /// Kart görünümünü kurar. Alt sınıf kendi işlem çubuğu düğmelerini ekledikten sonra çağırır;
    /// böylece "Kart / Liste" geçişi çubuğun sonunda yer alır.
    /// </summary>
    protected void KartlariOlustur()
    {
        TileView kartlar = KartGorunumuEkle();

        // Tablo yerleşimi: 64 piksellik avatar sütunu + kalan genişlik; üç eşit satır.
        kartlar.TileColumns.Add(new TableColumnDefinition { Length = { Value = 64, Type = TableDefinitionLengthType.Pixel } });
        kartlar.TileColumns.Add(new TableColumnDefinition());
        for (int i = 0; i < 3; i++)
        {
            kartlar.TileRows.Add(new TableRowDefinition());
        }

        kartlar.TileSpans.Add(new TableSpan { RowIndex = 0, ColumnIndex = 0, RowSpan = 3 });

        TileViewItemElement avatar = Oge(kartlar, KartKolonu(AvatarAlani, UnboundColumnType.Object), 0, 0, TileItemContentAlignment.MiddleLeft);
        avatar.ImageOptions.ImageAlignment = TileItemContentAlignment.MiddleLeft;
        avatar.ImageOptions.ImageScaleMode = TileItemImageScaleMode.Squeeze;
        avatar.ImageOptions.ImageSize = new Size(48, 48);

        TileViewItemElement ad = Oge(kartlar, KartKolonu(nameof(Kisi.TamAd)), 1, 0, TileItemContentAlignment.MiddleLeft);
        ad.Appearance.Normal.FontSizeDelta = 2;
        ad.Appearance.Normal.FontStyleDelta = FontStyle.Bold;

        TileViewItemElement bilgi = Oge(kartlar, KartKolonu(BilgiAlani, UnboundColumnType.String), 1, 1, TileItemContentAlignment.MiddleLeft);
        bilgi.Appearance.Normal.ForeColor = DXSkinColors.ForeColors.DisabledText;

        TileViewItemElement solAlt = Oge(kartlar, KartKolonu(SolAltAlani, UnboundColumnType.String), 1, 2, TileItemContentAlignment.MiddleLeft);
        solAlt.Appearance.Normal.ForeColor = DXSkinColors.ForeColors.DisabledText;

        TileViewItemElement sagAlt = Oge(kartlar, KartKolonu(SagAltAlani, UnboundColumnType.String), 1, 2, TileItemContentAlignment.MiddleRight);
        sagAlt.Appearance.Normal.FontStyleDelta = FontStyle.Bold;

        // Soluk kartlar (örnek: pasif temsilci) gri yazıyla çizilir.
        kartlar.ItemCustomize += (_, e) =>
        {
            if (kartlar.GetRow(e.RowHandle) is T kisi && KartSolukMu(kisi))
            {
                foreach (TileItemElement oge in e.Item.Elements)
                {
                    oge.Appearance.Normal.ForeColor = DXSkinColors.ForeColors.DisabledText;
                }
            }
        };
    }

    private static TileViewItemElement Oge(TileView kartlar, GridColumn kolon, int sutun, int satir, TileItemContentAlignment hizalama)
    {
        var oge = new TileViewItemElement
        {
            Column = kolon,
            ColumnIndex = sutun,
            RowIndex = satir,
            TextAlignment = hizalama
        };
        kartlar.TileTemplate.Add(oge);
        return oge;
    }
}
