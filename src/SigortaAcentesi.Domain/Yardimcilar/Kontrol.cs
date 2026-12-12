using System.Text.RegularExpressions;
using SigortaAcentesi.Domain.Exceptions;

namespace SigortaAcentesi.Domain.Yardimcilar;

/// <summary>
/// Property setter'larında tekrar eden doğrulamalar.
/// Değer geçersizse GecersizVeriException fırlatır, geçerliyse temizlenmiş değeri döndürür.
/// </summary>
public static class Kontrol
{
    // Türk plakası: il kodu (01-81) + 1-3 harf + 2-4 rakam. Örnek: 23 ABC 123
    private static readonly Regex PlakaDeseni = new(@"^(0[1-9]|[1-7][0-9]|8[01])([A-Z]{1,3})([0-9]{2,4})$");

    public static string ZorunluMetin(string? deger, string alanAdi, string etiket, int enFazlaUzunluk)
    {
        if (string.IsNullOrWhiteSpace(deger))
        {
            throw new GecersizVeriException(alanAdi, $"{etiket} boş bırakılamaz.");
        }

        string temiz = deger.Trim();
        if (temiz.Length > enFazlaUzunluk)
        {
            throw new GecersizVeriException(alanAdi, $"{etiket} en fazla {enFazlaUzunluk} karakter olabilir.");
        }

        return temiz;
    }

    public static decimal Pozitif(decimal deger, string alanAdi, string etiket)
    {
        if (deger <= 0)
        {
            throw new GecersizVeriException(alanAdi, $"{etiket} sıfırdan büyük olmalıdır.");
        }

        return deger;
    }

    public static int Aralikta(int deger, int enAz, int enCok, string alanAdi, string etiket)
    {
        if (deger < enAz || deger > enCok)
        {
            throw new GecersizVeriException(alanAdi, $"{etiket} {enAz} ile {enCok} arasında olmalıdır.");
        }

        return deger;
    }

    public static decimal Aralikta(decimal deger, decimal enAz, decimal enCok, string alanAdi, string etiket)
    {
        if (deger < enAz || deger > enCok)
        {
            throw new GecersizVeriException(alanAdi, $"{etiket} {enAz} ile {enCok} arasında olmalıdır.");
        }

        return deger;
    }

    public static DateTime GelecekteOlamaz(DateTime deger, string alanAdi, string etiket)
    {
        if (deger.Date > DateTime.Today)
        {
            throw new GecersizVeriException(alanAdi, $"{etiket} bugünden sonra olamaz.");
        }

        return deger.Date;
    }

    /// <summary>Plakayı doğrular ve "23 ABC 123" biçimine getirir.</summary>
    public static string Plaka(string? deger, string alanAdi)
    {
        string bitisik = new string(ZorunluMetin(deger, alanAdi, "Plaka", 12)
            .Where(c => !char.IsWhiteSpace(c))
            .ToArray())
            .ToUpperInvariant();

        Match eslesme = PlakaDeseni.Match(bitisik);
        if (!eslesme.Success)
        {
            throw new GecersizVeriException(alanAdi, "Plaka geçersiz. Örnek: 23 ABC 123");
        }

        return $"{eslesme.Groups[1].Value} {eslesme.Groups[2].Value} {eslesme.Groups[3].Value}";
    }
}
