using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace MitLib.UserInterface.CustomComponents.UIComponents
{
    /// <summary>
    /// Interaction logic for LedButton.xaml
    /// </summary>
    public partial class LedButton : UserControl
    {
        public LedButton()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty LedButtonBackgroundProperty =
            DependencyProperty.Register("LedButtonBackground", typeof(Brush), typeof(LedButton), new PropertyMetadata(Brushes.White));

        public Brush LedButtonBackground
        {
            get { return (Brush)GetValue(LedButtonBackgroundProperty); }
            set { SetValue(LedButtonBackgroundProperty, value); }
        }

        public static readonly DependencyProperty LedButtonContentProperty =
            DependencyProperty.Register("LedButtonContent", typeof(string), typeof(LedButton), new PropertyMetadata(""));

        public string LedButtonContent
        {
            get { return (string)GetValue(LedButtonContentProperty); }
            set { SetValue(LedButtonContentProperty, value); }
        }

        public static readonly DependencyProperty LedButtonMouseOverColorProperty =
            DependencyProperty.Register("LedButtonMouseOverColor", typeof(Brush), typeof(LedButton), new PropertyMetadata(Brushes.White));

        public Brush LedButtonMouseOverColor
        {
            get { return (Brush)GetValue(LedButtonMouseOverColorProperty); }
            set { SetValue(LedButtonMouseOverColorProperty, value); }
        }

        public static readonly DependencyProperty LedButtonCommandProperty =
            DependencyProperty.Register("LedButtonCommand", typeof(ICommand), typeof(LedButton), new PropertyMetadata(null));

        public ICommand LedButtonCommand
        {
            get { return (ICommand)GetValue(LedButtonCommandProperty); }
            set { SetValue(LedButtonCommandProperty, value); }
        }
    }
}