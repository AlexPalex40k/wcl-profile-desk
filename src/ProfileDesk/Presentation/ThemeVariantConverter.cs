using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Styling;

namespace ProfileDesk.Presentation;

public sealed class ThemeVariantConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is true ? ThemeVariant.Dark : ThemeVariant.Light;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
