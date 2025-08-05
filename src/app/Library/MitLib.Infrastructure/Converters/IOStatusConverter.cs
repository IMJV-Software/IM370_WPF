// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StatusConverter.cs" company="">
//
// </copyright>
// <summary>
//   The Status converter.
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

    /// <summary>
    ///     The Input Status converter.
    /// </summary>
    [ValueConversion(typeof(IOStatus), typeof(BitmapImage))]
    public class IOStatusConverter : IValueConverter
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
                switch ((IOStatus)value)
                {
                    case IOStatus.Off:
                        return Application.Current.FindResource("OffIcon") as BitmapImage;

                    case IOStatus.On:
                        return Application.Current.FindResource("OnIcon") as BitmapImage;

                    default:
                        return null;
                }
            }
            catch (ResourceReferenceKeyNotFoundException e)
            {
                Console.WriteLine(e.Message);
                this.Log().ErrorFormat("Exception: ", e.Message);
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