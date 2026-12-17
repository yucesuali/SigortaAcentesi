using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.UI.Bilesenler;

namespace SigortaAcentesi.UI.Sihirbaz;

/// <summary>
/// Poliçe sihirbazının bir adımı. Zorunlu alan kontrolünü ve domain hatasının ilgili alanın yanında
/// gösterilmesini ortak AlanDogrulayici'ya bırakır; her adım poliçeye nasıl veri aktaracağını
/// ve poliçeden nasıl doldurulacağını kendisi belirler. Editörler Editorler sınıfından üretilir.
/// </summary>
public abstract class SihirbazAdimi : XtraUserControl
{
    private readonly AlanDogrulayici _dogrulayici = new();

    protected SihirbazAdimi(string baslik, string aciklama)
    {
        Baslik = baslik;
        Aciklama = aciklama;
        Dock = DockStyle.Fill;

        Yerlesim = new LayoutControl { Dock = DockStyle.Fill };
        Yerlesim.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
        Controls.Add(Yerlesim);
    }

    public string Baslik { get; }

    public string Aciklama { get; }

    protected LayoutControl Yerlesim { get; }

    /// <summary>Editörlerdeki değerleri poliçeye yazar. Domain geçersiz değeri GecersizVeriException ile reddeder.</summary>
    public abstract void PoliceyeAktar(Police police);

    /// <summary>Düzenleme modunda editörleri poliçenin değerleriyle doldurur.</summary>
    public abstract void PolicedenDoldur(Police police);

    /// <summary>Adım ekrana gelmeden hemen önce çağrılır.</summary>
    public virtual void Gosteriliyor()
    {
    }

    /// <summary>Boş bırakılmış zorunlu alanları işaretler; hepsi doluysa true döner.</summary>
    public bool BosAlanlariDogrula() => _dogrulayici.BosAlanlariDogrula(DogrulanmaliMi);

    /// <summary>Domain'den gelen hata alanının (AlanAdi) bu adımdaki editörü; bu adımda yoksa null.</summary>
    public virtual BaseEdit? AlanEditoru(string alanAdi) => _dogrulayici.AlanEditoru(alanAdi);

    public void HataGoster(BaseEdit editor, string mesaj) => _dogrulayici.HataGoster(editor, mesaj);

    public void HatalariTemizle() => _dogrulayici.HatalariTemizle();

    /// <summary>Adımın yüklendiği andaki değerlerini saklar; DegisiklikVarMi bunlarla karşılaştırır.</summary>
    public void IlkDegerleriSakla() => _dogrulayici.IlkDegerleriSakla();

    /// <summary>Kullanıcı bu adımda bir bilgi girdi ya da değiştirdiyse true.</summary>
    public bool DegisiklikVarMi() => _dogrulayici.DegisiklikVarMi();

    /// <summary>Gizli bölümlerdeki editörler (örneğin seçilmeyen poliçe türünün alanları) atlanabilir.</summary>
    protected virtual bool DogrulanmaliMi(BaseEdit editor) => true;

    /// <summary>Editörü domain alan adıyla ilişkilendirir; isteğe bağlı olarak zorunlu yapar.</summary>
    protected T Alan<T>(T editor, string alanAdi, string? bosMesaji = null) where T : BaseEdit =>
        _dogrulayici.Alan(editor, alanAdi, bosMesaji);

    protected void Zorunlu(BaseEdit editor, string? bosMesaji) => _dogrulayici.Zorunlu(editor, bosMesaji);
}
