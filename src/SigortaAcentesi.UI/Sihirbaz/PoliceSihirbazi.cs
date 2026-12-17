using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using SigortaAcentesi.Business;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Fabrikalar;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.UI.Bilesenler;

namespace SigortaAcentesi.UI.Sihirbaz;

/// <summary>
/// Poliçe ekleme/düzenleme sihirbazı: üstte adım çubuğu (StepProgressBar), ortada adım sayfaları
/// (NavigationFrame), altta Geri / İleri / Kaydet. Her geçişte o adımın boş alanları ve domain kuralları
/// denetlenir; domain'den gelen GecersizVeriException ilgili adıma dönülerek alanın yanında gösterilir.
/// </summary>
public class PoliceSihirbazi : XtraForm
{
    private readonly Servisler _servisler;
    private readonly int? _policeId;
    private Police? _duzenlenen;
    private string? _onerilenNo;

    private readonly StepProgressBar _adimCubugu = new();
    private readonly NavigationFrame _cerceve = new();
    private readonly SimpleButton _geri = new();
    private readonly SimpleButton _ileri = new();
    private readonly SimpleButton _kaydet = new();
    private readonly SimpleButton _iptal = new();

    private readonly MusteriTemsilciAdimi _musteriAdimi = new();
    private readonly PoliceTuruAdimi _turAdimi = new();
    private readonly DonemPrimAdimi _donemAdimi = new();
    private readonly List<SihirbazAdimi> _adimlar;
    private int _aktifAdim;

    /// <param name="policeId">Düzenlenecek poliçe; null ise yeni poliçe eklenir.</param>
    public PoliceSihirbazi(Servisler servisler, int? policeId = null)
    {
        _servisler = servisler;
        _policeId = policeId;
        _adimlar = [_musteriAdimi, _turAdimi, _donemAdimi];

        Text = policeId is null ? "Yeni Poliçe" : "Poliçe Düzenle";
        IconOptions.SvgImage = Simgeler.Getir(Simgeler.Policeler);
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(960, 700);
        MinimumSize = new Size(860, 620);
        ShowInTaskbar = false;
        MinimizeBox = false;

        AdimCubugunuKur();
        DugmeleriKur(out PanelControl dugmePaneli);

        _cerceve.Dock = DockStyle.Fill;
        _cerceve.TransitionType = DevExpress.Utils.Animation.Transitions.SlideFade;
        foreach (SihirbazAdimi adim in _adimlar)
        {
            var sayfa = new NavigationPage { Caption = adim.Baslik };
            sayfa.Controls.Add(adim);
            _cerceve.Pages.Add(sayfa);
        }

        Controls.Add(_cerceve);
        Controls.Add(dugmePaneli);
        Controls.Add(_adimCubugu);

        _turAdimi.TurDegisti += async (_, tur) => await NumaraOnerAsync(tur);
        _donemAdimi.PrimHesaplaIstendi += (_, _) => PrimiHesapla();
        _donemAdimi.DegerDegisti += (_, _) => OzetiGuncelle();

        Load += async (_, _) => await VerileriYukleAsync();
        FormClosing += (_, e) => e.Cancel = !CikisOnaylandiMi();
    }

    /// <summary>Başarıyla kaydedilen poliçe; sihirbaz OK ile kapandıysa dolu.</summary>
    public Police? KaydedilenPolice { get; private set; }

    private bool DuzenlemeModu => _policeId is not null;

    /// <summary>Yeni poliçede tür seçmek de bilgi girmektir; düzenlemede tür zaten kilitlidir.</summary>
    private bool DegisiklikVarMi =>
        _adimlar.Any(adim => adim.DegisiklikVarMi()) || (!DuzenlemeModu && _turAdimi.SeciliTur is not null);

    /// <summary>
    /// Sihirbaz kaydedilmeden kapanırken (Vazgeç, Esc ya da pencerenin çarpısı) girilmiş bilgi varsa onay ister.
    /// </summary>
    private bool CikisOnaylandiMi() =>
        DialogResult == DialogResult.OK || !DegisiklikVarMi ||
        Mesajlar.Onayla(this, "Değişiklikler kaydedilmeyecek, çıkılsın mı?", Text);

    private async Task VerileriYukleAsync()
    {
        try
        {
            UseWaitCursor = true;
            Enabled = false;

            List<Musteri> musteriler = await _servisler.Musteriler.TumunuGetirAsync();
            List<Temsilci> temsilciler = await _servisler.Temsilciler.TumunuGetirAsync();

            if (_policeId is int id)
            {
                // Grid'deki nesne yerine taze bir kopya düzenlenir; vazgeçilirse liste etkilenmez.
                _duzenlenen = await _servisler.Policeler.GetirAsync(id);
                Text = $"Poliçe Düzenle - {_duzenlenen.PoliceNo} ({_duzenlenen.TurAdi})";
            }

            _musteriAdimi.ListeleriYukle(musteriler, temsilciler, _duzenlenen?.TemsilciId);

            if (_duzenlenen is not null)
            {
                foreach (SihirbazAdimi adim in _adimlar)
                {
                    adim.PolicedenDoldur(_duzenlenen);
                }
            }
            else
            {
                _donemAdimi.VarsayilanDonem();
            }

            AdimaGit(0);
            _adimlar.ForEach(adim => adim.IlkDegerleriSakla());
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
            DialogResult = DialogResult.Cancel;
            Close();
        }
        finally
        {
            Enabled = true;
            UseWaitCursor = false;
        }
    }

    private void AdimaGit(int indeks)
    {
        _aktifAdim = indeks;
        SihirbazAdimi adim = _adimlar[indeks];

        if (adim == _turAdimi)
        {
            _turAdimi.OnerilenYas = _musteriAdimi.SeciliMusteri?.Yas;
        }

        adim.Gosteriliyor();
        _cerceve.SelectedPage = (NavigationPage)adim.Parent!;
        _adimCubugu.SelectedItemIndex = indeks;

        bool sonAdim = indeks == _adimlar.Count - 1;
        _geri.Enabled = indeks > 0;
        _ileri.Visible = !sonAdim;
        _kaydet.Visible = sonAdim;
        AcceptButton = sonAdim ? _kaydet : _ileri;

        if (sonAdim)
        {
            OzetiGuncelle();
        }
    }

    private void Ileri()
    {
        SihirbazAdimi adim = _adimlar[_aktifAdim];
        if (!adim.BosAlanlariDogrula() || (adim == _turAdimi && !_turAdimi.TurSeciliMi()))
        {
            return;
        }

        // Domain kurallarını da şimdi denetle (örneğin plaka biçimi), hata varsa bu adımda kal.
        if (_turAdimi.SeciliTur is PoliceTuru tur && _aktifAdim >= 1)
        {
            try
            {
                Police deneme = PoliceFabrikasi.Olustur(tur);
                for (int i = 0; i <= _aktifAdim; i++)
                {
                    _adimlar[i].PoliceyeAktar(deneme);
                }
            }
            catch (GecersizVeriException ex)
            {
                AlanHatasiniGoster(ex);
                return;
            }
        }

        AdimaGit(_aktifAdim + 1);
    }

    private async Task KaydetAsync()
    {
        // Önce tüm adımların boş alanları: ilk eksik olan adıma dönülür.
        for (int i = 0; i < _adimlar.Count; i++)
        {
            if (!_adimlar[i].BosAlanlariDogrula() || (_adimlar[i] == _turAdimi && !_turAdimi.TurSeciliMi()))
            {
                AdimaGit(i);
                _adimlar[i].BosAlanlariDogrula();
                return;
            }
        }

        try
        {
            _kaydet.Enabled = false;
            UseWaitCursor = true;

            // Yeni poliçe türüne göre fabrikadan üretilir; düzenlemede yüklenen nesne güncellenir.
            Police police = _duzenlenen ?? PoliceFabrikasi.Olustur(_turAdimi.SeciliTur!.Value);
            foreach (SihirbazAdimi adim in _adimlar)
            {
                adim.PoliceyeAktar(police);
            }

            if (DuzenlemeModu)
            {
                await _servisler.Policeler.GuncelleAsync(police);
            }
            else
            {
                // Prim seçilen sayıda aylık taksite bölünür; ilk vade poliçenin başlangıcıdır.
                police.Taksitlendir(_donemAdimi.TaksitSayisi, police.BaslangicTarihi);
                await _servisler.Policeler.EkleAsync(police);
            }

            KaydedilenPolice = police;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (GecersizVeriException ex)
        {
            // Hem setter'lardan hem servisten (müşteri seçilmemiş, numara kullanılıyor ...) gelebilir.
            AlanHatasiniGoster(ex);
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
        finally
        {
            _kaydet.Enabled = true;
            UseWaitCursor = false;
        }
    }

    /// <summary>Hatalı alanın bulunduğu adıma döner ve mesajı o alanın yanında gösterir.</summary>
    private void AlanHatasiniGoster(GecersizVeriException ex)
    {
        for (int i = 0; i < _adimlar.Count; i++)
        {
            if (_adimlar[i].AlanEditoru(ex.AlanAdi) is BaseEdit editor)
            {
                AdimaGit(i);
                _adimlar[i].HatalariTemizle();
                _adimlar[i].HataGoster(editor, ex.Message);
                return;
            }
        }

        Mesajlar.Hata(this, ex);
    }

    /// <summary>
    /// Girilen bilgilerle geçici bir poliçe kurar ve türüne göre PrimHesapla()'yı çağırır.
    /// Hangi formülün çalışacağını nesnenin gerçek türü belirler (çok biçimlilik).
    /// </summary>
    private void PrimiHesapla()
    {
        if (_turAdimi.SeciliTur is not PoliceTuru tur || !_turAdimi.BosAlanlariDogrula())
        {
            AdimaGit(1);
            _turAdimi.BosAlanlariDogrula();
            _turAdimi.TurSeciliMi();
            return;
        }

        try
        {
            Police gecici = PoliceFabrikasi.Olustur(tur);
            _musteriAdimi.PoliceyeAktar(gecici);
            _turAdimi.PoliceyeAktar(gecici);
            _donemAdimi.PrimAyarla(gecici.PrimHesapla());
            OzetiGuncelle();
        }
        catch (GecersizVeriException ex)
        {
            AlanHatasiniGoster(ex);
        }
    }

    /// <summary>Özet kartı için bilgileri geçici bir nesneye elden geldiğince aktarır; hatalı alanlar atlanır.</summary>
    private void OzetiGuncelle()
    {
        if (_turAdimi.SeciliTur is not PoliceTuru tur)
        {
            return;
        }

        Police gecici = PoliceFabrikasi.Olustur(tur);
        foreach (SihirbazAdimi adim in _adimlar)
        {
            try
            {
                adim.PoliceyeAktar(gecici);
            }
            catch (GecersizVeriException)
            {
                // Özet için eksik/hatalı alan sorun değil; kaydederken kullanıcıya gösterilir.
            }
        }

        // Düzenlemede durum kayıttaki gibi görünsün: iptal bilgisi ve (müşteri değişmediyse) müşterinin poliçeleri.
        if (_duzenlenen is not null)
        {
            gecici.Id = _duzenlenen.Id;
            gecici.Durum = _duzenlenen.Durum;
            if (_duzenlenen.Musteri?.Id == gecici.MusteriId)
            {
                gecici.Musteri = _duzenlenen.Musteri;
            }
        }

        _donemAdimi.OzetGoster(gecici);
    }

    /// <summary>Yeni poliçede, numara boşsa ya da önceki öneri değiştirilmemişse türe uygun numara önerir.</summary>
    private async Task NumaraOnerAsync(PoliceTuru tur)
    {
        if (DuzenlemeModu || (!string.IsNullOrWhiteSpace(_donemAdimi.PoliceNo) && _donemAdimi.PoliceNo != _onerilenNo))
        {
            return;
        }

        try
        {
            _onerilenNo = await _servisler.Policeler.SiradakiPoliceNoAsync(tur);
            _donemAdimi.PoliceNo = _onerilenNo;
        }
        catch (SigortaAcentesiException)
        {
            // Öneri yapılamazsa kullanıcı numarayı kendisi yazar.
        }
    }

    private void AdimCubugunuKur()
    {
        _adimCubugu.Dock = DockStyle.Top;
        _adimCubugu.Height = 96;
        _adimCubugu.AllowUserInteraction = DevExpress.Utils.DefaultBoolean.False;
        _adimCubugu.Padding = new Padding(24, 8, 24, 8);

        for (int i = 0; i < _adimlar.Count; i++)
        {
            var oge = new StepProgressBarItem();
            oge.ContentBlock2.Caption = $"{i + 1}. {_adimlar[i].Baslik}";
            oge.ContentBlock2.Description = _adimlar[i].Aciklama;
            _adimCubugu.Items.Add(oge);
        }
    }

    private void DugmeleriKur(out PanelControl panel)
    {
        panel = Editorler.DugmePaneli();

        Editorler.Dugme(_iptal, "Vazgeç", Simgeler.Iptal, DockStyle.Left, (_, _) => Close());
        Editorler.Dugme(_kaydet, "Kaydet", Simgeler.Kaydet, DockStyle.Right, async (_, _) => await KaydetAsync());
        Editorler.Dugme(_ileri, "İleri", Simgeler.Ileri, DockStyle.Right, (_, _) => Ileri());
        Editorler.Dugme(_geri, "Geri", Simgeler.Geri, DockStyle.Right, (_, _) => AdimaGit(_aktifAdim - 1));

        _ileri.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
        _iptal.DialogResult = DialogResult.Cancel;
        CancelButton = _iptal;

        // Dock sırası: en son eklenen en dışa yerleşir. Sağdan sola: Kaydet / İleri, boşluk, Geri.
        panel.Controls.Add(_iptal);
        panel.Controls.Add(_geri);
        panel.Controls.Add(new PanelControl { Dock = DockStyle.Right, Width = 8, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder });
        panel.Controls.Add(_ileri);
        panel.Controls.Add(_kaydet);
    }
}
