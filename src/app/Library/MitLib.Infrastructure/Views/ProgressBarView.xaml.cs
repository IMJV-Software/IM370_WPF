using System.ComponentModel.Composition;
using System.Windows;
using MitLib.Infrastructure.Logging;
using System;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace MitLib.Infrastructure.Views
{
    /// <summary>
    /// Interaction logic for ProgressBar.xaml
    /// </summary>
    [Export]
    public partial class ProgressBarView : Window
    {
        private const int GWL_STYLE = -16;
        private const int WS_SYSMENU = 0x80000;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        private delegate void UpdateProgressBarDelegate(DependencyProperty dp, object value);

        public ProgressBarView(string str)
        {
            InitializeComponent();
            label.Text = str;
            this.Log().InfoFormat("Progress Bar View:{0}", label.Text);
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
    }
}