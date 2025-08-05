using System.Windows;
using System.Windows.Controls.Primitives;

namespace MitLib.UserInterface.CustomControls
{
    internal class ToggleButtonControl : ToggleButton
    {
        public static readonly DependencyProperty ToggleTextProperty =
            DependencyProperty.Register("ToggleText", typeof(string), typeof(ToggleButtonControl), new PropertyMetadata(""));

        public string ToggleText
        {
            get { return (string)GetValue(ToggleTextProperty); }
            set { SetValue(ToggleTextProperty, value); }
        }
    }
}