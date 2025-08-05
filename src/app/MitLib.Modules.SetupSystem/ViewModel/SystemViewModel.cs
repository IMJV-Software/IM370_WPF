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
    using MitLib.Infrastructure.PnPStnConfig;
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

    [Export]
    public class SystemViewModel : ViewModelBase, IActiveAware
    {
        private IEventAggregator eventAggregator { get; set; }
        private IBackupSystemService bksystemfileservice;
        private readonly IMachineDataService<SubSecurityLevelDto> subsecurityservice;
        private readonly IMachineService machineService;
        private readonly ILanguageSevice languageservice;

        public List<SubSecurityLevelDto> SubSecurityList = new List<SubSecurityLevelDto>();
        private RunId run = new RunId();
        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);

        private string m_loadedPkgName = "Default";
        private bool m_active;
        public event EventHandler IsActiveChanged;
        private bool bFirstTime = true;

        public ICommand cmdLoadPage { get; set; }
        public ICommand cmdMonitorSave { get; set; }
        public ICommand cmdBackupSystemFile { get; set; }
        public ICommand cmdSave { get; set; }

        public bool IsActive
        {
            get { return m_active; }
            set
            {
                m_active = value;
            }
        }

        public string HeaderInfo
        {
            get
            {
                return SubSecurityLevelPage.General_Setup;
            }
        }

        public bool isaccessright
        {
            get { return GetValue(() => isaccessright); }
            set { SetValue(() => isaccessright, value); }
        }

        public int Days
        {
            get { return this.GetValue(() => this.Days); }
            set { this.SetValue(() => this.Days, value); }
        }

        public ObservableCollection<int> DaysList
        {
            get { return this.GetValue(() => this.DaysList); }
            set { this.SetValue(() => this.DaysList, value); }
        }

        public DateTime MaintenanceDate
        {
            get { return this.GetValue(() => this.MaintenanceDate); }
            set { this.SetValue(() => this.MaintenanceDate, value); }
        }

        public bool IsMonitorEnable
        {
            get { return this.GetValue(() => this.IsMonitorEnable); }
            set
            {
                if (EnableCheckMaintMc(value))
                {
                    this.SetValue(() => this.IsMonitorEnable, value);
                }
            }
        }

        public DateTime SelectedDate
        {
            get { return this.GetValue(() => this.SelectedDate); }
            set { this.SetValue(() => this.SelectedDate, value); }
        }

        public bool IsLanguageEnable
        {
            get { return GetValue(() => IsLanguageEnable); }
            set { SetValue(() => IsLanguageEnable, value); }
        }

        [ImportingConstructor]
        public SystemViewModel(IEventAggregator _eventAggregator, IBackupSystemService _bksystemfileservice, IMachineDataService<SubSecurityLevelDto> _subsecurityservice,
            IMachineService _machineService, ILanguageSevice _languageservice)
        {
            this.eventAggregator = _eventAggregator;
            this.bksystemfileservice = _bksystemfileservice;
            this.subsecurityservice = _subsecurityservice;  
            this.machineService = _machineService;
            this.languageservice = _languageservice;

            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<RecipeLoadedEvent>().Subscribe(OnLoadedRecipe, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineControlMessageReceivedEvent>().Subscribe(this.OnMachineControlMessageReceived, ThreadOption.UIThread);

            cmdLoadPage = new DelegateCommand(this.OnLoadPage);
            cmdMonitorSave = new DelegateCommand(this.OnMaintenanceMonitorSave);
            cmdBackupSystemFile = new DelegateCommand(this.OnBackupSystemFile);
            cmdSave = new DelegateCommand(this.OnSave);
            
            UpdateReminderDays();
            UpdateMaintenanceMonitorData();

            MaintenanceDate = DateTime.Now;
            IsLanguageEnable = languageservice.IsLanguageEnable();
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
                // init run.Id
                run.Init();
            }
        }

        private bool EnableCheckMaintMc(bool bEnable)
        {
            if (bEnable)
            {
                configIni.IniWriteValue("Machine Maintenance", "Machine Maintenance Monitor Enable", "YES");

                if (bFirstTime)
                {
                    bFirstTime = false;
                    return true;
                }
                MessageBoxView messagebox = new MessageBoxView("Please select the maintenance date and reminder day.\nAnd click Save button to turn on the Machine Maintenance Monitor feature.");
                messagebox.ShowDialog();

                return true;
            }
            else
            {
                if (!bFirstTime)
                {
                    ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView("Confirm to Disable Machine Maintenance Monitor?");
                    confirmMessageBox.ShowDialog();
                    if (confirmMessageBox.DialogResult == false)
                    {
                        return false;
                    }
                }
                else
                {
                    bFirstTime = false;
                }

                SelectedDate = DateTime.Now;

                configIni.IniWriteValue("Machine Maintenance", "Machine Maintenance Monitor Enable", "NO");

                // Record data in D:\Machine\Report\MaintRecord.txt
                string filename = "MaintRecord.txt";
                string currentFolder = IniConstData.REPORT_PATH;
                if (!Directory.Exists(currentFolder))
                {
                    Directory.CreateDirectory(currentFolder);
                }

                string Printfilename = String.Format("{0}\\{1}", currentFolder, filename);

                // Create a writer and open the file:
                StreamWriter fp;
                fp = new StreamWriter(Printfilename, true);

                //Header
                string msg = "";

                msg = String.Format("Updating is on {0}. \n", DateTime.Now);
                fp.WriteLine(msg);
                fp.WriteLine("Disable Machine Maintenance Monitor Feature. \n");

                fp.Close();
                return true;
            }
        }

        private void OnLoadPage()
        {
            if (IsActive)
            {
                if (!isaccessright)
                {
                    MessageBoxView messagebox = new MessageBoxView("Unauthorized User ! Please Login As a Higher Level!!");
                    messagebox.ShowDialog();
                    return;
                }
            }
        }

        private void OnMaintenanceMonitorSave()
        {
            // check dates are valid
            if (MaintenanceDate < DateTime.Now)
            {
                MessageBoxView messagebox = new MessageBoxView("The maintenance date cannot be in the past!");
                messagebox.ShowDialog();
            }
            else
            {
                string csMsg;
                csMsg = String.Format("The maintenance date is set on {0}. \nMachine will remind user to do maintenance {1} days in advance during open new lot.\nConfirm to save?", MaintenanceDate, Days);
                ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(csMsg);
                confirmmessagebox.ShowDialog();
                if (confirmmessagebox.DialogResult == false)
                {
                    return;
                }

                //Write info in Ini file
                configIni.IniWriteValue("Machine Maintenance", "Machine Maintenance Monitor Warning Date", MaintenanceDate.DayOfYear.ToString());
                configIni.IniWriteValue("Machine Maintenance", "Machine Maintenance Monitor Warning Date Normal Format", MaintenanceDate.ToString());
                configIni.IniWriteValue("Machine Maintenance", "Machine Maintenance Monitor Advance Warning", Days.ToString());

                // Record data in D:\Machine\Report\MaintRecord.txt
                string filename = "MaintRecord.txt";
                string currentFolder = IniConstData.REPORT_PATH;

                if (!Directory.Exists(currentFolder))
                {
                    Directory.CreateDirectory(currentFolder);
                }

                string PrintFilename = String.Format("{0}\\{1}", currentFolder, filename);

                // Create a writer and open the file:
                StreamWriter fp;
                fp = new StreamWriter(PrintFilename, true);

                //Header
                string msg = "";

                msg = String.Format("Updating is on {0}. \n", DateTime.Now);
                fp.WriteLine(msg);
                msg = String.Format("Next maintenance date is set on {0}. \n", MaintenanceDate);
                fp.WriteLine(msg);
                msg = String.Format("Advance warning is {0} days before. \n", Days);
                fp.WriteLine(msg);

                fp.Close();
            }
        }

        private void OnBackupSystemFile()
        {
            this.bksystemfileservice.ManualBackupSystemfile();
        }

        private void UpdateReminderDays()
        {
            this.DaysList = new ObservableCollection<int> { 1, 2, 3 };
            if (this.DaysList.Count > 0)
            {
                Days = this.DaysList[0];
            }
        }

        private void UpdateMaintenanceMonitorData()
        {
            IsMonitorEnable = configIni.GetBool("Machine Maintenance", "Machine Maintenance Monitor Enable", "No");
            MaintenanceDate = Convert.ToDateTime(configIni.GetString("Machine Maintenance", "Machine Maintenance Monitor Warning Date Normal Format", "0"));
            Days = configIni.GetInteger("Machine Maintenance", "Machine Maintenance Monitor Advance Warning", 0);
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

            ConfigData.ReadConfigData();
            eventAggregator.GetEvent<SetupSystemSaveRequestEvent>().Publish(true);

            this.machineService.SendCommand(CommandString.CMD_INITPARAMETERS);

            MessageBoxView msgBox = new MessageBoxView("Save Data is completed!");
            msgBox.ShowDialog();
        }
    }
}