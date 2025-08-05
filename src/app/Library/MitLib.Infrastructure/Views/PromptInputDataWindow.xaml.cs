using System.Windows;
using MitLib.Infrastructure.Logging;
using System;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace MitLib.Infrastructure.Views
{
    /// <summary>
    /// Interaction logic for RetryMessageBoxWindow.xaml
    /// </summary>
    public partial class PromptInputDataWindow : Window
    {
        private const int GWL_STYLE = -16;
        private const int WS_SYSMENU = 0x80000;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        public PromptInputDataWindow(string strmsg)
        {
            InitializeComponent();
            TextDisplay.Text = strmsg;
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

        private void Retry_Click(object sender, RoutedEventArgs e)
        {
            this.Log().InfoFormat("PromptInputDataWindow:{0}: OK", TextDisplay.Text);

            DialogResult = true;
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Log().InfoFormat("PromptInputDataWindow:{0}: Cancel", TextDisplay.Text);
            DialogResult = false;
            this.Close();
        }
    }
}