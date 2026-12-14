namespace SigortaAcentesi.Business.YapayZeka;

/// <summary>Yapay zekanın hatırlatma mesajı için döndürdüğü JSON'un ham hali.</summary>
internal class HatirlatmaYaniti
{
    public string? Sms { get; set; }

    public string? EpostaKonusu { get; set; }

    public string? EpostaMetni { get; set; }
}
