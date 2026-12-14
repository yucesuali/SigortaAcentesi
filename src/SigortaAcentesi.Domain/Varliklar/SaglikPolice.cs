using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Yardimcilar;

namespace SigortaAcentesi.Domain.Varliklar;

/// <summary>
/// Özel sağlık sigortası poliçesi.
/// Prim = taban prim × sigortalının yaş katsayısı × kapsam çarpanı.
/// </summary>
public class SaglikPolice : Police
{
    private const decimal TabanPrim = 9_000m;

    private static readonly Dictionary<KapsamTuru, decimal> KapsamCarpanlari = new()
    {
        [KapsamTuru.Yatarak] = 1.00m,
        [KapsamTuru.AyaktaVeYatarak] = 1.65m,
        [KapsamTuru.Tamamlayici] = 0.55m
    };

    private int _sigortaliYasi;

    public int SigortaliYasi
    {
        get => _sigortaliYasi;
        set => _sigortaliYasi = Kontrol.Aralikta(value, 0, 100, nameof(SigortaliYasi), "Sigortalının yaşı");
    }

    public KapsamTuru KapsamTuru { get; set; } = KapsamTuru.Yatarak;

    public override PoliceTuru PoliceTuru => PoliceTuru.Saglik;

    public override decimal PrimHesapla()
    {
        decimal yasKatsayisi = SigortaliYasi switch
        {
            < 18 => 0.70m,
            < 30 => 1.00m,
            < 40 => 1.25m,
            < 50 => 1.60m,
            < 60 => 2.10m,
            _ => 2.80m
        };

        return Math.Round(TabanPrim * yasKatsayisi * KapsamCarpanlari[KapsamTuru], 2);
    }

    public override string OzetBilgi() => $"{SigortaliYasi} yaş, {KapsamTuru.Metin()}";

    /// <summary>Sigortalının yaşı her yıl değiştiği için yenilemede kapsam türü karşılaştırılır.</summary>
    protected override string YenilemeAnahtari() => KapsamTuru.ToString();

    /// <summary>Yenilemede sigortalı, iki dönem arasındaki yıl farkı kadar yaşlanır; prim yeni yaşla hesaplanır.</summary>
    protected override void YenilemeyeHazirla(Police onceki)
    {
        int gecenYil = Math.Max(0, BaslangicTarihi.Year - onceki.BaslangicTarihi.Year);
        SigortaliYasi = Math.Min(100, SigortaliYasi + gecenYil);
    }
}
