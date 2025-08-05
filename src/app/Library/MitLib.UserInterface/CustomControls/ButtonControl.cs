using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MitLib.UserInterface.CustomControls
{
    internal class ButtonControl : Button
    {
        static ButtonControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ButtonControl), new FrameworkPropertyMetadata(typeof(ButtonControl)));
        }

        public static readonly DependencyProperty MouseOverColorProperty =
            DependencyProperty.Register("MouseOverColor", typeof(Brush), typeof(ButtonControl), new PropertyMetadata(Brushes.White));

        public Brush MouseOverColor
        {
            get { return (Brush)GetValue(MouseOverColorProperty); }
            set { SetValue(MouseOverColorProperty, value); }
        }
    }
}