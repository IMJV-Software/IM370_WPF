using MitLib.Infrastructure.Behavior;
using System.ComponentModel.Composition;
using System.Windows;
using MitLib.Infrastructure.Logging;
using MitLib.Infrastructure.Services;
using System;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace MitLib.Infrastructure.Views
{
    /// <summary>
    /// Interaction logic for MessageBoxView.xaml
    /// </summary>
    [Export]
    public partial class MessageBoxView : Window
    {
        private const int GWL_STYLE = -16;
        private const int WS_SYSMENU = 0x80000;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        /// <summary>
        /// common service
        /// </summary>
        private CommonMessageService commonservice = new CommonMessageService();

        public MessageBoxView(string str)
        {
            InitializeComponent();
            TextDisplay.Text = str;
            this.MaxHeight = GetMaxWindowHeight();

            UpdateLanguageMenu();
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

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            this.Log().InfoFormat("Confirm Message Box:{0}: OK", TextDisplay.Text);
            DialogResult = true;
            this.Close();
        }

        private double GetMaxWindowHeight()
        {
            GetScreenSizeBehavior screen = GetScreenSizeBehavior.GetScreenFrom(this);
            return screen.WorkingArea.Height;
        }

        #region public LanguageProperties and Methods

        public static readonly DependencyProperty OKProperty = DependencyProperty.Register("OKText", typeof(string), typeof(MessageBoxView), new UIPropertyMetadata(string.Empty));

        /// <summary>
        /// OKText
        /// </summary>
        public string OKText
        {
            get { return (string)GetValue(OKProperty); }
            set { SetValue(OKProperty, value); }
        }

        /// <summary>
        /// UpdateLanguageMenu
        /// </summary>
        public void UpdateLanguageMenu()
        {
            OKText = commonservice.GetMessageLanguageName("Ok");
        }
        #endregion
    }
}