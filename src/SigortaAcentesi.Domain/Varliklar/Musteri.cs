using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Yardimcilar;

namespace SigortaAcentesi.Domain.Varliklar;

/// <summary>Sigorta ettiren müşteri. Bir müşterinin birden çok poliçesi olabilir.</summary>
public class Musteri : Kisi
{
    private string _tcKimlikNo = string.Empty;
    private DateTime _dogumTarihi;
    private string _il = string.Empty;
    private string? _adres;

    public string TcKimlikNo
    {
        get => _tcKimlikNo;
        set
        {
            string temiz = value?.Trim() ?? string.Empty;
            if (temiz.Length != 11 || !temiz.All(char.IsDigit))
            {
                throw new GecersizVeriException(nameof(TcKimlikNo), "TC kimlik numarası 11 haneli olmalı ve sadece rakam içermelidir.");
            }

            _tcKimlikNo = temiz;
        }
    }

    public DateTime DogumTarihi
    {
        get => _dogumTarihi;
        set
        {
            DateTime tarih = Kontrol.GelecekteOlamaz(value, nameof(DogumTarihi), "Doğum tarihi");
            if (tarih < DateTime.Today.AddYears(-120))
            {
                throw new GecersizVeriException(nameof(DogumTarihi), "Doğum tarihi 120 yıldan eski olamaz.");
            }

            _dogumTarihi = tarih;
        }
    }

    /// <summary>Bugünkü tarihe göre tamamlanmış yaş.</summary>
    public int Yas
    {
        get
        {
            DateTime bugun = DateTime.Today;
            int yas = bugun.Year - DogumTarihi.Year;
            return DogumTarihi.Date > bugun.AddYears(-yas) ? yas - 1 : yas;
        }
    }

    public string Il
    {
        get => _il;
        set => _il = Kontrol.ZorunluMetin(value, nameof(Il), "İl", 30);
    }

    /// <summary>İsteğe bağlı açık adres.</summary>
    public string? Adres
    {
        get => _adres;
        set => _adres = string.IsNullOrWhiteSpace(value)
            ? null
            : Kontrol.ZorunluMetin(value, nameof(Adres), "Adres", 250);
    }

    public List<Police> Policeler { get; set; } = [];

    public override string Rol => "Müşteri";

    public override string RaporSatiri() => $"{base.RaporSatiri()} | TC: {TcKimlikNo} | {Il}";
}
