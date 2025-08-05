using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MitLib.UserInterface.CustomComponents.UIComponents
{
    /// <summary>
    /// Interaction logic for GlossyToggleButton.xaml
    /// </summary>
    public partial class GlossyToggleButton : UserControl
    {
        public GlossyToggleButton()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty GlossyToggleButtonBackgroundProperty =
            DependencyProperty.Register("GlossyToggleButtonBackground", typeof(Brush), typeof(GlossyToggleButton), new PropertyMetadata(Brushes.White));

        public Brush GlossyToggleButtonBackground
        {
            get { return (Brush)GetValue(GlossyToggleButtonBackgroundProperty); }
            set { SetValue(GlossyToggleButtonBackgroundProperty, value); }
        }

        public static readonly DependencyProperty GlossyToggleButtonContentProperty =
           DependencyProperty.Register("GlossyToggleButtonContent", typeof(string), typeof(GlossyToggleButton), new PropertyMetadata(""));

        public string GlossyToggleButtonContent
        {
            get { return (string)GetValue(GlossyToggleButtonContentProperty); }
            set { SetValue(GlossyToggleButtonContentProperty, value); }
        }

        public static readonly DependencyProperty GlossyToggleButtonIsCheckedProperty =
           DependencyProperty.Register("GlossyToggleButtonIsChecked", typeof(bool), typeof(GlossyToggleButton), new PropertyMetadata(false));

        public bool GlossyToggleButtonIsChecked
        {
            get { return (bool)GetValue(GlossyToggleButtonIsCheckedProperty); }
            set { SetValue(GlossyToggleButtonIsCheckedProperty, value); }
        }

        public static readonly DependencyProperty GlossyToggleButtonToggleTextProperty =
           DependencyProperty.Register("GlossyToggleButtonToggleText", typeof(string), typeof(GlossyToggleButton), new PropertyMetadata(""));

        public string GlossyToggleButtonToggleText
        {
            get { return (string)GetValue(GlossyToggleButtonToggleTextProperty); }
            set { SetValue(GlossyToggleButtonToggleTextProperty, value); }
        }
    }
}