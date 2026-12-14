using DevExpress.Data;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.UI.Bilesenler;

/// <summary>
/// Detay pencerelerindeki salt okunur hasar tablosunun kolonları (müşteri detayı ve poliçe detayı ortak kullanır).
/// Durum sütunu renkli etiket olarak çizilir.
/// </summary>
public static class HasarTablosu
{
    /// <param name="policeNoGoster">Birden çok poliçenin hasarları listeleniyorsa poliçe numarası da gösterilir.</param>
    public static void KolonlariKur(GridView v, bool policeNoGoster)
    {
        GridColumn durum = Tablolar.Kolon(v, nameof(HasarKaydi.Durum), "Durum", 110);
        HasarDurumEtiketi.Uygula(v, durum);

        GridColumn sayilan = durum;
        if (policeNoGoster)
        {
            sayilan = Tablolar.Kolon(v, $"{nameof(HasarKaydi.Police)}.{nameof(Police.PoliceNo)}", "Poliçe No", 105);
        }

        KolonBicimi.Tarih(Tablolar.Kolon(v, nameof(HasarKaydi.HasarTarihi), "Hasar Tarihi", 90));
        Tablolar.Kolon(v, nameof(HasarKaydi.Aciklama), "Açıklama", 300);
        GridColumn talep = KolonBicimi.Para(Tablolar.Kolon(v, nameof(HasarKaydi.TalepEdilenTutar), "Talep Edilen", 110));
        GridColumn odenen = KolonBicimi.Para(Tablolar.Kolon(v, nameof(HasarKaydi.OdenenTutar), "Ödenen", 110));

        sayilan.Summary.Add(SummaryItemType.Count, sayilan.FieldName, "{0} hasar");
        talep.Summary.Add(SummaryItemType.Sum, talep.FieldName, "{0:n2} ₺");
        odenen.Summary.Add(SummaryItemType.Sum, odenen.FieldName, "{0:n2} ₺");
    }
}
