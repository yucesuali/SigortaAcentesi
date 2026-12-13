using DevExpress.Utils;
using DevExpress.XtraGrid.Columns;

namespace SigortaAcentesi.UI.Bilesenler;

/// <summary>Grid kolonlarında tekrar eden görüntüleme biçimleri.</summary>
public static class KolonBicimi
{
    public static GridColumn Tarih(GridColumn kolon)
    {
        kolon.DisplayFormat.FormatType = FormatType.DateTime;
        kolon.DisplayFormat.FormatString = "dd.MM.yyyy";
        return kolon;
    }

    public static GridColumn Para(GridColumn kolon)
    {
        kolon.DisplayFormat.FormatType = FormatType.Numeric;
        kolon.DisplayFormat.FormatString = "{0:n2} ₺";
        return kolon;
    }

    public static GridColumn Yuzde(GridColumn kolon)
    {
        kolon.DisplayFormat.FormatType = FormatType.Numeric;
        kolon.DisplayFormat.FormatString = "{0:0.##}";
        return kolon;
    }
}
