using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Yardimcilar;

namespace SigortaAcentesi.Domain.Varliklar;

/// <summary>
/// Konut (ev) sigortası poliçesi.
/// Prim = bina değeri × oran; 30 yaşından eski binalarda prim artırılır.
/// </summary>
public class KonutPolice : Police
{
    private const decimal TemelOran = 0.0012m;      // binde 1,2
    private const int EskiBinaYasi = 30;
    private const decimal EskiBinaCarpani = 1.25m;  // %25 artış

    private string _adres = string.Empty;
    private int _metrekare;
    private int _yapiYili;
    private decimal _binaDegeri;

    public string Adres
    {
        get => _adres;
        set => _adres = Kontrol.ZorunluMetin(value, nameof(Adres), "Adres", 250);
    }

    public int Metrekare
    {
        get => _metrekare;
        set => _metrekare = Kontrol.Aralikta(value, 10, 10_000, nameof(Metrekare), "Metrekare");
    }

    public int YapiYili
    {
        get => _yapiYili;
        set => _yapiYili = Kontrol.Aralikta(value, 1900, DateTime.Today.Year, nameof(YapiYili), "Yapı yılı");
    }

    public decimal BinaDegeri
    {
        get => _binaDegeri;
        set => _binaDegeri = Kontrol.Pozitif(value, nameof(BinaDegeri), "Bina değeri");
    }

    public int BinaYasi => Math.Max(0, DateTime.Today.Year - YapiYili);

    public override PoliceTuru PoliceTuru => PoliceTuru.Konut;

    public override decimal PrimHesapla()
    {
        if (BinaDegeri <= 0)
        {
            throw new GecersizVeriException(nameof(BinaDegeri), "Prim hesaplamak için bina değeri girilmelidir.");
        }

        if (YapiYili == 0)
        {
            throw new GecersizVeriException(nameof(YapiYili), "Prim hesaplamak için yapı yılı girilmelidir.");
        }

        decimal prim = BinaDegeri * TemelOran;
        if (BinaYasi > EskiBinaYasi)
        {
            prim *= EskiBinaCarpani;
        }

        return Math.Round(prim, 2);
    }

    public override string OzetBilgi() => $"{Metrekare} m², {YapiYili} yapımı - {Adres}";
}
