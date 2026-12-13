using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraLayout;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.Domain.Yardimcilar;

namespace SigortaAcentesi.UI.Sihirbaz;

/// <summary>
/// Poliçe sihirbazının bir adımı. Ortak işleri (zorunlu alan kontrolü, domain hatasının ilgili
/// alanın yanında gösterilmesi, editör üretimi) üstlenir; her adım poliçeye nasıl veri aktaracağını
/// ve poliçeden nasıl doldurulacağını kendisi belirler.
/// </summary>
public abstract class SihirbazAdimi : XtraUserControl
{
    private readonly DXValidationProvider _dogrulayici = new() { ValidationMode = ValidationMode.Manual };
    private readonly List<BaseEdit> _zorunluEditorler = new();
    private readonly Dictionary<string, BaseEdit> _alanEditorleri = new();
    private readonly HashSet<BaseEdit> _hatasiIzlenenler = new();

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
    public bool BosAlanlariDogrula()
    {
        HatalariTemizle();
        bool gecerli = true;
        foreach (BaseEdit editor in _zorunluEditorler.Where(DogrulanmaliMi))
        {
            gecerli &= _dogrulayici.Validate(editor);
        }

        if (!gecerli)
        {
            _dogrulayici.GetInvalidControls().FirstOrDefault()?.Focus();
        }

        return gecerli;
    }

    /// <summary>Domain'den gelen hata alanının (AlanAdi) bu adımdaki editörü; bu adımda yoksa null.</summary>
    public virtual BaseEdit? AlanEditoru(string alanAdi) => _alanEditorleri.GetValueOrDefault(alanAdi);

    public void HataGoster(BaseEdit editor, string mesaj)
    {
        editor.ErrorText = mesaj;
        editor.Focus();
    }

    public void HatalariTemizle()
    {
        foreach (BaseEdit editor in _alanEditorleri.Values.Concat(_zorunluEditorler))
        {
            _dogrulayici.RemoveControlError(editor);
            editor.ErrorText = string.Empty;
        }
    }

    /// <summary>Gizli bölümlerdeki editörler (örneğin seçilmeyen poliçe türünün alanları) atlanabilir.</summary>
    protected virtual bool DogrulanmaliMi(BaseEdit editor) => true;

    /// <summary>Editörü domain alan adıyla ilişkilendirir; isteğe bağlı olarak zorunlu yapar.</summary>
    protected T Alan<T>(T editor, string alanAdi, string? bosMesaji = null) where T : BaseEdit
    {
        _alanEditorleri[alanAdi] = editor;
        Zorunlu(editor, bosMesaji);
        DuzeltilinceHatayiKaldir(editor);
        return editor;
    }

    protected void Zorunlu(BaseEdit editor, string? bosMesaji)
    {
        if (bosMesaji is null)
        {
            return;
        }

        DuzeltilinceHatayiKaldir(editor);

        _dogrulayici.SetValidationRule(editor, new ConditionValidationRule
        {
            ConditionOperator = ConditionOperator.IsNotBlank,
            ErrorText = bosMesaji,
            ErrorType = ErrorType.Critical
        });
        _zorunluEditorler.Add(editor);
    }

    /// <summary>Kullanıcı hatalı alanın değerini değiştirince hata simgesi kalkar.</summary>
    private void DuzeltilinceHatayiKaldir(BaseEdit editor)
    {
        if (!_hatasiIzlenenler.Add(editor))
        {
            return;
        }

        editor.EditValueChanged += (_, _) =>
        {
            if (!string.IsNullOrEmpty(editor.ErrorText))
            {
                _dogrulayici.RemoveControlError(editor);
                editor.ErrorText = string.Empty;
            }
        };
    }

    // ---- Editör üreticileri ----

    protected static TextEdit MetinKutusu(int enUzun, bool buyukHarf = false)
    {
        var editor = new TextEdit();
        editor.Properties.MaxLength = enUzun;
        if (buyukHarf)
        {
            editor.Properties.CharacterCasing = CharacterCasing.Upper;
        }

        return editor;
    }

    protected static SpinEdit TamSayiKutusu(int enAz, int enCok)
    {
        var editor = new SpinEdit { EditValue = null };
        RepositoryItemSpinEdit p = editor.Properties;
        p.IsFloatValue = false;
        p.MinValue = enAz;
        p.MaxValue = enCok;
        p.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
        p.EditMask = "d";
        editor.EditValue = null; // MinValue atanınca değer en küçüğe çekilir; kutu boş başlamalı
        return editor;
    }

    protected static SpinEdit ParaKutusu()
    {
        var editor = new SpinEdit { EditValue = null };
        RepositoryItemSpinEdit p = editor.Properties;
        p.IsFloatValue = true;
        p.MinValue = 0;
        p.MaxValue = 1_000_000_000;
        p.Increment = 1000;
        p.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
        p.EditMask = "n2";
        p.UseMaskAsDisplayFormat = true;
        editor.EditValue = null;
        return editor;
    }

    protected static DateEdit TarihKutusu()
    {
        var editor = new DateEdit { EditValue = null };
        editor.Properties.EditMask = "dd.MM.yyyy";
        editor.Properties.UseMaskAsDisplayFormat = true;
        return editor;
    }

    /// <summary>Enum değerlerini Türkçe adlarıyla listeleyen açılır kutu.</summary>
    protected static ImageComboBoxEdit SecimKutusu<TEnum>() where TEnum : struct, Enum
    {
        var editor = new ImageComboBoxEdit();
        foreach (TEnum deger in Enum.GetValues<TEnum>())
        {
            editor.Properties.Items.Add(new DevExpress.XtraEditors.Controls.ImageComboBoxItem(deger.Metin(), deger));
        }

        editor.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        return editor;
    }

    // ---- Editörden değer okuma ----

    protected static int TamSayi(BaseEdit editor) => editor.EditValue is null ? 0 : Convert.ToInt32(editor.EditValue);

    protected static decimal Para(BaseEdit editor) => editor.EditValue is null ? 0m : Convert.ToDecimal(editor.EditValue);

    protected static DateTime? Tarih(BaseEdit editor) => editor.EditValue as DateTime?;
}
