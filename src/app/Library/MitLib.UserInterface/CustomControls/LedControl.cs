using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MitLib.UserInterface.CustomControls
{
    internal class LedControl : CheckBox
    {
        static LedControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(LedControl), new FrameworkPropertyMetadata(typeof(LedControl)));
        }

        public static readonly DependencyProperty OnColorProperty =
            DependencyProperty.Register("OnColor", typeof(Brush), typeof(LedControl), new PropertyMetadata(Brushes.Green));

        public Brush OnColor
        {
            get { return (Brush)GetValue(OnColorProperty); }
            set { SetValue(OnColorProperty, value); }
        }

        public static readonly DependencyProperty OffColorProperty =
            DependencyProperty.Register("OffColor", typeof(Brush), typeof(LedControl), new PropertyMetadata(Brushes.Red));

        public Brush OffColor
        {
            get { return (Brush)GetValue(OffColorProperty); }
            set { SetValue(OffColorProperty, value); }
        }

        public static readonly DependencyProperty ToolTipContentProperty =
            DependencyProperty.Register("ToolTipContent", typeof(string), typeof(LedControl), new PropertyMetadata(""));

        public string ToolTipContent
        {
            get { return (string)GetValue(ToolTipContentProperty); }
            set { SetValue(ToolTipContentProperty, value); }
        }

        public static readonly DependencyProperty CheckBoxVisibleContentProperty =
          DependencyProperty.Register("CheckBoxVisible", typeof(bool), typeof(LedControl), new PropertyMetadata(true));

        public bool CheckBoxVisible
        {
            get { return (bool)GetValue(CheckBoxVisibleContentProperty); }
            set { SetValue(CheckBoxVisibleContentProperty, value); }
        }

    }
}