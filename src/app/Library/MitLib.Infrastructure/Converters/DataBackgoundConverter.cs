using MitLib.Infrastructure.Logging;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace MitLib.Infrastructure.Converters
{
    [ValueConversion(typeof(bool), typeof(SolidColorBrush))]
    public class DataBackgoundConverter : IValueConverter
    {
        #region Public Methods

        private const string RedColor = "#FFFFB083";

        public object Convert(object values, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (((bool)values))
                    return new BrushConverter().ConvertFrom(RedColor);
                else
                    return new SolidColorBrush(Colors.LightGreen);
            }
            catch (ResourceReferenceKeyNotFoundException e)
            {
                Console.WriteLine(e.Message);
                this.Log().ErrorFormat("Converter Exception: ", e.Message);
            }

            return null;
        }

        public object ConvertBack(object value, Type targetTypes, object parameter, CultureInfo culture)
        {
            return null;
        }

        #endregion Public Methods
    }

    [ValueConversion(typeof(string), typeof(SolidColorBrush))]
    public class BackgoundConverter : IValueConverter
    {
        #region Public Methods

        private const string RedColor = "#FFFFB083";

        public object Convert(object values, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                int data = (int)values;
                var myColor = System.Drawing.Color.FromArgb(data);
                Color mediacolor = System.Windows.Media.Color.FromArgb(myColor.A, myColor.R, myColor.G, myColor.B);
                SolidColorBrush BinColor = new SolidColorBrush(mediacolor);
                return BinColor;
            }
            catch (ResourceReferenceKeyNotFoundException e)
            {
                Console.WriteLine(e.Message);
                this.Log().ErrorFormat("Converter Exception: ", e.Message);
            }

            return null;
        }

        public object ConvertBack(object value, Type targetTypes, object parameter, CultureInfo culture)
        {
            return null;
        }

        #endregion Public Methods
    }
}