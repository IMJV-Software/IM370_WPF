using System;
using System.Globalization;
using System.Windows;

//using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace MitLib.Components.Behavior
{
    public class ComboboxWidthToMaxItemBehavior
    {
        public static readonly DependencyProperty ComboboxWidthToMaxItemProperty =
        DependencyProperty.RegisterAttached
        (
            "ComboboxWidthToMaxItem",
            typeof(bool),
            typeof(ComboboxWidthToMaxItemBehavior),
            new UIPropertyMetadata(false, OnComboboxWidthToMaxItemPropertyChanged)
        );

        public static bool GetComboboxWidthToMaxItem(DependencyObject obj)
        {
            return (bool)obj.GetValue(ComboboxWidthToMaxItemProperty);
        }

        public static void SetComboboxWidthToMaxItem(DependencyObject obj, bool value)
        {
            obj.SetValue(ComboboxWidthToMaxItemProperty, value);
        }

        private static void OnComboboxWidthToMaxItemPropertyChanged(DependencyObject dpo, DependencyPropertyChangedEventArgs e)
        {
            ComboBox comboBox = dpo as ComboBox;
            if (comboBox != null)
            {
                if ((bool)e.NewValue == true)
                    comboBox.Loaded += OnComboBoxLoaded;
                else
                    comboBox.Loaded -= OnComboBoxLoaded;
            }
        }

        private static void OnComboBoxLoaded(object sender, RoutedEventArgs e)
        {
            ComboBox comboBox = sender as ComboBox;
            Action action = () => { comboBox.SetWidthToMaxItem(); };
            comboBox.Dispatcher.BeginInvoke(action, DispatcherPriority.ContextIdle);
        }
    }

    public static class ComboBoxExtensionMethods
    {
        public static void SetWidthToMaxItem(this ComboBox comboBox)
        {
            double arrowWidth = 25;
            double maxWidth = 0;
            double temp = 0;

            Typeface tf = new Typeface("Calibri");
            SolidColorBrush brush = new SolidColorBrush(Colors.Black);
            FormattedText ft;
            foreach (var obj in comboBox.Items)
            {
                //20 is the global font size.
                ft = new FormattedText(obj.ToString(), CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, tf, 20, brush);
                temp = ft.Width;

                if (temp > maxWidth)
                {
                    maxWidth = temp;
                }
            }

            double idealWidth = maxWidth + arrowWidth;

            if (idealWidth > comboBox.Width)
                comboBox.Width = idealWidth;
        }
    }
}