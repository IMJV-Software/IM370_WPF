using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MitLib.UserInterface.CustomComponents.Converters
{
    public class IntToStyleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            ResourceDictionary resourceDictionary = new ResourceDictionary
            {
                Source = new Uri("/MitLib.UserInterface;component/CustomComponents/LedCheckBox/LedCheckBoxResourceLibrary.xaml", UriKind.RelativeOrAbsolute)
            };
            switch ((int)value)
            {
                case 0:
                    {
                        return (Style)resourceDictionary["EclipseLEDCheckBox"];
                    }
                case 1:
                    {
                        return (Style)resourceDictionary["SquareLEDWithStateColorCheckBox"];
                    }
                default:
                    {
                        return (Style)resourceDictionary["EclipseLEDCheckBox"];
                    }
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}