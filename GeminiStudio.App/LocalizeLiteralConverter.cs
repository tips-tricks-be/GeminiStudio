using System.Globalization;
using System.Windows.Data;
using GeminiStudio.Core.Localization;

namespace GeminiStudio.App;

/// <summary>
/// Translates known Dutch literals (preset names, option values, categories, ...)
/// for display. Values without a translation are shown unchanged.
/// </summary>
public sealed class LocalizeLiteralConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        LocalizationService.Instance.TranslateLiteral(value as string);

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
