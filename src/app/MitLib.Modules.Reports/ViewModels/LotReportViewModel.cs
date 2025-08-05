namespace MitLib.Modules.Reports.ViewModels
{
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Models;
    using MitLib.Infrastructure.SharedMem.Data;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.Data;
    using MitLib.InfrastructureModules.Events;
    using MitLib.Modules.Reports;
    using MitLib.Modules.Reports.ViewModels;
    using MitLib.Modules.Reports.Data;
    using MitLib.Modules.Reports.Events;
    using MitLib.Modules.Reports.Interfaces;
    using MitLib.Utility.Data;
    using MitLib.Utility.IniFiles;
    using MITUserAccounts;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using System.Windows.Input;
    using System.Windows.Threading;
    using System.Xml;
    using MitLib.InfrastructureModules.DataConstant;
    using MitLib.Modules.Reports.Models;
    using MitLib.Utility;
    using MitLib.InfrastructureModules.DataRunId;

    [Export]
    public class LotReportViewModel : ViewModelBase, IActiveAware
    {
        private readonly IRegionManager regionManager;
        private readonly IEventAggregator eventAggregator;
        private readonly IMachineDataService<LotWaferVisionStatsDto> lotVisionStatsService;
        private readonly IMachineDataService<LotTimeInfoDto> lotTimeService;
        private readonly IMachineDataService<LotMessageDto> lotMsgService;
        private readonly IMachineDataService<SubSecurityLevelDto> subSecurityService;
        private readonly IMachineDataService<MachineSettingDto> mcSettingService;
        private readonly IMachineDataService<LotInfoDto> lotInfoService;
        private readonly IReportService reportService;
        private readonly ISharedMemService sharedMemService;
        private readonly ILanguageSevice languageservice;
        public event EventHandler IsActiveChanged;
        private readonly IMachineService machineService;

        public List<SubSecurityLevelDto> SubSecurityList = new List<SubSecurityLevelDto>();
        private ObservableCollection<LotInfoDto> _lotList;
        private DispatcherTimer IntervalLotReportTimer = new DispatcherTimer { Interval = System.TimeSpan.FromMilliseconds(300), IsEnabled = false };
        private LotSPCStatus lotSpcData = new LotSPCStatus();
        private RunId run = new RunId();
        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
        private IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);

        private bool m_active;
        private bool m_bSelectByLotNumber;
        private bool m_bSelectAll;
        private bool m_bSelectByRecipe;
        private DateTime _startDateTime;
        private DateTime _stopDateTime;
        private bool bLotEndDataUpdate = false;

        public ICommand cmdSelectAllLot { get; set; }
        public ICommand cmdSelectByLot { get; set; }
        public ICommand cmdSelectByRecipe { get; set; }
        public ICommand cmdSelectByDate { get; set; }
        public ICommand CmdBatchSet { get; set; }
        public ICommand cmdDeleteLot { get; set; }
        public ICommand cmdViewLot { get; set; }
        public ICommand cmdViewCombineLot { get; set; }

        public bool IsActive
        {
            get { return m_active; }
            set
            {
                m_active = value;
                OnActive(value);
            }
        }

        public bool isaccessright
        {
            get { return GetValue(() => isaccessright); }
            set { SetValue(() => isaccessright, value); }
        }

        public bool isenabled
        {
            get { return GetValue(() => isenabled); }
            set { SetValue(() => isenabled, value); }
        }

        public ObservableCollection<string> LotList
        {
            get
            {
                return this.GetValue(() => this.LotList);
            }

            set
            {
                this.SetValue(() => this.LotList, value);
            }
        }

        public string LotNumber
        {
            get { return GetValue(() => LotNumber); }
            set
            {
                SetValue(() => LotNumber, value);
                if (!String.IsNullOrEmpty(value))
                {
                    if (m_bSelectByLotNumber)
                    {
                        SelectByLot(value);
                    }
                }
            }
        }

        public ObservableCollection<LotInfoDto> UpdateLotList
        {
            get { return this.GetValue(() => this.UpdateLotList); }
            set { this.SetValue(() => this.UpdateLotList, value); IsSelectAll = false; }
        }

        public bool IsSelectAll
        {
            get { return GetValue(() => IsSelectAll); }
            set { SetValue(() => IsSelectAll, value); }
        }

        public ObservableCollection<string> RecipeList
        {
            get
            {
                return this.GetValue(() => this.RecipeList);
            }

            set
            {
                this.SetValue(() => this.RecipeList, value);
            }
        }

        public string RecipeName
        {
            get { return GetValue(() => RecipeName); }
            set
            {
                SetValue(() => RecipeName, value);
                if (!String.IsNullOrEmpty(value))
                {
                    if (m_bSelectByRecipe)
                    {
                        SelectByRecipe(value);
                    }
                }
            }
        }

        public DateTime StartDate
        {
            get { return _startDateTime; }
            set
            {
                _startDateTime = value;
                if (value != null)
                {
                    if (!m_bSelectByRecipe && !m_bSelectAll && !m_bSelectByLotNumber)
                    {
                        SelectAllLot(value, EndDate);
                    }
                }
            }
        }

        public DateTime EndDate
        {
            get { return _stopDateTime; }
            set
            {
                _stopDateTime = value;
                if (value != null)
                {
                    if (!m_bSelectByRecipe && !m_bSelectAll && !m_bSelectByLotNumber)
                    {
                        SelectAllLot(StartDate, EndDate);
                    }
                }
            }
        }

        public string LGCombineLotView
        {
            get { return GetValue(() => LGCombineLotView); }
            set { SetValue(() => LGCombineLotView, value); }
        }

        public string LGView
        {
            get { return GetValue(() => LGView); }
            set { SetValue(() => LGView, value); }
        }

        public string LGDelete
        {
            get { return GetValue(() => LGDelete); }
            set { SetValue(() => LGDelete, value); }
        }

        public string LGSearchOption
        {
            get { return GetValue(() => LGSearchOption); }
            set { SetValue(() => LGSearchOption, value); }
        }

        public string LGAll
        {
            get { return GetValue(() => LGAll); }
            set { SetValue(() => LGAll, value); }
        }

        public string LGByLotNumber
        {
            get { return GetValue(() => LGByLotNumber); }
            set { SetValue(() => LGByLotNumber, value); }
        }

        public string LGByDate
        {
            get { return GetValue(() => LGByDate); }
            set { SetValue(() => LGByDate, value); }
        }

        public string LGByRecipeName
        {
            get { return GetValue(() => LGByRecipeName); }
            set { SetValue(() => LGByRecipeName, value); }
        }

        public string LGLotName
        {
            get { return GetValue(() => LGLotName); }
            set { SetValue(() => LGLotName, value); }
        }

        public string LGStartDate
        {
            get { return GetValue(() => LGStartDate); }
            set { SetValue(() => LGStartDate, value); }
        }

        public string LGEndDate
        {
            get { return GetValue(() => LGEndDate); }
            set { SetValue(() => LGEndDate, value); }
        }

        public string LGRecipeName
        {
            get { return GetValue(() => LGRecipeName); }
            set { SetValue(() => LGRecipeName, value); }
        }

        public List<Tuple<LotInfoDto, LotTimeInfoDto, List<LotWaferVisionStatsDto>>> SelectedLotDataList
        {
            get { return this.GetValue(() => this.SelectedLotDataList); }
            set { this.SetValue(() => this.SelectedLotDataList, value); }
        }

        [ImportingConstructor]
        public LotReportViewModel(IRegionManager _regionManager, IEventAggregator _eventAggregator,
                        IMachineDataService<LotWaferVisionStatsDto> _lotvisionstatsservice,
                        IMachineDataService<LotTimeInfoDto> _lottimeservice,
                        IMachineDataService<LotMessageDto> _lotmsgservice,
                        IMachineDataService<SubSecurityLevelDto> _subsecurityservice,
                        IMachineDataService<MachineSettingDto> _mcsettingService,
                        IMachineService _machineService, IMachineDataService<LotInfoDto> _service, IReportService _reportservice,
                        ISharedMemService _sharedMemService,
                        ILanguageSevice _languageservice)
        {
            this.regionManager = _regionManager;
            this.eventAggregator = _eventAggregator;
            this.lotVisionStatsService = _lotvisionstatsservice;
            this.lotTimeService = _lottimeservice;
            this.lotMsgService = _lotmsgservice;
            this.subSecurityService = _subsecurityservice;
            this.mcSettingService = _mcsettingService;
            this.lotInfoService = _service;
            this.reportService = _reportservice;
            this.sharedMemService = _sharedMemService;
            this.languageservice = _languageservice;
            this.machineService = _machineService;

            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<LotStartedEvent>().Subscribe(OnLotStarted, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<LotEndDataUpdateEvent>().Subscribe(OnLotEndDataUpdate, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SingleStripEndDataUpdateEvent>().Subscribe(OnSingleStripEndDataUpdate, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MMFLotSPCStatusEvent>().Subscribe(this.OnLotSPCStatusUpdate, ThreadOption.UIThread, false, x => this.bLotEndDataUpdate);
            this.eventAggregator.GetEvent<SecsGemVidEvent>().Publish(new Tuple<int, int, string>(Gemcppbase.EquipmentID, SecsGemConstData.S2_STRING, configIni.GetString("MachineSetting", "Machine ID", "CAERUS C340")));

            StartDate = System.DateTime.Now;
            EndDate = System.DateTime.Now;
            LotNumber = "Default";

            OnSelectAllLot();

            this.cmdSelectAllLot = new DelegateCommand(this.OnSelectAllLot);
            this.cmdSelectByLot = new DelegateCommand(this.OnSelectByLot);
            this.cmdSelectByDate = new DelegateCommand(this.OnSelectByDate);
            this.cmdSelectByRecipe = new DelegateCommand(this.OnSelectByRecipe);
            this.CmdBatchSet = new DelegateCommand(this.OnBatchSet);
            this.cmdDeleteLot = new DelegateCommand(this.OnDeleteLot);
            this.cmdViewLot = new DelegateCommand(this.OnViewLot);
            this.cmdViewCombineLot = new DelegateCommand(this.OnViewCombineLot);

            isenabled = true;
            isaccessright = true;

            UpdateLanguageMenu();
        }

        private void OnActive(bool active)
        {
            if (!active)
                return;
       
            OnLotStarted(null);

            if (!isaccessright)
            {
                MessageBoxView messagebox = new MessageBoxView("Unauthorized User ! Please Login As a Higher Level!!");
                messagebox.ShowDialog();
                return;
            }
        }

        private void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;
            SubSecurityList = Datalist.Item2;
            int i = SubSecurityList.FindIndex(x => x.SubPageName == SubSecurityLevelPage.Lot_Report);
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

        private void OnRunModeStatus(RunModeEnum runmode)
        {
            if ((runmode == RunModeEnum.MCINITIALIZING) || (runmode == RunModeEnum.MCRUNNING))
            {
                isenabled = false;
            }
            else
            {
                isenabled = true;
            }
        }

        private void OnLotStarted(LotInfo lotinfo)
        {
            UpdateLotListCombo();

            if (m_bSelectAll)
            {
                OnSelectAllLot();
            }
            else if (m_bSelectByLotNumber)
            {
                OnSelectByLot();
            }
            else if (m_bSelectByRecipe)
            {
                OnSelectByRecipe();
            }
            else
            {
                OnSelectByDate();
            }

            if (RunTimeData.IsLotOpened())
                IntervalLotReportTimer.Start();
        }

        private void UpdateLotListCombo()
        {
            //lot number combobox
            var lotInfoList = lotInfoService.FindAll();
            var lotNumList = lotInfoList.Select(lotinfo => lotinfo.LotNumber).ToList();
            var distinctLotNumList = lotNumList.Distinct().ToList();
            distinctLotNumList.Remove(null);
            distinctLotNumList.Remove(String.Empty);
            LotList = new ObservableCollection<string>(distinctLotNumList);
            LotNumber = (LotList.Count > 0) ? LotList[0] : String.Empty;

            //recipe name combobox
            var recipeNameList = lotInfoList.Select(lotinfo => lotinfo.RecipeName).ToList();
            var distinctRecipeNameList = recipeNameList.Distinct().ToList();
            distinctRecipeNameList.Remove(null);
            distinctRecipeNameList.Remove(String.Empty);
            RecipeList = new ObservableCollection<string>(distinctRecipeNameList);
            RecipeName = (RecipeList.Count > 0) ? RecipeList[0] : String.Empty;
        }

        private void SelectByLot(string lotname)
        {
            if (String.IsNullOrEmpty(lotname))
            {
                return;
            }

            var lotList = this.lotInfoService.FindSome("Lot Number", lotname);

            this.UpdateLotList = new ObservableCollection<LotInfoDto>(lotList);
        }

        private void SelectByRecipe(string recipename)
        {
            if (String.IsNullOrEmpty(recipename))
            {
                return;
            }

            var lotList = this.lotInfoService.FindSome("Recipe Name", recipename);
            this.UpdateLotList = new ObservableCollection<LotInfoDto>(lotList);
        }

        private void OnSelectAllLot()
        {
            m_bSelectAll = true;
            m_bSelectByLotNumber = false;
            m_bSelectByRecipe = false;

            SelectAllLot();
        }

        private void SelectAllLot()
        {
            var lotList = this.lotInfoService.FindAll();
            this.UpdateLotList = new ObservableCollection<LotInfoDto>(lotList);
        }

        private void OnSelectByLot()
        {
            m_bSelectAll = false;
            m_bSelectByLotNumber = true;
            m_bSelectByRecipe = false;

            SelectByLot(LotNumber);
        }

        private void OnSelectByRecipe()
        {
            m_bSelectAll = false;
            m_bSelectByLotNumber = false;
            m_bSelectByRecipe = true;

            SelectByRecipe(RecipeName);
        }

        private void OnSelectByDate()
        {
            m_bSelectAll = false;
            m_bSelectByLotNumber = false;
            m_bSelectByRecipe = false;

            SelectAllLot(StartDate, EndDate);
        }

        private void SelectAllLot(DateTime startDate, DateTime stopDate)
        {
            var lotList = this.lotInfoService.FindAll();

            this._lotList = new ObservableCollection<LotInfoDto>();

            foreach (LotInfoDto lot in lotList)
            {
                DateTime dtEnd = (lot.EndLotTime == "")
                                    ? System.DateTime.Now
                                    : Convert.ToDateTime(lot.EndLotTime);

                DateTime dtStart = (lot.StartLotTime == "")
                                    ? System.DateTime.Now
                                    : Convert.ToDateTime(lot.StartLotTime);

                DateTime _startDate = new DateTime(startDate.Year, startDate.Month, startDate.Day, 0, 0, 0);
                DateTime _stopDate = new DateTime(stopDate.Year, stopDate.Month, stopDate.Day, 23, 59, 59);
                if ((dtStart >= _startDate) && (dtEnd <= _stopDate))
                {
                    this._lotList.Add(lot);
                }
            }

            this.UpdateLotList = this._lotList;
        }

        private void OnLotEndDataUpdate(LotInfoDto endlot)
        {
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
            bLotEndDataUpdate = true;
            Thread.Sleep(50);

            var endLotInfo = SaveLotInfo(endlot);

            int ret = this.lotInfoService.Delete("Start Lot Time", endLotInfo.StartLotTime);
            Thread.Sleep(100);
            ret = this.lotInfoService.AddItem(endLotInfo);
            if (ret == 0)
            {
                string msg = String.Format("Fail to update endlot {0} data to lot info database!", endlot.LotNumber);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
            }

            // update Lot Time Info
            var lotTimeInfo = GetLotTimeInfoData(endLotInfo.LotNumber, endLotInfo.StartLotTime);
            if (lotTimeInfo != null)
            {
                this.lotTimeService.AddItem(lotTimeInfo);
            }

            // create lot report
            List<LotInfoDto> lotlist = new List<LotInfoDto>();
            lotlist.Add(endLotInfo);
            this.reportService.PrintLotReport(lotlist, true);

            int keepPeriod = GetAutoDeleteKeepLotPeriod();
            if (keepPeriod > 0)
            {
                {
                    string msg1 = String.Format("Auto Delete Lot Feature is On. Now Cleaning up lot data.Please Wait.....");
                    ProgressBarView progressBar = new ProgressBarView(msg1);
                    progressBar.Show();
                    this.reportService.AutoCleanupLotData(keepPeriod);
                    progressBar.Close();
                }
            }
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;

            this.eventAggregator.GetEvent<LotEndDataUpdateDoneEvent>().Publish("Done");

            IntervalLotReportTimer.Stop();
        }

        private void OnSingleStripEndDataUpdate(LotInfoDto endlot)
        {
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
            bLotEndDataUpdate = true;
            Thread.Sleep(50);

            var endLotInfo = SaveLotInfo(endlot);

            int ret = this.lotInfoService.Delete("Start Lot Time", endLotInfo.StartLotTime);
            Thread.Sleep(100);
            ret = this.lotInfoService.AddItem(endLotInfo);
            if (ret == 0)
            {
                string msg = String.Format("Fail to update endlot {0} data to lot info database!", endlot.LotNumber);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
            }

            // update Lot Time Info
            var lotTimeInfo = GetLotTimeInfoData(endLotInfo.LotNumber, endLotInfo.StartLotTime);
            if (lotTimeInfo != null)
            {
                this.lotTimeService.AddItem(lotTimeInfo);
            }

            // create lot report
            List<LotInfoDto> lotlist = new List<LotInfoDto>();
            lotlist.Add(endLotInfo);
            this.reportService.PrintLotReport(lotlist, false);

            int keepPeriod = GetAutoDeleteKeepLotPeriod();
            if (keepPeriod > 0)
            {
                {
                    string msg1 = String.Format("Auto Delete Lot Feature is On. Now Cleaning up lot data.Please Wait.....");
                    ProgressBarView progressBar = new ProgressBarView(msg1);
                    progressBar.Show();
                    this.reportService.AutoCleanupLotData(keepPeriod);
                    progressBar.Close();
                }
            }
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;

            machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_GANTRY_TABLE), (int)MessageEnum.UPLOAD_SINGLE_REPORT);
        }

        private LotInfoDto SaveLotInfo(LotInfoDto lotinfo)
        {
            LotInfoDto endLotInfo   = new LotInfoDto();

            endLotInfo = lotinfo;

            //Start Get Data
            endLotInfo.ProcessUph                   = runtimeIni.GetInteger(IniConstData.LOT_INFORMATION_SECTION_NAME, "Processed Uph", 0);
            endLotInfo.SprintUphCycleTime           = runtimeIni.GetInteger(IniConstData.LOT_INFORMATION_SECTION_NAME, "Sprint Uph", 0);
            
            //Strip Counter
            endLotInfo.ProcessedWaferCount          = runtimeIni.GetInteger(IniConstData.CONVEYOR_AWA_SECTION_NAME, "Processed Strip Count", 0);

            return endLotInfo;
        }

        private LotTimeInfoDto GetLotTimeInfoData(string lotNumber, string startLotTime)
        {
            LotTimeInfoDto lotTimeInfo = new LotTimeInfoDto();
            lotTimeInfo.LotNumber = lotNumber;
            lotTimeInfo.StartLotTime = startLotTime;

            //need to divide by 1000 to store into mdb double type (s)
            lotTimeInfo.RegularProduction   = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Regular Production", 0) / 1000;
            lotTimeInfo.NoMaterial          = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "No Material", 0) / 1000;
            lotTimeInfo.StopMachine         = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Stop Machine", 0) / 1000;
            lotTimeInfo.Jam                 = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Jam", 0) / 1000;
            lotTimeInfo.AssistTime          = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Assist Time", 0) / 1000;
            lotTimeInfo.FailureTime         = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Failure Time", 0) / 1000;

            lotTimeInfo.AssistCount         = runtimeIni.GetInteger(IniConstData.SEMIE10_SECTION_NAME, "Assist Count", 0);
            lotTimeInfo.FailureCount        = runtimeIni.GetInteger(IniConstData.SEMIE10_SECTION_NAME, "Failure Count", 0);

            //unused
            lotTimeInfo.InstallationModificationRebuildUpgrade = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Installation Modification Rebuild Upgrade", 0) / 1000;
            lotTimeInfo.Rework = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Rework", 0) / 1000;         
            lotTimeInfo.EngineeringRuns = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Engineering Runs", 0) / 1000;
            lotTimeInfo.EquipmentExperiments = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Equipment Experiments", 0) / 1000;
            lotTimeInfo.NoOperator = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "No Operator", 0) / 1000;
            lotTimeInfo.NoSupportTool = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "No Support Tool", 0) / 1000;
            lotTimeInfo.OffLineTraining = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "OffLine Training", 0) / 1000;
            lotTimeInfo.OutOfSpecInput = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Out Of Spec Input", 0) / 1000;
            lotTimeInfo.PreventiveMaintenance = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Preventive Maintenance", 0) / 1000;
            lotTimeInfo.ProcessExperiments = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Process Experiments", 0) / 1000;
            lotTimeInfo.EquipmentExperiments = runtimeIni.GetInteger(IniConstData.SEMIE10_SECTION_NAME, "Equipment Experiments", 0) / 1000;
            lotTimeInfo.ProductionTest = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Production Test", 0) / 1000;
            lotTimeInfo.ScheduledChangeOfConsumablesChemicals = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Scheduled Change Of Consumables Chemicals", 0) / 1000;
            lotTimeInfo.ScheduledFacilitiesRelated = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Scheduled Facilities Related", 0) / 1000;
            lotTimeInfo.ScheduledMaintenanceDelay = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Scheduled Maintenance Delay", 0) / 1000;
            lotTimeInfo.Setup = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Setup", 0) / 1000;
            lotTimeInfo.ShutdownStartup = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Shutdown Startup", 0) / 1000;
            lotTimeInfo.SoftwareQualification = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Software Qualification", 0) / 1000;
            lotTimeInfo.UnScheduledChangeOfConsumablesChemicals = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "UnScheduled Change Of Consumables Chemicals", 0) / 1000;
            lotTimeInfo.UnScheduledFacilitiesRelated = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "UnScheduled Facilities Related", 0) / 1000;
            lotTimeInfo.UnScheduledMaintenanceDelay = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "UnScheduled Maintenance Delay", 0) / 1000;
            lotTimeInfo.UnworkedShiftsDays = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Unworked Shifts Days", 0) / 1000;
            lotTimeInfo.WorkForThreerdParty = runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "Work For 3rd Party", 0) / 1000;

            return lotTimeInfo;
        }

        private int GetAutoDeleteKeepLotPeriod()
        {
            var mcSetting = this.mcSettingService.FindAll();
            if (mcSetting.Count <= 0)
            {
                return 0;
            }

            bool autoDelete = mcSetting[0].AutoDeleteLotEnable;
            if (!autoDelete)
            {
                return 0;
            }

            int keepPeriod = (int)mcSetting[0].KeepLotPeriod;
            if (keepPeriod <= 0)
            {
                return 0;
            }
            return keepPeriod;
        }

        private void OnLotSPCStatusUpdate(LotSPCStatus _lotSpcData)
        {
            if (bLotEndDataUpdate)
            {
                lotSpcData = _lotSpcData;
                bLotEndDataUpdate = false;
                return;
            }
        }

        private void OnBatchSet()
        {
            if (IsSelectAll)
                UpdateLotList.ToList().ForEach(x => x.IsSelected = true);
            else
                UpdateLotList.ToList().ForEach(x => x.IsSelected = false);
        }

        private void OnDeleteLot()
        {
            string msg = "";
            List<LotInfoDto> selectedLotInfoItems = UpdateLotList.ToList().FindAll(x => x.IsSelected == true);
            if (selectedLotInfoItems.Count == 0)
            {
                MessageBoxView messagebox = new MessageBoxView("Please select the Lot data to delete!");
                messagebox.ShowDialog();
                return;
            }

            if (RunTimeData.IsLotOpened())
            {
                string loadedLotNumber = RunTimeData.GetLotNumber();
                foreach (LotInfoDto lotInfo in selectedLotInfoItems)
                {
                    if (loadedLotNumber == lotInfo.LotNumber)
                    {
                        msg = String.Format("Lot [{0}] is running lot. It can not be deleted!", loadedLotNumber);
                        MessageBoxView messagebox = new MessageBoxView(msg);
                        messagebox.ShowDialog();
                        return;
                    }
                }
            }

            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(String.Format("Confirm to delete Lot Info Data from MitLot Database?"));
            confirmMessageBox.ShowDialog();
            if (confirmMessageBox.DialogResult == false)
            {
                return;
            }

            foreach (LotInfoDto lotInfo in selectedLotInfoItems)
            {
                this.lotTimeService.Delete("Start Lot Time", lotInfo.StartLotTime);
                this.lotMsgService.Delete("Lot Start Date Time", lotInfo.StartLotTime);
                this.lotVisionStatsService.Delete("Start Lot Time", lotInfo.StartLotTime);
                int ret = this.lotInfoService.Delete("Start Lot Time", lotInfo.StartLotTime);

                if (ret == 0)
                {
                    msg = String.Format("Fail to delete lot {0}!", lotInfo.LotNumber);
                    MessageBoxView messagebox = new MessageBoxView(msg);
                    messagebox.ShowDialog();
                    return;
                }
            }

            UpdateLotListCombo();

            if (m_bSelectAll)
            {
                OnSelectAllLot();
            }
            else if (m_bSelectByLotNumber)
            {
                OnSelectByLot();
            }
            else if (m_bSelectByRecipe)
            {
                OnSelectByRecipe();
            }
            else
            {
                OnSelectByDate();
            }
        }

        private void OnViewLot()
        {
            LotReportView();
        }

        private void LotReportView(bool bCombineLot = false)
        {
            List<LotInfoDto> lotInfolist = UpdateLotList.ToList().FindAll(x => x.IsSelected == true);
            if (lotInfolist == null || (lotInfolist.Count == 0) || (!bCombineLot && lotInfolist.Count > 1))
            {
                MessageBoxView msgBox = new MessageBoxView("Please select ONE specific lot data to view!");
                msgBox.ShowDialog();
                return;
            }

            string filename = String.Empty;

            if (bCombineLot)
            {
                lotInfolist = GetSelectedLotInfo(lotInfolist);
                if (lotInfolist == null)
                {
                    MessageBoxView msgBox = new MessageBoxView("Error! Different lot number selected for combine lot report! \nPlease select same lot number for combine lot report!");
                    msgBox.ShowDialog();
                    return;
                }
            }
            else
            {
                filename = GetLotFile(lotInfolist[0]);

                if (File.Exists(filename) && CheckFileIsOpened(filename))
                    return;

                if (!File.Exists(filename))
                {
                    string msg = String.Format("Lot file [{0}] does not exist to view!\n Do you want to create Lot Report?", filename);
                    ConfirmMessageBoxView confirmMsg = new ConfirmMessageBoxView(msg);
                    confirmMsg.ShowDialog();
                    if (confirmMsg.DialogResult == false)
                    {
                        return;
                    }
                }
            }

            if (filename.Contains("Overall"))
                filename = this.reportService.PrintLotReport(lotInfolist, true);
            else
                filename = this.reportService.PrintLotReport(lotInfolist, false);

            eventAggregator.GetEvent<LotReportViewEvent>().Publish(filename);

            eventAggregator.GetEvent<LotMessageViewEvent>().Publish(lotInfolist);

            regionManager.RequestNavigate(ReportsRegionNames.LotReportMainRegion, new Uri("LotReportReadView", UriKind.Relative));
        }

        private string GetLotFile(LotInfoDto lotdata)
        {
            string lotNumber = lotdata.LotNumber;
            string lotEndTime = lotdata.EndLotTime;
            string lotStartTime = lotdata.StartLotTime;
            DateTime dtEnd = Convert.ToDateTime(lotEndTime);
            DateTime dtStart = Convert.ToDateTime(lotStartTime);
            string strDate = dtEnd.ToString(DateFormat.TIME_FORMAT) + ".csv";

            string startTime = dtStart.ToString(DateFormat.TIME_FORMAT);
            string endTime = dtEnd.ToString(DateFormat.TIME_FORMAT);

            string filename;
            filename = String.Format("{0}\\{1}\\{2}_{3}_{4}", IniConstData.REPORT_PATH, lotNumber, "Overall", lotNumber, strDate);

            return filename;
        }

        private bool CheckFileIsOpened(string strfilepath)
        {
            try
            {
                using (FileStream fileStream = File.Open(strfilepath, FileMode.Open))
                {
                    if (fileStream != null)
                        fileStream.Close();
                    return false;
                }
            }
            catch (IOException ex)
            {
                MessageBoxView msg = new MessageBoxView("File is already opened, please close the file.");
                msg.ShowDialog();
                return true;
            }
        }

        private void OnViewCombineLot()
        {
            LotReportView(true);
        }

        private List<LotInfoDto> GetSelectedLotInfo(List<LotInfoDto> lotselectedlist)
        {
            string strLotNumber = "";
            List<LotInfoDto> selectedLotList = new List<LotInfoDto>();

            if (lotselectedlist.Count == 1)
            {
                strLotNumber = lotselectedlist[0].LotNumber;
                selectedLotList = lotInfoService.FindAll().Where(x => x.LotNumber == strLotNumber)
                                                          .OrderBy(x => Convert.ToDateTime(x.StartLotTime)).ToList();
                return selectedLotList;
            }
            else//more them one
            {
                LotInfoDto predata = null;
                foreach (var data in lotselectedlist)
                {
                    if (predata == null)
                    {
                        selectedLotList.Add(data);
                        predata = new LotInfoDto();
                        predata = data;
                    }
                    else
                    {
                        if (predata.LotNumber != data.LotNumber)// check same lot number
                        {
                            return null;
                        }
                        else
                        {
                            selectedLotList.Add(data);
                        }
                    }
                }
                return selectedLotList;
            }
        }

        public void UpdateLanguageMenu()
        {
            LGCombineLotView = languageservice.GetCommonLanguageName("Combine Lot View");
            LGView = languageservice.GetCommonLanguageName("View");
            LGDelete = languageservice.GetCommonLanguageName("Delete");
            LGSearchOption = languageservice.GetCommonLanguageName("Search Option");
            LGAll = languageservice.GetCommonLanguageName("All");
            LGByLotNumber = languageservice.GetCommonLanguageName("By Lot Number");
            LGByDate = languageservice.GetCommonLanguageName("By Date");
            LGByRecipeName = languageservice.GetCommonLanguageName("By Recipe Name");
            LGLotName = languageservice.GetCommonLanguageName("Lot Name") + ":";
            LGStartDate = languageservice.GetCommonLanguageName("Start Date") + ":";
            LGEndDate = languageservice.GetCommonLanguageName("End Date") + ":";
            LGRecipeName = languageservice.GetRecipeLanguageName("Recipe Name") + ":";
        }
    }
}