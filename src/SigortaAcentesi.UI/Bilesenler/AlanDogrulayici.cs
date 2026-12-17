using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;

namespace SigortaAcentesi.UI.Bilesenler;

/// <summary>
/// Bir formdaki editörlerin doğrulamasını yönetir: boş bırakılan zorunlu alanları işaretler (DXValidationProvider)
/// ve domain'den gelen GecersizVeriException'ın alan adına (AlanAdi) göre hatayı ilgili editörün yanında gösterir.
/// Poliçe sihirbazının adımları ve düzenleme formları bu sınıfı ortak kullanır.
/// </summary>
public class AlanDogrulayici
{
    private readonly DXValidationProvider _dogrulayici = new() { ValidationMode = ValidationMode.Manual };
    private readonly List<BaseEdit> _zorunluEditorler = new();
    private readonly Dictionary<string, BaseEdit> _alanEditorleri = new();
    private readonly HashSet<BaseEdit> _hatasiIzlenenler = new();
    private Dictionary<BaseEdit, object?> _ilkDegerler = new();

    /// <summary>Editörü domain alan adıyla ilişkilendirir; boş mesajı verilirse alan zorunlu olur.</summary>
    public T Alan<T>(T editor, string alanAdi, string? bosMesaji = null) where T : BaseEdit
    {
        _alanEditorleri[alanAdi] = editor;
        Zorunlu(editor, bosMesaji);
        DuzeltilinceHatayiKaldir(editor);
        return editor;
    }

    public void Zorunlu(BaseEdit editor, string? bosMesaji)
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

    /// <summary>
    /// Boş bırakılmış zorunlu alanları işaretler ve ilkine odaklanır; hepsi doluysa true döner.
    /// <paramref name="dahilMi"/> verilirse yalnızca onun true döndürdüğü editörler denetlenir.
    /// </summary>
    public bool BosAlanlariDogrula(Func<BaseEdit, bool>? dahilMi = null)
    {
        HatalariTemizle();
        bool gecerli = true;
        foreach (BaseEdit editor in _zorunluEditorler.Where(e => dahilMi?.Invoke(e) ?? true))
        {
            gecerli &= _dogrulayici.Validate(editor);
        }

        if (!gecerli)
        {
            _dogrulayici.GetInvalidControls().FirstOrDefault()?.Focus();
        }

        return gecerli;
    }

    /// <summary>Domain alan adına karşılık gelen editör; kayıtlı değilse null.</summary>
    public BaseEdit? AlanEditoru(string alanAdi) => _alanEditorleri.GetValueOrDefault(alanAdi);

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

    /// <summary>Editörlerin şu anki değerlerini "değişmemiş" hal olarak saklar (form yüklendikten sonra çağrılır).</summary>
    public void IlkDegerleriSakla() =>
        _ilkDegerler = _hatasiIzlenenler.ToDictionary(editor => editor, KarsilastirmaDegeri);

    /// <summary>Saklanan ilk değerlerden farklı bir editör var mı? İlk değerler saklanmadıysa false.</summary>
    public bool DegisiklikVarMi() =>
        _ilkDegerler.Any(ilk => !Equals(ilk.Value, KarsilastirmaDegeri(ilk.Key)));

    /// <summary>Boş metin ile null aynı sayılır; SpinEdit tam sayıyı decimal'e çevirebildiği için sayılar decimal karşılaştırılır.</summary>
    private static object? KarsilastirmaDegeri(BaseEdit editor) => editor.EditValue switch
    {
        null or DBNull or "" => null,
        int sayi => (decimal)sayi,
        object deger => deger
    };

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
}
