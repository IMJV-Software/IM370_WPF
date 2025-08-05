// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AlarmCategoryConverter.cs" company="">
//
// </copyright>
// <summary>
//   The alarm category converter.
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
    ///     The alarm category converter.
    /// </summary>
    [ValueConversion(typeof(AlarmCategory), typeof(BitmapImage))]
    public class AlarmCategoryConverter : IValueConverter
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
                switch ((AlarmCategory)value)
                {
                    case AlarmCategory.Category1:
                        return Application.Current.FindResource("AlarmCat1") as BitmapImage;

                    case AlarmCategory.Category2:
                        return Application.Current.FindResource("AlarmCat2") as BitmapImage;

                    case AlarmCategory.Category3:
                        return Application.Current.FindResource("AlarmCat3") as BitmapImage;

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