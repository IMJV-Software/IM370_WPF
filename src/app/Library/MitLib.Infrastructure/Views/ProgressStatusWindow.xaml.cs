using Microsoft.Practices.Prism.Events;
using System;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace MitLib.Infrastructure.Views
{
    /// <summary>
    /// Interaction logic for ProgressStatusWindow.xaml
    /// </summary>
    public partial class ProgressStatusWindow : Window
    {
        private const int GWL_STYLE = -16;
        private const int WS_SYSMENU = 0x80000;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        #region Field

        private delegate void UpdateProgressBarDelegate(DependencyProperty dp, object value);

        private bool m_isFakeStatus;
        private int m_time_ms; // <=0 (infinity until notify to close) - >0 how long it lasts
        private bool bstartTimer = false;

        /// <summary>
        ///     The MachineServer will keep processing message until endWork is true.
        /// </summary>
        private bool endWork;

        /// <summary>
        ///     The worker thread.
        /// </summary>
        private Thread workerThread;

        #endregion Field

        public ProgressStatusWindow(string msg, int time_ms, bool fakeStatus)
        {
            InitializeComponent();
            TextDisplay.Content = msg;
            m_isFakeStatus = fakeStatus;
            m_time_ms = time_ms;
            this.Activated += ProgressStatusWindow_Activated;
            this.Closed += ProgressStatusWindow_Closed;
            IsProgressBarVisible = true;
            IsBtnVisible = false;
            BtnText = "";
            replyname = -1;
            IsConfirm = false;
            displaymessage = "";
            IsBtnEnable = true;
        }

        #region Properties

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        public IEventAggregator eventAggregator { get; set; }

        public int replyname { get; set; }
        public bool IsConfirm { get; set; }
        public string displaymessage { get; set; }
        public string displayProgressmsg { get; set; }

        public static readonly DependencyProperty BtnTextProperty = DependencyProperty.Register("BtnText", typeof(string), typeof(ProgressStatusWindow), new UIPropertyMetadata(string.Empty));
        public static readonly DependencyProperty IsBtnVisibleProperty = DependencyProperty.Register("IsBtnVisible", typeof(bool), typeof(ProgressStatusWindow), new UIPropertyMetadata(false));
        public static readonly DependencyProperty IsBtnEnableProperty = DependencyProperty.Register("IsBtnEnable", typeof(bool), typeof(ProgressStatusWindow), new UIPropertyMetadata(false));
        public static readonly DependencyProperty IsProgressBarVisibleProperty = DependencyProperty.Register("IsProgressBarVisible", typeof(bool), typeof(ProgressStatusWindow), new UIPropertyMetadata(false));

        public string BtnText
        {
            get { return (string)GetValue(BtnTextProperty); }
            set { SetValue(BtnTextProperty, value); }
        }

        public bool IsBtnVisible
        {
            get { return (bool)GetValue(IsBtnVisibleProperty); }
            set { SetValue(IsBtnVisibleProperty, value); }
        }

        public bool IsBtnEnable
        {
            get { return (bool)GetValue(IsBtnEnableProperty); }
            set { SetValue(IsBtnEnableProperty, value); }
        }

        public bool IsProgressBarVisible
        {
            get { return (bool)GetValue(IsProgressBarVisibleProperty); }
            set { SetValue(IsProgressBarVisibleProperty, value); }
        }

        #endregion Properties

        #region Public Function

        public void SetButtonData(bool bvisioble, string buttontext, IEventAggregator _eventAggregator, int _replyname)
        {
            IsBtnVisible = bvisioble;
            BtnText = buttontext;
            eventAggregator = _eventAggregator;
            replyname = _replyname;
            IsProgressBarVisible = !IsBtnVisible;
        }

        public void SetConfirmMessageData(bool bConfirm, string Msg, string Progressmsg)
        {
            IsConfirm = bConfirm;
            displaymessage = Msg;
            displayProgressmsg = Progressmsg;
        }

        #endregion Public Function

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

        private void ProgressStatusWindow_Closed(object sender, EventArgs e)
        {
            if (IsProgressWndOpen<ProgressStatusWindow>())
                this.Close();
        }

        private void ProgressStatusWindow_Activated(object sender, EventArgs e)
        {
            if (m_isFakeStatus && IsProgressBarVisible)
                Process();
            else
            {
                //TODO
            }
        }

        private void Process()
        {
            PrgBar.Minimum = 0;
            PrgBar.Maximum = 5000;
            PrgBar.Value = 0;

            double value = 0;
            int time_elasped = 0;
            UpdateProgressBarDelegate updatePbDelegate = new UpdateProgressBarDelegate(PrgBar.SetValue);

            do
            {
                if (!IsProgressWndOpen<ProgressStatusWindow>())
                    return;

                value += 10;
                time_elasped += 10;
                Thread.Sleep(10);
                Dispatcher.Invoke(updatePbDelegate, DispatcherPriority.Background, new object[] { ProgressBar.ValueProperty, value });

                if (value >= PrgBar.Maximum)
                    value = 0;
            }
            while ((m_time_ms <= 0) || (time_elasped < m_time_ms));

            // this.Close();
        }

        private bool IsProgressWndOpen<T>() where T : Window
        {
            return Application.Current.Windows.OfType<T>().Any();
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            if (eventAggregator == null)
                return;

            if (IsConfirm)
            {
                ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(displaymessage);
                confirmmessagebox.ShowDialog();
                if (confirmmessagebox.DialogResult == false)
                {
                    return;
                }
            }
            TextDisplay.Content = displayProgressmsg;
            IsBtnEnable = false;
            //this.eventAggregator.GetEvent<ProgressSatusButtonEvent>().Publish(replyname);
        }
    }
}