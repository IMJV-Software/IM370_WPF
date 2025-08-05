using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MitLib.Infrastructure.Converters
{
    public class BoolToStarLengthConverter : IValueConverter
    {
        public object Convert(object values, Type targetType, object parameter, CultureInfo culture)
        {
            if ((bool)values)
            {
                return new GridLength(System.Convert.ToDouble(parameter), GridUnitType.Star);
            }
            else
                return new GridLength(0);
        }

        public object ConvertBack(object value, Type targetTypes, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}