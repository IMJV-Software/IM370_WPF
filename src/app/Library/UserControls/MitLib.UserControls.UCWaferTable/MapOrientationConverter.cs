using MitLib.Infrastructure.Logging;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace MitLib.UserControls.UCWaferTable
{
    [ValueConversion(typeof(int), typeof(BitmapImage))]
    public class MapOrientationConverter : IValueConverter
    {
        #region Public Methods

        public object Convert(object values, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                //    WaferOrientation orientation;
                //    if (Enum.TryParse<WaferOrientation>((int)values, out orientation))
                switch ((int)values)
                {
                    case (int)WaferOrientation.Degree_0:
                        return Application.Current.FindResource("MapOrient0") as BitmapImage;

                    case (int)WaferOrientation.Degree_90:
                        return Application.Current.FindResource("MapOrient90") as BitmapImage;

                    case (int)WaferOrientation.Degree_180:
                        return Application.Current.FindResource("MapOrient180") as BitmapImage;

                    case (int)WaferOrientation.Degree_270:
                        return Application.Current.FindResource("MapOrient270") as BitmapImage;

                    default:
                        break;
                }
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

    public enum WaferOrientation
    {
        /// <summary>
        /// notch at bottom position
        /// </summary>
        Degree_0 = 0,

        /// <summary>
        /// nothc at left position
        /// </summary>
        Degree_90 = 90,

        /// <summary>
        /// notch at top position
        /// </summary>
        Degree_180 = 180,

        /// <summary>
        /// notch at right position
        /// </summary>
        Degree_270 = 270,
    }
}