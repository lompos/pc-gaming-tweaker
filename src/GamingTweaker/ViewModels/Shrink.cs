using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace GamingTweaker.ViewModels;

/// <summary>Zieht von der Fensterhöhe ab, was Titel, Knöpfe und Ränder brauchen.</summary>
public sealed class Shrink(double by) : IValueConverter
{
    public static Shrink ForQuestion { get; } = new(260);
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => Math.Max(120, (double)value - by);
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotSupportedException();
}

/// <summary>Blendet Zusatztext in niedrigen Fenstern aus, damit für die Liste genug Platz bleibt.</summary>
public sealed class WhenRoomy : IValueConverter
{
    public static WhenRoomy Show { get; } = new();
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => (double)value >= 680 ? Visibility.Visible : Visibility.Collapsed;
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotSupportedException();
}
