using System;
using System.Windows;
using System.Windows.Data;

namespace MitLib.Infrastructure.Converters
{
    public class MarginConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            Thickness margin = new Thickness
            {
                Left = (double)values[0],
                Top = (double)values[1],
                Right = (double)values[2],
                Bottom = (double)values[3]
            };

            return margin;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}