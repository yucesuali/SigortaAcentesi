using System.Text.RegularExpressions;
using SigortaAcentesi.Domain.Arayuzler;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Yardimcilar;

namespace SigortaAcentesi.Domain.Varliklar;

/// <summary>
/// Müşteri ve temsilcinin ortak bilgilerini tutan soyut sınıf.
/// Kisi'den doğrudan nesne üretilemez; her alt sınıf kendi Rol'ünü tanımlar.
/// </summary>
public abstract class Kisi : Varlik, IRaporlanabilir
{
    // Harfle başlar; harf, boşluk, kesme, tire ve nokta içerebilir. \p{L} Türkçe harfleri de kapsar.
    private static readonly Regex AdDeseni = new(@"^\p{L}[\p{L} '\-\.]*$");
    private static readonly Regex EpostaDeseni = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    private string _ad = string.Empty;
    private string _soyad = string.Empty;
    private string _telefon = string.Empty;
    private string? _eposta;

    public string Ad
    {
        get => _ad;
        set => _ad = IsimDogrula(value, nameof(Ad), "Ad");
    }

    public string Soyad
    {
        get => _soyad;
        set => _soyad = IsimDogrula(value, nameof(Soyad), "Soyad");
    }

    /// <summary>Başında 0 olan 11 haneli numara olarak saklanır (örnek: 05321234567).</summary>
    public string Telefon
    {
        get => _telefon;
        set
        {
            string girilen = Kontrol.ZorunluMetin(value, nameof(Telefon), "Telefon", 20);
            string rakamlar = new string(girilen.Where(c => c is not (' ' or '-' or '(' or ')')).ToArray());

            if (!rakamlar.All(char.IsDigit))
            {
                throw new GecersizVeriException(nameof(Telefon), "Telefon numarası sadece rakam içerebilir.");
            }

            if (rakamlar.Length == 10)
            {
                rakamlar = "0" + rakamlar;
            }

            if (rakamlar.Length != 11 || rakamlar[0] != '0')
            {
                throw new GecersizVeriException(nameof(Telefon), "Telefon numarası 10 veya 11 haneli olmalıdır. Örnek: 0532 123 45 67");
            }

            _telefon = rakamlar;
        }
    }

    /// <summary>İsteğe bağlı; boş bırakılırsa null saklanır.</summary>
    public string? Eposta
    {
        get => _eposta;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _eposta = null;
                return;
            }

            string temiz = value.Trim();
            if (temiz.Length > 100 || !EpostaDeseni.IsMatch(temiz))
            {
                throw new GecersizVeriException(nameof(Eposta), "E-posta adresi geçersiz. Örnek: ad.soyad@ornek.com");
            }

            _eposta = temiz;
        }
    }

    public string TamAd => $"{Ad} {Soyad}";

    /// <summary>Ad ve soyadın ilk harfleri (örnek: "Ayşe Yıldız" -> "AY"); kart görünümündeki yuvarlakta kullanılır.</summary>
    public string BasHarfler
    {
        get
        {
            var tr = new System.Globalization.CultureInfo("tr-TR");
            string ad = Ad.Length > 0 ? Ad[..1] : string.Empty;
            string soyad = Soyad.Length > 0 ? Soyad[..1] : string.Empty;
            return (ad + soyad).ToUpper(tr);
        }
    }

    /// <summary>Telefonun okunaklı biçimi (örnek: 0532 123 45 67).</summary>
    public string TelefonBicimli =>
        Telefon.Length == 11
            ? $"{Telefon[..4]} {Telefon[4..7]} {Telefon[7..9]} {Telefon[9..]}"
            : Telefon;

    /// <summary>Kişinin sistemdeki rolü ("Müşteri", "Temsilci").</summary>
    public abstract string Rol { get; }

    public virtual string RaporSatiri() => $"{Rol}: {TamAd} | Tel: {Telefon}";

    public override string ToString() => TamAd;

    private static string IsimDogrula(string? deger, string alanAdi, string etiket)
    {
        string temiz = Kontrol.ZorunluMetin(deger, alanAdi, etiket, 50);
        if (!AdDeseni.IsMatch(temiz))
        {
            throw new GecersizVeriException(alanAdi, $"{etiket} sadece harf içerebilir.");
        }

        return temiz;
    }
}
