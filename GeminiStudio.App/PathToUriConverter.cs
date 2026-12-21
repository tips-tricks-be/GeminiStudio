using System.Globalization;
using System.Windows.Data;

namespace GeminiStudio.App;

public sealed class PathToUriConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is string path && !string.IsNullOrEmpty(path)
            ? new Uri(path)
            : null!;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
