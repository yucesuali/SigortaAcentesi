using SigortaAcentesi.Domain.Arayuzler;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Yardimcilar;

namespace SigortaAcentesi.Domain.Varliklar;

/// <summary>Bir poliçeye bağlı hasar dosyası.</summary>
public class HasarKaydi : Varlik, IRaporlanabilir
{
    private DateTime _hasarTarihi;
    private string _aciklama = string.Empty;
    private decimal _talepEdilenTutar;
    private decimal _odenenTutar;

    public int PoliceId { get; set; }

    public Police? Police { get; set; }

    public DateTime HasarTarihi
    {
        get => _hasarTarihi;
        set => _hasarTarihi = Kontrol.GelecekteOlamaz(value, nameof(HasarTarihi), "Hasar tarihi");
    }

    public string Aciklama
    {
        get => _aciklama;
        set => _aciklama = Kontrol.ZorunluMetin(value, nameof(Aciklama), "Açıklama", 500);
    }

    public decimal TalepEdilenTutar
    {
        get => _talepEdilenTutar;
        set
        {
            Kontrol.Pozitif(value, nameof(TalepEdilenTutar), "Talep edilen tutar");
            if (value < _odenenTutar)
            {
                throw new GecersizVeriException(nameof(TalepEdilenTutar), "Talep edilen tutar, ödenen tutardan küçük olamaz.");
            }

            _talepEdilenTutar = value;
        }
    }

    /// <summary>Henüz ödeme yapılmadıysa 0'dır; talep edilen tutarı geçemez.</summary>
    public decimal OdenenTutar
    {
        get => _odenenTutar;
        set
        {
            if (value < 0)
            {
                throw new GecersizVeriException(nameof(OdenenTutar), "Ödenen tutar negatif olamaz.");
            }

            if (value > _talepEdilenTutar)
            {
                throw new GecersizVeriException(nameof(OdenenTutar), "Ödenen tutar, talep edilen tutardan büyük olamaz.");
            }

            _odenenTutar = value;
        }
    }

    public HasarDurumu Durum { get; set; } = HasarDurumu.Inceleniyor;

    public string RaporSatiri() =>
        $"{Police?.PoliceNo ?? "-"} | {HasarTarihi:dd.MM.yyyy} | {Aciklama} | " +
        $"Talep: {TalepEdilenTutar:N2} TL | Ödenen: {OdenenTutar:N2} TL | {Durum.Metin()}";
}
