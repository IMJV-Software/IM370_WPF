using System;
using System.Globalization;
using System.Windows.Data;

namespace MitLib.Infrastructure.Converters
{
    public class RadioButtonCheckedConverter : IValueConverter
    {
        public object Convert(object values, Type targetType, object parameter, CultureInfo culture)
        {
            return values.Equals(parameter);
        }

        public object ConvertBack(object value, Type targetTypes, object parameter, CultureInfo culture)
        {
            return value.Equals(true) ? parameter : Binding.DoNothing;
        }
    }
}