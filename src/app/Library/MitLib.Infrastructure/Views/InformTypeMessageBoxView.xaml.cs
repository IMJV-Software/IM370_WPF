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
    [Export]
    public partial class InformTypeMessageBoxView : Window
    {
        private const int GWL_STYLE = -16;
        private const int WS_SYSMENU = 0x80000;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        private CommonMessageService commonservice = new CommonMessageService();

        public InformTypeMessageBoxView(string str)
        {
            InitializeComponent();
            TextDisplay.Text = str;
            this.MaxHeight = GetMaxWindowHeight();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            SetWindowLong(hwnd, GWL_STYLE, GetWindowLong(hwnd, GWL_STYLE) & ~WS_SYSMENU);
        }

        private double GetMaxWindowHeight()
        {
            GetScreenSizeBehavior screen = GetScreenSizeBehavior.GetScreenFrom(this);
            return screen.WorkingArea.Height;
        }
    }
}