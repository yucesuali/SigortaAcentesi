using DevExpress.Data;
using DevExpress.XtraGrid.Columns;
using SigortaAcentesi.Business;
using SigortaAcentesi.Business.VarlikServisleri;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.Domain.Yardimcilar;
using SigortaAcentesi.UI.Bilesenler;
using SigortaAcentesi.UI.Formlar;

namespace SigortaAcentesi.UI.Sayfalar;

/// <summary>
/// Hasar dosyaları: tüm poliçelerin hasarları, en yeni önce. Durum sütunu renkli etiket olarak çizilir
/// (İnceleniyor / Onaylandı / Reddedildi). Ekleme, düzenleme ve silme HasarFormu ile, ortak akışlar
/// TemelListeSayfasi'ndan gelir.
/// </summary>
public class HasarSayfasi : TemelListeSayfasi<HasarKaydi>
{
    private readonly Servisler _servisler;

    public HasarSayfasi(Servisler servisler)
        : base("Hasar Dosyaları", servisler.Hasarlar, "Ara (poliçe no, müşteri, açıklama...)")
    {
        _servisler = servisler;
        KolonlariOlustur();
    }

    protected override string ExcelDosyaAdi => "HasarDosyalari";

    protected override HasarKaydi? DuzenlemeFormunuAc(HasarKaydi? hasar)
    {
        using var form = new HasarFormu(_servisler, hasar?.Id);
        return form.ShowDialog(FindForm()) == DialogResult.OK ? form.KaydedilenKayit : null;
    }

    protected override string SilmeOnayMesaji(HasarKaydi hasar) =>
        $"{hasar.Police?.PoliceNo} numaralı poliçeye ait {hasar.HasarTarihi:dd.MM.yyyy} tarihli hasar dosyası silinsin mi?\n\n" +
        $"\"{hasar.Aciklama}\"\n\nBu işlem geri alınamaz.";

    protected override void KayitlarYuklendi(IReadOnlyList<HasarKaydi> hasarlar)
    {
        Dictionary<HasarDurumu, int> sayilar = HasarServisi.DurumaGoreSayilar(hasarlar);
        string durumlar = string.Join("     ", sayilar.Select(s => $"{s.Key.Metin()}: {s.Value}"));
        BilgiEtiketi.Text = $"{hasarlar.Count} hasar dosyası     {durumlar}     " +
                            $"Toplam ödenen: {hasarlar.Sum(h => h.OdenenTutar):n2} ₺";
    }

    private void KolonlariOlustur()
    {
        GridColumn durum = Kolon(nameof(HasarKaydi.Durum), "Durum", 115);
        HasarDurumEtiketi.Uygula(Liste, durum);
        durum.Fixed = FixedStyle.Left;

        GridColumn policeNo = Kolon($"{nameof(HasarKaydi.Police)}.{nameof(Police.PoliceNo)}", "Poliçe No", 110);
        Kolon($"{nameof(HasarKaydi.Police)}.{nameof(Police.TurAdi)}", "Tür", 70);
        Kolon($"{nameof(HasarKaydi.Police)}.{nameof(Police.Musteri)}.{nameof(Musteri.TamAd)}", "Müşteri", 140);
        GridColumn tarih = KolonBicimi.Tarih(Kolon(nameof(HasarKaydi.HasarTarihi), "Hasar Tarihi", 90));
        Kolon(nameof(HasarKaydi.Aciklama), "Açıklama", 360);
        GridColumn talep = KolonBicimi.Para(Kolon(nameof(HasarKaydi.TalepEdilenTutar), "Talep Edilen", 115));
        GridColumn odenen = KolonBicimi.Para(Kolon(nameof(HasarKaydi.OdenenTutar), "Ödenen", 115));

        tarih.SortOrder = ColumnSortOrder.Descending;
        policeNo.Summary.Add(SummaryItemType.Count, policeNo.FieldName, "{0} dosya");
        talep.Summary.Add(SummaryItemType.Sum, talep.FieldName, "{0:n2} ₺");
        odenen.Summary.Add(SummaryItemType.Sum, odenen.FieldName, "{0:n2} ₺");
    }
}
