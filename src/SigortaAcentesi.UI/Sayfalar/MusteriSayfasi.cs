using DevExpress.Data;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using SigortaAcentesi.Business;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.UI.Formlar;

using SigortaAcentesi.UI.Bilesenler;

namespace SigortaAcentesi.UI.Sayfalar;

/// <summary>
/// Müşteriler: kart görünümünde baş harf yuvarlağı, ad soyad, telefon, il ve aktif poliçe sayısı;
/// "Liste" seçilince tablo. Karta çift tıklamak müşteri detayını (poliçeleri ve hasarları) açar.
/// </summary>
public class MusteriSayfasi : KisiSayfasi<Musteri>
{
    private const string AktifPoliceAlani = "AktifPoliceSayisi";

    private readonly Servisler _servisler;

    // Müşteri Id -> aktif poliçe sayısı; her yenilemede servisten tazelenir.
    private Dictionary<int, int> _aktifPoliceSayilari = new();

    public MusteriSayfasi(Servisler servisler)
        : base("Müşteriler", servisler.Musteriler, "Ara (ad, TC kimlik no, telefon, il...)")
    {
        _servisler = servisler;

        Cubuk.DugmeEkle("Detay", Simgeler.Detay, async (_, _) =>
        {
            if (SeciliKayit() is Musteri musteri)
            {
                await DetayiAcAsync(musteri);
            }
            else
            {
                Mesajlar.Uyari(FindForm(), "Lütfen bir müşteri seçin.");
            }
        });

        ListeKolonlariniOlustur();
        KartlariOlustur();
    }

    protected override string ExcelDosyaAdi => "Musteriler";

    protected override async Task<List<Musteri>> KayitlariGetirAsync()
    {
        List<Musteri> musteriler = await _servisler.Musteriler.TumunuGetirAsync();
        _aktifPoliceSayilari = await _servisler.Musteriler.AktifPoliceSayilariAsync();
        return musteriler.OrderBy(m => m.Ad).ThenBy(m => m.Soyad).ToList();
    }

    protected override void KayitlarYuklendi(IReadOnlyList<Musteri> musteriler)
    {
        int policeliSayisi = musteriler.Count(m => AktifPoliceSayisi(m) > 0);
        BilgiEtiketi.Text = $"{musteriler.Count} müşteri     Aktif poliçesi olan: {policeliSayisi}     " +
                            $"Aktif poliçesi olmayan: {musteriler.Count - policeliSayisi}";
    }

    protected override Musteri? DuzenlemeFormunuAc(Musteri? musteri)
    {
        using var form = new MusteriFormu(_servisler.Musteriler, musteri?.Id);
        return form.ShowDialog(FindForm()) == DialogResult.OK ? form.KaydedilenKayit : null;
    }

    protected override string SilmeOnayMesaji(Musteri musteri) =>
        $"{musteri.TamAd} ({musteri.TcKimlikNo}) adlı müşteri silinsin mi?\n\nBu işlem geri alınamaz.";

    /// <summary>Çift tıklama müşteri detayını açar.</summary>
    protected override Task KayitAcAsync(Musteri musteri) => DetayiAcAsync(musteri);

    protected override string KartBilgiSatiri(Musteri musteri) => musteri.TelefonBicimli;

    protected override string KartSolAlt(Musteri musteri) => musteri.Il;

    protected override string KartSagAlt(Musteri musteri) =>
        AktifPoliceSayisi(musteri) is int sayi and > 0 ? $"{sayi} aktif poliçe" : "Aktif poliçe yok";

    private int AktifPoliceSayisi(Musteri musteri) => _aktifPoliceSayilari.GetValueOrDefault(musteri.Id);

    private async Task DetayiAcAsync(Musteri musteri)
    {
        using var detay = new MusteriDetayFormu(_servisler, musteri.Id);
        detay.ShowDialog(FindForm());
        if (detay.MusteriDegisti)
        {
            await YenileAsync(musteri.Id);
        }
    }

    private void ListeKolonlariniOlustur()
    {
        GridColumn ad = Kolon(nameof(Kisi.TamAd), "Ad Soyad", 150);
        Kolon(nameof(Musteri.TcKimlikNo), "TC Kimlik No", 105);
        Kolon(nameof(Kisi.TelefonBicimli), "Telefon", 110);
        Kolon(nameof(Kisi.Eposta), "E-posta", 170);
        KolonBicimi.Tarih(Kolon(nameof(Musteri.DogumTarihi), "Doğum Tarihi", 90));
        Kolon(nameof(Musteri.Yas), "Yaş", 50);
        Kolon(nameof(Musteri.Il), "İl", 90);
        GridColumn aktifPolice = HesaplananKolon(AktifPoliceAlani, "Aktif Poliçe", 85, UnboundColumnType.Integer,
            m => AktifPoliceSayisi(m));

        ad.Summary.Add(SummaryItemType.Count, ad.FieldName, "{0} müşteri");
        aktifPolice.Summary.Add(SummaryItemType.Sum, aktifPolice.FieldName, "{0}");
    }
}
