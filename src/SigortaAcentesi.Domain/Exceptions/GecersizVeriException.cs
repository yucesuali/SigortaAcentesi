namespace SigortaAcentesi.Domain.Exceptions;

/// <summary>
/// Bir özelliğe geçersiz değer atanmaya çalışıldığında fırlatılır.
/// AlanAdi, hatanın formda hangi alanın yanında gösterileceğini belirtir.
/// </summary>
public class GecersizVeriException : SigortaAcentesiException
{
    public GecersizVeriException(string alanAdi, string mesaj)
        : base(mesaj)
    {
        AlanAdi = alanAdi;
    }

    /// <summary>Hatalı özelliğin adı (örnek: "TcKimlikNo").</summary>
    public string AlanAdi { get; }
}
