using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace MitLib.UserInterface.CustomComponents.UIComponents
{
    /// <summary>
    /// Interaction logic for GlossyButton.xaml
    /// </summary>
    public partial class GlossyButton : UserControl
    {
        public GlossyButton()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty GlossyButtonBackgroundProperty =
            DependencyProperty.Register("GlossyButtonBackground", typeof(Brush), typeof(GlossyButton), new PropertyMetadata(Brushes.White));

        public Brush GlossyButtonBackground
        {
            get { return (Brush)GetValue(GlossyButtonBackgroundProperty); }
            set { SetValue(GlossyButtonBackgroundProperty, value); }
        }

        public static readonly DependencyProperty GlossyButtonContentProperty =
            DependencyProperty.Register("GlossyButtonContent", typeof(string), typeof(GlossyButton), new PropertyMetadata(""));

        public string GlossyButtonContent
        {
            get { return (string)GetValue(GlossyButtonContentProperty); }
            set { SetValue(GlossyButtonContentProperty, value); }
        }

        public static readonly DependencyProperty GlossyButtonMouseOverColorProperty =
            DependencyProperty.Register("GlossyButtonMouseOverColor", typeof(Brush), typeof(GlossyButton), new PropertyMetadata(Brushes.White));

        public Brush GlossyButtonMouseOverColor
        {
            get { return (Brush)GetValue(GlossyButtonMouseOverColorProperty); }
            set { SetValue(GlossyButtonMouseOverColorProperty, value); }
        }

        public static readonly DependencyProperty GlossyButtonCommandProperty =
            DependencyProperty.Register("GlossyButtonCommand", typeof(ICommand), typeof(GlossyButton), new PropertyMetadata(null));

        public ICommand GlossyButtonCommand
        {
            get { return (ICommand)GetValue(GlossyButtonCommandProperty); }
            set { SetValue(GlossyButtonCommandProperty, value); }
        }
    }
}