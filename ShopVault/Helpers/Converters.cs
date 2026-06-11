using System.Globalization;

namespace ShopVault.Helpers
{
    public class BoolToStarConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is true ? "★" : "☆";
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public class InvertBoolConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is false;
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is false;
    }
}
