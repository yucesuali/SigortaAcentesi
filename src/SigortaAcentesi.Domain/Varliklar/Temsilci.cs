using SigortaAcentesi.Domain.Yardimcilar;

namespace SigortaAcentesi.Domain.Varliklar;

/// <summary>Poliçeleri düzenleyen ve sattığı poliçelerden komisyon alan acente temsilcisi.</summary>
public class Temsilci : Kisi
{
    private decimal _komisyonOrani;
    private DateTime _iseBaslamaTarihi;

    /// <summary>Yüzde olarak komisyon oranı (0-100).</summary>
    public decimal KomisyonOrani
    {
        get => _komisyonOrani;
        set => _komisyonOrani = Kontrol.Aralikta(value, 0m, 100m, nameof(KomisyonOrani), "Komisyon oranı");
    }

    public DateTime IseBaslamaTarihi
    {
        get => _iseBaslamaTarihi;
        set => _iseBaslamaTarihi = Kontrol.GelecekteOlamaz(value, nameof(IseBaslamaTarihi), "İşe başlama tarihi");
    }

    public bool AktifMi { get; set; } = true;

    public List<Police> Policeler { get; set; } = [];

    public override string Rol => "Temsilci";

    public override string RaporSatiri() => $"{base.RaporSatiri()} | Komisyon: %{KomisyonOrani:0.##}";
}
