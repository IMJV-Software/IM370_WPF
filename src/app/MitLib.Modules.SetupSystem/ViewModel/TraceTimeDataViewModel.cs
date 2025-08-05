namespace MitLib.Modules.SetupSystem.ViewModels
{
    using InfrastructureModules.DataConstant;
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.Data;
    using MitLib.Utility.IniFiles;
    using MITUserAccounts;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Windows.Input;
    using MitLib.InfrastructureModules.DataRunId;
    using MitLib.Infrastructure.Models;
    using Properties;

    [Export]
    public class TraceTimeDataViewModel : ViewModelBase, IActiveAware
    {
        private readonly IMachineDataService<SubSecurityLevelDto> subsecurityservice;
        private IEventAggregator eventAggregator { get; set; }
        private readonly IMachineService machineService;
        private readonly ILanguageSevice languageservice;
        public List<SubSecurityLevelDto> SubSecurityList = new List<SubSecurityLevelDto>();
        public event EventHandler IsActiveChanged;

        private bool m_active;
        private string m_loadedPkgName = "Default";
        private RunId run = new RunId();
        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
        private List<MyTraceData> _tracedatalist = new List<MyTraceData>();

        public ICommand cmdSave { get; set; }

        public string HeaderInfo
        {
            get { return Resources.TabHeaderTraceTimeData; }
        }

        public bool isaccessright
        {
            get { return GetValue(() => isaccessright); }
            set { SetValue(() => isaccessright, value); }
        }

        public string LGTrace
        {
            get { return GetValue(() => LGTrace); }
            set { SetValue(() => LGTrace, value); }
        }

        public string LGEnableTraceTimeData
        {
            get { return GetValue(() => LGEnableTraceTimeData); }
            set { SetValue(() => LGEnableTraceTimeData, value); }
        }

        public string LGSave
        {
            get { return GetValue(() => LGSave); }
            set { SetValue(() => LGSave, value); }
        }

        public bool IsTraceTimeLog
        {
            get { return this.GetValue(() => this.IsTraceTimeLog); }
            set
            {
                this.SetValue(() => this.IsTraceTimeLog, value);
                configIni.IniWriteValue("Debug", "Debug Timing Log", value ? "Yes" : "No");
            }
        }

        public bool IsTraceDataLog
        {
            get { return this.GetValue(() => this.IsTraceDataLog); }
            set
            {
                this.SetValue(() => this.IsTraceDataLog, value);
                configIni.IniWriteValue("Debug", "Debug Log", value ? "Yes" : "No");
            }
        }

        public ObservableCollection<MyTraceData> TraceDataList
        {
            get { return this.GetValue(() => this.TraceDataList); }
            set { this.SetValue(() => this.TraceDataList, value); }
        }

        public readonly string[] TraceModuleNames =
        {
           IniConstData.CONVEYOR_AWA_SECTION_NAME,
           IniConstData.GANTRY_TABLE_SECTION_NAME,
           IniConstData.GP_VISION_SECTION_NAME,
       };

        public enum TraceModules
        {
            MODULE_CONVEYOR_AWA = 0,
            MODULE_GANTRY_TABLE,
            MODULE_GP_VISION,
            NUM_MODULE,
        }

        [ImportingConstructor]
        public TraceTimeDataViewModel(IEventAggregator _eventAggregator, IMachineDataService<SubSecurityLevelDto> _subsecurityservice, IMachineService _machineService, ILanguageSevice _languageservice)
        {
            this.subsecurityservice = _subsecurityservice;
            this.eventAggregator = _eventAggregator;
            this.machineService = _machineService;
            this.languageservice = _languageservice;

            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            eventAggregator.GetEvent<RecipeLoadedEvent>().Subscribe(OnLoadedRecipe, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineControlMessageReceivedEvent>().Subscribe(this.OnMachineControlMessageReceived, ThreadOption.UIThread);
            
            this.cmdSave = new DelegateCommand(this.OnSave);

            isaccessright = true;
            UpdateLanguageMenu();
        }

        private void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;
            SubSecurityList = Datalist.Item2;
            int i = SubSecurityList.FindIndex(x => x.SubPageName == SubSecurityLevelPage.Setup_System);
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

        private void OnLoadedRecipe(Tuple<string, string> loadedRecPkgName)
        {
            m_loadedPkgName = loadedRecPkgName.Item2;
        }

        private void OnMachineControlMessageReceived(int wp)
        {
            if (wp == (int)MessageConstantData.CONTROL_MSG_ENUM.CTRL_ALL_RUNS_RDY)
            {
                run.Init();
            }
        }

        private void OnSave()
        {
            string csMsg;
            csMsg = String.Format("Do you want to save data?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();
            if (confirmMessageBox.DialogResult == false)
            {
                return;
            }

            UpdataCurrentTraceDataStatus();
            UpdataCurrentTraceTimeStatus();

            eventAggregator.GetEvent<SetupSystemSaveRequestEvent>().Publish(true);

            this.machineService.SendCommand(CommandString.CMD_INITPARAMETERS);

            MessageBoxView msgBox = new MessageBoxView("Save Data is completed!");
            msgBox.ShowDialog();
        }

        private void UpdataCurrentTraceDataStatus()
        {
            configIni.IniWriteValue(IniConstData.CONVEYOR_AWA_SECTION_NAME, "Trace Data", TraceDataList[(int)TraceModules.MODULE_CONVEYOR_AWA].IsSelectData ? "Yes" : "No");
            configIni.IniWriteValue(IniConstData.GANTRY_TABLE_SECTION_NAME, "Trace Data", TraceDataList[(int)TraceModules.MODULE_GANTRY_TABLE].IsSelectData ? "Yes" : "No");
            configIni.IniWriteValue("Hardware", "GP Vision Trace Data", TraceDataList[(int)TraceModules.MODULE_GP_VISION].IsSelectData ? "Yes" : "No");
        }

        private void UpdataCurrentTraceTimeStatus()
        {
            configIni.IniWriteValue(IniConstData.CONVEYOR_AWA_SECTION_NAME, "Trace Timing Data", TraceDataList[(int)TraceModules.MODULE_CONVEYOR_AWA].IsSelectTime ? "Yes" : "No");
            configIni.IniWriteValue(IniConstData.GANTRY_TABLE_SECTION_NAME, "Trace Timing Data", TraceDataList[(int)TraceModules.MODULE_GANTRY_TABLE].IsSelectTime ? "Yes" : "No");
            configIni.IniWriteValue("Hardware", "GP Vision Trace Time", TraceDataList[(int)TraceModules.MODULE_GP_VISION].IsSelectTime ? "Yes" : "No");
        }

        public void UpdateLanguageMenu()
        {
            LGTrace = languageservice.GetSetupLanguageName("Trace");
            LGEnableTraceTimeData = languageservice.GetSetupLanguageName("Enable Trace Time / Data");
            LGSave = languageservice.GetCommonLanguageName("Save");
        }

        public bool IsActive
        {
            get { return m_active; }
            set
            {
                m_active = value;
                if (value)
                {
                    if (!isaccessright)
                    {
                        MessageBoxView messagebox = new MessageBoxView("Unauthorized User ! Please Login As a Higher Level!!");
                        messagebox.ShowDialog();
                        return;
                    }
                    GetCurrentTraceDataStatus();
                }
            }
        }

        private void GetCurrentTraceDataStatus()
        {
            List<MyTraceData> tracelist = new List<MyTraceData>();
            for (int i = 0; i < (int)TraceModules.NUM_MODULE; i++)
            {
                MyTraceData data = new MyTraceData();
                data.ModuleName = TraceModuleNames[i];

                if (i == (int)TraceModules.MODULE_CONVEYOR_AWA)
                {
                    data.IsSelectData = configIni.GetBool(IniConstData.CONVEYOR_AWA_SECTION_NAME, "Trace Data", "No");
                    data.IsSelectTime = configIni.GetBool(IniConstData.CONVEYOR_AWA_SECTION_NAME, "Trace Timing Data", "No");
                    tracelist.Add(data);
                }
                else if (i == (int)TraceModules.MODULE_GANTRY_TABLE)
                {
                    data.IsSelectData = configIni.GetBool(IniConstData.GANTRY_TABLE_SECTION_NAME, "Trace Data", "No");
                    data.IsSelectTime = configIni.GetBool(IniConstData.GANTRY_TABLE_SECTION_NAME, "Trace Timing Data", "No");
                    tracelist.Add(data);
                }
                else if (i == (int)TraceModules.MODULE_GP_VISION)
                {
                    data.IsSelectData = configIni.GetBool("Hardware", "GP Vision Trace Data", "No");
                    data.IsSelectTime = configIni.GetBool("Hardware", "GP Vision Trace Time", "No");
                    tracelist.Add(data);
                }
            }

            _tracedatalist = tracelist;

            TraceDataList = new ObservableCollection<MyTraceData>(tracelist);

            IsEnableAllTime = false;
            IsEnableAllData = false;
            IsDisableAllTime = false;
            IsDisableAllData = false;

            IsTraceTimeLog = configIni.GetBool("Debug", "Debug Timing Log", "No");
            IsTraceDataLog = configIni.GetBool("Debug", "Debug Log", "No");
        }

        public bool IsEnableAllData
        {
            get { return this.GetValue(() => this.IsEnableAllData); }
            set
            {
                this.SetValue(() => this.IsEnableAllData, value);
                if (value)
                {
                    EnableAllData(true);
                    IsDisableAllData = false;
                }
            }
        }
        
        public bool IsDisableAllData
        {
            get { return this.GetValue(() => this.IsDisableAllData); }
            set
            {
                this.SetValue(() => this.IsDisableAllData, value);
                if (value)
                {
                    EnableAllData(false);
                    IsEnableAllData = false;
                }
            }
        }

        private void EnableAllData(bool bEnable)
        {
            foreach (MyTraceData data in _tracedatalist)
            {
                data.IsSelectData = bEnable;
            }

            TraceDataList = new ObservableCollection<MyTraceData>(_tracedatalist);
        }

        public bool IsEnableAllTime
        {
            get { return this.GetValue(() => this.IsEnableAllTime); }
            set
            {
                this.SetValue(() => this.IsEnableAllTime, value);
                if (value)
                {
                    EnableAllTime(true);
                    IsDisableAllTime = false;
                }
            }
        }

        public bool IsDisableAllTime
        {
            get { return this.GetValue(() => this.IsDisableAllTime); }
            set
            {
                this.SetValue(() => this.IsDisableAllTime, value);
                if (value)
                {
                    EnableAllTime(false);
                    IsEnableAllTime = false;
                }
            }
        }

        private void EnableAllTime(bool bEnable)
        {
            foreach (MyTraceData data in _tracedatalist)
            {
                data.IsSelectTime = bEnable;
            }

            TraceDataList = new ObservableCollection<MyTraceData>(_tracedatalist);
        }
    }

    public class MyTraceData : ViewModelBase
    {
        public MyTraceData()
        {
            ModuleName = "";
            IsSelectTime = false;
            IsSelectData = false;
            IsDataVisible = IsTimeVisible = true;
        }

        public MyTraceData(MyTraceData copyFrom)
        {
            ModuleName = copyFrom.ModuleName;
            IsSelectTime = copyFrom.IsSelectTime;
            IsSelectData = copyFrom.IsSelectData;
            IsDataVisible = IsTimeVisible = true;
        }

        public string ModuleName
        {
            get { return GetValue(() => ModuleName); }
            set { SetValue(() => ModuleName, value); }
        }

        public bool IsSelectTime
        {
            get { return GetValue(() => IsSelectTime); }
            set { SetValue(() => IsSelectTime, value); }
        }

        public bool IsSelectData
        {
            get { return GetValue(() => IsSelectData); }
            set { SetValue(() => IsSelectData, value); }
        }

        public bool IsTimeVisible
        {
            get { return GetValue(() => IsTimeVisible); }
            set { SetValue(() => IsTimeVisible, value); }
        }

        public bool IsDataVisible
        {
            get { return GetValue(() => IsDataVisible); }
            set { SetValue(() => IsDataVisible, value); }
        }
    }
}