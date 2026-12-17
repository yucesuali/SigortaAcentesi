using DevExpress.Export.Xl;
using DevExpress.XtraEditors;

namespace SigortaAcentesi.UI.Bilesenler;

/// <summary>Tablodaki veri çubuğu kuralının aynı ölçek ve renklerle Excel karşılığını üretir.</summary>
public static class ExcelVeriCubugu
{
    /// <summary>
    /// Sınırları sayı olarak verilmiş kuralı çevirir. Uygulanacağı hücreleri (Ranges) çağıran ekler.
    /// Alt sınır kuralınkinden farklıysa üst sınır da aynı oranda büyütülür, böylece sıfır ekseninin yeri değişmez.
    /// </summary>
    public static XlConditionalFormatting Olustur(FormatConditionRuleDataBar kural, decimal altSinir)
    {
        var cubuk = new XlCondFmtRuleDataBar
        {
            FillColor = kural.Appearance.BackColor,
            BorderColor = kural.Appearance.BorderColor,
            NegativeFillColor = kural.AppearanceNegative.BackColor2,
            NegativeBorderColor = kural.AppearanceNegative.BorderColor,
            AxisColor = kural.AxisColor,
            GradientFill = true,
            MinLength = 0,
            MaxLength = 100
        };
        cubuk.MinValue.ObjectType = XlCondFmtValueObjectType.Number;
        cubuk.MinValue.Value = (double)altSinir;
        cubuk.MaxValue.ObjectType = XlCondFmtValueObjectType.Number;
        cubuk.MaxValue.Value = (double)(kural.Maximum * altSinir / kural.Minimum);

        var bicim = new XlConditionalFormatting();
        bicim.Rules.Add(cubuk);
        return bicim;
    }
}
