using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using SigortaAcentesi.Domain.Yardimcilar;

namespace SigortaAcentesi.UI.Bilesenler;

/// <summary>
/// Formlarda tekrar eden DevExpress editörlerinin ve düğmelerinin tek yerden, aynı ayarlarla üretilmesi;
/// editörlerden tür güvenli değer okuma. Sihirbaz adımları ve düzenleme formları bunu kullanır.
/// </summary>
public static class Editorler
{
    public static TextEdit MetinKutusu(int enUzun, bool buyukHarf = false)
    {
        var editor = new TextEdit();
        editor.Properties.MaxLength = enUzun;
        if (buyukHarf)
        {
            editor.Properties.CharacterCasing = CharacterCasing.Upper;
        }

        return editor;
    }

    /// <summary>Yalnızca rakam girilebilen metin kutusu (TC kimlik no gibi).</summary>
    public static TextEdit RakamKutusu(int enUzun)
    {
        TextEdit editor = MetinKutusu(enUzun);
        editor.KeyPress += (_, e) => e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);
        return editor;
    }

    public static MemoEdit CokSatirliKutu(int enUzun)
    {
        var editor = new MemoEdit();
        editor.Properties.MaxLength = enUzun;
        editor.Properties.ScrollBars = ScrollBars.Vertical;
        return editor;
    }

    public static SpinEdit TamSayiKutusu(int enAz, int enCok)
    {
        var editor = new SpinEdit { EditValue = null };
        RepositoryItemSpinEdit p = editor.Properties;
        p.IsFloatValue = false;
        p.MinValue = enAz;
        p.MaxValue = enCok;
        p.AllowNullInput = DefaultBoolean.True;
        p.EditMask = "d";
        editor.EditValue = null; // MinValue atanınca değer en küçüğe çekilir; kutu boş başlamalı
        return editor;
    }

    public static SpinEdit ParaKutusu()
    {
        var editor = new SpinEdit { EditValue = null };
        RepositoryItemSpinEdit p = editor.Properties;
        p.IsFloatValue = true;
        p.MinValue = 0;
        p.MaxValue = 1_000_000_000;
        p.Increment = 1000;
        p.AllowNullInput = DefaultBoolean.True;
        p.EditMask = "n2";
        p.UseMaskAsDisplayFormat = true;
        editor.EditValue = null;
        return editor;
    }

    /// <summary>0-100 arası, iki ondalıklı yüzde kutusu.</summary>
    public static SpinEdit YuzdeKutusu()
    {
        var editor = new SpinEdit { EditValue = null };
        RepositoryItemSpinEdit p = editor.Properties;
        p.IsFloatValue = true;
        p.MinValue = 0;
        p.MaxValue = 100;
        p.Increment = 0.5m;
        p.AllowNullInput = DefaultBoolean.True;
        p.EditMask = "n2";
        p.UseMaskAsDisplayFormat = true;
        editor.EditValue = null;
        return editor;
    }

    public static DateEdit TarihKutusu()
    {
        var editor = new DateEdit { EditValue = null };
        editor.Properties.EditMask = "dd.MM.yyyy";
        editor.Properties.UseMaskAsDisplayFormat = true;
        return editor;
    }

    /// <summary>Enum değerlerini Türkçe adlarıyla listeleyen açılır kutu.</summary>
    public static ImageComboBoxEdit SecimKutusu<TEnum>() where TEnum : struct, Enum
    {
        var editor = new ImageComboBoxEdit();
        foreach (TEnum deger in Enum.GetValues<TEnum>())
        {
            editor.Properties.Items.Add(new ImageComboBoxItem(deger.Metin(), deger));
        }

        editor.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        return editor;
    }

    /// <summary>Verilen metinleri listeleyen, yazarak süzülebilen açılır kutu (örnek: iller).</summary>
    public static ComboBoxEdit ListeKutusu(IEnumerable<string> secenekler)
    {
        var editor = new ComboBoxEdit();
        editor.Properties.Items.AddRange(secenekler.ToArray());
        editor.Properties.TextEditStyle = TextEditStyles.Standard;
        editor.Properties.AutoComplete = true;
        editor.Properties.DropDownRows = 12;
        return editor;
    }

    public static ToggleSwitch AcikKapaliDugmesi(string acikMetni, string kapaliMetni)
    {
        var editor = new ToggleSwitch();
        editor.Properties.OnText = acikMetni;
        editor.Properties.OffText = kapaliMetni;
        return editor;
    }

    /// <summary>Formların altındaki ikonlu düğme (Kaydet, Vazgeç, İleri ...).</summary>
    public static SimpleButton Dugme(SimpleButton dugme, string metin, string simge, DockStyle konum, EventHandler tiklandi)
    {
        dugme.Text = metin;
        dugme.Dock = konum;
        dugme.Width = 120;
        dugme.ImageOptions.SvgImage = Simgeler.Getir(simge);
        dugme.ImageOptions.SvgImageSize = new Size(18, 18);
        dugme.Click += tiklandi;
        return dugme;
    }

    /// <summary>Formun altındaki düğme şeridi.</summary>
    public static PanelControl DugmePaneli() => new()
    {
        Dock = DockStyle.Bottom,
        Height = 56,
        BorderStyle = BorderStyles.NoBorder,
        Padding = new Padding(12, 10, 12, 10)
    };

    // ---- Editörden değer okuma ----

    public static int TamSayi(BaseEdit editor) => editor.EditValue is null ? 0 : Convert.ToInt32(editor.EditValue);

    public static decimal Para(BaseEdit editor) => editor.EditValue is null ? 0m : Convert.ToDecimal(editor.EditValue);

    public static DateTime? Tarih(BaseEdit editor) => editor.EditValue as DateTime?;

    public static string Metin(BaseEdit editor) => editor.EditValue?.ToString() ?? string.Empty;
}
