// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LightColorConverter.cs" company="MIT">
//
// </copyright>
// <summary>
//   The Light color converter.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Converters
{
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Logging;
    using System;
    using System.Globalization;
    using System.Windows;
    using System.Windows.Data;
    using System.Windows.Media.Imaging;

    public class LightColorConverter : IValueConverter
    {
        #region Public Methods

        public object Convert(object values, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (!((LampInfo)values).Status)
                    return Application.Current.FindResource("LampOff") as BitmapImage;
                else
                {
                    switch (((LampInfo)values).Index)
                    {
                        case (int)LampNameEnum.RedLight:
                            return Application.Current.FindResource("LampRed") as BitmapImage;

                        case (int)LampNameEnum.AmberLight:
                            return Application.Current.FindResource("LampAmber") as BitmapImage;

                        case (int)LampNameEnum.GreenLight:
                            return Application.Current.FindResource("LampGreen") as BitmapImage;

                        default:
                            break;
                    }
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
            //throw new NotImplementedException();
            return null;
        }

        #endregion Public Methods
    }
}