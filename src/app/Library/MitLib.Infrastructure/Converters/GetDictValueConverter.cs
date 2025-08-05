using System;
using System.Collections.Generic;
using System.Windows.Data;

namespace MitLib.Infrastructure.Converters
{
    public class GetDictValueConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value == null)
                return value;
            Type type = value.GetType();
            bool isDict = type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Dictionary<,>);

            if (isDict)
            {
                try
                {
                    var iteProp = type.GetProperty("Item");
                    var iteObj = iteProp.GetValue(value, new object[] { parameter.ToString() });
                    return iteObj;
                }
                catch (Exception)
                {
                    return null;
                }
            }

            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}