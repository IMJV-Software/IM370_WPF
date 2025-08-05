// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Shell.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for MainWindow.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitApp.Desktop
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.Models;
    using MitLib.Infrastructure.Views;
    using MitLib.Utility.IniFiles;
    using MITUserAccounts;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Diagnostics;
    using System.Reflection;
    using System.Threading;
    using System.Windows;
    using System.Windows.Media;

    [Export]
    public partial class Shell : Window
    {
        #region Fields

        private readonly IBackupSystemService bksystemservive;
        private readonly IEventAggregator m_eventAggregator;
        private readonly IMachineService m_machineService;
        private List<SecurityLevelDto> m_securityList;
        private bool m_isAccessible;
        private IniFile m_runinifile = new IniFile(IniConstData.RUNTIME_INI);
        private IniFile m_GuiIniFile = new IniFile(IniConstData.GUIDLL_INI);
        private IniFile m_configIniFile = new IniFile(IniConstData.CONFIG_INI);
        private static Semaphore semClosePool;
        private bool semClosePoolWasCreated;
        private const int NUM_CONNCURRENT_THREADS = 5;
        private string m_sysSemaphore = MitLib.Infrastructure.Properties.Resources.AppCloseSemphore;
        private RunModeEnum m_runMode;

        #endregion Fields

        #region Constructors and Destructors

        [ImportingConstructor]
        public Shell(IEventAggregator eventAggregator, IMachineDataService<SecurityLevelDto> securityservice, IMachineService machineService, IBackupSystemService _bksystemservive)
        {
            InitializeComponent();
            GetAssemblyTitle();
            this.bksystemservive = _bksystemservive;
            this.m_eventAggregator = eventAggregator;
            this.m_machineService = machineService;

            m_securityList = new List<SecurityLevelDto>(securityservice.FindAll());
            semClosePool = new Semaphore(0, NUM_CONNCURRENT_THREADS, m_sysSemaphore, out semClosePoolWasCreated);

            m_eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            m_eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            m_eventAggregator.GetEvent<ApplicationCloseEvent>().Subscribe(OnApplicationExit, ThreadOption.UIThread);
        }

        #endregion Constructors and Destructors

        #region Method and function

        private void GetAssemblyTitle()
        {
            AssemblyTitleAttribute attributes = (AssemblyTitleAttribute)Attribute.GetCustomAttribute(Assembly.GetExecutingAssembly(), typeof(AssemblyTitleAttribute), false);
            this.Title = attributes.Title;

            FileVersionInfo version = FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location);
            IniFile configinifile = new IniFile(IniConstData.CONFIG_INI);
            string swversion = String.Format("App:V{0}", version.FileVersion);
            configinifile.IniWriteValue("App Version", "Version", swversion);
        }

        private void OnRunModeStatus(RunModeEnum runmode)
        {
            m_runMode = runmode;
        }

        /// <summary>
        /// User Log In change trigger event
        /// </summary>
        /// <param name="sublist"></param>
        private void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;
            m_isAccessible = ((int)user.m_nAccountType < (int)MITUserAccounts.User.USER_TYPE.USER_ENGINEER) ? false : true;

            SwitchShellBackground(user.m_nAccountType);
        }

        private void OnApplicationExit(bool input)
        {
            this.Close();
        }

        private void SwitchShellBackground(User.USER_TYPE userType)
        {
            bool displayBKColorByUserLevel = m_GuiIniFile.GetBool(IniConstData.GUI_RUN_VIEW_SECTION_NAME, "Display Color According to User Level", "FALSE");

            ImageSource bkSource = Application.Current.FindResource("ShellOp") as ImageSource;
            if (displayBKColorByUserLevel)
            {
                switch (userType)
                {
                    case User.USER_TYPE.USER_TECHNICIAN:
                        bkSource = Application.Current.FindResource("ShellTec") as ImageSource;
                        break;

                    case User.USER_TYPE.USER_ENGINEER:
                        bkSource = Application.Current.FindResource("ShellEng") as ImageSource;
                        break;

                    case User.USER_TYPE.USER_SUPERUSER:
                        bkSource = Application.Current.FindResource("ShellSU") as ImageSource;
                        break;

                    default:
                        break;
                }
            }
            ImageBrush backgroudnBrush = new ImageBrush(bkSource);
            ShellWindow.Background = backgroudnBrush;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            MessageBoxView msg;
            ConfirmMessageBoxView confirmMsg;
            if ((m_runMode == RunModeEnum.MCRUNNING) || (m_runMode == RunModeEnum.MCINITIALIZING))
            {
                msg = new MessageBoxView("Cannot terminate application! Because Machine is running Mode!!");
                msg.ShowDialog();
                e.Cancel = true;
                return;
            }
            if (!m_isAccessible)//unauthorized
            {
                msg = new MessageBoxView("Only Engineer can terminate application!");
                msg.ShowDialog();
                e.Cancel = true;
                return;
            }
            else if (RunTimeData.IsLotOpened())//authorized,but lot is opened
            {
                confirmMsg = new ConfirmMessageBoxView("Lot is opened! Do you want to continue to Terminate Application?");
                confirmMsg.ShowDialog();
                if (confirmMsg.DialogResult == false)
                {
                    e.Cancel = true;
                    return;
                }
            }
            else if (!RunTimeData.IsLotOpened())//authorized and lot closed
            {
                confirmMsg = new ConfirmMessageBoxView("Are you sure to Terminate Application?");
                confirmMsg.ShowDialog();
                if (confirmMsg.DialogResult == false)
                {
                    e.Cancel = true;
                    return;
                }
            }

            this.m_eventAggregator.GetEvent<ApplicationClosingEvent>().Publish(true);

            //  Debug.WriteLine("\nStart to copy file.");

            this.bksystemservive.SetDirectBackup(false);

            //  Debug.WriteLine("\n finish copy file.");

            Thread.Sleep(1500);

            this.bksystemservive.BackupSystemFile(false);
            //   Debug.WriteLine("\n finish Backup zip file.");

            this.m_eventAggregator.GetEvent<SecsGemClosedAppEvent>().Publish("Closed Secsgem App");

            // Debug.WriteLine("\n Send Close Handler application.");

            m_machineService.SendCommand(CommandString.CMD_CLOSEAPP);

            bool bShowShutdown = m_configIniFile.GetBool("Handler", "Option Show Shutdown Splash Screen", "Yes");
            if (bShowShutdown)
                WaitUntilHandlerAppClosed();

            //  Debug.WriteLine("\n Already Sent Close Handler application.");
            semClosePool.Release(NUM_CONNCURRENT_THREADS);

            //   Debug.WriteLine("\nStart to Backup zip file.");
        }

        private void WaitUntilHandlerAppClosed()
        {
            int iCount = 0;

            CloseMapViewerApplocation();

            if (!this.m_machineService.IsHandlerConnected())
            {
                CleanupHandlerApplication();
                return;
            }
            ProgressBarView progressBar = new ProgressBarView("Shutting Down");
            progressBar.Show();

            while (true)
            {
                if ((Process.GetProcessesByName("PrjBD").Length == 0) && (Process.GetProcessesByName("Prj").Length == 0)
                    || iCount > 60)
                {
                    progressBar.Close();
                    this.Log().Info("MIT C330i Application Ends");
                    break;
                }
                Thread.Sleep(1000);
                iCount++;
            }
        }

        /// <summary>
        /// CleanupHandlerApplication
        /// </summary>
        private void CleanupHandlerApplication()
        {
            var Processes = Process.GetProcessesByName("PrjBD");

            foreach (var process in Processes)
            {
                process.Kill();
                this.Log().Info("GUI Force to kill PrjBD.exe!");
            }
            Processes = Process.GetProcessesByName("Prj");

            foreach (var process in Processes)
            {
                process.Kill();
                this.Log().Info("GUI Force to kill Prj.exe!");
            }
        }

        public void CloseMapViewerApplocation()
        {
            if (!ConfigData.IsMapViewerEnable)
            {
                return;
            }
            var Processes = Process.GetProcessesByName("MITViewer");

            foreach (var process in Processes)
            {
                process.Kill();
                this.Log().Info("Closed MITViewer.exe!");
            }
        }
        #endregion Method and function
    }
}