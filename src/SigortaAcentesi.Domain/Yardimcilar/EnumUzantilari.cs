using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace SigortaAcentesi.Domain.Yardimcilar;

/// <summary>
/// Enum değerlerinin [Display(Name = ...)] ile verilen Türkçe metnini okur.
/// </summary>
public static class EnumUzantilari
{
    public static string Metin(this Enum deger)
    {
        FieldInfo? alan = deger.GetType().GetField(deger.ToString());
        return alan?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? deger.ToString();
    }
}
