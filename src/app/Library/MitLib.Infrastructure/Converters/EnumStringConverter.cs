using MitLib.Infrastructure.Behavior;
using System;
using System.Globalization;
using System.Reflection;
using System.Windows.Data;

namespace MitLib.Infrastructure.Converters
{
    [ValueConversion(typeof(object), typeof(string))]
    public class EnumStringConverter : IValueConverter//MQ TODO can combine with EnumDisplayer class??
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value != null)
            {
                FieldInfo fi = value.GetType().GetField(value.ToString());

                if (fi != null)
                {
                    var attributes = (DisplayStringAttribute[])fi.GetCustomAttributes(typeof(DisplayStringAttribute), false);

                    if (attributes.Length > 0 && (!string.IsNullOrEmpty(attributes[0].ResourceKey)))
                        return attributes[0].ResourceKey;
                    else
                        return value.ToString();
                }
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new Exception("Cant convert back");
        }
    }
}