using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Yardimcilar;

namespace SigortaAcentesi.Domain.Varliklar;

/// <summary>
/// Aracın kendisini güvence altına alan kasko poliçesi.
/// Prim = araç değeri × oran; araç yaşlandıkça oran artar.
/// </summary>
public class KaskoPolice : Police
{
    private string _plaka = string.Empty;
    private string _markaModel = string.Empty;
    private int _modelYili;
    private decimal _aracDegeri;

    public string Plaka
    {
        get => _plaka;
        set => _plaka = Kontrol.Plaka(value, nameof(Plaka));
    }

    public string MarkaModel
    {
        get => _markaModel;
        set => _markaModel = Kontrol.ZorunluMetin(value, nameof(MarkaModel), "Marka / model", 60);
    }

    public int ModelYili
    {
        get => _modelYili;
        set => _modelYili = Kontrol.Aralikta(value, 1950, DateTime.Today.Year + 1, nameof(ModelYili), "Model yılı");
    }

    public decimal AracDegeri
    {
        get => _aracDegeri;
        set => _aracDegeri = Kontrol.Pozitif(value, nameof(AracDegeri), "Araç değeri");
    }

    public int AracYasi => Math.Max(0, DateTime.Today.Year - ModelYili);

    public override PoliceTuru PoliceTuru => PoliceTuru.Kasko;

    public override decimal PrimHesapla()
    {
        if (AracDegeri <= 0)
        {
            throw new GecersizVeriException(nameof(AracDegeri), "Prim hesaplamak için araç değeri girilmelidir.");
        }

        if (ModelYili == 0)
        {
            throw new GecersizVeriException(nameof(ModelYili), "Prim hesaplamak için model yılı girilmelidir.");
        }

        decimal oran = AracYasi switch
        {
            <= 3 => 0.020m,
            <= 7 => 0.025m,
            <= 12 => 0.030m,
            _ => 0.035m
        };

        return Math.Round(AracDegeri * oran, 2);
    }

    public override string OzetBilgi() => $"{Plaka} - {MarkaModel} ({ModelYili})";
}
