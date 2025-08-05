namespace MitLib.Modules.Maintenance.ViewModels
{
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Components.MiTControl;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.DataEnum;
    using MitLib.Infrastructure.Enums;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.Events;
    using MitLib.Infrastructure.SharedMem.Data;
    using MitLib.Modules.Maintenance.Data;
    using MitLib.Modules.Maintenance.Events;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Linq;
    using System.Windows.Input;
    using nsRunMode;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.Models;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Utility.IniFiles;
    using MitLib.InfrastructureModules.DataRunId;
    using MitLib.InfrastructureModules.Data;
    using MITUserAccounts;

    [Export]
    public class MaintenanceMotorViewModel : ViewModelBase, IActiveAware
    {
        private readonly IMachineDataService<MotorProfileDto> _profileservice;
        private readonly IMachineDataService<MotorDto> _posservice;
        private readonly IMachineDataService<MotorPositionDto> _pkgposservice;
        private readonly IMachineDataService<MotorSubFieldDto> _subposservice;
        private readonly IMachineDataService<MotorSpeedDto> _pkgspeedservice;
        private readonly IMachineService _machineService;
        private readonly ILanguageSevice languageservice;
        private IEventAggregator EventAggregator;
        private List<ModuleDto> modulelist = new List<ModuleDto>();
        public IList<MotorProfileDto> motorProfilelist { get; private set; }

        public Dictionary<string, int> motorIndexMap;
        public Dictionary<string, int> moduleIndexMap = new Dictionary<string, int>();

        private RunId run = new RunId();
        private User CurrentUser = new User();
        private IniFile guiWpfIni = new IniFile(IniConstData.GUIWPF_INI);
        private IniFile MachineIni = new IniFile(IniConstData.MACHINE_INI);
        private IniFile ConfigIni = new IniFile(IniConstData.CONFIG_INI);

        private GUILogData guilog = new GUILogData("Saving Motor Parameters", "Motor Name");
        private Position curPosObj = new Position();
        private SubPosition curSubPosObj = new SubPosition();
        private List<MotorStatus> backupMotorStatusList = new List<MotorStatus>();
        private List<MotorStatus> curMotorStatusList = new List<MotorStatus>();
        private bool IsMaintenancePageStart = false;
        private string curSelectPositionName = "";
        private const string MANUAL_POSITION = "Manual Position";
        private DecimalWithRange m_offsetValueSet = new DecimalWithRange();
        private bool _isSubPosition;
        private object selectobj;
        private int SelectedModuleId;
        private int SelectedSequenceNum;
        private int SelectedMotorPosIndex;
        private bool isEngineeringMode = false;
        private bool m_active;
        public event EventHandler IsActiveChanged;
        bool handlerInMaintenanceMode = false;
        private int nMotorAxis = 0;

        public bool Is2ndLimitPercentageVisible
        {
            get { return GetValue(() => Is2ndLimitPercentageVisible); }
            set { SetValue(() => Is2ndLimitPercentageVisible, value); }
        }
       
        private bool IsSubPosition
        {
            get { return _isSubPosition; }
            set
            {
                _isSubPosition = value;
                IsOffsetEnable = (_isSubPosition) ? false : IsOffsetEnable;
            }
        }

        public bool IsActive
        {
            get { return m_active; }
            set
            {
                m_active = value;
                if (value)
                {
                    IsSaveWithRecalculatedPosition = true;
                    MaintenanceMessage = "";
                    if (curSelectPositionName != "")
                    {
                        SelectMotorPosition = curSelectPositionName;
                    }
                }
            }
        }

        private IList<MotorSubFieldDto> subposlist = new List<MotorSubFieldDto>();

        public ICommand CmdSlowSpeed { get; set; }

        public ICommand CmdNormalSpeed { get; set; }

        public ICommand CmdMotorOff { get; set; }

        public ICommand CmdMotorOn { get; set; }

        public ICommand CmdMotorHome { get; set; }

        public ICommand CmdMotorMove { get; set; }

        public ICommand CmdMotorStop { get; set; }

        public ICommand CmdTriggerOTF { get; set; }

        public ICommand CmdMotorSave { get; set; }

        public ICommand cmdLoadPage { get; set; }

        public ICommand cmdUnLoadPage { get; set; }

        public object SelectedArea
        {
            get
            {
                return this.selectobj;
            }

            set
            {
                if (!IsEnableButton)
                {
                    return;
                }
                this.selectobj = value;

                var selectname = this.selectobj.GetType();
                //var members = selectname.GetNestedTypes();
                SelectedMotorPosIndex = -2;
                if (selectname.Name == "Position")
                {
                    IsSubPosition = false;
                    curPosObj = (Position)this.selectobj;

                    SelectMotorName = curPosObj.MotorName;
                    IsOffsetEnable = curPosObj.TeachEnable;
                    m_offsetValueSet.MinValue = curPosObj.MinOffsetValue;
                    m_offsetValueSet.MaxValue = curPosObj.MaxOffsetValue;
                    SelectMotorPosition = curPosObj.PositionName;//must set min & max before set SelectMotorPosition

                    SelectMotorIndex = motorIndexMap[SelectMotorName];

                    if (curPosObj.PositionName == MANUAL_POSITION)
                    {
                        SelectedMotorPosIndex = -1;
                    }
                    else
                    {
                        SelectedMotorPosIndex = GetMotorPosIndex(curPosObj.PositionName) + 1;
                    }
                    curSelectPositionName = SelectMotorPosition;
                }
                else if (selectname.Name == "SubPosition")
                {
                    IsSubPosition = true;
                    curSubPosObj = (SubPosition)this.selectobj;
                    SelectMotorName = curSubPosObj.MotorName;
                    SelectMotorPosition = curSubPosObj.SubPositionName;
                    SelectMotorIndex = motorIndexMap[SelectMotorName];
                    curSelectPositionName = SelectMotorPosition;
                }
                else
                {
                    Motor mtr = new Motor();
                    mtr = (Motor)this.selectobj;
                    SelectMotorName = mtr.MotorName;
                    SelectMotorPosition = "";
                    SelectMotorIndex = motorIndexMap[mtr.MotorName];
                    IsOffsetEnable = false;

                    List<string> motorNames = _profileservice.FindColumn("Motor Name").OfType<string>().ToList();
                    List<int> indexes = new List<int>();

                    try
                    {
                        foreach (MotorProfileDto motorprofile in motorProfilelist)
                        {
                            if (motorprofile.MotorName == SelectMotorName)
                            {
                                nMotorAxis = (int)motorprofile.MotorNo;

                                //purposely for gantry table-z axis
                                if (nMotorAxis == 2)
                                    IsTriggerOTFVisible = true;
                                else
                                    IsTriggerOTFVisible = false;
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        this.Log().Error("Sort Motor name in Maintenance Motor exception: " + e.ToString());
                    }

                }
            }
        }

        private List<MotorDto> motorNameListOrderByID = new List<MotorDto>();

        private MotorPositionDto _selectedMotorPos;

        private MotorSubFieldDto _selectedMotorSubPos;

        private MotorSpeedDto _selectedMotorSpeed;

        private IList<MotorPositionDto> pkgMotorPosList;

        private IList<MotorSpeedDto> pkgMotorSpeedList;

        private IList<MotorDto> moduleMotorNameList;

        private IList<MotorDto> motorPosList;

        public bool IsSaveWithRecalculatedPosition
        {
            get { return GetValue(() => IsSaveWithRecalculatedPosition); }
            set { SetValue(() => IsSaveWithRecalculatedPosition, value); }
        }

        public bool IsEnableButton
        {
            get { return GetValue(() => IsEnableButton); }
            set { SetValue(() => IsEnableButton, value); }
        }

        public bool IsOffsetEnable
        {
            get { return GetValue(() => IsOffsetEnable); }
            set { SetValue(() => IsOffsetEnable, value); }
        }

        public ObservableCollection<Motor> MotorList
        {
            get
            {
                return this.GetValue(() => this.MotorList);
            }

            set
            {
                this.SetValue(() => this.MotorList, value);
            }
        }

        public int SelectMotorIndex { get; private set; }

        public string SelectMotorName
        {
            get { return this.GetValue(() => this.SelectMotorName); }

            set
            {
                this.SetValue(() => this.SelectMotorName, value);
                if (!String.IsNullOrEmpty(value))
                {
                    if (value.Contains("Gantry Table"))
                    {
                        Is2ndLimitPercentageVisible = true;
                        LGSetLimit = languageservice.GetMaintenanceLanguageName("Set 2D Limit") + "(%)";
                        LG2ndSetLimit = languageservice.GetMaintenanceLanguageName("Set 3D Limit") + "(%)";
                    }
                    else
                    {
                        Is2ndLimitPercentageVisible = false;
                        LGSetLimit = languageservice.GetMaintenanceLanguageName("Set Limit") + "(%)";
                        LG2ndSetLimit = languageservice.GetMaintenanceLanguageName("Set 2nd Limit") + "(%)";
                    }

                    foreach (MotorSpeedDto speed in pkgMotorSpeedList)
                    {
                        if (speed.MotorName == value)
                        {
                            _selectedMotorSpeed = speed;
                            break;
                        }
                    }
                    UpdateMotorSpeed(IsNormalSpeed);
                }
                else
                {
                    ResetMotorData();
                }
            }
        }

        public void ResetMotorData()
        {
            SelectMotorPosition = "";
            NLimitStatus = IOStatus.Off;
            HomeStatus = IOStatus.Off;
            PLimitStatus = IOStatus.Off;
            PLimitStatus = IOStatus.Off;
            ReadyStatus = IOStatus.Off;
            AlarmStatus = IOStatus.Off;
            InPositionStatus = IOStatus.Off;
            StartSpeed = "0";
            MaxSpeed = "0";
            AccelValue = "0";
            DecelValue = "0";
        }

        public string SelectMotorPosition
        {
            get { return GetValue(() => SelectMotorPosition); }
            set
            {
                if (!String.IsNullOrEmpty(value))
                {
                    if (IsSubPosition)
                    {
                        subposlist = _subposservice.FindSome("SubFieldPosName", value);
                        foreach (MotorSubFieldDto subpos in subposlist)
                        {
                            if ((subpos.SubFieldPosName == value) && (subpos.PositionName == curSubPosObj.PositionName))
                            {
                                _selectedMotorSubPos = subpos;
                                break;
                            }
                        }
                    }
                    else
                    {
                        if (value == MANUAL_POSITION)
                        {
                            _selectedMotorPos.PositionName = MANUAL_POSITION;
                        }
                        else
                        {
                            bool bfound = false;
                            if (String.IsNullOrEmpty(selectedPackageName))
                            {
                                return;
                            }
                            pkgMotorPosList = _pkgposservice.FindSome("Package Name", selectedPackageName);

                            foreach (MotorPositionDto pos in pkgMotorPosList)
                            {
                                if (pos.PositionName == value)
                                {
                                    _selectedMotorPos = pos;
                                    bfound = true;
                                    break;
                                }
                            }
                            if (bfound == false)
                            {
                                MessageBoxView msgbox = new MessageBoxView("Position name can not find the pkgmotorposlist variable");
                                msgbox.ShowDialog();
                            }
                        }
                    }
                    UpdateMotorPosition();
                }
                else
                {
                    CalculatedValue = 0;
                    PositionValue = 0;

                    m_offsetValueSet.Reset();
                }
                SetValue(() => SelectMotorPosition, value);

                LimitedOffsetValue = new DecimalWithRange(m_offsetValueSet.DataValue, m_offsetValueSet.MinValue, m_offsetValueSet.MaxValue);
                MaintenanceMessage = "";
                IsOffsetEnable = (String.IsNullOrEmpty(value)) ? false : IsOffsetEnable;
            }
        }

        private string selectedPackageName;

        public string MotorStatus
        {
            get { return GetValue(() => MotorStatus); }
            set { SetValue(() => MotorStatus, value); }
        }

        public string MotorPos
        {
            get { return GetValue(() => MotorPos); }
            set { SetValue(() => MotorPos, value); }
        }

        public string MotorPosError
        {
            get { return GetValue(() => MotorPosError); }
            set { SetValue(() => MotorPosError, value); }
        }

        public string MaintenanceMessage
        {
            get { return GetValue(() => MaintenanceMessage); }
            set { SetValue(() => MaintenanceMessage, value); }
        }

        public string StartSpeed
        {
            get { return GetValue(() => StartSpeed); }
            set { SetValue(() => StartSpeed, value); }
        }

        public string MaxSpeed
        {
            get { return GetValue(() => MaxSpeed); }
            set { SetValue(() => MaxSpeed, value); }
        }

        public string AccelValue
        {
            get { return GetValue(() => AccelValue); }
            set { SetValue(() => AccelValue, value); }
        }

        public string DecelValue
        {
            get { return GetValue(() => DecelValue); }
            set { SetValue(() => DecelValue, value); }
        }

        public double CalculatedValue
        {
            get { return GetValue(() => CalculatedValue); }
            set { SetValue(() => CalculatedValue, value); }
        }

        public DecimalWithRange LimitedOffsetValue
        {
            get { return GetValue(() => LimitedOffsetValue); }
            set
            {
                SetValue(() => LimitedOffsetValue, value);

                double min, max, data;
                min = value.MinValue;
                max = value.MaxValue;
                data = value.DataValue;

                if ((min == max) || (data <= max) && (data >= min))
                    PositionValue = CalculatedValue + value.DataValue;

                if (m_offsetValueSet != value)
                    m_offsetValueSet = value;
            }
        }

        public double OffsetChange
        {
            get { return GetValue(() => OffsetChange); }
            set
            {
                SetValue(() => OffsetChange, value);

                PositionValue = CalculatedValue + value;
            }
        }

        public bool IsNormalSpeed
        {
            get { return GetValue(() => IsNormalSpeed); }

            set
            {
                SetValue(() => IsNormalSpeed, value);
            }
        }

        public double PositionValue
        {
            get { return GetValue(() => PositionValue); }
            set
            { SetValue(() => PositionValue, value); }
        }

        public double SetLimitPercentage
        {
            get { return GetValue(() => SetLimitPercentage); }
            set
            { SetValue(() => SetLimitPercentage, value); }
        }

        public double Set2ndLimitPercentage
        {
            get { return GetValue(() => Set2ndLimitPercentage); }
            set
            { SetValue(() => Set2ndLimitPercentage, value); }
        }

        public string GroupHeader
        {
            get { return this.GetValue(() => this.GroupHeader); }

            set
            {
                this.SetValue(() => this.GroupHeader, value);
            }
        }

        public IOStatus NLimitStatus
        {
            get { return this.GetValue(() => this.NLimitStatus); }

            set
            {
                this.SetValue(() => this.NLimitStatus, value);
            }
        }

        public IOStatus HomeStatus
        {
            get { return this.GetValue(() => this.HomeStatus); }

            set
            {
                this.SetValue(() => this.HomeStatus, value);
            }
        }

        public IOStatus PLimitStatus
        {
            get { return this.GetValue(() => this.PLimitStatus); }

            set
            {
                this.SetValue(() => this.PLimitStatus, value);
            }
        }

        public IOStatus ReadyStatus
        {
            get { return this.GetValue(() => this.ReadyStatus); }

            set
            {
                this.SetValue(() => this.ReadyStatus, value);
            }
        }

        public IOStatus AlarmStatus
        {
            get { return this.GetValue(() => this.AlarmStatus); }

            set
            {
                this.SetValue(() => this.AlarmStatus, value);
            }
        }

        public IOStatus InPositionStatus
        {
            get { return this.GetValue(() => this.InPositionStatus); }

            set
            {
                this.SetValue(() => this.InPositionStatus, value);
            }
        }

        public bool IsMaintenanceMotorModifiable
        {
            get { return this.GetValue(() => this.IsMaintenanceMotorModifiable); }
            set { this.SetValue(() => this.IsMaintenanceMotorModifiable, value); }
        }

        public bool IsTriggerOTFVisible
        {
            get { return GetValue(() => IsTriggerOTFVisible); }
            set { SetValue(() => IsTriggerOTFVisible, value); }
        }

        public string LGPosition
        {
            get { return GetValue(() => LGPosition); }
            set { SetValue(() => LGPosition, value); }
        }

        public string LGCalculated
        {
            get { return GetValue(() => LGCalculated); }
            set { SetValue(() => LGCalculated, value); }
        }

        public string LGOffset
        {
            get { return GetValue(() => LGOffset); }
            set { SetValue(() => LGOffset, value); }
        }

        public string LGSaveCalPosn
        {
            get { return GetValue(() => LGSaveCalPosn); }
            set { SetValue(() => LGSaveCalPosn, value); }
        }

        public string LGSpeedSetting
        {
            get { return GetValue(() => LGSpeedSetting); }
            set { SetValue(() => LGSpeedSetting, value); }
        }

        public string LGSlow
        {
            get { return GetValue(() => LGSlow); }
            set { SetValue(() => LGSlow, value); }
        }

        public string LGNormal
        {
            get { return GetValue(() => LGNormal); }
            set { SetValue(() => LGNormal, value); }
        }

        public string LGSetLimit
        {
            get { return GetValue(() => LGSetLimit); }
            set { SetValue(() => LGSetLimit, value); }
        }

        public string LG2ndSetLimit
        {
            get { return GetValue(() => LG2ndSetLimit); }
            set { SetValue(() => LG2ndSetLimit, value); }
        }

        public string LGStartSpeed
        {
            get { return GetValue(() => LGStartSpeed); }
            set { SetValue(() => LGStartSpeed, value); }
        }

        public string LGMaxSpeed
        {
            get { return GetValue(() => LGMaxSpeed); }
            set { SetValue(() => LGMaxSpeed, value); }
        }

        public string LGAccel
        {
            get { return GetValue(() => LGAccel); }
            set { SetValue(() => LGAccel, value); }
        }

        public string LGDecel
        {
            get { return GetValue(() => LGDecel); }
            set { SetValue(() => LGDecel, value); }
        }

        public string LGMLimit
        {
            get { return GetValue(() => LGMLimit); }
            set { SetValue(() => LGMLimit, value); }
        }

        public string LGStatus
        {
            get { return GetValue(() => LGStatus); }
            set { SetValue(() => LGStatus, value); }
        }

        public string LGPlimit
        {
            get { return GetValue(() => LGPlimit); }
            set { SetValue(() => LGPlimit, value); }
        }

        public string LGReady
        {
            get { return GetValue(() => LGReady); }
            set { SetValue(() => LGReady, value); }
        }

        public string LGAlarm
        {
            get { return GetValue(() => LGAlarm); }
            set { SetValue(() => LGAlarm, value); }
        }

        public string LGInPosition
        {
            get { return GetValue(() => LGInPosition); }
            set { SetValue(() => LGInPosition, value); }
        }

        public string LGMotorOff
        {
            get { return GetValue(() => LGMotorOff); }
            set { SetValue(() => LGMotorOff, value); }
        }

        public string LGMotorOn
        {
            get { return GetValue(() => LGMotorOn); }
            set { SetValue(() => LGMotorOn, value); }
        }

        public string LGHome
        {
            get { return GetValue(() => LGHome); }
            set { SetValue(() => LGHome, value); }
        }

        public string LGMove
        {
            get { return GetValue(() => LGMove); }
            set { SetValue(() => LGMove, value); }
        }

        public string LGStop
        {
            get { return GetValue(() => LGStop); }
            set { SetValue(() => LGStop, value); }
        }

        public string LGSave
        {
            get { return GetValue(() => LGSave); }
            set { SetValue(() => LGSave, value); }
        }

        public string LGMotorStatus
        {
            get { return GetValue(() => LGMotorStatus); }
            set { SetValue(() => LGMotorStatus, value); }
        }

        public string LGMessage
        {
            get { return GetValue(() => LGMessage); }
            set { SetValue(() => LGMessage, value); }
        }

        public string LGPositionData
        {
            get { return GetValue(() => LGPositionData); }
            set { SetValue(() => LGPositionData, value); }
        }

        public int NoOfLoaderSlots
        {
            get { return this.GetValue(() => this.NoOfLoaderSlots); }
            set { this.SetValue(() => this.NoOfLoaderSlots, value); }
        }

        public double LoaderSlotPitch
        {
            get { return this.GetValue(() => this.LoaderSlotPitch); }
            set { this.SetValue(() => this.LoaderSlotPitch, value); }
        }

        public int NoOfUnloaderSlots
        {
            get { return this.GetValue(() => this.NoOfUnloaderSlots); }
            set { this.SetValue(() => this.NoOfUnloaderSlots, value); }
        }

        public double UnloaderSlotPitch
        {
            get { return this.GetValue(() => this.UnloaderSlotPitch); }
            set { this.SetValue(() => this.UnloaderSlotPitch, value); }
        }

        public void UpdateLanguageMenu()
        {
            LGPosition = languageservice.GetMaintenanceLanguageName("Position") + "[mm]";
            LGCalculated = languageservice.GetMaintenanceLanguageName("Calculated");
            LGOffset = languageservice.GetMaintenanceLanguageName("Offset");
            LGSaveCalPosn = languageservice.GetMaintenanceLanguageName("Save Cal Posn: Reload INI");
            LGPositionData = languageservice.GetMaintenanceLanguageName("Position");

            LGSpeedSetting = languageservice.GetMaintenanceLanguageName("Speed Setting");
            LGSlow = languageservice.GetMaintenanceLanguageName("SLOW");
            LGNormal = languageservice.GetMaintenanceLanguageName("NORMAL");

            LGSetLimit = languageservice.GetMaintenanceLanguageName("Set 1st Limit") + "(%)";
            LG2ndSetLimit = languageservice.GetMaintenanceLanguageName("Set 2nd Limit") + "(%)";
            LGStartSpeed = languageservice.GetMaintenanceLanguageName("Start Speed");
            LGMaxSpeed = languageservice.GetMaintenanceLanguageName("Max Speed");
            LGAccel = languageservice.GetMaintenanceLanguageName("Accel");
            LGDecel = languageservice.GetMaintenanceLanguageName("Decel");

            LGMLimit = languageservice.GetMaintenanceLanguageName("- limit");
            LGPlimit = languageservice.GetMaintenanceLanguageName("+ limit");
            LGReady = languageservice.GetMaintenanceLanguageName("Motor Ready");
            LGAlarm = languageservice.GetMaintenanceLanguageName("Motor Alarm");
            LGInPosition = languageservice.GetMaintenanceLanguageName("In Position");

            LGMotorOff = languageservice.GetMaintenanceLanguageName("Motor Off");
            LGMotorOn = languageservice.GetMaintenanceLanguageName("Motor On");
            LGHome = languageservice.GetMaintenanceLanguageName("Home");
            LGMove = languageservice.GetMaintenanceLanguageName("Move");
            LGStop = languageservice.GetMaintenanceLanguageName("Stop");
            LGSave = languageservice.GetMaintenanceLanguageName("Save");

            LGMotorStatus = languageservice.GetMaintenanceLanguageName("Motor Status");
            LGMessage = languageservice.GetMaintenanceLanguageName("Maintenance Message");

        }
 
        [ImportingConstructor]
        public MaintenanceMotorViewModel(IEventAggregator eventAggregator,
            IMachineService machineService, IMachineDataService<MotorProfileDto> profileservice,
            IMachineDataService<MotorSubFieldDto> subposservice, IMachineDataService<MotorPositionDto> pkgmotorposservice,
            IMachineDataService<MotorSpeedDto> pkgmotorspeedservice, IMachineDataService<MotorDto> motorposservice,
            ILanguageSevice _languageservice)
        {
            this.EventAggregator = eventAggregator;
            this._machineService = machineService;
            this._profileservice = profileservice;
            this._pkgposservice = pkgmotorposservice;
            this._pkgspeedservice = pkgmotorspeedservice;
            this._posservice = motorposservice;
            this._subposservice = subposservice;
            this.languageservice = _languageservice;
            LimitedOffsetValue = new DecimalWithRange();

            modulelist = this._machineService.GetModuleList();
            UpdateModuleList();

            this.OnLoadMotorList(new ModuleDto() { ModuleName = this._machineService.GetModuleName((int)ModdulesDotH.Modules.MODULE_SYSTEM) });//"Machine System" });

            pkgMotorPosList = _pkgposservice.FindSome("Package Name", "Default");
            pkgMotorSpeedList = _pkgspeedservice.FindSome("Package Name", "Default");

            IsNormalSpeed = true;

            this.CmdSlowSpeed = new DelegateCommand(this.SelectSlowSpeed);
            this.CmdNormalSpeed = new DelegateCommand(this.SelectNormalSpeed);
            this.CmdMotorOff = new DelegateCommand(this.OnMotorOff);
            this.CmdMotorOn = new DelegateCommand(this.OnMotorOn);
            this.CmdMotorHome = new DelegateCommand(this.OnMotorHome);
            this.CmdMotorMove = new DelegateCommand(this.OnMotorMove);
            this.CmdMotorStop = new DelegateCommand(this.OnMotorStop);
            this.CmdTriggerOTF = new DelegateCommand(this.OnTriggerOTF);
            this.CmdMotorSave = new DelegateCommand(this.OnMotorSave);
            this.cmdLoadPage = new DelegateCommand(OnLoadPage);
            this.cmdUnLoadPage = new DelegateCommand(onUnloadPage);

            eventAggregator.GetEvent<MaintenanceModuleSelectEvent>().Subscribe(this.OnLoadMotorList, ThreadOption.UIThread);
            eventAggregator.GetEvent<RecipeLoadedEvent>().Subscribe(this.OnRecipeSelect, ThreadOption.UIThread);
            eventAggregator.GetEvent<MMFMotorStatusEvent>().Subscribe(this.OnMotorStatusUpdate, ThreadOption.UIThread, false, x => this.IsActive);
            eventAggregator.GetEvent<MMFMotionControllerdataStatusEvent>().Subscribe(this.OnMotorDataStatusUpdate, ThreadOption.UIThread, false, x => this.IsActive);
            eventAggregator.GetEvent<MaintenanceMessageDisplayEvent>().Subscribe(this.OnMaintenanceMessage, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineOperationModeUpdateEvent>().Subscribe(OnOperationModeStatus, ThreadOption.UIThread);
            eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            eventAggregator.GetEvent<LoaderSlotsChangedEvent>().Subscribe(OnLoaderSlotsChanged);
            eventAggregator.GetEvent<LoaderSlotPitchChangedEvent>().Subscribe(OnLoaderSlotPitchChanged);
            eventAggregator.GetEvent<UnloaderSlotsChangedEvent>().Subscribe(OnUnloaderSlotsChanged);
            eventAggregator.GetEvent<UnloaderSlotPitchChangedEvent>().Subscribe(OnUnloaderSlotPitchChanged); 

            IsOffsetEnable = true;
            IsEnableButton = true;
            Is2ndLimitPercentageVisible = false;
            SelectMotorIndex = -1;
            SelectedMotorPosIndex = -2;

            if (motorIndexMap == null)
            {
                motorIndexMap = new Dictionary<string, int>();
            }

            _selectedMotorPos = new MotorPositionDto();
            _selectedMotorSubPos = new MotorSubFieldDto();
            _selectedMotorSpeed = new MotorSpeedDto();
            MaintenanceMessage = "Maintenance Message";

            List<MotorProfileDto> motorprofilelist = new List<MotorProfileDto>();
            motorProfilelist = _profileservice.FindAll();

            IsSaveWithRecalculatedPosition = true;
            IsMaintenanceMotorModifiable = true;

            UpdateLanguageMenu();
        }

        #region Method and Function

        private void OnOperationModeStatus(int operationMode)
        {
            handlerInMaintenanceMode = (operationMode == (int)eConstOperation.eMAINT_MODE);
        }
        /// <summary>
        /// update motor and position name at tree view
        /// </summary>
        /// <param name="module"></param>
        public void OnLoadMotorList(ModuleDto module)
        {
            MaintenanceMessage = "";
            SelectMotorIndex = -1;
            SelectedMotorPosIndex = -2;

            if (module == null || string.IsNullOrEmpty(module.ModuleName))
                return;

            string strpre = "";
            GroupHeader = languageservice.GetMaintenanceLanguageName("Motors") + "[ " + module.ModuleName + " Module ]";
            List<Motor> motors = new List<Motor>();

            if (motorIndexMap != null && motorIndexMap.Count != 0)
                motorIndexMap.Clear();
            else
                motorIndexMap = new Dictionary<string, int>();

            moduleMotorNameList = _posservice.FindSome("Module Name", module.ModuleName);
            SelectedModuleId = moduleIndexMap[module.ModuleName];
            SelectedSequenceNum = Array.IndexOf(ModdulesDotH.RunTimeClasses, module.ModuleName);

            int index = 0;
            motorNameListOrderByID = moduleMotorNameList.OrderBy(m => m.ID).ToList();

            foreach (MotorDto motor in motorNameListOrderByID)
            {
                string motorNameTrimmed = motor.MotorName.Trim();
                //hide 
                if (motorNameTrimmed.Equals("M6 Conveyor Stepper Motor", StringComparison.OrdinalIgnoreCase))
                    continue;

                if (motors.Exists(x => x.MotorName.Trim().Equals(motorNameTrimmed, StringComparison.OrdinalIgnoreCase)))
                    continue;

                Motor motor1 = new Motor() { MotorName = motorNameTrimmed };
                motorPosList = _posservice.FindSome("Motor Name", motor.MotorName, "ID");

                foreach (MotorDto pos in motorPosList)
                {
                    if (!pos.DisplayEnable)
                        continue;

                    Position position = new Position()
                    {
                        PositionName = pos.PositionName,
                        MotorName = pos.MotorName,
                        TeachEnable = pos.TeachEnable,
                        MaxOffsetValue = pos.MaxOffsetValue,
                        MinOffsetValue = pos.MinOffsetValue
                    };

                    double baseZ = 0.0;
                    double pitch = 0.0;

                    if (module.ModuleName == "Loader")
                    {
                        baseZ = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Loader Slot Pos", 0.0);
                        pitch = LoaderSlotPitch;
                    }
                    else if (module.ModuleName == "Unloader")
                    {
                        baseZ = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Unloader Slot Pos", 0.0);
                        pitch = UnloaderSlotPitch;
                    }
                    bool isLoaderZ = (module.ModuleName == "Loader" && pos.PositionName == "Loader Slot Pos");
                    bool isUnloaderZ = (module.ModuleName == "Unloader" && pos.PositionName == "Unloader Slot Pos");

                    if (isLoaderZ || isUnloaderZ)
                    {
                        string prefix = module.ModuleName;
                        int slotCount = isLoaderZ ? NoOfLoaderSlots : NoOfUnloaderSlots;

                        for (int i = 0; i < slotCount; i++)
                        {
                            string subPosName = prefix + " Slot " + (i + 1) + " Pos";
                            double subPosValue = baseZ - (i * pitch);

                            System.Diagnostics.Debug.WriteLine("SubPosition: " + subPosName + ", Value: " + subPosValue.ToString("F3"));

                            SubPosition newSub = new SubPosition()
                            {
                                SubPositionName = subPosName,
                                MotorName = pos.MotorName,
                                PositionName = pos.PositionName,
                                SubFieldPos = subPosValue
                            };

                            position.SubPositions.Add(newSub);

                            if (pos.PositionName == "Loader Slot Pos" || pos.PositionName == "Unloader Slot Pos")
                            {
                                var existingList = _subposservice.FindSome("SubFieldPosName", newSub.SubPositionName).ToList();
                                if (existingList != null && existingList.Count > 0)
                                {
                                    MotorSubFieldDto existingDto = existingList[0];
                                    guilog.UpdateFieldData(existingDto.PositionName, "SubFieldPos", existingDto.SubFieldPos, newSub.SubFieldPos);
                                    existingDto.SubFieldPos = newSub.SubFieldPos;
                                    _subposservice.UpdateItem(existingDto, "SubFieldPosName", "SubFieldPosName");
                                }
                            }
                        }
                    }

                    motor1.Positions.Add(position);
                }

                if (!motor1.Positions.Any(p => p.PositionName == MANUAL_POSITION))
                {
                    Position manualpos = new Position()
                    {
                        PositionName = MANUAL_POSITION,
                        MotorName = motor1.MotorName,
                        TeachEnable = true,
                        MaxOffsetValue = 0.0,
                        MinOffsetValue = 0.0
                    };
                    motor1.Positions.Add(manualpos);
                }

                motors.Add(motor1);

                strpre = motor1.MotorName;
                if (!motorIndexMap.ContainsKey(strpre))
                {
                    motorIndexMap.Add(strpre, index);
                    index++;
                }
            }

            this.MotorList = new ObservableCollection<Motor>(motors);
            SelectMotorName = this.MotorList.Count > 0 ? this.MotorList[0].MotorName : "";
            SelectMotorPosition = "";
        }


        private void OnLoaderSlotsChanged(int noOfLoaderSlots)
        {
            NoOfLoaderSlots = noOfLoaderSlots;
        }

        private void OnLoaderSlotPitchChanged(double pitch)
        {
            LoaderSlotPitch = pitch;

        }

        private void OnUnloaderSlotsChanged(int noOfUnloaderSlots)
        {
            NoOfUnloaderSlots = noOfUnloaderSlots;
        }

        private void OnUnloaderSlotPitchChanged(double pitch)
        {
            UnloaderSlotPitch = pitch;

        }
        /// <summary>
        /// Recalulate and save Sub Pos
        /// </summary>
        /// <param name="msg"></param>
        private void RecalculateAndSaveSubPositions(string moduleName)
        {
            double baseZ = 0.0;
            double pitch = 0.0;

            if (moduleName == "Loader")
            {
                baseZ = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Loader Slot Pos", 0.0);
                pitch = LoaderSlotPitch;
            }
            else if (moduleName == "Unloader")
            {
                baseZ = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Unloader Slot Pos", 0.0);
                pitch = UnloaderSlotPitch;
            }

            string prefix = moduleName;
            string zSlotPositionName = prefix + " Slot Pos";

            for (int i = 0; i < NoOfLoaderSlots; i++)
            {
                string subPosName = prefix + " Slot " + (i + 1).ToString() + " Pos";
                double newSubFieldPos = baseZ - (i * pitch);

                var existingList = _subposservice.FindSome("SubFieldPosName", subPosName).ToList();
                if (existingList != null && existingList.Count > 0)
                {
                    var dto = existingList[0];

                    if (dto.PositionName == zSlotPositionName)
                    {
                        guilog.UpdateFieldData(dto.PositionName, "SubFieldPos", dto.SubFieldPos, newSubFieldPos);
                        dto.SubFieldPos = newSubFieldPos;
                        _subposservice.UpdateItem(dto, "SubFieldPosName", "SubFieldPosName");
                    }
                }
            }
        }

        /// <summary>
        /// Update motor speed data
        /// </summary>
        /// <param name="pkgname"></param>
        public void UpdateMotorSpeed(bool bnormalspeed)
        {
            if (_selectedMotorSpeed == null)
            {
                return;
            }

            if (bnormalspeed)
            {
                StartSpeed = _selectedMotorSpeed.NormalStartSpeed.ToString();
                MaxSpeed = _selectedMotorSpeed.NormalMaxSpeed.ToString();
                AccelValue = _selectedMotorSpeed.NormalAccRate.ToString();
                DecelValue = _selectedMotorSpeed.NormalDecRate.ToString();
                SetLimitPercentage = _selectedMotorSpeed.NormalPercentage;
                Set2ndLimitPercentage = _selectedMotorSpeed.NormalSpeedLimitPercentage;
            }
            else
            {
                StartSpeed = _selectedMotorSpeed.SlowStartSpeed.ToString();
                MaxSpeed = _selectedMotorSpeed.SlowMaxSpeed.ToString();
                AccelValue = _selectedMotorSpeed.SlowAccRate.ToString();
                DecelValue = _selectedMotorSpeed.SlowDecRate.ToString();
                SetLimitPercentage = _selectedMotorSpeed.SlowPercentage;
                Set2ndLimitPercentage = _selectedMotorSpeed.SlowPercentage;
            }
        }

        /// <summary>
        /// select slow speed command
        /// </summary>
        public void SelectSlowSpeed()
        {
            IsNormalSpeed = false;
            UpdateMotorSpeed(IsNormalSpeed);
        }

        /// <summary>
        /// select normal speed command
        /// </summary>
        public void SelectNormalSpeed()
        {
            IsNormalSpeed = true;
            UpdateMotorSpeed(IsNormalSpeed);
        }

        public void UpdateMotorPosition()
        {
            if (IsSubPosition)
            {
                CalculatedValue = _selectedMotorSubPos.SubFieldPos;

                m_offsetValueSet.Reset();
                PositionValue = CalculatedValue;
            }
            else
            {
                if (_selectedMotorPos.PositionName == MANUAL_POSITION)
                {
                    CalculatedValue = 0;
                    m_offsetValueSet.Reset();
                    PositionValue = 0;
                }
                else
                {
                    CalculatedValue = _selectedMotorPos.CalculatedValue;
                    m_offsetValueSet.DataValue = _selectedMotorPos.OffsetValue;
                    PositionValue = CalculatedValue + m_offsetValueSet.DataValue;
                }
            }
        }

        /// <summary>
        /// Get current motor position
        /// </summary>
        public MotorPositionDto GetCurrentMotorPos()
        {
            MotorPositionDto posdata = new MotorPositionDto();
            _selectedMotorPos.CalculatedValue = CalculatedValue;
           // _selectedMotorPos.OffsetValue = m_offsetValueSet.DataValue;
            var guilog1 = new GUILogData("Saving Position Parameters", "Position Name");
            _selectedMotorPos.OffsetValue = (double)guilog1.UpdateFieldData(_selectedMotorPos.PositionName, "OffsetValue", _selectedMotorPos.OffsetValue, m_offsetValueSet.DataValue);

            posdata = _selectedMotorPos;
            return posdata;
        }

        private bool IsMotorPosChanged()
        {
            bool posChanged = (_selectedMotorPos.CalculatedValue != CalculatedValue || _selectedMotorPos.OffsetValue != m_offsetValueSet.DataValue) ? true : false;
            return posChanged;
        }

        /// <summary>
        /// update motor position and speed
        /// </summary>
        /// <param name="selectrecipe"></param>
        public void OnRecipeSelect(Tuple<string, string> selectrecipe)
        {
            if (selectrecipe == null)
            {
                return;
            }

            if (String.IsNullOrEmpty(selectrecipe.Item2))
            {
                return;
            }

            selectedPackageName = selectrecipe.Item2;
            pkgMotorPosList = _pkgposservice.FindSome("Package Name", selectedPackageName);
            pkgMotorSpeedList = _pkgspeedservice.FindSome("Package Name", selectedPackageName);
            _selectedMotorPos.PackageName = selectrecipe.Item2;
        }

        /// <summary>
        /// Upadte Motor status
        /// </summary>
        /// <param name="mprofile"></param>
        private void UpdateMotorStatus(MotorProfileDto mprofile)
        {
            mprofile.NLimitStatus = IOStatus.On;
            NLimitStatus = mprofile.NLimitStatus;
        }

        /// <summary>
        /// motor status update
        /// </summary>
        /// <param name="motorstatuslist"></param>
        public void OnMotorStatusUpdate(List<MotorStatus> motorstatuslist)
        {
            if (IsMaintenancePageStart)
            {
                IsMaintenancePageStart = false;
                backupMotorStatusList = motorstatuslist;
            }
            if (String.IsNullOrEmpty(SelectMotorName))
            {
                return;
            }
            curMotorStatusList = motorstatuslist;
            foreach (MotorStatus status in motorstatuslist)
            {
                string strtemp = status.GetMotorName();
                if (SelectMotorName == strtemp)
                {
                    NLimitStatus = Convert.ToBoolean(status.NegLimHit) ? IOStatus.On : IOStatus.Off;

                    HomeStatus = Convert.ToBoolean(status.Homed) ? IOStatus.On : IOStatus.Off;
 
                    PLimitStatus = Convert.ToBoolean(status.PosLimHit) ? IOStatus.On : IOStatus.Off;

                    ReadyStatus = Convert.ToBoolean(status.ServoReady) ? IOStatus.On : IOStatus.Off;

                    AlarmStatus = Convert.ToBoolean(status.ServoAlarm) ? IOStatus.On : IOStatus.Off;

                    InPositionStatus = Convert.ToBoolean(status.InPosition) ? IOStatus.On : IOStatus.Off;

                    MotorPosError = String.Format("Err:   {0:0.000}", status.PosErr);
                    MotorPos = String.Format("Pos:  {0:0.000}", status.MtrPos);

                    var type = typeof(MotionStatus);
                    int nStatus = status.MotionStatus; // !!! MUST convert to int before use Enum.IsDefined() !!!
                    if (Enum.IsDefined(type, nStatus))
                    {
                        MotionStatus eStatus = (MotionStatus)nStatus;
                        MotorStatus = eStatus.ToDescription();
                    }
                    else
                    {
                        MotorStatus = "Unknown";
                    }

                    return;
                }
            }
        }

        public void OnMotorDataStatusUpdate(MotionControllerdataStatus MCdata)
        {
            if (IsMaintenancePageStart)
                IsMaintenancePageStart = false;

            if (String.IsNullOrEmpty(SelectMotorName))
                return;

            if (SelectMotorIndex < 0 || SelectedSequenceNum < 0)
                return;

            HomeStatus = MCdata.GetIntMotorHomeData(nMotorAxis) == 1 ? IOStatus.On : IOStatus.Off;
            PLimitStatus = MCdata.GetIntMotorPositiveLimitData(nMotorAxis) == 1 ? IOStatus.On : IOStatus.Off;
            NLimitStatus = MCdata.GetIntMotorNegativeLimitData(nMotorAxis) == 1 ? IOStatus.On : IOStatus.Off;
            AlarmStatus = MCdata.GetIntMotorAlarmData(nMotorAxis) == 1 ? IOStatus.On : IOStatus.Off;
            ReadyStatus = MCdata.GetIntMotorEnableData(nMotorAxis) == 1 ? IOStatus.On : IOStatus.Off;
            InPositionStatus = MCdata.GetIntMotorInPositionData(nMotorAxis) == 1 ? IOStatus.On : IOStatus.Off;

            MotorPosError = String.Format("Pos Error:  {0:0.000}", MCdata.GetDoublePositionErrorData(nMotorAxis));
            MotorPos = String.Format("Pos:  {0:0.000}", MCdata.GetDoubleCurrentPositionData(nMotorAxis));
        }

        /// <summary>
        /// Motor off command
        /// </summary>
        public void OnMotorOff()
        {
            if (!handlerInMaintenanceMode)
            {
                return;
            }

            MaintenanceMessage = "";
            if (SelectMotorIndex < 0)
            {
                MessageBoxView messagebox = new MessageBoxView("Please select the Motor to off!");
                messagebox.ShowDialog();
                return;
            }

            this._machineService.MaintMotorOff(SelectedSequenceNum, SelectedModuleId, SelectMotorIndex);

            IsEnableButton = true;
        }

        /// <summary>
        /// Motor on command
        /// </summary>
        public void OnMotorOn()
        {
            if (!handlerInMaintenanceMode)
            {
                return;
            }

            MaintenanceMessage = "";
            if (SelectMotorIndex < 0)
            {
                MessageBoxView messagebox = new MessageBoxView("Please select the Motor to On!");
                messagebox.ShowDialog();
                return;
            }

            this._machineService.MaintMotorOn(SelectedSequenceNum, SelectedModuleId, SelectMotorIndex);

            EnableButtons(false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bEnable"></param>
        private void EnableButtons(bool bEnable)
        {
            IsEnableButton = bEnable;
            this.EventAggregator.GetEvent<MaintenanceMotorJobEvent>().Publish(bEnable 
                                                    ? MotionStatus.MOTION_END.ToDescription()
                                                    : MotionStatus.MOTION_MOVING.ToDescription());
        }

        /// <summary>
        /// Motor home command
        /// </summary>
        public void OnMotorHome()
        {
            if (!handlerInMaintenanceMode)
            {
                return;
            }

            MaintenanceMessage = "";
            if (SelectMotorIndex < 0)
            {
                MessageBoxView messagebox = new MessageBoxView("Please select the Motor to Move Home!");
                messagebox.ShowDialog();
                return;
            }

            this._machineService.MaintMotorHome(SelectedSequenceNum, SelectedModuleId, SelectMotorIndex);

            EnableButtons(false);
        }

        /// <summary>
        /// update data for sub position
        /// </summary>
        public void UpdateMotorDataIndexForSubPosition()
        {
            if (IsSubPosition)
            {
                if (_selectedMotorSubPos == null)
                {
                    return;
                }

                var subPosListData = _subposservice.FindSome("Position Name", _selectedMotorSubPos.PositionName);
                var pair1 = subPosListData.Select((Value, Index) => new { Value, Index }).Single(x => x.Value.SubFieldPosName == SelectMotorPosition);
                int subpositionindex = pair1.Index + 1;

                int posindex = GetMotorPosIndex(_selectedMotorSubPos.PositionName);
                SelectedMotorPosIndex = posindex + 1 + subpositionindex;
            }
        }

        /// <summary>
        /// update data for sub position
        /// </summary>
        public int GetMotorPosIndex(string posname)
        {
            int PosIndex = 0;

            var pair = motorNameListOrderByID.Select((Value, Index) => new { Value, Index }).Single(x => x.Value.PositionName == posname);
            string motornameOfPosn = pair.Value.MotorName;
            //Console.WriteLine("GetMotorPosIndex--");
            for (int i = 0; i < pair.Index; i++)
            {
                var pair1 = motorNameListOrderByID.Select((Value, Index) => new { Value, Index }).Single(x => x.Index == i);
                if (pair1.Value.MotorName != motornameOfPosn)
                    continue;
                PosIndex++;

                var subposlistData = _subposservice.FindSome("Position Name", pair1.Value.PositionName);
                int pindex = subposlistData.Count;
                PosIndex = PosIndex + pindex;
            }
            // PosIndex = PosIndex + pair.Index;
            //Console.WriteLine("GetMotorPosIndex - PosIndex = {0}", PosIndex);
            return PosIndex;
        }

        /// <summary>
        /// Motor move command
        /// </summary>
        public void OnMotorMove()
        {
            if (!handlerInMaintenanceMode)
            {
                return;
            }

            MaintenanceMessage = "";
            if (SelectMotorPosition == "")
            {
                MessageBoxView messagebox = new MessageBoxView("Please select the Motor Position to Move!");
                messagebox.ShowDialog();
                return;
            }

            UpdateMotorDataIndexForSubPosition();

            if ((SelectMotorIndex < 0))
            {
                MessageBoxView messagebox = new MessageBoxView("Please select the Motor to Move!");
                messagebox.ShowDialog();
                return;
            }

            if (SelectedMotorPosIndex < -1)
            {
                MessageBoxView messagebox = new MessageBoxView("Please select the Motor Position to Move!");
                messagebox.ShowDialog();
                return;
            }
            int iSpeed = Convert.ToInt32(IsNormalSpeed);

            this._machineService.MaintMotorMove(SelectedSequenceNum, SelectedModuleId, SelectMotorIndex,
                                                SelectedMotorPosIndex, PositionValue.ToString(), iSpeed);

            EnableButtons(false);
        }

        /// <summary>
        /// Motor stop command
        /// </summary>
        public void OnMotorStop()
        {
            if (!handlerInMaintenanceMode)
            {
                return;
            }

            MaintenanceMessage = "";
            if (SelectMotorIndex < 0)
            {
                MessageBoxView messagebox = new MessageBoxView("Please select the Motor to Stop!");
                messagebox.ShowDialog();
                return;
            }
            this._machineService.MaintMotorStop(SelectedSequenceNum, SelectedModuleId, SelectMotorIndex);

            EnableButtons(true);
        }

        public void OnTriggerOTF()
        {
            if (!handlerInMaintenanceMode)
            {
                return;
            }

            MaintenanceMessage = "";
            if (SelectMotorIndex < 0)
            {
                MessageBoxView messagebox = new MessageBoxView("Please select the Motor to Trigger On the Fly!");
                messagebox.ShowDialog();
                return;
            }

            this._machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_GANTRY_TABLE), (int)MessageEnum.TRIGGER_GANTRY_TABLE_Z_OTF_MODE);

            EnableButtons(true);
        }

        /// <summary>
        /// Motor off command
        /// </summary>
        public void OnMotorSave()
        {
            bool bSelectPosition = false;
            bool bSpeedChangeData = false;

            string msg = "";
            MaintenanceMessage = "";
            int ret = -1;
            MessageBoxView messageBox;

            if ((SelectMotorPosition == "Manual Position")
                || (SelectMotorPosition == "")
                || IsSubPosition
                || String.IsNullOrEmpty(_selectedMotorPos.PackageName))
            {
                bSelectPosition = false;
            }
            else
            {
                bSelectPosition = true;
            }

            // for speed update
            if (bSelectPosition || (!bSelectPosition && (SelectMotorName != "")))
            {
                // check motor speed percentage
                if (IsNormalSpeed)
                {
                    if (_selectedMotorSpeed.NormalPercentage != SetLimitPercentage)
                    {
                        if ((SetLimitPercentage < 0) || (SetLimitPercentage > 100))
                        {
                            messageBox = new MessageBoxView("Speed Setting Percentage must be from 0 to 100. Please key in correct percentage!");
                            messageBox.ShowDialog();
                            return;
                        }
                        msg = String.Format(" Motor Normal speed is changed. Confirm to Save Normal Motor Speed:{0}!", SetLimitPercentage);
                        bSpeedChangeData = true;
                    }

                    if (_selectedMotorSpeed.NormalSpeedLimitPercentage != Set2ndLimitPercentage)
                    {
                        if ((Set2ndLimitPercentage < 0) || (Set2ndLimitPercentage > 100))
                        {
                            messageBox = new MessageBoxView("Speed Setting Percentage must be from 0 to 100. Please key in correct percentage!");
                            messageBox.ShowDialog();
                            return;
                        }
                        msg = String.Format(" Motor Normal speed is changed. Confirm to Save Normal Motor Speed:{0}!", Set2ndLimitPercentage);
                        bSpeedChangeData = true;
                    }
                }
                else
                {
                    if (_selectedMotorSpeed.SlowPercentage != SetLimitPercentage)
                    {
                        if ((SetLimitPercentage < 0) || (SetLimitPercentage > 100))
                        {
                            messageBox = new MessageBoxView("Speed Setting Percentage must be from 0 to 100. Please key in correct percentage!");
                            messageBox.ShowDialog();
                            return;
                        }
                        msg = String.Format("Motor Slow Speed is changed. Confirm to Save Slow Motor Speed:{0}!", SetLimitPercentage);
                        bSpeedChangeData = true;
                    }
                }
                if (bSpeedChangeData)
                {
                    bSpeedChangeData = false;
                    ConfirmMessageBoxView confirmmessagebox1 = new ConfirmMessageBoxView(msg);
                    confirmmessagebox1.ShowDialog();
                    if (confirmmessagebox1.DialogResult == false)
                    {
                        return;
                    }
                }

                //save motor speed percentage. get updated speed data from database first
                pkgMotorSpeedList = _pkgspeedservice.FindSome("Package Name", selectedPackageName);
                var mtrspeedlist = pkgMotorSpeedList.ToList();
                int index = mtrspeedlist.FindIndex(x => x.MotorName == SelectMotorName);
                if (index >= 0)
                {
                    _selectedMotorSpeed = mtrspeedlist[index];
                }
                else
                {
                    messageBox = new MessageBoxView("Position Name is not selected. Please select to save the Position Name!");
                    messageBox.ShowDialog();
                    return;
                }

               // Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
                if (IsNormalSpeed)
                {
                    _selectedMotorSpeed.NormalPercentage = (double)guilog.UpdateFieldData(_selectedMotorSpeed.MotorName, "NormalPercentage", _selectedMotorSpeed.NormalPercentage, SetLimitPercentage);
                    _selectedMotorSpeed.NormalSpeedLimitPercentage = (double)guilog.UpdateFieldData(_selectedMotorSpeed.MotorName, "NormalSpeedLimitPercentage", _selectedMotorSpeed.NormalSpeedLimitPercentage, Set2ndLimitPercentage);
                }
                else
                {
                    _selectedMotorSpeed.SlowPercentage = (double)guilog.UpdateFieldData(_selectedMotorSpeed.MotorName, "SlowPercentage", _selectedMotorSpeed.SlowPercentage, SetLimitPercentage);
                }

                if (IsSaveMotorSpeedForAllPackage())
                {
                    ret = SaveMotorSpeedAllPackage(_selectedMotorSpeed);
                }
                else
                {
                    ret = this._pkgspeedservice.UpdateItem(_selectedMotorSpeed, "Motor Name", "MotorName");
                }
                if (ret == 0)
                {
                   // Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                    messageBox = new MessageBoxView("Fail to save motor speed to Package database!");
                    messageBox.ShowDialog();
                    return;
                }
            }

            // position update
            if (bSelectPosition)
            {
               // Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;

                //check & save motor position
                if (IsMotorPosChanged() && IsOffsetEnable)
                {
                    msg = String.Format("Confirm to Save Motor Position Offset of Position: {0}\nMotor: {1}", SelectMotorPosition, SelectMotorName);
                    ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(msg);
                    confirmMessageBox.ShowDialog();
                    if (confirmMessageBox.DialogResult == false)
                    {
                        return;
                    }

                    if (String.IsNullOrEmpty(_selectedMotorPos.PositionName))
                    {
                        messageBox = new MessageBoxView("Position Name is not selected. Please select to save the Position Name!");
                        messageBox.ShowDialog();
                        return;
                    }
                    Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
                    var posdata = GetCurrentMotorPos();

                    // save motor position
                    if (IsSaveForAllPackage(posdata.PositionName))
                    {
                        ret = SavePositionAllPackage(posdata);
                    }
                    else
                    {
                        ret = this._pkgposservice.UpdateItem(posdata, "Position Name", "PositionName");
                    }

                    if (ret == 0)
                    {
                        Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                        messageBox = new MessageBoxView("Fail to save motor position to Package database!");
                        messageBox.ShowDialog();
                        return;
                    }                   
                    this.Log().InfoFormat("Successful Save Motor Position for Package [{0}].", posdata.PackageName);
                }
            }
            else
            {
                bSelectPosition = false;
            }

            if (!bSelectPosition && !bSpeedChangeData)
            {
                msg = "Do you want to recalculate motor position and initialize data?";
                ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(msg);
                confirmMessageBox.ShowDialog();
                if (confirmMessageBox.DialogResult == false)
                {
                    Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                    return;
                }
                else
                {
                    RecalculateAndSaveSubPositions("Loader");
                    RecalculateAndSaveSubPositions("Unloader");
                }
            }
            //save all MotorSpeed & MotorPos
            EventAggregator.GetEvent<SaveCalculatedMotorPositionEvent>().Publish(new Tuple<string, int>(selectedPackageName, (int)ModdulesDotH.Modules.MODULE_INVALID));
            // trigger CRun::InitParameters()
            this.EventAggregator.GetEvent<InitParametersEvent>().Publish(0);

            SelectMotorPosition = curSelectPositionName;

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
        }

        /// <summary>
        /// Receive maintenance message from handler
        /// </summary>
        /// <param name="msg"></param>
        public void OnMaintenanceMessage(string msg)
        {
            MaintenanceMessage = msg;
            //
            EnableButtons(true);
        }

        /// <summary>
        /// check save for all package
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public bool IsSaveForAllPackage(string position)
        {
            var PositionList = this._posservice.FindSome("Position Name", position);

            if (PositionList.Count == 1)
            {
                return PositionList[0].SaveAllPkg;
            }
            return false;
        }

        /// <summary>
        /// Save Position All Package
        /// </summary>
        /// <param name="dvalue"></param>
        public int SavePositionAllPackage(MotorPositionDto position)
        {
            int bret = 0;

            var motorPosNamelist = _pkgposservice.FindSome("Position Name", position.PositionName);
            foreach (MotorPositionDto posdata in motorPosNamelist)
            {
                //posdata.CalculatedValue = position.CalculatedValue;
                // only need to save the offset value
                posdata.OffsetValue = position.OffsetValue;
                bret = _pkgposservice.UpdateItem(posdata, "Position Name", "PositionName");
                if (bret <= 0)
                {
                    return bret;
                }
            }
            return bret;
        }
        /// <summary>
        /// IsSaveMotorSpeedForAllPackage
        /// </summary>
        /// <returns></returns>
        public bool IsSaveMotorSpeedForAllPackage()
        {
            int iUserLevel = guiWpfIni.GetInteger("MaintenanceMotorView", "User Level To Save Motor Speed For All Package", 3,true);
            if ((int)CurrentUser.m_nAccountType >= iUserLevel)// >= (int)MITUserAccounts.User.USER_TYPE.USER_SUPERUSER)
            {
               string  msg = "Do you want to Save Motor Speed Data for All Package?";
                ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(msg);
                confirmMessageBox.ShowDialog();
                if (confirmMessageBox.DialogResult == true)
                {
                    return true;
                }
            }
            return false;
        }

        public int SaveMotorSpeedAllPackage(MotorSpeedDto motorspeed)
        {
            int bret = 0;

            var motorspeedlist = _pkgspeedservice.FindSome("Motor Name", motorspeed.MotorName);
            foreach (MotorSpeedDto mtrspeeddata in motorspeedlist)
            {
                motorspeed.PackageName = mtrspeeddata.PackageName;
                bret = this._pkgspeedservice.UpdateItem(motorspeed, "Motor Name", "MotorName");
                if (bret <= 0)
                {
                    return bret;
                }
            }
            return bret;
        }
        /// <summary>
        /// OnMouseDoubleClick
        /// </summary>
        public void OnMouseDoubleClick()
        {
            this.EventAggregator.GetEvent<MaintenanceMotorViewDoubleClickEvent>().Publish("");
        }
        private void OnLoadPage()
        {
            if (IsActive)
            {
                IsSaveWithRecalculatedPosition = true;
                MaintenanceMessage = "";
                if (curSelectPositionName != "")
                {
                    SelectMotorPosition = curSelectPositionName;
                }
            }
            //
        }

        /// <summary>
        /// The onUnloadPage
        /// </summary>
        private void onUnloadPage()
        {
        }

        /// <summary>
        /// User Log In change trigger event
        /// </summary>
        /// <param name="sublist"></param>
        public void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            CurrentUser = Datalist.Item1;
        }

        /// <summary>
        /// UpdateModuleList
        /// </summary>
        public void UpdateModuleList()
        {
            int index = 0;
            moduleIndexMap = new Dictionary<string, int>();

            foreach (ModuleDto module in modulelist)
            {
                moduleIndexMap.Add(module.ModuleName, index);
                index++;
            }
        }
        #endregion Method and Function
    }

    public class Motor
    {
        /// <summary>
        ///
        /// </summary>
        public Motor()
        {
            this.Positions = new List<Position>();
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="copyFrom"></param>
        public Motor(Motor copyFrom)
        {
            this.Positions = new List<Position>();
            this.MotorName = copyFrom.MotorName;
            this.Positions = copyFrom.Positions;
        }

        private string motorName;

        public string MotorName
        {
            get { return motorName; }
            set { motorName = value; }
        }

        private List<Position> positions;

        public List<Position> Positions
        {
            get { return positions; }
            set { positions = value; }
        }
    }

    public class Position
    {
        public Position()
        {
            this.SubPositions = new List<SubPosition>();
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="copyFrom"></param>
        public Position(Position copyFrom)
        {
            this.SubPositions = new List<SubPosition>();
            this.PositionName = copyFrom.PositionName;
            this.SubPositions = copyFrom.SubPositions;
            this.MotorName = copyFrom.MotorName;
            this.MaxOffsetValue = copyFrom.MaxOffsetValue;
            this.MinOffsetValue = copyFrom.MinOffsetValue;
            this.TeachEnable = copyFrom.TeachEnable;
        }

        private string positionName;

        public string PositionName
        {
            get { return positionName; }
            set
            {
                positionName = value;
            }
        }

        private List<SubPosition> _subpositions;

        public List<SubPosition> SubPositions
        {
            get { return _subpositions; }
            set
            {
                _subpositions = value;
            }
        }

        public string MotorName { get; set; }
        public double MaxOffsetValue { get; set; }
        public double MinOffsetValue { get; set; }
        public bool TeachEnable { get; set; }
    }

    public class SubPosition
    {
        private string subpositionName;

        public SubPosition()
        {
        }

        public SubPosition(SubPosition copyFrom)
        {
            this.PositionName = copyFrom.PositionName;
            this.MotorName = copyFrom.MotorName;
            this.SubPositionName = copyFrom.SubPositionName;
            this.SubFieldPos = copyFrom.SubFieldPos;
        }

        public string SubPositionName
        {
            get { return subpositionName; }
            set { subpositionName = value; }
        }

        public string MotorName { get; set; }
        public string PositionName { get; set; }
        public double SubFieldPos { get; set; }
    }
}