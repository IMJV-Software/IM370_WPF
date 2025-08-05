using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MitLib.UserInterface.CustomComponents.UIComponents
{
    /// <summary>
    /// Interaction logic for LedCheckBox.xaml
    /// </summary>
    public partial class LedCheckBox : UserControl
    {
        public LedCheckBox()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty CheckBoxIsCheckedProperty =
            DependencyProperty.Register("CheckBoxIsChecked", typeof(bool), typeof(LedCheckBox), new PropertyMetadata(false));

        public bool CheckBoxIsChecked
        {
            get { return (bool)GetValue(CheckBoxIsCheckedProperty); }
            set { SetValue(CheckBoxIsCheckedProperty, value); }
        }

        public static readonly DependencyProperty CheckBoxContentProperty =
            DependencyProperty.Register("CheckBoxContent", typeof(string), typeof(LedCheckBox), new PropertyMetadata(null));

        public string CheckBoxContent
        {
            get { return (string)GetValue(CheckBoxContentProperty); }
            set { SetValue(CheckBoxContentProperty, value); }
        }

        public static readonly DependencyProperty CheckBoxLedHeightProperty =
            DependencyProperty.Register("CheckBoxLedHeight", typeof(double), typeof(LedCheckBox), new PropertyMetadata(0.0));

        public double CheckBoxLedHeight
        {
            get { return (double)GetValue(CheckBoxLedHeightProperty); }
            set { SetValue(CheckBoxLedHeightProperty, value); }
        }

        public static readonly DependencyProperty CheckBoxLedOffColorProperty =
            DependencyProperty.Register("CheckBoxOffColor", typeof(Brush), typeof(LedCheckBox), new PropertyMetadata(Brushes.Red));

        public Brush CheckBoxOffColor
        {
            get { return (Brush)GetValue(CheckBoxLedOffColorProperty); }
            set { SetValue(CheckBoxLedOffColorProperty, value); }
        }

        public static readonly DependencyProperty CheckBoxOnColorProperty =
            DependencyProperty.Register("CheckBoxOnColor", typeof(Brush), typeof(LedCheckBox), new PropertyMetadata(Brushes.LimeGreen));

        public Brush CheckBoxOnColor
        {
            get { return (Brush)GetValue(CheckBoxOnColorProperty); }
            set { SetValue(CheckBoxOnColorProperty, value); }
        }

        public static readonly DependencyProperty CheckBoxStyleProperty =
            DependencyProperty.Register("CheckBoxStyle", typeof(int), typeof(LedCheckBox), new PropertyMetadata(0));

        public int CheckBoxStyle
        {
            get { return (int)GetValue(CheckBoxStyleProperty); }
            set { SetValue(CheckBoxStyleProperty, value); }
        }

        public static readonly DependencyProperty CheckBoxToolTipContentProperty =
            DependencyProperty.Register("CheckBoxToolTipContent", typeof(string), typeof(LedCheckBox), new PropertyMetadata(""));

        public string CheckBoxToolTipContent
        {
            get { return (string)GetValue(CheckBoxToolTipContentProperty); }
            set { SetValue(CheckBoxToolTipContentProperty, value); }
        }

        public static readonly DependencyProperty CheckBoxBackGroundProperty =
            DependencyProperty.Register("CheckBoxBackGround", typeof(Brush), typeof(LedCheckBox), new PropertyMetadata(Brushes.White));

        public string CheckBoxBackGround
        {
            get { return (string)GetValue(CheckBoxBackGroundProperty); }
            set { SetValue(CheckBoxBackGroundProperty, value); }
        }

        public static readonly DependencyProperty CheckBoxVisibleProperty =
           DependencyProperty.Register("CheckBoxVisible", typeof(bool), typeof(LedCheckBox), new PropertyMetadata(true));

        public bool CheckBoxVisible
        {
            get { return (bool)GetValue(CheckBoxVisibleProperty); }
            set { SetValue(CheckBoxVisibleProperty, value); }
        }
    }
}