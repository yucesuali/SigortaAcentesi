using DevExpress.Data;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using SigortaAcentesi.Business;
using SigortaAcentesi.Business.Raporlar;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.UI.Formlar;

using SigortaAcentesi.UI.Bilesenler;

namespace SigortaAcentesi.UI.Sayfalar;

/// <summary>
/// Temsilciler: kart görünümünde baş harf yuvarlağı, ad soyad, komisyon ve telefon, poliçe sayısı ve
/// bu yıl üretilen toplam prim. Pasif temsilcilerin kartı gri görünür. "Liste" seçilince tablo.
/// </summary>
public class TemsilciSayfasi : KisiSayfasi<Temsilci>
{
    private const string DurumAlani = "DurumMetni";
    private const string PoliceSayisiAlani = "PoliceSayisi";
    private const string YilPrimiAlani = "YilPrimi";

    private readonly Servisler _servisler;
    private readonly int _yil = DateTime.Today.Year;

    // Temsilci Id -> üretim özeti; her yenilemede servisten tazelenir.
    private Dictionary<int, TemsilciUretimi> _uretimler = new();

    public TemsilciSayfasi(Servisler servisler)
        : base("Temsilciler", servisler.Temsilciler, "Ara (ad, telefon, e-posta...)")
    {
        _servisler = servisler;
        ListeKolonlariniOlustur();
        KartlariOlustur();
    }

    protected override string ExcelDosyaAdi => "Temsilciler";

    protected override async Task<List<Temsilci>> KayitlariGetirAsync()
    {
        List<Temsilci> temsilciler = await _servisler.Temsilciler.TumunuGetirAsync();
        _uretimler = await _servisler.Temsilciler.UretimBilgileriAsync(_yil);

        // Aktifler önce, kendi içinde bu yıl en çok prim üreten önce.
        return temsilciler
            .OrderByDescending(t => t.AktifMi)
            .ThenByDescending(t => Uretim(t).YilPrimi)
            .ToList();
    }

    protected override void KayitlarYuklendi(IReadOnlyList<Temsilci> temsilciler)
    {
        decimal toplamPrim = temsilciler.Sum(t => Uretim(t).YilPrimi);
        BilgiEtiketi.Text = $"{temsilciler.Count} temsilci     Aktif: {temsilciler.Count(t => t.AktifMi)}     " +
                            $"{_yil} yılında üretilen toplam prim: {toplamPrim:n2} ₺";
    }

    protected override Temsilci? DuzenlemeFormunuAc(Temsilci? temsilci)
    {
        using var form = new TemsilciFormu(_servisler.Temsilciler, temsilci?.Id);
        return form.ShowDialog(FindForm()) == DialogResult.OK ? form.KaydedilenKayit : null;
    }

    protected override string SilmeOnayMesaji(Temsilci temsilci) =>
        $"{temsilci.TamAd} adlı temsilci silinsin mi?\n\nBu işlem geri alınamaz.";

    protected override string KartBilgiSatiri(Temsilci temsilci) =>
        $"Komisyon %{temsilci.KomisyonOrani:0.##}   ·   {temsilci.TelefonBicimli}";

    protected override string KartSolAlt(Temsilci temsilci)
    {
        int sayi = Uretim(temsilci).PoliceSayisi;
        string policeler = sayi > 0 ? $"{sayi} poliçe" : "Poliçe yok";
        return temsilci.AktifMi ? policeler : $"{policeler}   (pasif)";
    }

    protected override string KartSagAlt(Temsilci temsilci) => $"{_yil}: {Uretim(temsilci).YilPrimi:n0} ₺";

    protected override bool KartSolukMu(Temsilci temsilci) => !temsilci.AktifMi;

    private TemsilciUretimi Uretim(Temsilci temsilci) =>
        _uretimler.GetValueOrDefault(temsilci.Id) ?? TemsilciUretimi.Bos;

    private void ListeKolonlariniOlustur()
    {
        GridColumn ad = Kolon(nameof(Kisi.TamAd), "Ad Soyad", 150);
        Kolon(nameof(Kisi.TelefonBicimli), "Telefon", 110);
        Kolon(nameof(Kisi.Eposta), "E-posta", 170);
        KolonBicimi.Yuzde(Kolon(nameof(Temsilci.KomisyonOrani), "Komisyon %", 80));
        KolonBicimi.Tarih(Kolon(nameof(Temsilci.IseBaslamaTarihi), "İşe Başlama", 90));
        HesaplananKolon(DurumAlani, "Durum", 65, UnboundColumnType.String, t => t.AktifMi ? "Aktif" : "Pasif");
        GridColumn policeSayisi = HesaplananKolon(PoliceSayisiAlani, "Poliçe", 60, UnboundColumnType.Integer,
            t => Uretim(t).PoliceSayisi);
        GridColumn yilPrimi = HesaplananKolon(YilPrimiAlani, $"{_yil} Primi", 120, UnboundColumnType.Decimal,
            t => Uretim(t).YilPrimi);
        KolonBicimi.Para(yilPrimi);

        ad.Summary.Add(SummaryItemType.Count, ad.FieldName, "{0} temsilci");
        policeSayisi.Summary.Add(SummaryItemType.Sum, policeSayisi.FieldName, "{0}");
        yilPrimi.Summary.Add(SummaryItemType.Sum, yilPrimi.FieldName, "{0:n2} ₺");
    }
}
