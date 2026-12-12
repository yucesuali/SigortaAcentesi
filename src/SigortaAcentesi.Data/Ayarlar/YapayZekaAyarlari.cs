namespace SigortaAcentesi.Data.Ayarlar;

/// <summary>appsettings.json içindeki "YapayZeka" bölümü.</summary>
public class YapayZekaAyarlari
{
    /// <summary>appsettings.ornek.json dosyasındaki yer tutucu; gerçek anahtar sayılmaz.</summary>
    public const string OrnekAnahtar = "BURAYA_GEMINI_API_ANAHTARINIZI_YAZIN";

    public string Saglayici { get; set; } = "gemini";

    public string ApiAnahtari { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public string BaseUrl { get; set; } = string.Empty;

    public int ZamanAsimiSaniye { get; set; } = 45;

    public bool AnahtarGirilmisMi =>
        !string.IsNullOrWhiteSpace(ApiAnahtari) && ApiAnahtari != OrnekAnahtar;
}
