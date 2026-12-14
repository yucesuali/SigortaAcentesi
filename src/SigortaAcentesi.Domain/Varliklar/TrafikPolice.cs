using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Yardimcilar;

namespace SigortaAcentesi.Domain.Varliklar;

/// <summary>
/// Zorunlu trafik sigortası poliçesi.
/// Prim = araç tipinin taban primi × hasarsızlık kademesinin katsayısı.
/// </summary>
public class TrafikPolice : Police
{
    public const int EnDusukKademe = 0;
    public const int EnYuksekKademe = 7;

    private static readonly Dictionary<AracTipi, decimal> TabanPrimler = new()
    {
        [AracTipi.Otomobil] = 7_500m,
        [AracTipi.Motosiklet] = 2_500m,
        [AracTipi.Kamyonet] = 9_500m,
        [AracTipi.Minibus] = 12_000m,
        [AracTipi.Kamyon] = 15_000m,
        [AracTipi.Otobus] = 16_500m
    };

    // Kademe 0: hasarlı / ilk kez sigortalanan, kademe 7: uzun süredir hasarsız (en çok indirim).
    private static readonly Dictionary<int, decimal> KademeKatsayilari = new()
    {
        [0] = 1.35m,
        [1] = 1.20m,
        [2] = 1.10m,
        [3] = 1.00m,
        [4] = 0.90m,
        [5] = 0.80m,
        [6] = 0.70m,
        [7] = 0.60m
    };

    private string _plaka = string.Empty;
    private int _hasarsizlikKademesi = 3;

    public string Plaka
    {
        get => _plaka;
        set => _plaka = Kontrol.Plaka(value, nameof(Plaka));
    }

    public AracTipi AracTipi { get; set; } = AracTipi.Otomobil;

    /// <summary>0 (en kötü) ile 7 (en iyi) arasında hasarsızlık kademesi.</summary>
    public int HasarsizlikKademesi
    {
        get => _hasarsizlikKademesi;
        set => _hasarsizlikKademesi = Kontrol.Aralikta(value, EnDusukKademe, EnYuksekKademe, nameof(HasarsizlikKademesi), "Hasarsızlık kademesi");
    }

    public override PoliceTuru PoliceTuru => PoliceTuru.Trafik;

    public override decimal PrimHesapla() =>
        Math.Round(TabanPrimler[AracTipi] * KademeKatsayilari[HasarsizlikKademesi], 2);

    public override string OzetBilgi() => $"{Plaka} - {AracTipi.Metin()}, {HasarsizlikKademesi}. kademe";

    /// <summary>Kademe yıldan yıla değiştiği için yenilemede aracı plaka tanımlar.</summary>
    protected override string YenilemeAnahtari() => Plaka;

    /// <summary>
    /// Yenilemede hasarsızlık kademesi güncellenir: önceki dönemde onaylanan hasar varsa bir kademe düşer,
    /// yoksa bir kademe yükselir (0 ile 7 arasında kalır).
    /// </summary>
    protected override void YenilemeyeHazirla(Police onceki)
    {
        bool hasarliDonem = onceki.Hasarlar.Any(h => h.Durum == HasarDurumu.Onaylandi);
        HasarsizlikKademesi = hasarliDonem
            ? Math.Max(EnDusukKademe, HasarsizlikKademesi - 1)
            : Math.Min(EnYuksekKademe, HasarsizlikKademesi + 1);
    }
}
