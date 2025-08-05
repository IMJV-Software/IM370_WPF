using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace MitLib.UserInterface.CustomComponents.Converters
{
    public class BackgroundToStyleConverter : IValueConverter
    {
        private static readonly ResourceDictionary resourceDictionary = new ResourceDictionary
        {
            Source = new Uri("/MitLib.UserInterface;component/CustomComponents/LedButton/LedButtonResourceDictionary.xaml", UriKind.RelativeOrAbsolute)
        };

        private static readonly Dictionary<Color, Func<Style>> BtncolorToAction = new Dictionary<Color, Func<Style>>()
        {
            {Colors.LimeGreen,  () => { return (Style)resourceDictionary["RoundedLedWithRing_LimeGreen"]; }},
            {Colors.Red, () => { return (Style)resourceDictionary["RoundedLedWithRing_Red"]; }},
            {Colors.Orange, ()=> {return (Style)resourceDictionary["RoundedLedWithRing_Orange"];} },
            {Colors.IndianRed, ()=> {return (Style)resourceDictionary["RoundedLedWithRing_IndianRed"];} },
            {Colors.Purple, ()=> {return (Style)resourceDictionary["RoundedLedWithRing_Purple"];} },
            {Colors.Cyan, () => {return (Style)resourceDictionary["RoundedLedWithRing_Cyan"];} }
        };

        private static readonly Dictionary<Color, Func<Style>> TBcolorToAction = new Dictionary<Color, Func<Style>>()
        {
            {Colors.Cyan,  () => { return (Style)resourceDictionary["TBRoundedLedWithRing_Cyan"]; }},
        };

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var colorProp = value.GetType().GetProperty("Color");
            var colorValue = colorProp.GetValue(value, null);
            Func<Style> func = null;
            switch (parameter.ToString())
            {
                case "Button":
                    {
                        func = BtncolorToAction[(Color)ColorConverter.ConvertFromString(colorValue.ToString())];
                    }
                    break;

                case "ToggleButton":
                    {
                        func = TBcolorToAction[(Color)ColorConverter.ConvertFromString(colorValue.ToString())];
                    }
                    break;
            }

            return func();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}