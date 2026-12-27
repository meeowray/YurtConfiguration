using System.Globalization;

namespace YurtConfiguration.Converters;

public class HexToColorConverter: IValueConverter
{
    // from ViewModel into screen: "#B22222" → red color
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string hex && !string.IsNullOrWhiteSpace(hex))
            return Color.FromArgb(hex);
        return Colors.Transparent;
    }

    // back
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
