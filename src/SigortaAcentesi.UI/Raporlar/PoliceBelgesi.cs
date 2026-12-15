using System.Globalization;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using SigortaAcentesi.Domain.Enumlar;
using SigortaAcentesi.Domain.Varliklar;
using SigortaAcentesi.Domain.Yardimcilar;

namespace SigortaAcentesi.UI.Raporlar;

/// <summary>
/// Yazdırılabilir poliçe belgesi (XtraReport, A4): acente başlığı, sigortalı müşteri, poliçe bilgileri
/// (türe özgü sigorta konusu çok biçimli OzetBilgi() ile), prim ve taksit tablosu, imza alanları.
/// Rapor kodla kurulur; taksit satırları DetailReportBand ile poliçenin taksit listesine bağlanır.
/// </summary>
public class PoliceBelgesi : XtraReport
{
    public const string AcenteAdi = "Yücesu Sigorta Aracılık Hizmetleri";
    private const string AcenteAltBaslik = "Sigorta Acentesi · Elazığ";

    // A4 genişliği (827) - kenar boşlukları (2 x 50); birim: inçin yüzde biri.
    private const float Genislik = 727f;
    private const float SatirYuksekligi = 22f;
    private const string YaziTipi = "Segoe UI";

    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");
    private static readonly Color Vurgu = Color.FromArgb(0, 122, 104);
    private static readonly Color Soluk = Color.FromArgb(110, 110, 110);
    private static readonly Color Cizgi = Color.FromArgb(210, 210, 210);
    private static readonly Color BaslikZemini = Color.FromArgb(232, 244, 241);

    private readonly Police _police;

    public PoliceBelgesi(Police police)
    {
        _police = police;

        PaperKind = DXPaperKind.A4;
        Margins = new DXMargins(50, 50, 50, 50);
        DisplayName = $"Police_{police.PoliceNo}";
        Font = new DXFont(YaziTipi, 9f);

        Bands.Add(new TopMarginBand { HeightF = 50f });
        Bands.Add(new BottomMarginBand { HeightF = 50f });
        Bands.Add(BaslikBandi());
        Bands.Add(BilgiBandi());
        Bands.Add(TaksitBandi());
        Bands.Add(ImzaBandi());
        Bands.Add(SayfaAltBandi());
    }

    // ---- Bantlar ----

    private ReportHeaderBand BaslikBandi()
    {
        var bant = new ReportHeaderBand { HeightF = 96f };

        bant.Controls.Add(Etiket(AcenteAdi.ToUpper(Turkce), 0, 2, 480, 30, 15f, kalin: true, Vurgu));
        bant.Controls.Add(Etiket(AcenteAltBaslik, 0, 34, 480, 20, 9.5f, renk: Soluk));

        XRLabel belgeAdi = Etiket("POLİÇE BELGESİ", 480, 0, 247, 30, 15f, kalin: true);
        belgeAdi.TextAlignment = TextAlignment.TopRight;
        bant.Controls.Add(belgeAdi);

        XRLabel numara = Etiket($"No: {_police.PoliceNo}", 480, 32, 247, 20, 10.5f, kalin: true, Vurgu);
        numara.TextAlignment = TextAlignment.TopRight;
        bant.Controls.Add(numara);

        XRLabel duzenleme = Etiket($"Düzenleme tarihi: {DateTime.Today.ToString("dd.MM.yyyy", Turkce)}", 480, 54, 247, 18, 8.5f, renk: Soluk);
        duzenleme.TextAlignment = TextAlignment.TopRight;
        bant.Controls.Add(duzenleme);

        bant.Controls.Add(new XRLine { LocationF = new PointF(0, 80), SizeF = new SizeF(Genislik, 6), LineWidth = 2f, ForeColor = Vurgu });
        return bant;
    }

    private DetailBand BilgiBandi()
    {
        var bant = new DetailBand { HeightF = 300f };
        Musteri? musteri = _police.Musteri;
        Temsilci? temsilci = _police.Temsilci;
        const float yarim = 350f;

        bant.Controls.Add(BolumBasligi("SİGORTALI", 0, 0, yarim));
        bant.Controls.Add(BilgiTablosu(0, 26, yarim,
        [
            ("Ad Soyad", musteri?.TamAd ?? "-"),
            ("T.C. Kimlik No", musteri?.TcKimlikNo ?? "-"),
            ("Telefon", musteri?.TelefonBicimli ?? "-"),
            ("E-posta", string.IsNullOrWhiteSpace(musteri?.Eposta) ? "-" : musteri.Eposta),
            ("İl", musteri?.Il ?? "-"),
            ("Adres", string.IsNullOrWhiteSpace(musteri?.Adres) ? "-" : musteri.Adres)
        ]));

        float sag = Genislik - yarim;
        string durum = _police.Durum == PoliceDurumu.Iptal ? _police.Durum.Metin() : _police.YenilemeDurumu.Metin();
        bant.Controls.Add(BolumBasligi("POLİÇE BİLGİLERİ", sag, 0, yarim));
        bant.Controls.Add(BilgiTablosu(sag, 26, yarim,
        [
            ("Poliçe türü", _police.TurAdi),
            ("Sigorta konusu", _police.OzetBilgi()),
            ("Başlangıç", _police.BaslangicTarihi.ToString("dd.MM.yyyy", Turkce)),
            ("Bitiş", _police.BitisTarihi.ToString("dd.MM.yyyy", Turkce)),
            ("Durum", durum),
            ("Temsilci", temsilci?.TamAd ?? "-")
        ]));

        // Prim kutusu: tutar büyük yazılır, altında ödeme planının özeti.
        int taksitSayisi = _police.Taksitler.Count;
        string odemePlani = taksitSayisi switch
        {
            0 => "Ödeme planı oluşturulmamış.",
            1 => "Tek seferde (peşin) ödeme.",
            _ => $"{taksitSayisi} taksitte ödeme; taksitler aşağıda listelenmiştir."
        };

        var kutu = new XRPanel
        {
            LocationF = new PointF(0, 196),
            SizeF = new SizeF(Genislik, 70),
            BackColor = BaslikZemini,
            Borders = BorderSide.All,
            BorderColor = Vurgu,
            BorderWidth = 1f
        };
        kutu.Controls.Add(Etiket("YILLIK PRİM", 14, 10, 300, 18, 9f, kalin: true, Soluk));
        kutu.Controls.Add(Etiket(odemePlani, 14, 34, 400, 20, 9f, renk: Soluk));
        XRLabel tutar = Etiket(Para(_police.Prim), 380, 8, 333, 46, 22f, kalin: true, Vurgu);
        tutar.TextAlignment = TextAlignment.MiddleRight;
        kutu.Controls.Add(tutar);
        bant.Controls.Add(kutu);
        return bant;
    }

    private DetailReportBand TaksitBandi()
    {
        List<Taksit> taksitler = _police.Taksitler.OrderBy(t => t.TaksitNo).ToList();
        var rapor = new DetailReportBand { DataSource = taksitler, Level = 0 };

        // Kolonlar: no | vade | tutar | durum | ödeme tarihi
        float[] genislikler = [70, 165, 165, 162, 165];

        var baslik = new ReportHeaderBand { HeightF = taksitler.Count == 0 ? 56f : 34f + SatirYuksekligi };
        baslik.Controls.Add(BolumBasligi("TAKSİT PLANI", 0, 4, Genislik));
        if (taksitler.Count == 0)
        {
            baslik.Controls.Add(Etiket("Bu poliçe için taksit planı bulunmuyor.", 0, 32, Genislik, 20, 9f, renk: Soluk));
        }
        else
        {
            XRTable kolonBasliklari = Tablo(0, 34, genislikler,
                ["Taksit", "Vade Tarihi", "Tutar", "Durum", "Ödeme Tarihi"]);
            foreach (XRTableCell hucre in kolonBasliklari.Rows[0].Cells)
            {
                hucre.BackColor = Vurgu;
                hucre.ForeColor = Color.White;
                hucre.Font = new DXFont(YaziTipi, 9f, DXFontStyle.Bold);
            }

            kolonBasliklari.Rows[0].Cells[2].TextAlignment = TextAlignment.MiddleRight;
            baslik.Controls.Add(kolonBasliklari);
        }

        rapor.Bands.Add(baslik);

        var detay = new DetailBand { HeightF = SatirYuksekligi };
        XRTable satir = Tablo(0, 0, genislikler, ["", "", "", "", ""]);
        XRTableCellCollection hucreler = satir.Rows[0].Cells;
        Bagla(hucreler[0], "[TaksitNo]", "{0}. taksit");
        Bagla(hucreler[1], "[VadeTarihi]", "{0:dd.MM.yyyy}");
        Bagla(hucreler[2], "[Tutar]", "{0:n2} ₺");
        Bagla(hucreler[3], "Iif([OdendiMi], 'Ödendi', Iif([GecikmisMi], 'Gecikmiş', 'Bekliyor'))");
        hucreler[3].ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "ForeColor",
            "Iif([OdendiMi], '#16A16C', Iif([GecikmisMi], '#D92E3A', '#505050'))"));
        Bagla(hucreler[4], "Iif(IsNull([OdemeTarihi]), '-', FormatString('{0:dd.MM.yyyy}', [OdemeTarihi]))");
        hucreler[2].TextAlignment = TextAlignment.MiddleRight;
        detay.Controls.Add(satir);
        rapor.Bands.Add(detay);

        if (taksitler.Count > 0)
        {
            decimal odenen = taksitler.Where(t => t.OdendiMi).Sum(t => t.Tutar);
            decimal toplam = taksitler.Sum(t => t.Tutar);
            var alt = new ReportFooterBand { HeightF = 34f };
            XRTable toplamSatiri = Tablo(0, 0, genislikler,
                ["Toplam", "", Para(toplam), $"Ödenen: {Para(odenen)}", $"Kalan: {Para(toplam - odenen)}"]);
            foreach (XRTableCell hucre in toplamSatiri.Rows[0].Cells)
            {
                hucre.Font = new DXFont(YaziTipi, 9f, DXFontStyle.Bold);
                hucre.BackColor = BaslikZemini;
            }

            toplamSatiri.Rows[0].Cells[2].TextAlignment = TextAlignment.MiddleRight;
            alt.Controls.Add(toplamSatiri);
            rapor.Bands.Add(alt);
        }

        return rapor;
    }

    private static ReportFooterBand ImzaBandi()
    {
        var bant = new ReportFooterBand { HeightF = 130f };
        const float kutuGenisligi = 260f;
        foreach ((string baslik, float x) in new[] { ("Acente (Kaşe / İmza)", 0f), ("Sigortalı (İmza)", Genislik - kutuGenisligi) })
        {
            bant.Controls.Add(new XRLine { LocationF = new PointF(x, 90), SizeF = new SizeF(kutuGenisligi, 4), ForeColor = Soluk });
            XRLabel etiket = Etiket(baslik, x, 96, kutuGenisligi, 20, 9f, renk: Soluk);
            etiket.TextAlignment = TextAlignment.TopCenter;
            bant.Controls.Add(etiket);
        }

        bant.Controls.Add(Etiket(
            "Bu belge bilgilendirme amaçlıdır. Poliçe şartları ve teminat ayrıntıları için acentenize başvurunuz.",
            0, 20, Genislik, 20, 8f, renk: Soluk));
        return bant;
    }

    private static PageFooterBand SayfaAltBandi()
    {
        var bant = new PageFooterBand { HeightF = 28f };
        bant.Controls.Add(new XRLine { LocationF = new PointF(0, 0), SizeF = new SizeF(Genislik, 4), ForeColor = Cizgi });
        bant.Controls.Add(new XRPageInfo
        {
            LocationF = new PointF(0, 6),
            SizeF = new SizeF(400, 18),
            PageInfo = PageInfo.DateTime,
            TextFormatString = $"{AcenteAdi} · Yazdırılma: {{0:dd.MM.yyyy HH:mm}}",
            Font = new DXFont(YaziTipi, 8f),
            ForeColor = Soluk
        });
        bant.Controls.Add(new XRPageInfo
        {
            LocationF = new PointF(Genislik - 200, 6),
            SizeF = new SizeF(200, 18),
            PageInfo = PageInfo.NumberOfTotal,
            TextFormatString = "Sayfa {0} / {1}",
            TextAlignment = TextAlignment.TopRight,
            Font = new DXFont(YaziTipi, 8f),
            ForeColor = Soluk
        });
        return bant;
    }

    // ---- Yardımcılar ----

    private static XRLabel Etiket(string metin, float x, float y, float genislik, float yukseklik, float punto,
        bool kalin = false, Color? renk = null) =>
        new()
        {
            Text = metin,
            LocationF = new PointF(x, y),
            SizeF = new SizeF(genislik, yukseklik),
            Font = new DXFont(YaziTipi, punto, kalin ? DXFontStyle.Bold : DXFontStyle.Regular),
            ForeColor = renk ?? Color.Black,
            Padding = new PaddingInfo(0, 0, 0, 0),
            Borders = BorderSide.None,
            WordWrap = true
        };

    private static XRLabel BolumBasligi(string metin, float x, float y, float genislik)
    {
        XRLabel etiket = Etiket(metin, x, y, genislik, 22, 10f, kalin: true, Vurgu);
        etiket.Borders = BorderSide.Bottom;
        etiket.BorderColor = Vurgu;
        etiket.BorderWidth = 1f;
        return etiket;
    }

    /// <summary>İki kolonlu (ad | değer) bilgi tablosu.</summary>
    private static XRTable BilgiTablosu(float x, float y, float genislik, (string Ad, string Deger)[] satirlar)
    {
        var tablo = new XRTable { LocationF = new PointF(x, y), SizeF = new SizeF(genislik, satirlar.Length * SatirYuksekligi) };
        tablo.BeginInit();
        foreach ((string ad, string deger) in satirlar)
        {
            var satir = new XRTableRow { HeightF = SatirYuksekligi };
            satir.Cells.Add(Hucre(ad, 110f, Soluk));
            XRTableCell degerHucresi = Hucre(deger, genislik - 110f, Color.Black);
            degerHucresi.Font = new DXFont(YaziTipi, 9f, DXFontStyle.Bold);
            satir.Cells.Add(degerHucresi);
            tablo.Rows.Add(satir);
        }

        tablo.EndInit();
        return tablo;
    }

    /// <summary>Tek satırlı, verilen kolon genişliklerinde tablo.</summary>
    private static XRTable Tablo(float x, float y, float[] genislikler, string[] metinler)
    {
        var tablo = new XRTable { LocationF = new PointF(x, y), SizeF = new SizeF(genislikler.Sum(), SatirYuksekligi) };
        tablo.BeginInit();
        var satir = new XRTableRow { HeightF = SatirYuksekligi };
        for (int i = 0; i < genislikler.Length; i++)
        {
            satir.Cells.Add(Hucre(metinler[i], genislikler[i], Color.Black));
        }

        tablo.Rows.Add(satir);
        tablo.EndInit();
        return tablo;
    }

    private static XRTableCell Hucre(string metin, float genislik, Color renk) =>
        new()
        {
            Text = metin,
            WidthF = genislik,
            ForeColor = renk,
            Padding = new PaddingInfo(6, 6, 0, 0),
            TextAlignment = TextAlignment.MiddleLeft,
            Borders = BorderSide.Bottom,
            BorderColor = Cizgi,
            CanGrow = true
        };

    private static void Bagla(XRTableCell hucre, string ifade, string? bicim = null)
    {
        hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", ifade));
        if (bicim is not null)
        {
            hucre.TextFormatString = bicim;
        }
    }

    private static string Para(decimal tutar) => tutar.ToString("n2", Turkce) + " ₺";
}
