using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Collections.Specialized;

namespace MitLib.Infrastructure.Converters
{
    public class BitVector32ToBool : IValueConverter
    {
        BitVector32 vOrgValue;

        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            vOrgValue = (BitVector32)value;
            int mask = int.Parse((string)parameter);

            bool bState = vOrgValue[mask];
            return bState;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            bool bState = (bool)value;
            int mask = int.Parse((string)parameter);

            vOrgValue[mask] = bState;

            return vOrgValue;
        }
    }
}
