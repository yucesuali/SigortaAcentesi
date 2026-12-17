using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.Domain.Yardimcilar;
using SigortaAcentesi.UI.Bilesenler;

namespace SigortaAcentesi.UI.Sihirbaz;

/// <summary>
/// 3. adım: poliçe numarası, dönem ve prim. "Primi Hesapla" türün kendi PrimHesapla() kuralını çalıştırır;
/// sağdaki kart girilen bilgilerle poliçenin özetini gösterir.
/// </summary>
public class DonemPrimAdimi : SihirbazAdimi
{
    private readonly TextEdit _policeNo = Editorler.MetinKutusu(20, buyukHarf: true);
    private readonly DateEdit _baslangic = Editorler.TarihKutusu();
    private readonly DateEdit _bitis = Editorler.TarihKutusu();
    private readonly SpinEdit _prim = Editorler.ParaKutusu();
    private readonly SimpleButton _primiHesapla = new() { Text = "Primi Hesapla" };
    private readonly SpinEdit _taksitSayisi = Editorler.TamSayiKutusu(1, Police.EnFazlaTaksit);
    private readonly LabelControl _ozet = new();
    private LayoutControlItem? _taksitOgesi;
    private bool _dolduruluyor;

    public DonemPrimAdimi()
        : base("Dönem ve Prim", "Poliçe dönemini ve primi belirleyin.")
    {
        Alan(_policeNo, nameof(Police.PoliceNo), "Poliçe numarası girilmelidir.");
        Alan(_baslangic, nameof(Police.BaslangicTarihi), "Başlangıç tarihi girilmelidir.");
        Alan(_bitis, nameof(Police.BitisTarihi), "Bitiş tarihi girilmelidir.");
        Alan(_prim, nameof(Police.Prim), "Prim girilmeli ya da \"Primi Hesapla\" ile hesaplanmalıdır.");
        Alan(_taksitSayisi, nameof(Police.Taksitler), "Taksit sayısı girilmelidir (peşin için 1).");
        _taksitSayisi.EditValue = 1;

        _primiHesapla.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Hesapla);
        _primiHesapla.ImageOptions.SvgImageSize = new Size(18, 18);
        _primiHesapla.Click += (_, _) => PrimHesaplaIstendi?.Invoke(this, EventArgs.Empty);

        // Poliçeler genelde bir yıllıktır: başlangıç seçilince bitiş bir yıl sonrasına ayarlanır.
        _baslangic.EditValueChanged += (_, _) =>
        {
            if (!_dolduruluyor && Editorler.Tarih(_baslangic) is DateTime baslangic)
            {
                _bitis.EditValue = baslangic.AddYears(1);
            }
        };

        foreach (BaseEdit editor in new BaseEdit[] { _policeNo, _baslangic, _bitis, _prim, _taksitSayisi })
        {
            editor.EditValueChanged += (_, _) =>
            {
                if (!_dolduruluyor)
                {
                    DegerDegisti?.Invoke(this, EventArgs.Empty);
                }
            };
        }

        YerlesimiKur();
    }

    /// <summary>"Primi Hesapla" düğmesine basıldığında tetiklenir; hesabı sihirbaz yapar.</summary>
    public event EventHandler? PrimHesaplaIstendi;

    /// <summary>Özetin yenilenmesi gereken bir değer değiştiğinde tetiklenir.</summary>
    public event EventHandler? DegerDegisti;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public string PoliceNo
    {
        get => _policeNo.Text;
        set => _policeNo.Text = value;
    }

    /// <summary>Yeni poliçede varsayılan dönem: bugünden itibaren bir yıl.</summary>
    public void VarsayilanDonem()
    {
        _baslangic.EditValue = DateTime.Today;
        _bitis.EditValue = DateTime.Today.AddYears(1);
    }

    public void PrimAyarla(decimal prim)
    {
        _prim.EditValue = prim;
        _prim.ErrorText = string.Empty;
    }

    /// <summary>Yeni poliçede primin bölüneceği taksit sayısı (1 = peşin).</summary>
    public int TaksitSayisi => Editorler.TamSayi(_taksitSayisi);

    /// <summary>
    /// Düzenlemede taksit sayısı buradan değiştirilmez (ödenmiş taksitler olabilir);
    /// ödeme planı poliçe detayındaki "Taksitlendir" ile yeniden kurulur.
    /// </summary>
    private bool TaksitAlaniGorunur => _taksitOgesi?.Visibility != LayoutVisibility.Never;

    protected override bool DogrulanmaliMi(BaseEdit editor) => editor != _taksitSayisi || TaksitAlaniGorunur;

    public override void PoliceyeAktar(Police police)
    {
        police.PoliceNo = _policeNo.Text;

        // Dönem ve prim ayrı ayrı aktarılır: biri hatalıysa diğeri yine de özete yansır.
        // Kayıt sırasında ilk hata kullanıcıya gösterilsin diye sonda fırlatılır.
        GecersizVeriException? ilkHata = null;
        try
        {
            DonemiAktar(police);
        }
        catch (GecersizVeriException hata)
        {
            ilkHata = hata;
        }

        try
        {
            police.Prim = Editorler.Para(_prim);
        }
        catch (GecersizVeriException hata)
        {
            ilkHata ??= hata;
        }

        if (ilkHata is not null)
        {
            throw ilkHata;
        }
    }

    private void DonemiAktar(Police police)
    {
        if (Editorler.Tarih(_baslangic) is not DateTime baslangic)
        {
            throw new GecersizVeriException(nameof(Police.BaslangicTarihi), "Başlangıç tarihi girilmelidir.");
        }

        if (Editorler.Tarih(_bitis) is not DateTime bitis)
        {
            throw new GecersizVeriException(nameof(Police.BitisTarihi), "Bitiş tarihi girilmelidir.");
        }

        police.DonemBelirle(baslangic, bitis);
    }

    public override void PolicedenDoldur(Police police)
    {
        _dolduruluyor = true;
        _policeNo.Text = police.PoliceNo;
        _baslangic.EditValue = police.BaslangicTarihi;
        _bitis.EditValue = police.BitisTarihi;
        _prim.EditValue = police.Prim;
        _taksitSayisi.EditValue = police.Taksitler.Count;
        _taksitOgesi!.Visibility = LayoutVisibility.Never;
        _dolduruluyor = false;
    }

    /// <summary>Sağdaki özet kartını yazar. Poliçe nesnesi girilen bilgilerle doldurulmuş geçici bir kopyadır.</summary>
    public void OzetGoster(Police police)
    {
        string konu;
        try
        {
            konu = police.OzetBilgi();
        }
        catch (SigortaAcentesiException)
        {
            konu = "-";
        }

        bool donemVar = police.BaslangicTarihi != default && police.BitisTarihi != default;
        string donem = donemVar
            ? $"{police.BaslangicTarihi:dd.MM.yyyy} - {police.BitisTarihi:dd.MM.yyyy}  ({(police.BitisTarihi - police.BaslangicTarihi).Days} gün)"
            : "<color=gray>girilmedi</color>";
        string durum = donemVar ? DurumMetni(police) : "<color=gray>-</color>";
        string prim = police.Prim > 0 ? $"<size=+6><b>{police.Prim:n2} ₺</b></size>" : "<color=gray>hesaplanmadı</color>";
        string no = string.IsNullOrWhiteSpace(police.PoliceNo) ? "<color=gray>numara yok</color>" : police.PoliceNo;
        string odeme = OdemeMetni(police.Prim);

        _ozet.Text =
            $"<size=+8><b>{police.TurAdi} Poliçesi</b></size><br>" +
            $"<color=gray>{no}</color><br><br>" +
            $"<b>Müşteri</b><br>{police.Musteri?.TamAd ?? "<color=gray>seçilmedi</color>"}<br><br>" +
            $"<b>Temsilci</b><br>{police.Temsilci?.TamAd ?? "<color=gray>seçilmedi</color>"}<br><br>" +
            $"<b>Sigorta konusu</b><br>{konu}<br><br>" +
            $"<b>Dönem</b><br>{donem}<br><br>" +
            $"<b>Yenileme durumu</b><br>{durum}<br><br>" +
            $"<b>Prim</b><br>{prim}<br><br>" +
            $"<b>Ödeme</b><br>{odeme}";
    }

    private string OdemeMetni(decimal prim)
    {
        int sayi = TaksitSayisi;
        if (!TaksitAlaniGorunur)
        {
            return sayi == 0
                ? "<color=gray>Ödeme planı yok (poliçe detayından taksitlendirilebilir)</color>"
                : $"{sayi} taksit <color=gray>(plan poliçe detayından değiştirilir)</color>";
        }

        if (sayi <= 1)
        {
            return "Peşin";
        }

        return prim > 0
            ? $"{sayi} taksit × yaklaşık {Math.Round(prim / sayi, 2):n2} ₺ (aylık)"
            : $"{sayi} taksit (aylık)";
    }

    private static string DurumMetni(Police police) => police.YenilemeDurumu switch
    {
        YenilemeDurumu.Iptal or YenilemeDurumu.Yenilendi => $"<color=gray>{police.YenilemeDurumu.Metin()}</color>",
        YenilemeDurumu.SuresiDoldu => $"<color=red>{police.YenilemeDurumu.Metin()}</color>",
        YenilemeDurumu.Yaklasiyor => $"<color=darkorange>{police.YenilemeDurumu.Metin()} ({police.KalanGun} gün kaldı)</color>",
        _ => $"{police.YenilemeDurumu.Metin()} ({police.KalanGun} gün kaldı)"
    };

    private void YerlesimiKur()
    {
        LayoutControlGroup sol = Yerlesim.Root.AddGroup("Dönem ve Prim");
        sol.AddItem("Poliçe No", _policeNo);
        sol.AddItem("Başlangıç Tarihi", _baslangic);
        sol.AddItem("Bitiş Tarihi", _bitis);
        LayoutControlItem primOgesi = sol.AddItem("Prim (₺)", _prim);
        LayoutControlItem dugmeOgesi = sol.AddItem(string.Empty, _primiHesapla, primOgesi, InsertType.Right);
        dugmeOgesi.TextVisible = false;
        dugmeOgesi.SizeConstraintsType = SizeConstraintsType.Custom;
        dugmeOgesi.MinSize = dugmeOgesi.MaxSize = new Size(140, 0);
        _taksitOgesi = sol.AddItem("Taksit Sayısı (1 = peşin)", _taksitSayisi);

        var aciklama = new LabelControl
        {
            AllowHtmlString = true,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Text = "<color=gray>Primi Hesapla, seçilen türün kuralını uygular (kasko: araç değeri ve yaşı, " +
                   "trafik: araç tipi ve kademe, konut: bina değeri ve yaşı, sağlık: yaş ve kapsam). " +
                   "Hesaplanan primi gerekirse elle değiştirebilirsiniz.</color>"
        };
        aciklama.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        sol.AddItem(string.Empty, aciklama).TextVisible = false;
        sol.AddItem(new EmptySpaceItem());

        LayoutControlGroup sag = Yerlesim.Root.AddGroup("Poliçe Özeti", sol, InsertType.Right);
        _ozet.AllowHtmlString = true;
        _ozet.AutoSizeMode = LabelAutoSizeMode.None;
        _ozet.Appearance.TextOptions.VAlignment = VertAlignment.Top;
        _ozet.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        _ozet.Appearance.FontSizeDelta = 1;
        LayoutControlItem ozetOgesi = sag.AddItem(string.Empty, _ozet);
        ozetOgesi.TextVisible = false;
        ozetOgesi.Padding = new DevExpress.XtraLayout.Utils.Padding(10);
    }
}
