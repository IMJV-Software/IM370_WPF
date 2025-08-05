using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MitLib.Infrastructure.Converters
{
    public class RectConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            return new Rect(0d, values[3].ToString() == "Top" ? 0 : (double)values[0], (double)values[1] + 40, (double)values[2] + 20); //Margin Compensation
            //return new Rect(0d, 0d, 200d, 80d);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}