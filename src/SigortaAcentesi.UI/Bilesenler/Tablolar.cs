using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace SigortaAcentesi.UI.Bilesenler;

/// <summary>
/// Detay pencerelerindeki ve yan panellerdeki küçük, salt okunur tabloların (GridControl + GridView)
/// aynı ayarlarla kurulması. Ana liste sayfaları bunun yerine TemelListeSayfasi kullanır.
/// </summary>
public static class Tablolar
{
    /// <summary>Grid'i verilen kapsayıcıya yerleştirir ve salt okunur bir GridView bağlar.</summary>
    public static GridView SaltOkunur(GridControl grid, Control kapsayici, bool altBilgi = true)
    {
        var v = new GridView(grid);
        grid.Dock = DockStyle.Fill;
        grid.MainView = v;
        grid.ViewCollection.Add(v);
        v.OptionsBehavior.AutoPopulateColumns = false;
        v.OptionsBehavior.Editable = false;
        v.OptionsBehavior.ReadOnly = true;
        v.OptionsDetail.EnableMasterViewMode = false;
        v.OptionsView.ShowGroupPanel = false;
        v.OptionsView.ShowFooter = altBilgi;
        v.OptionsView.ShowIndicator = false;
        v.OptionsSelection.EnableAppearanceFocusedCell = false;
        v.FocusRectStyle = DrawFocusRectStyle.RowFullFocus;
        v.RowHeight = 26;
        kapsayici.Controls.Add(grid);
        return v;
    }

    public static GridColumn Kolon(GridView v, string alan, string baslik, int genislik)
    {
        GridColumn kolon = v.Columns.AddVisible(alan, baslik);
        kolon.Width = genislik;
        return kolon;
    }
}
