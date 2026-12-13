using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using SigortaAcentesi.Business.VarlikServisleri;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.UI.Bilesenler;

namespace SigortaAcentesi.UI.Formlar;

/// <summary>
/// Müşteri ekleme/düzenleme formu. Alan kuralları (TC 11 hane, telefon biçimi, e-posta ...) Musteri
/// sınıfının setter'larında, "aynı TC ile başka müşteri olamaz" kuralı MusteriServisi'ndedir;
/// her ikisinin hatası da ilgili alanın yanında gösterilir.
/// </summary>
public class MusteriFormu : TemelDuzenlemeFormu<Musteri>
{
    private readonly TextEdit _ad = Editorler.MetinKutusu(50);
    private readonly TextEdit _soyad = Editorler.MetinKutusu(50);
    private readonly TextEdit _tcKimlikNo = Editorler.RakamKutusu(11);
    private readonly DateEdit _dogumTarihi = Editorler.TarihKutusu();
    private readonly TextEdit _telefon = Editorler.MetinKutusu(20);
    private readonly TextEdit _eposta = Editorler.MetinKutusu(100);
    private readonly ComboBoxEdit _il = Editorler.ListeKutusu(Iller.Tumu);
    private readonly MemoEdit _adres = Editorler.CokSatirliKutu(250);

    /// <param name="musteriId">Düzenlenecek müşteri; null ise yeni müşteri eklenir.</param>
    public MusteriFormu(MusteriServisi servis, int? musteriId = null)
        : base(servis, musteriId, "Müşteri", Simgeler.Musteriler, new Size(620, 520))
    {
        Dogrulayici.Alan(_ad, nameof(Kisi.Ad), "Ad boş bırakılamaz.");
        Dogrulayici.Alan(_soyad, nameof(Kisi.Soyad), "Soyad boş bırakılamaz.");
        Dogrulayici.Alan(_tcKimlikNo, nameof(Musteri.TcKimlikNo), "TC kimlik numarası girilmelidir.");
        Dogrulayici.Alan(_dogumTarihi, nameof(Musteri.DogumTarihi), "Doğum tarihi girilmelidir.");
        Dogrulayici.Alan(_telefon, nameof(Kisi.Telefon), "Telefon numarası girilmelidir.");
        Dogrulayici.Alan(_eposta, nameof(Kisi.Eposta));
        Dogrulayici.Alan(_il, nameof(Musteri.Il), "İl seçilmelidir.");
        Dogrulayici.Alan(_adres, nameof(Musteri.Adres));

        _tcKimlikNo.Properties.NullValuePrompt = "11 haneli";
        _telefon.Properties.NullValuePrompt = "0532 123 45 67";
        _eposta.Properties.NullValuePrompt = "ad.soyad@ornek.com (isteğe bağlı)";
        _dogumTarihi.Properties.MaxValue = DateTime.Today;

        LayoutControlItem ad = AlanEkle("Ad", _ad);
        AlanEkle("Soyad", _soyad, ad);
        LayoutControlItem tc = AlanEkle("TC Kimlik No", _tcKimlikNo);
        AlanEkle("Doğum Tarihi", _dogumTarihi, tc);
        LayoutControlItem telefon = AlanEkle("Telefon", _telefon);
        AlanEkle("E-posta", _eposta, telefon);
        AlanEkle("İl", _il);
        LayoutControlItem adres = AlanEkle("Adres", _adres);
        adres.SizeConstraintsType = SizeConstraintsType.Custom;
        adres.MinSize = new Size(100, 90);
        adres.MaxSize = Size.Empty; // sınırsız: genişliği ve kalan yüksekliği doldurur
        Yerlesim.Root.AddItem(new EmptySpaceItem());
    }

    protected override Musteri YeniKayitOlustur() => new();

    protected override void FormuDoldur(Musteri musteri)
    {
        Text = $"Müşteri Düzenle - {musteri.TamAd}";
        _ad.EditValue = musteri.Ad;
        _soyad.EditValue = musteri.Soyad;
        _tcKimlikNo.EditValue = musteri.TcKimlikNo;
        _dogumTarihi.EditValue = musteri.DogumTarihi;
        _telefon.EditValue = musteri.TelefonBicimli;
        _eposta.EditValue = musteri.Eposta;
        _il.EditValue = musteri.Il;
        _adres.EditValue = musteri.Adres;
    }

    protected override async Task KaydetmeAdimiAsync(Musteri musteri)
    {
        musteri.Ad = Editorler.Metin(_ad);
        musteri.Soyad = Editorler.Metin(_soyad);
        musteri.TcKimlikNo = Editorler.Metin(_tcKimlikNo);
        musteri.DogumTarihi = Editorler.Tarih(_dogumTarihi)
            ?? throw new GecersizVeriException(nameof(Musteri.DogumTarihi), "Doğum tarihi girilmelidir.");
        musteri.Telefon = Editorler.Metin(_telefon);
        musteri.Eposta = Editorler.Metin(_eposta);
        musteri.Il = Editorler.Metin(_il);
        musteri.Adres = Editorler.Metin(_adres);

        await ServisteKaydetAsync(musteri);
    }
}
