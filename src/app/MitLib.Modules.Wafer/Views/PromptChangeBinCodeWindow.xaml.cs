using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;

namespace MitLib.Modules.Wafer.Views
{
    /// <summary>
    /// Interaction logic for PromptChangeBinCodeWindow.xaml
    /// </summary>
    public partial class PromptChangeBinCodeWindow : Window
    {
        public PromptChangeBinCodeWindow(string strdata, int bincolor)
        {
            InitializeComponent();
            BinCode = strdata;
            BinColor = bincolor;
        }

        public static readonly DependencyProperty BinCodeProperty = DependencyProperty.Register("BinCode", typeof(string), typeof(PromptChangeBinCodeWindow), new UIPropertyMetadata(string.Empty));
        public static readonly DependencyProperty BinColorProperty = DependencyProperty.Register("BinColor", typeof(int), typeof(PromptChangeBinCodeWindow), new UIPropertyMetadata(0));

        public string BinCode
        {
            get { return (string)GetValue(BinCodeProperty); }
            set { SetValue(BinCodeProperty, value); }
        }

        public int BinColor
        {
            get { return (int)GetValue(BinColorProperty); }
            set { SetValue(BinColorProperty, value); }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            this.Close();
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            this.Close();
        }

        private void Color_Click(object sender, RoutedEventArgs e)
        {
            ColorDialog dialog = new ColorDialog();
            dialog.FullOpen = true;
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Color mediacolor = Color.FromArgb(dialog.Color.A, dialog.Color.R, dialog.Color.G, dialog.Color.B);
                BinColor = BitConverter.ToInt32(new byte[] { mediacolor.B, mediacolor.G, mediacolor.R, mediacolor.A }, 0);
            }
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            // MIN Value is 0 and MAX value is 255
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
            if (e.Handled)
            {
                return;
            }
            var textBox = sender as System.Windows.Controls.TextBox;
            bool bFlag = false;
            if (!string.IsNullOrWhiteSpace(e.Text) && !string.IsNullOrWhiteSpace(textBox.Text))
            {
                string str = textBox.Text + e.Text;
                bFlag = str.Length <= 2 ? false : true;
                if (str.Length == 3)
                {
                    bFlag = (Convert.ToInt32(str) <= 255) ? false : true;
                }
            }
            e.Handled = (Regex.IsMatch(e.Text, "[^0-9]+") || bFlag);
        }
    }
}