using System.ComponentModel.Composition;
using System.Windows;
using MitLib.Infrastructure.Logging;
using System;
using System.Windows.Interop;
using System.Runtime.InteropServices;

namespace MitLib.Infrastructure.Views
{
    /// <summary>
    /// Interaction logic for PromptMessageBoxView.xaml
    /// </summary>
    [Export]
    public partial class PromptMessageBoxView : Window
    {
        private const int GWL_STYLE = -16;
        private const int WS_SYSMENU = 0x80000;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        public MessageBoxSelectedEnum UserSelected;

        // sample to render this window using software only
        //protected override void OnSourceInitialized(EventArgs e)
        //{
        //    var hwndSource = PresentationSource.FromVisual(this) as HwndSource;

        //    if (hwndSource != null)
        //        hwndSource.CompositionTarget.RenderMode = RenderMode.SoftwareOnly;

        //    base.OnSourceInitialized(e);
        //}

        public PromptMessageBoxView(string strmsg, MessageBoxTypeEnum MsgType)
        {
            InitBoxView(strmsg, null, MsgType);
        }

        public PromptMessageBoxView(string strmsg, string title, MessageBoxTypeEnum MsgType)
        {
            InitBoxView(strmsg, title, MsgType);
        }

        public void InitBoxView(string strmsg, string title, MessageBoxTypeEnum MsgType)
        {
            InitializeComponent();

            Grid_Btn.Columns = (int)MsgType;
            switch (MsgType)
            {
                case MessageBoxTypeEnum.MESSAGE_TYPE_1:
                {
                    Grid_Btn.Children.Remove(Btn_No);
                    Grid_Btn.Children.Remove(Btn_Cancel);
                    break;
                }
                case MessageBoxTypeEnum.MESSAGE_TYPE_2:
                {
                    Grid_Btn.Children.Remove(Btn_Cancel);
                    break;
                }
            }
            InitializeComponent();
            TextDisplay.Text = strmsg;

            YesText = "Yes";
            NoText = "No";
            CancelText = "Cancel";

            if (title != null)
                Title = title;
        }

        public static readonly DependencyProperty YesProperty = DependencyProperty.Register("YesText", typeof(string), typeof(PromptMessageBoxView), new UIPropertyMetadata(string.Empty));
        public static readonly DependencyProperty NoProperty = DependencyProperty.Register("NoText", typeof(string), typeof(PromptMessageBoxView), new UIPropertyMetadata(string.Empty));
        public static readonly DependencyProperty CancelProperty = DependencyProperty.Register("CancelText", typeof(string), typeof(PromptMessageBoxView), new UIPropertyMetadata(string.Empty));

        public string YesText
        {
            get { return (string)GetValue(YesProperty); }
            set { SetValue(YesProperty, value); }
        }

        public string NoText
        {
            get { return (string)GetValue(NoProperty); }
            set { SetValue(NoProperty, value); }
        }

        public string CancelText
        {
            get { return (string)GetValue(CancelProperty); }
            set { SetValue(CancelProperty, value); }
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

        private void Yes_Click(object sender, RoutedEventArgs e)
        {
            this.Log().InfoFormat("Prompt Message Box:{0}: {1}", TextDisplay.Text, YesText);
            UserSelected = MessageBoxSelectedEnum.USER_SELECT_YES;
            this.Close();
        }

        private void No_Click(object sender, RoutedEventArgs e)
        {
            this.Log().InfoFormat("Prompt Message Box:{0}: {1}", TextDisplay.Text, NoText);
            UserSelected = MessageBoxSelectedEnum.USER_SELECT_NO;
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Log().InfoFormat("Prompt Message Box:{0}: {1}", TextDisplay.Text, CancelText);
            UserSelected = MessageBoxSelectedEnum.USER_SELECT_CANCEL;
            this.Close();
        }
    }

    public enum MessageBoxSelectedEnum
    {
        USER_SELECT_YES,
        USER_SELECT_NO,
        USER_SELECT_CANCEL,
    };
    public enum MessageBoxTypeEnum
    {
        MESSAGE_TYPE_1 = 1,     // Yes
        MESSAGE_TYPE_2,         // Yes, No
        MESSAGE_TYPE_3,         // Yes, No, Cancel
    };
}