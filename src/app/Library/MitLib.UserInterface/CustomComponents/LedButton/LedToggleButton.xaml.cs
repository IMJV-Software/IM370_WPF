using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MitLib.UserInterface.CustomComponents.UIComponents
{
    /// <summary>
    /// Interaction logic for LedToggleButton.xaml
    /// </summary>
    public partial class LedToggleButton : UserControl
    {
        public LedToggleButton()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty LedToggleButtonBackgroundProperty =
            DependencyProperty.Register("LedToggleButtonBackground", typeof(Brush), typeof(LedToggleButton), new PropertyMetadata(Brushes.White));

        public Brush LedToggleButtonBackground
        {
            get { return (Brush)GetValue(LedToggleButtonBackgroundProperty); }
            set { SetValue(LedToggleButtonBackgroundProperty, value); }
        }

        public static readonly DependencyProperty LedToggleButtonContentProperty =
           DependencyProperty.Register("LedToggleButtonContent", typeof(string), typeof(LedToggleButton), new PropertyMetadata(""));

        public string LedToggleButtonContent
        {
            get { return (string)GetValue(LedToggleButtonContentProperty); }
            set { SetValue(LedToggleButtonContentProperty, value); }
        }

        public static readonly DependencyProperty LedToggleButtonIsCheckedProperty =
           DependencyProperty.Register("LedToggleButtonIsChecked", typeof(bool), typeof(LedToggleButton), new PropertyMetadata(false));

        public bool LedToggleButtonIsChecked
        {
            get { return (bool)GetValue(LedToggleButtonIsCheckedProperty); }
            set { SetValue(LedToggleButtonIsCheckedProperty, value); }
        }

        public static readonly DependencyProperty LedToggleButtonToggleTextProperty =
           DependencyProperty.Register("LedToggleButtonToggleText", typeof(string), typeof(LedToggleButton), new PropertyMetadata(""));

        public string LedToggleButtonToggleText
        {
            get { return (string)GetValue(LedToggleButtonToggleTextProperty); }
            set { SetValue(LedToggleButtonToggleTextProperty, value); }
        }
    }
}