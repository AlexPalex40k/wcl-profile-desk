using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Styling;

namespace ProfileDesk.Presentation;

/// <summary>Maps the view model's dark-mode setting to an Avalonia theme variant.</summary>
public sealed class ThemeVariantConverter : IValueConverter
{
    /// <summary>Returns the dark variant for <see langword="true"/> and the light variant for other values.</summary>
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is true ? ThemeVariant.Dark : ThemeVariant.Light;
    }

    /// <summary>Always throws because theme conversion is used only in one-way bindings.</summary>
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
