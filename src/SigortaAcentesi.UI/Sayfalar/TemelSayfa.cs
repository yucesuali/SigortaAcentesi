using DevExpress.XtraEditors;

namespace SigortaAcentesi.UI.Sayfalar;

/// <summary>
/// Ana penceredeki tüm sayfaların soyut temeli. Ana pencere bir sayfaya geçtiğinde
/// SayfaAcildiAsync çağrılır; her sayfa verisini burada kendisi yükler.
/// </summary>
public abstract class TemelSayfa : XtraUserControl
{
    protected TemelSayfa(string baslik)
    {
        Baslik = baslik;
        Dock = DockStyle.Fill;
    }

    public string Baslik { get; }

    public virtual Task SayfaAcildiAsync() => Task.CompletedTask;
}
