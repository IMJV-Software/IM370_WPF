namespace MitLib.Modules.Reports.ViewModels
{
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Linq;

    using Microsoft.Practices.Prism.Commands;
    using MitLib.InfrastructureModules.DataConversion;
    using MitLib.InfrastructureModules.Data;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using System.Windows.Input;
    using System;
    using System.Collections.Generic;
    using MitLib.Infrastructure.Views;
    using MitLib.Utility.IniFiles;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure;
    using System.IO;
    using Microsoft.Practices.Prism;
    using MITUserAccounts;
    using System.Threading;
    using MitLib.Modules.Reports.Interfaces;
    using MitLib.Infrastructure.IniFile;
    using System.Reflection;
    using MitLib.InfrastructureModules.Events;
    using MitLib.Modules.Reports.Events;
    using MitLib.Modules.Reports.Data;
    using MitLib.Infrastructure.Models;
    using nsLotSPC;
    using System.Diagnostics;
    using MitLib.InfrastructureModules.DataRunId;

    [Export]
    public class GUILogViewModel : ViewModelBase, IHeaderInfoProvider<string>, IActiveAware
    {
        private IEventAggregator eventAggregator { get; set; }
        private readonly ILanguageSevice languageservice;
        private readonly IMachineService machineService;

        private RunId run = new RunId();
        private bool m_active;
        public event EventHandler IsActiveChanged;
        public string _LBGUIEventLogData = "";

        public ICommand cmdViewLog { get; set; }
        public ICommand cmdLoadedCommand { get; set; }
        public ICommand cmdUnLoadedCommand { get; set; }
        public ICommand CmdSnapShot { get; set; }

        public string HeaderInfo
        {
            get
            {
                return languageservice.GetDatalogLanguageName("GUI Log");
            }
        }

        public bool IsActive
        {
            get { return m_active; }
            set { m_active = value; }
        }

        public bool isaccessright
        {
            get { return GetValue(() => isaccessright); }
            set { SetValue(() => isaccessright, value); }
        }

        public LogFileInfo SelectedFile
        {
            get
            {
                return this.GetValue(() => this.SelectedFile);
            }

            set
            {
                this.SetValue(() => this.SelectedFile, value);
            }
        }

        public string LBGUIEventLogData
        {
            get { return GetValue(() => LBGUIEventLogData); }
            set { SetValue(() => LBGUIEventLogData, value); }
        }

        public ObservableCollection<string> GUIEventLogDataList
        {
            get
            {
                return this.GetValue(() => this.GUIEventLogDataList);
            }

            set
            {
                this.SetValue(() => this.GUIEventLogDataList, value);
            }
        }

        public bool IsFileListExpand
        {
            get
            {
                return this.GetValue(() => this.IsFileListExpand);
            }

            set
            {
                this.SetValue(() => this.IsFileListExpand, value);
            }
        }

        public ObservableCollection<LogFileInfo> LogFileInfoList
        {
            get
            {
                return this.GetValue(() => this.LogFileInfoList);
            }

            set
            {
                this.SetValue(() => this.LogFileInfoList, value);
            }
        }

        public string LBView
        {
            get { return GetValue(() => LBView); }
            set { SetValue(() => LBView, value); }
        }

        public string LBGUIEventLogFile
        {
            get { return GetValue(() => LBGUIEventLogFile); }
            set { SetValue(() => LBGUIEventLogFile, value); }
        }

        public string LBSnapShot
        {
            get { return GetValue(() => LBSnapShot); }
            set { SetValue(() => LBSnapShot, value); }
        }

        [ImportingConstructor]
        public GUILogViewModel(IMachineService _machineService, IEventAggregator _eventAggregator, ILanguageSevice _languageservice)
        {
            this.machineService = _machineService;
            this.languageservice = _languageservice;
            this.eventAggregator = _eventAggregator;

            eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);

            this.cmdViewLog = new DelegateCommand(this.OnViewLog);
            this.cmdLoadedCommand = new DelegateCommand(this.onLoaded);
            this.cmdUnLoadedCommand = new DelegateCommand(this.onUnloaded);
            this.CmdSnapShot = new DelegateCommand(this.OnSnapShot);

            isaccessright = true;
            UpdateLanguageMenu();
        }

        public void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;
            List<SubSecurityLevelDto> SubSecurityList = new List<SubSecurityLevelDto>();
            SubSecurityList = Datalist.Item2;

            int i = SubSecurityList.FindIndex(x => x.SubPageName == SubSecurityLevelPage.GUI_Log);
            if (i < 0) return;

            if ((int)user.m_nAccountType < (int)SubSecurityList[i].SecurityLevel)
            {
                isaccessright = false;
            }
            else
            {
                isaccessright = true;
            }
        }

        public void OnViewLog()
        {
            if (SelectedFile == null)
            {
                MessageBoxView messagebox1 = new MessageBoxView("Please Select the GUI Log File to View log data.");
                messagebox1.ShowDialog();
                return;
            }
            if (SelectedFile.FileName == "")
            {
                MessageBoxView messagebox1 = new MessageBoxView("File Name is Empty!Please Select the GUI Log File to View log data.");
                messagebox1.ShowDialog();
                return;

            }

            ViewFileData();
        }

        public void ViewFileData()
        {
            if (SelectedFile == null)
            {
                return;
            }
            if (SelectedFile.FileName == "")
            {
                return;
            }

            LBGUIEventLogData = String.Format("{0} [{1}]", _LBGUIEventLogData, SelectedFile.FileName);
            ReadFile(SelectedFile.FileName);
            IsFileListExpand = false;
        }

        private void ReadFile(string filename)
        {
            string filenamewithpath = Path.Combine(IniConstData.GUIFilePath, filename);
            List<string> stringlist = new List<string>();
            using (FileStream stream = File.Open(filenamewithpath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                using (StreamReader reader = new StreamReader(stream))
                {
                    while (!reader.EndOfStream)
                    {
                        string textLine = reader.ReadLine();
                        stringlist.Add(textLine);
                    }
                }
            }
            GUIEventLogDataList = new ObservableCollection<string>(stringlist);
        }

        public void onLoaded()
        {
            if (IsActive)
            {
                OnActive();
            }
        }

        private void OnActive()
        {
            UpdateGUIFileList();
            IsFileListExpand = true;
            ViewFileData();
        }

        public void UpdateGUIFileList()
        {
            List<LogFileInfo> versionlist = new List<LogFileInfo>();
            string filefolder = IniConstData.GUIFilePath;
            string[] logfiles = System.IO.Directory.GetFiles(filefolder, "*.txt");
            for (int i = 0; i < logfiles.Length; i++)
            {
                LogFileInfo fileinfo = new LogFileInfo();
                var versionInfo = FileVersionInfo.GetVersionInfo(logfiles[i]);
                fileinfo.FileName = Path.GetFileName(versionInfo.FileName);
                fileinfo.ModifieddDate = System.IO.File.GetLastAccessTime(logfiles[i]).ToString(DateFormat.TIME_FORMAT); ;
                versionlist.Add(fileinfo);
            }

            var datalist = new ObservableCollection<LogFileInfo>();
            versionlist.ToList().ForEach(datalist.Add);
            LogFileInfoList = datalist;
        }

        public void onUnloaded()
        {
            if (GUIEventLogDataList != null)
            {
                GUIEventLogDataList.Clear();
            }
        }

        public void OnMouseDoubleClick()
        {
            ViewFileData();
        }

        public void UpdateLanguageMenu()
        {
            LBView = languageservice.GetCommonLanguageName("View");
            LBGUIEventLogFile = languageservice.GetCommonLanguageName("GUI Log Files");
            _LBGUIEventLogData = languageservice.GetCommonLanguageName("GUI Log Data");
            LBSnapShot = languageservice.GetCommonLanguageName("Log SnapShot");
        }

        private void OnSnapShot()
        {
            string csMsg = "Do you want to snap shot log events?";
            bool result = this.machineService.DisplayConfirmMessageBox("OK", "Cancel", csMsg);
            if (result == true)
            {
                this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_CONVEYOR), (int)MessageEnum.LOG_EVENTS_SNAPSHOT);
                this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_GANTRY_TABLE), (int)MessageEnum.LOG_EVENTS_SNAPSHOT);
                this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_XYTHETA_VISION), (int)MessageEnum.LOG_EVENTS_SNAPSHOT);
            }
        }
    }

    public class LogFileInfo : ViewModelBase
    {
        public string FileName
        {
            get { return (GetValue(() => FileName)); }
            set { SetValue(() => FileName, value); }
        }

        public string ModifieddDate
        {
            get { return (GetValue(() => ModifieddDate)); }
            set { SetValue(() => ModifieddDate, value); }
        }

        public LogFileInfo()
        {
        }
    }
}
