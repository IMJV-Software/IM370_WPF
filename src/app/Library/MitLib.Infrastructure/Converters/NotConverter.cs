using System;
using System.Globalization;
using System.Windows.Data;

namespace MitLib.Infrastructure.Converters
{
    public class NotConverter : IValueConverter
    {
        public object Convert(object values, Type targetType, object parameter, CultureInfo culture)
        {
            return !(bool)values;
        }

        public object ConvertBack(object value, Type targetTypes, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}