using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace DaliMaster.App.Converters;

public sealed class BoolToBrushConverter : IValueConverter
{
    public object Convert(object value, Type t, object p, CultureInfo c)
        => (value is bool b && b) ? new SolidColorBrush(Color.FromRgb(0x4C, 0xC2, 0x6A))
                                  : new SolidColorBrush(Color.FromRgb(0x6E, 0x6E, 0x6E));
    public object ConvertBack(object value, Type t, object p, CultureInfo c) => throw new NotSupportedException();
}

public sealed class LevelToPercentConverter : IValueConverter
{
    public object Convert(object value, Type t, object p, CultureInfo c)
        => value is int i && i >= 0 ? $"{i * 100 / 254}%" : "—";
    public object ConvertBack(object value, Type t, object p, CultureInfo c) => throw new NotSupportedException();
}

public sealed class HexBytesConverter : IValueConverter
{
    public object Convert(object value, Type t, object p, CultureInfo c)
        => value is byte[] b ? string.Join(" ", b.Select(x => x.ToString("X2"))) : "";
    public object ConvertBack(object value, Type t, object p, CultureInfo c) => throw new NotSupportedException();
}

public sealed class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type t, object p, CultureInfo c)
        => (value is bool b && b) ? Visibility.Visible : Visibility.Collapsed;
    public object ConvertBack(object value, Type t, object p, CultureInfo c)
        => value is Visibility v && v == Visibility.Visible;
}
