using MitLib.Infrastructure.IniFile;
using MitLib.Infrastructure.Logging;
using System;
using System.Windows;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace MitLib.Infrastructure.Views
{
    /// <summary>
    /// Interaction logic for RetryMessageBoxWindow.xaml
    /// </summary>
    public partial class PromptManualKeyinWindow : Window
    {
        private const int GWL_STYLE = -16;
        private const int WS_SYSMENU = 0x80000;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);


        private string m_sPublishKey;
        private string m_sPublishSection;
        private MitLib.Utility.IniFiles.IniFile m_runtimeIni = new Utility.IniFiles.IniFile(IniConstData.RUNTIME_INI);

        public PromptManualKeyinWindow(string strmsg, string publishSection, string publishKey)
        {
            InitializeComponent();
            LabelName.Content = strmsg;
            m_sPublishKey = publishKey;
            m_sPublishSection = publishSection;
        }

        public static readonly DependencyProperty KeyInIDProperty = DependencyProperty.Register("KeyInID", typeof(string), typeof(PromptManualKeyinWindow), new UIPropertyMetadata(string.Empty));

        public string KeyInID
        {
            get { return (string)GetValue(KeyInIDProperty); }
            set { SetValue(KeyInIDProperty, value); }
        }

        /// <summary>
        /// Event to hide cross button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            SetWindowLong(hwnd, GWL_STYLE, GetWindowLong(hwnd, GWL_STYLE) & ~WS_SYSMENU);
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Log().InfoFormat("PromptManualKeyinWindow:{0}- {1}: Cancel", LabelName.Content, KeyInID);
            DialogResult = false;
            this.Close();
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            if (KeyInID == String.Empty)
            {
                MessageBoxView msgBox = new MessageBoxView(String.Format("{0} cannot be blank!\nPlease re-enter!", LabelName.Content));
                msgBox.ShowDialog();
            }
            else
            {
                if (m_sPublishKey != String.Empty && m_sPublishSection != String.Empty)
                {
                    // Have publishing section, publish to runtime.ini
                    m_runtimeIni.IniWriteValue(m_sPublishSection, m_sPublishKey, KeyInID);
                }
                this.Log().InfoFormat("PromptManualKeyinWindow:{0}- {1}: OK", LabelName.Content, KeyInID);
                DialogResult = true;
                this.Close();
            }
        }
    }
}