using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using SigortaAcentesi.Business.VarlikServisleri;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.UI.Bilesenler;

namespace SigortaAcentesi.UI.Formlar;

/// <summary>
/// Temsilci ekleme/düzenleme formu. Komisyon oranı (0-100) ve işe başlama tarihi (gelecekte olamaz)
/// kuralları Temsilci sınıfının setter'larındadır; hata ilgili alanın yanında gösterilir.
/// Poliçesi olan temsilci silinemediği için işten ayrılan temsilci "Pasif" yapılır.
/// </summary>
public class TemsilciFormu : TemelDuzenlemeFormu<Temsilci>
{
    private readonly TextEdit _ad = Editorler.MetinKutusu(50);
    private readonly TextEdit _soyad = Editorler.MetinKutusu(50);
    private readonly TextEdit _telefon = Editorler.MetinKutusu(20);
    private readonly TextEdit _eposta = Editorler.MetinKutusu(100);
    private readonly SpinEdit _komisyon = Editorler.YuzdeKutusu();
    private readonly DateEdit _iseBaslama = Editorler.TarihKutusu();
    private readonly ToggleSwitch _aktif = Editorler.AcikKapaliDugmesi("Aktif", "Pasif");

    /// <param name="temsilciId">Düzenlenecek temsilci; null ise yeni temsilci eklenir.</param>
    public TemsilciFormu(TemsilciServisi servis, int? temsilciId = null)
        : base(servis, temsilciId, "Temsilci", Simgeler.Temsilciler, new Size(620, 420))
    {
        Dogrulayici.Alan(_ad, nameof(Kisi.Ad), "Ad boş bırakılamaz.");
        Dogrulayici.Alan(_soyad, nameof(Kisi.Soyad), "Soyad boş bırakılamaz.");
        Dogrulayici.Alan(_telefon, nameof(Kisi.Telefon), "Telefon numarası girilmelidir.");
        Dogrulayici.Alan(_eposta, nameof(Kisi.Eposta));
        Dogrulayici.Alan(_komisyon, nameof(Temsilci.KomisyonOrani), "Komisyon oranı girilmelidir.");
        Dogrulayici.Alan(_iseBaslama, nameof(Temsilci.IseBaslamaTarihi), "İşe başlama tarihi girilmelidir.");

        _telefon.Properties.NullValuePrompt = "0532 123 45 67";
        _eposta.Properties.NullValuePrompt = "ad.soyad@ornek.com (isteğe bağlı)";
        _iseBaslama.Properties.MaxValue = DateTime.Today;

        LayoutControlItem ad = AlanEkle("Ad", _ad);
        AlanEkle("Soyad", _soyad, ad);
        LayoutControlItem telefon = AlanEkle("Telefon", _telefon);
        AlanEkle("E-posta", _eposta, telefon);
        LayoutControlItem komisyon = AlanEkle("Komisyon Oranı (%)", _komisyon);
        AlanEkle("İşe Başlama Tarihi", _iseBaslama, komisyon);
        AlanEkle("Durum", _aktif);
        Yerlesim.Root.AddItem(new EmptySpaceItem());
    }

    protected override Temsilci YeniKayitOlustur() => new();

    protected override void VarsayilanlariDoldur()
    {
        _aktif.IsOn = true;
        _iseBaslama.EditValue = DateTime.Today;
    }

    protected override void FormuDoldur(Temsilci temsilci)
    {
        Text = $"Temsilci Düzenle - {temsilci.TamAd}";
        _ad.EditValue = temsilci.Ad;
        _soyad.EditValue = temsilci.Soyad;
        _telefon.EditValue = temsilci.TelefonBicimli;
        _eposta.EditValue = temsilci.Eposta;
        _komisyon.EditValue = temsilci.KomisyonOrani;
        _iseBaslama.EditValue = temsilci.IseBaslamaTarihi;
        _aktif.IsOn = temsilci.AktifMi;
    }

    protected override async Task KaydetmeAdimiAsync(Temsilci temsilci)
    {
        temsilci.Ad = Editorler.Metin(_ad);
        temsilci.Soyad = Editorler.Metin(_soyad);
        temsilci.Telefon = Editorler.Metin(_telefon);
        temsilci.Eposta = Editorler.Metin(_eposta);
        temsilci.KomisyonOrani = Editorler.Para(_komisyon);
        temsilci.IseBaslamaTarihi = Editorler.Tarih(_iseBaslama)
            ?? throw new GecersizVeriException(nameof(Temsilci.IseBaslamaTarihi), "İşe başlama tarihi girilmelidir.");
        temsilci.AktifMi = _aktif.IsOn;

        await ServisteKaydetAsync(temsilci);
    }
}
