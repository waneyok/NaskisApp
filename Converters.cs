using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace NaskisApp
{
    public class FirstCharConverter : IValueConverter
    {
        public static readonly FirstCharConverter Instance = new FirstCharConverter();
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string s && s.Length > 0)
                return s[0].ToString().ToUpper();
            return "?";
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }

    public class RoleColorConverter : IValueConverter
    {
        public static readonly RoleColorConverter Instance = new RoleColorConverter();
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string role)
            {
                switch (role.ToLower())
                {
                    case "admin": return new SolidColorBrush(Color.FromRgb(217, 164, 65));
                    case "manager": return new SolidColorBrush(Color.FromRgb(31, 168, 163));
                    case "user": return new SolidColorBrush(Color.FromRgb(18, 59, 109));
                    default: return new SolidColorBrush(Color.FromRgb(45, 55, 72));
                }
            }
            return new SolidColorBrush(Color.FromRgb(45, 55, 72));
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}
