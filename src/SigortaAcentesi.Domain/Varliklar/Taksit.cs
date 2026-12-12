using SigortaAcentesi.Domain.Yardimcilar;

namespace SigortaAcentesi.Domain.Varliklar;

/// <summary>Poliçe priminin bir taksiti.</summary>
public class Taksit : Varlik
{
    private int _taksitNo;
    private decimal _tutar;
    private DateTime? _odemeTarihi;

    public int PoliceId { get; set; }

    public Police? Police { get; set; }

    public int TaksitNo
    {
        get => _taksitNo;
        set => _taksitNo = Kontrol.Aralikta(value, 1, 36, nameof(TaksitNo), "Taksit numarası");
    }

    public DateTime VadeTarihi { get; set; }

    public decimal Tutar
    {
        get => _tutar;
        set => _tutar = Kontrol.Pozitif(value, nameof(Tutar), "Taksit tutarı");
    }

    public bool OdendiMi { get; set; }

    public DateTime? OdemeTarihi
    {
        get => _odemeTarihi;
        set => _odemeTarihi = value is null
            ? null
            : Kontrol.GelecekteOlamaz(value.Value, nameof(OdemeTarihi), "Ödeme tarihi");
    }

    /// <summary>Ödenmemiş ve vadesi geçmişse gecikmiştir.</summary>
    public bool GecikmisMi => !OdendiMi && VadeTarihi.Date < DateTime.Today;

    public void OdendiOlarakIsaretle(DateTime odemeTarihi)
    {
        OdemeTarihi = odemeTarihi;
        OdendiMi = true;
    }

    public void OdemeyiGeriAl()
    {
        OdendiMi = false;
        OdemeTarihi = null;
    }
}
