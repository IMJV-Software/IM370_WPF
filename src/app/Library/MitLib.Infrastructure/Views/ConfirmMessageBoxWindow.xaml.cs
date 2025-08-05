using System.ComponentModel.Composition;
using System.Windows;
using MitLib.Infrastructure.Logging;
using MitLib.Infrastructure.Interfaces;
using MitLib.Infrastructure.Services;
using System;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace MitLib.Infrastructure.Views
{
    /// <summary>
    /// Interaction logic for ConfirmMessageBoxView.xaml
    /// </summary>
    [Export]
    public partial class ConfirmMessageBoxView : Window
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

        public ConfirmMessageBoxView(string strmsg)
        {
            InitBoxView(strmsg, null);
        }

        public ConfirmMessageBoxView(string strmsg, string title)
        {
            InitBoxView(strmsg, title);
        }

        public ConfirmMessageBoxView(string strmsg, bool showCancelButton)
        {
            InitBoxView(strmsg, null);

            if (!showCancelButton)
            {
                OkButton.HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
                OkButton.VerticalAlignment = System.Windows.VerticalAlignment.Center;

                RemoveCancelButton();
            }

        }
        private void RemoveCancelButton()
        {
            if (CancelButton != null)
            {
                CancelButton.Visibility = Visibility.Collapsed; // Hides the Cancel button
                CancelButton.IsEnabled = false;
            }


        }

        public void InitBoxView(string strmsg, string title)
        {
            InitializeComponent();
            TextDisplay.Text = strmsg;

            if (title != null)
                Title = title;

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
            this.Log().InfoFormat("Confirm Message Box:{0}: {1}", TextDisplay.Text, OKText);
            DialogResult = true;
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Log().InfoFormat("Confirm Message Box:{0}: {1}", TextDisplay.Text, CancelText);
            DialogResult = false;
            this.Close();
        }

        #region public LanguageProperties and Methods
        public static readonly DependencyProperty OKProperty = DependencyProperty.Register("OKText", typeof(string), typeof(ConfirmMessageBoxView), new UIPropertyMetadata(string.Empty));
        public static readonly DependencyProperty CancelProperty = DependencyProperty.Register("CancelText", typeof(string), typeof(ConfirmMessageBoxView), new UIPropertyMetadata(string.Empty));

        /// <summary>
        /// OKText
        /// </summary>
        public string OKText
        {
            get { return (string)GetValue(OKProperty); }
            set { SetValue(OKProperty, value); }
        }

        /// <summary>
        /// CancelText
        /// </summary>
        public string CancelText
        {
            get { return (string)GetValue(CancelProperty); }
            set { SetValue(CancelProperty, value); }
        }

        /// <summary>
        /// UpdateLanguageMenu
        /// </summary>
        public void UpdateLanguageMenu()
        {
            OKText = commonservice.GetMessageLanguageName("Ok");
            CancelText = commonservice.GetMessageLanguageName("Cancel");
        }
        #endregion
    }
}