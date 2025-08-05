// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AlarmTypeConverter.cs" company="">
//
// </copyright>
// <summary>
//   The alarm type converter.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.Alarm.Converters
{
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Logging;
    using System;
    using System.Globalization;
    using System.Windows;
    using System.Windows.Data;
    using System.Windows.Media.Imaging;

    /// <summary>
    ///     The alarm type converter.
    /// </summary>
    [ValueConversion(typeof(AlarmType), typeof(BitmapImage))]
    public class AlarmTypeConverter : IValueConverter
    {
        #region Public Methods and Operators

        /// <summary>
        /// The convert.
        /// </summary>
        /// <param name="value">
        /// The value.
        /// </param>
        /// <param name="targetType">
        /// The target type.
        /// </param>
        /// <param name="parameter">
        /// The parameter.
        /// </param>
        /// <param name="culture">
        /// The culture.
        /// </param>
        /// <returns>
        /// The <see cref="object"/>.
        /// </returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                switch ((AlarmType)value)
                {
                    case AlarmType.Jam:
                        return Application.Current.FindResource("AlarmJamIcon") as BitmapImage;

                    case AlarmType.Warning:
                    case AlarmType.WarningWithAssist:
                        return Application.Current.FindResource("AlarmWarningIcon") as BitmapImage;

                    default:
                        return null;
                }
            }
            catch (ResourceReferenceKeyNotFoundException e)
            {
                Console.WriteLine(e.Message);
                this.Log().ErrorFormat("Converter Exception:", e.Message);
            }

            return null;
        }

        /// <summary>
        /// The convert back.
        /// </summary>
        /// <param name="value">
        /// The value.
        /// </param>
        /// <param name="targetType">
        /// The target type.
        /// </param>
        /// <param name="parameter">
        /// The parameter.
        /// </param>
        /// <param name="culture">
        /// The culture.
        /// </param>
        /// <returns>
        /// The <see cref="object"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        #endregion Public Methods and Operators
    }
}