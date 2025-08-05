// --------------------------------------------------------------------------------------------------------------------
// <copyright file="App.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for App.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitApp.Desktop
{
    using System;
    using System.Threading;
    using System.Windows;
    using System.Windows.Interop;
    using MitLib.Infrastructure.Models;
    using System.IO;
    using MitLib.Infrastructure.IniFile;
    using System.Windows.Media;
    using MitLib.Utility.IniFiles;
using System.Globalization;

    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// The on startup.
        /// </summary>
        /// <param name="e">
        /// The e.
        /// </param>
        ///
        public const string appName = "MitApp.DeskTop.exe";

        public Mutex appMutex;

        public bool ForceSoftwareRendering
        {
            get
            {
                int renderingTier = (System.Windows.Media.RenderCapability.Tier >> 16);
                return renderingTier == 0;
            }
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            bool isNew;
            appMutex = new Mutex(true, appName, out isNew);
            if (!isNew)
            {
                MessageBox.Show("Another instance of " + appName + " is already running. -- please wait for it to complete initialization", appName);
                Environment.Exit(0);
                return;
            }

            // option to troubleshooting blank popup message if needed to isolate HW rendering issue
            IniFile guiWpfIni = new IniFile(IniConstData.GUIWPF_INI);
            bool useSoftwareRendering = guiWpfIni.GetBool("Rendering", "Use software Only", "No");
            if (ForceSoftwareRendering
                || useSoftwareRendering)
            {
                RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;
            }
            //

            ConfigData.ReadConfigData();

            ///
            /// !!! Note : Enforce DateTime formatting to dd/MM/yyyy format !!!
            /// Thus, DateTime.Now.ToString() will always return the above format
            /// regardless of OS system time formatting
            /// Convert.ToDateTime() will also convert according to dd/MM/yyyy pattern
            CultureInfo customCulture = new CultureInfo("en-GB");

            customCulture.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy";

            ///'HH means 24 hour time, while hh means 12 hour time
            customCulture.DateTimeFormat.ShortTimePattern = "HH:mm";
            customCulture.DateTimeFormat.LongTimePattern = "HH:mm:ss";
            System.Threading.Thread.CurrentThread.CurrentCulture = customCulture;

            System.Threading.Thread.CurrentThread.CurrentUICulture = customCulture;
            /// 
            DateTime t = Convert.ToDateTime("01/03/2020 12:31:33");
            ///
            base.OnStartup(e);

            //   Window_SourceInitialized(null, e);
            // Configure Bootstrapper
            var bootstrapper = new MitAppBootstrapper();
            bootstrapper.Run();
        }

        /* protected override void OnSourceInitialized(EventArgs e)
         {
             base.OnSourceInitialized(e);
             HwndSource source = PresentationSource.FromVisual(this) as HwndSource;
             source.AddHook(WndProc);
         }*/

        private void Window_SourceInitialized(object sender, EventArgs e)
        {
            IntPtr windowHandle = (new WindowInteropHelper(this.MainWindow)).Handle;
            HwndSource src = HwndSource.FromHwnd(windowHandle);
            src.AddHook(new HwndSourceHook(WndProc));
        }

        private IntPtr WndProc(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            // address the messages you are receiving using msg, wParam, lParam
            /*   if (msg == WM_LOOK_FOR_DROIDS)
               {
                   if (wParam == DROIDS_IM_LOOKING_FOR)
                   {
                       CaptureDroids(lParam);
                       handled = true;
                   }
                   else
                   {
                       AskToMoveAlong(lParam);
                   }
               }*/
            return IntPtr.Zero;
        }

        private void Window_Closing(object sender, EventArgs e)
        {
            IntPtr windowHandle = (new WindowInteropHelper(this.MainWindow)).Handle;
            HwndSource src = HwndSource.FromHwnd(windowHandle);
            src.RemoveHook(new HwndSourceHook(this.WndProc));
            appMutex.Close();
        }
    }
}