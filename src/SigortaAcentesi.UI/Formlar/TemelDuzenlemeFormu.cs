using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using SigortaAcentesi.Business.VarlikServisleri;
using SigortaAcentesi.Domain.Exceptions;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.UI.Bilesenler;

namespace SigortaAcentesi.UI.Formlar;

/// <summary>
/// Tek bir kaydı ekleme/düzenleme formlarının soyut, generic temeli: üstte LayoutControl ile alanlar,
/// altta Vazgeç / Kaydet. Kaydetme akışı Template Method ile burada sabittir:
/// <list type="number">
/// <item>Doğrula: boş bırakılan zorunlu alanlar işaretlenir, eksik varsa durulur.</item>
/// <item>Alt sınıfın kaydetme adımı (<see cref="KaydetmeAdimiAsync"/>): editörlerdeki değerler nesneye
/// yazılır (setter'lar doğrular) ve servise kaydedilir (servis iş kurallarını denetler).</item>
/// <item>Hata olursa: GecersizVeriException'ın AlanAdi'na göre mesaj ilgili alanın yanında gösterilir;
/// alanı olmayan hatalar mesaj kutusuyla gösterilir.</item>
/// </list>
/// </summary>
/// <typeparam name="T">Düzenlenen kayıt türü.</typeparam>
public abstract class TemelDuzenlemeFormu<T> : XtraForm where T : Varlik
{
    private readonly int? _kayitId;
    private readonly SimpleButton _kaydet = new();
    private readonly SimpleButton _iptal = new();
    private T? _kayit;

    /// <param name="kayitId">Düzenlenecek kaydın Id'si; null ise yeni kayıt eklenir.</param>
    protected TemelDuzenlemeFormu(TemelServis<T> servis, int? kayitId, string kayitAdi, string simge, Size boyut)
    {
        Servis = servis;
        _kayitId = kayitId;

        Text = kayitId is null ? $"Yeni {kayitAdi}" : $"{kayitAdi} Düzenle";
        IconOptions.SvgImage = Simgeler.Getir(simge);
        StartPosition = FormStartPosition.CenterParent;
        Size = boyut;
        MinimumSize = boyut;
        ShowInTaskbar = false;
        MinimizeBox = false;
        MaximizeBox = false;

        Yerlesim = new LayoutControl { Dock = DockStyle.Fill };
        Yerlesim.Root.EnableIndentsWithoutBorders = DefaultBoolean.True;
        Yerlesim.Root.Padding = new DevExpress.XtraLayout.Utils.Padding(12);

        PanelControl dugmePaneli = Editorler.DugmePaneli();
        Editorler.Dugme(_iptal, "Vazgeç", Simgeler.Iptal, DockStyle.Left, (_, _) => Close());
        Editorler.Dugme(_kaydet, "Kaydet", Simgeler.Kaydet, DockStyle.Right, async (_, _) => await KaydetAsync());
        _iptal.DialogResult = DialogResult.Cancel;
        CancelButton = _iptal;
        AcceptButton = _kaydet;
        dugmePaneli.Controls.Add(_iptal);
        dugmePaneli.Controls.Add(_kaydet);

        Controls.Add(Yerlesim);
        Controls.Add(dugmePaneli);

        Load += async (_, _) => await YukleAsync();
    }

    /// <summary>Formun kaydettiği kayıt; form OK ile kapandıysa dolu.</summary>
    public T? KaydedilenKayit { get; private set; }

    protected TemelServis<T> Servis { get; }

    protected bool YeniKayit => _kayitId is null;

    protected LayoutControl Yerlesim { get; }

    protected AlanDogrulayici Dogrulayici { get; } = new();

    // ---- Alt sınıfların doldurduğu adımlar ----

    /// <summary>Yeni kayıt için boş nesne.</summary>
    protected abstract T YeniKayitOlustur();

    /// <summary>Düzenlemede editörleri kaydın değerleriyle doldurur.</summary>
    protected abstract void FormuDoldur(T kayit);

    /// <summary>
    /// Alt sınıfın kaydetme adımı: editörlerdeki değerleri nesneye yazar ve servise kaydeder
    /// (genellikle <see cref="ServisteKaydetAsync"/> ile). Geçersiz değerde GecersizVeriException fırlar.
    /// </summary>
    protected abstract Task KaydetmeAdimiAsync(T kayit);

    /// <summary>
    /// Form açılırken, kayıt yüklenmeden önce çağrılır. Seçim listeleri (örnek: hasar formundaki poliçeler)
    /// servisten burada yüklenir.
    /// </summary>
    protected virtual Task HazirlanAsync() => Task.CompletedTask;

    /// <summary>Yeni kayıtta editörlere varsayılan değerleri yazar.</summary>
    protected virtual void VarsayilanlariDoldur()
    {
    }

    /// <summary>Yeni kayıtsa ekler, değilse günceller.</summary>
    protected Task ServisteKaydetAsync(T kayit) => YeniKayit ? Servis.EkleAsync(kayit) : Servis.GuncelleAsync(kayit);

    /// <summary>LayoutControl'e etiketli bir alan ekler; <paramref name="yaninda"/> verilirse onun sağına yerleşir.</summary>
    protected LayoutControlItem AlanEkle(string etiket, Control editor, BaseLayoutItem? yaninda = null)
    {
        LayoutControlItem oge = yaninda is null
            ? Yerlesim.Root.AddItem(etiket, editor)
            : Yerlesim.Root.AddItem(etiket, editor, yaninda, DevExpress.XtraLayout.Utils.InsertType.Right);
        oge.TextLocation = Locations.Top;
        return oge;
    }

    // ---- Sabit akış (Template Method) ----

    private async Task KaydetAsync()
    {
        // 1. Doğrula
        if (!Dogrulayici.BosAlanlariDogrula())
        {
            return;
        }

        try
        {
            _kaydet.Enabled = false;
            UseWaitCursor = true;

            // 2. Alt sınıfın kaydetme adımı
            T kayit = _kayit ?? YeniKayitOlustur();
            await KaydetmeAdimiAsync(kayit);

            KaydedilenKayit = kayit;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (GecersizVeriException ex)
        {
            // 3. Hatayı alanın yanında göster
            if (Dogrulayici.AlanEditoru(ex.AlanAdi) is BaseEdit editor)
            {
                Dogrulayici.HatalariTemizle();
                Dogrulayici.HataGoster(editor, ex.Message);
            }
            else
            {
                Mesajlar.Hata(this, ex);
            }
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

    private async Task YukleAsync()
    {
        try
        {
            UseWaitCursor = true;
            Enabled = false;

            await HazirlanAsync();

            if (_kayitId is int id)
            {
                // Listedeki nesne yerine taze bir kopya düzenlenir; vazgeçilirse liste etkilenmez.
                _kayit = await Servis.GetirAsync(id);
                FormuDoldur(_kayit);
            }
            else
            {
                VarsayilanlariDoldur();
            }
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
}
