using System;
using System.Windows.Data;

namespace MitLib.Infrastructure.Converters
{
    public class ArrayConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            //  string val = value.ToString();
            //  char[] c = val.ToCharArray();
            return value;
            //  return c.First();
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            // throw new NotImplementedException();
            return value;
        }
    }

    public class BoolArrayConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            //  string val = value.ToString();
            //  char[] c = val.ToCharArray();
            bool bvalue = (bool)value;
            return bvalue;
            //  return c.First();
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            // throw new NotImplementedException();
            bool bvalue = (bool)value;
            return bvalue;
        }
    }
}