namespace SigortaAcentesi.Domain.Modeller;

/// <summary>Müşteriye gönderilecek yenileme hatırlatması: kısa SMS ve konu satırlı e-posta.</summary>
public class HatirlatmaMesaji
{
    public required string Sms { get; init; }

    public required string EpostaKonusu { get; init; }

    public required string EpostaMetni { get; init; }
}
