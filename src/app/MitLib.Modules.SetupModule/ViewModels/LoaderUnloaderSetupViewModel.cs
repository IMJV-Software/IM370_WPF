namespace MitLib.Modules.SetupModule.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.PackageDatas;
    using MitLib.Infrastructure.PackageHandlers;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.Data;
    using MitLib.InfrastructureModules.Events;
    using MitLib.Utility.IniFiles;
    using Properties;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Linq;
    using System.Windows.Input;
    using nsRunMode;
    using MitLib.InfrastructureModules.DataRunId;
    using MitLib.InfrastructureModules.DataConversion;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.Models;
    using MitLib.Infrastructure.Attributes;
    using MitLib.Infrastructure.Behavior;
    using System.Threading;
    using nsPnPStnConfig;
    using MitLib.Infrastructure.PnPStnConfig;

    [Export]
    public class LoaderUnloaderSetupViewModel : ViewModelBase
    {
        private readonly IMachineService machineService;
        private readonly IMachineDataService<MotorPositionDto> _pkgposservice;
        private readonly IPackageHandler packageHandler;
        private readonly IMachineDataService<MotorDto> motorservice;
        private readonly IEventAggregator eventAggregator;

        private IniFile plcIni = new IniFile(IniConstData.PLC_INI);
        EnumMapper<PARAMETERPLCEnum> plctypeMapper = new EnumMapper<PARAMETERPLCEnum>();
        EnumMapper<AlarmPLCEnum> alarmtypeMapper = new EnumMapper<AlarmPLCEnum>();
        private RunId run = new RunId();
        private PnPStnConfiguration pnpconfig = new PnPStnConfiguration();

        private bool handlerInMaintenanceMode = false;
        private double m_dJogDistance;
        private int m_iPLCParameter;

        private const double dXPulse                    = 80.0;
        private const double dZPulse                    = 40.0;

        private const string PLCSet                     = "1";
        private const string PLCReset                   = "0";

        private const string TopConveyorDwell           = "D35";
        private const string BtmConveyorDwell           = "D45";

        private const string MagazineSlot               = "D10";
        private const string MagazinePitch              = "D11";

        private const string JogPDistanceX              = "D100";
        private const string JogMDistanceX              = "D105";
        private const string XPickPos                   = "D150";
        private const string XLoadPos                   = "D152";
        private const string JogPDistanceZ              = "D200";
        private const string JogMDistanceZ              = "D205";
        private const string ZPickPos                   = "D250";
        private const string ZPlacePos                  = "D252";
        private const string Z1stSlotPos                = "D254";
        private const string CurrentXValue              = "D8340";
        private const string CurrentZValue              = "D8350";

        private const string HomeXZ                     = "M2";
        private const string AlarmClear                 = "M5";
        private const string ZBrakeRelease              = "M17";
        private const string TopMotor                   = "M37";
        private const string BottomMotor                = "M47";
        private const string Gripper                    = "M57";
        private const string Kicker                     = "M67";
        private const string PinchWheelMotor            = "M76";
        private const string PinchWheel                 = "M77";
        private const string HomeX                      = "M100";
        private const string JogX                       = "M101";
        private const string MoveXToPick                = "M103";
        private const string MoveXToLoad                = "M104";
        private const string HomeZ                      = "M200";
        private const string JogZ                       = "M201";
        private const string MoveZToPick                = "M203";
        private const string MoveZToPlace               = "M204";
        private const string MoveZTo1stSlot             = "M205";
        private const string MoveZToNextSlot            = "M206";

        private const string OverShootXPlusJam          = "M21";
        private const string OverShootXMinusJam         = "M22";
        private const string OverShootZPlusJam          = "M23";
        private const string OverShootZMinusJam         = "M24";
        private const string MagazineDetectedJam        = "M59";
        private const string MagazineNotDetectedJam     = "M56";
        private const string KickerJam                  = "M61";
        private const string MotorInterlockJam          = "M26";
        private const string SettingInterlockJam        = "M27";
        private const string DoorOpenJam                = "M11";
        private const string MagazineFullJam            = "M48";
        private const string TopConveyorTimeOutJam      = "M39";
        private const string BottomConveyorTimeOutJam   = "M49";
        private const string PinchWheelTimeOutJam       = "M111";
        private const string StripDetectMagazineJam     = "M75";
        private const string StripBlockingJam           = "M115";

        private const string PLCConnection              = "M8000";

        public ICommand CmdJogX { get; set; }
        public ICommand CmdJogZ { get; set; }
        public ICommand CmdConnect { get; set; }
        public ICommand CmdDisconnect { get; set; }
        public ICommand CmdHomeX { get; set; }
        public ICommand CmdHomeZ { get; set; }
        public ICommand CmdHomeXZ { get; set; }
        public ICommand CmdZBrakeRelease { get; set; }
        public ICommand CmdMoveXToPickPos { get; set; }
        public ICommand CmdMoveXToLoadPos { get; set; }
        public ICommand CmdMoveZToPickPos { get; set; }
        public ICommand CmdMoveZToPlacePos { get; set; }
        public ICommand CmdMoveZTo1stSlotPos { get; set; }
        public ICommand CmdMoveZToNextSlotPos { get; set; }
        public ICommand CmdAlarmClear { get; set; }
        public ICommand CmdPLCParameterGet { get; set; }
        public ICommand CmdPLCParameterSave { get; set; }
        public ICommand CmdGripper { get; set; }
        public ICommand CmdKicker { get; set; }
        public ICommand CmdTopMotor { get; set; }
        public ICommand CmdBottomMotor { get; set; }
        public ICommand CmdPinchWheelMotor { get; set; }
        public ICommand CmdPinchWheel { get; set; }

        private enum LOADTYPEEnum
        {
            LOADER = 1,
            UNLOADER,

            PLUS_X,
            MINUS_X,
            PLUS_Z,
            MINUS_Z,
        };

        private enum PARAMETERPLCEnum
        {
            [EnumMap("Top Conveyor Dwell (s)")]
            parTopConveyorDwell,

            [EnumMap("Bottom Conveyor Dwell (s)")]
            parBtmConveyorDwell,

            [EnumMap("Magazine Slot")]
            parMagazineSlot,

            [EnumMap("Magazine Pitch")]
            parMagazinePitch,

            [EnumMap("Motor-X Pick Pos")]
            parXPickPos,

            [EnumMap("Motor-X Load Pos")]
            parXLoadPos,

            [EnumMap("Motor-Z Pick Pos")]
            parZPickPos,

            [EnumMap("Motor-Z Place Pos")]
            parZPlacePos,

            [EnumMap("Motor-Z 1st Cassette Slot Pos")]
            parZ1stSlotPos,

            [EnumMap("Current Motor-X Value")]
            parCurrentXValue,

            [EnumMap("Current Motor-Z Value")]
            parCurrentZValue,
        };

        private enum AlarmPLCEnum
        {
            [EnumMap("X Axis Overshoot +")]
            AlarmOverShootXPlusJam,

            [EnumMap("X Axis Overshoot -")]
            AlarmOverShootXMinusJam,

            [EnumMap("Z Axis Overshoot +")]
            AlarmOverShootZPlusJam,

            [EnumMap("Z Axis Overshoot -")]
            AlarmOverShootZMinusJam,

            [EnumMap("Magazine Detected (Initilaize)")]
            AlarmMagazineDetectedJam,

            [EnumMap("Magaizne Not Detected (Running)")]
            AlarmMagazineNotDetectedJam,

            [EnumMap("Kicker Jammed")]
            AlarmKickerJam,

            [EnumMap("Motor Setting Interlock ")]
            AlarmMotorInterlockJam,

            [EnumMap("Initial setting interlock")]
            AlarmSettingInterlockJam,

            [EnumMap("Side Door Open")]
            AlarmSideDoorOpenJam,

            [EnumMap("Magazine Full")]
            AlarmMagazineFullJam,

            [EnumMap("Top Conveyor TimeOut")]
            AlarmTopConveyorTimeOutJam,

            [EnumMap("Bottom Conveyor TimeOut")]
            AlarmBottomConveyorTimeOutJam,

            [EnumMap("Magazine Wrong Orientation")]
            AlarmMagazineWrongOrientationJam,

            [EnumMap("Strip Blocking")]
            AlarmStripBlockingJam,

            [EnumMap("Pinch Wheel TimeOut")]
            AlarmPinchWheelTimeOutJam,

            [EnumMap("Strip Detect / Magazine Jam")]
            AlarmStripDetectMagazineJam,
        };

        public string strLoadTypeName
        {
            get { return this.GetValue(() => this.strLoadTypeName); }
            set { this.SetValue(() => this.strLoadTypeName, value); }
        }

        public int iLoadTypeNumber
        {
            get { return this.GetValue(() => this.iLoadTypeNumber); }
            set { this.SetValue(() => this.iLoadTypeNumber, value); }
        }

        public ObservableCollection<string> LoadTypeList
        {
            get { return this.GetValue(() => this.LoadTypeList); }
            set { this.SetValue(() => this.LoadTypeList, value); }
        }

        public string strLoaderType
        {
            get { return this.GetValue(() => this.strLoaderType); }
            set { this.SetValue(() => this.strLoaderType, value); }
        }

        public ObservableCollection<double> JogDistanceList
        {
            get { return this.GetValue(() => this.JogDistanceList); }
            set { this.SetValue(() => this.JogDistanceList, value); }
        }

        public string LoaderJogDistance
        {
            get { return this.GetValue(() => this.LoaderJogDistance); }
            set { this.SetValue(() => this.LoaderJogDistance, value); }
        }

        public ObservableCollection<string> PLCParameterList
        {
            get { return this.GetValue(() => this.PLCParameterList); }
            set { this.SetValue(() => this.PLCParameterList, value); }
        }

        public string PLCParameterType
        {
            get { return this.GetValue(() => this.PLCParameterType); }
            set { this.SetValue(() => this.PLCParameterType, value); }
        }

        public int iPLCParameter
        {
            get { return this.GetValue(() => this.iPLCParameter); }
            set { this.SetValue(() => this.iPLCParameter, value); }
        }

        public string strPLCParameterType
        {
            get { return this.GetValue(() => this.strPLCParameterType); }
            set { this.SetValue(() => this.strPLCParameterType, value); }
        }

        public string PLCParameterValue
        {
            get { return this.GetValue(() => this.PLCParameterValue); }
            set { this.SetValue(() => this.PLCParameterValue, value); }
        }

        public ObservableCollection<string> PLCAlarmList
        {
            get { return this.GetValue(() => this.PLCAlarmList); }
            set { this.SetValue(() => this.PLCAlarmList, value); }
        }

        public string PLCAlarmType
        {
            get { return this.GetValue(() => this.PLCAlarmType); }
            set { this.SetValue(() => this.PLCAlarmType, value); }
        }

        public int iPLCAlarm
        {
            get { return this.GetValue(() => this.iPLCAlarm); }
            set { this.SetValue(() => this.iPLCAlarm, value); }
        }

        public string LGGripper
        {
            get { return this.GetValue(() => this.LGGripper); }
            set { this.SetValue(() => this.LGGripper, value); }
        }

        public string LGKicker
        {
            get { return this.GetValue(() => this.LGKicker); }
            set { this.SetValue(() => this.LGKicker, value); }
        }

        public string LGTopMotor
        {
            get { return this.GetValue(() => this.LGTopMotor); }
            set { this.SetValue(() => this.LGTopMotor, value); }
        }

        public string LGBtmMotor
        {
            get { return this.GetValue(() => this.LGBtmMotor); }
            set { this.SetValue(() => this.LGBtmMotor, value); }
        }

        public string LGPWMotor
        {
            get { return this.GetValue(() => this.LGPWMotor); }
            set { this.SetValue(() => this.LGPWMotor, value); }
        }

        public string LGPW
        {
            get { return this.GetValue(() => this.LGPW); }
            set { this.SetValue(() => this.LGPW, value); }
        }

        public string MessageString
        {
            get { return this.GetValue(() => this.MessageString); }
            set { this.SetValue(() => this.MessageString, value); }
        }

        public bool IsBtnEnable
        {
            get { return this.GetValue(() => this.IsBtnEnable); }
            set { this.SetValue(() => this.IsBtnEnable, value); }
        }

        public bool IsPageEnabled
        {
            get { return this.GetValue(() => this.IsPageEnabled); }
            set { this.SetValue(() => this.IsPageEnabled, value); }
        }

        public bool IsConnectEnable
        {
            get { return this.GetValue(() => this.IsConnectEnable); }
            set { this.SetValue(() => this.IsConnectEnable, value); }
        }

        public bool IsDisconnectEnable
        {
            get { return this.GetValue(() => this.IsDisconnectEnable); }
            set { this.SetValue(() => this.IsDisconnectEnable, value); }
        }

        public bool IsLoaderUnloaderVisible
        {
            get { return this.GetValue(() => this.IsLoaderUnloaderVisible); }
            set { this.SetValue(() => this.IsLoaderUnloaderVisible, value); }
        }

        [ImportingConstructor]
        public LoaderUnloaderSetupViewModel(IEventAggregator _eventAggregator, IMachineService _machineService,
            IMachineDataService<MotorDto> _motorservice, IMachineDataService<MotorPositionDto> pkgmotorposservice,
            IPackageHandler _packageHandler)
        {
            this.machineService = _machineService;
            this._pkgposservice = pkgmotorposservice;
            packageHandler = _packageHandler;
            this.motorservice = _motorservice;
            this.eventAggregator = _eventAggregator;

            eventAggregator.GetEvent<MaintenanceMessageDisplayEvent>().Subscribe(this.OnMaintenanceMessage, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineOperationModeUpdateEvent>().Subscribe(OnOperationModeStatus, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachinePLCGetDeviceValueEvent>().Subscribe(OnDisplayPLCGetValue, ThreadOption.UIThread);

            this.CmdJogX = new DelegateCommand<object>(this.OnJogXCommand);
            this.CmdJogZ = new DelegateCommand<object>(this.OnJogZCommand);
            this.CmdConnect = new DelegateCommand<object>(this.OnConnectCommand);
            this.CmdDisconnect = new DelegateCommand<object>(this.OnDisconnectCommand);
            this.CmdHomeX = new DelegateCommand<object>(this.OnHomeXCommand);
            this.CmdHomeZ = new DelegateCommand<object>(this.OnHomeZCommand);
            this.CmdHomeXZ = new DelegateCommand<object>(this.OnHomeXZCommand);
            this.CmdZBrakeRelease = new DelegateCommand<object>(this.OnZBrakeReleaseCommand);
            this.CmdMoveXToPickPos = new DelegateCommand<object>(this.OnMoveXToPickPosComand);
            this.CmdMoveXToLoadPos = new DelegateCommand<object>(this.OnMoveXToLoadPosCommand);
            this.CmdMoveZToPickPos = new DelegateCommand<object>(this.OnMoveZToPickPosCommand);
            this.CmdMoveZToPlacePos = new DelegateCommand<object>(this.OnMoveZToPlacePosCommand);
            this.CmdMoveZTo1stSlotPos = new DelegateCommand<object>(this.OnMoveZTo1stSlotPosCommand);
            this.CmdMoveZToNextSlotPos = new DelegateCommand<object>(this.OnMoveZToNextSlotPosCommand);
            this.CmdAlarmClear = new DelegateCommand<object>(this.OnAlarmClearCommand);
            this.CmdPLCParameterGet = new DelegateCommand<object>(this.OnPLCParameterGetCommand);
            this.CmdPLCParameterSave = new DelegateCommand<object>(this.OnPLCParameterSaveCommand);
            this.CmdGripper = new DelegateCommand<object>(this.OnGripperCommand);
            this.CmdKicker = new DelegateCommand<object>(this.OnKickerCommand);
            this.CmdTopMotor = new DelegateCommand<object>(this.OnTopMotorCommand);
            this.CmdBottomMotor = new DelegateCommand<object>(this.OnBottomMotorCommand);
            this.CmdPinchWheelMotor = new DelegateCommand<object>(this.OnPinchWheelMotorCommand);
            this.CmdPinchWheel = new DelegateCommand<object>(this.OnPinchWheelCommand);

            UpdateLoadTypeCombo();
            UpdateJogDistanceCombo();
            UpdatePLCParameterCombo();
            UpdatePLCAlarmCombo();
           
            IsBtnEnable = true;
            IsPageEnabled = false;
            IsConnectEnable = false;
            IsDisconnectEnable = true;

            if (!pnpconfig.isEnable(nsPnPStnConfig.ePnPStn.e3D))
                IsLoaderUnloaderVisible = true;
            else
                IsLoaderUnloaderVisible = false;

            iLoadTypeNumber = 1;
            m_iPLCParameter = 0;
            strLoaderType = IniConstData.LOADER_SECTION_NAME;
            strLoadTypeName = strLoaderType + " Setup";
            PLCParameterValue = "0";
            MessageString = "";

            UpdateLanguageMenu();
        }

        public string HeaderInfo
        {
            get
            {
                return "Loader / Unloader Setup";
            }
        }

        private void OnMaintenanceMessage(string msg)
        {
            IsBtnEnable = true;
            MessageString = msg;
        }

        private void OnRunModeStatus(RunModeEnum runmode)
        {
            if ((runmode == RunModeEnum.MCINITIALIZING) || (runmode == RunModeEnum.MCRUNNING))
            {
                IsPageEnabled = false;
            }
            else
            {
                IsPageEnabled = true;
            }
        }

        private void OnOperationModeStatus(int operationMode)
        {
            handlerInMaintenanceMode = (operationMode == (int)eConstOperation.eMAINT_MODE);
        }

        private void UpdateLoadTypeCombo()
        {
            this.LoadTypeList = new ObservableCollection<string> { IniConstData.LOADER_SECTION_NAME, IniConstData.UNLOADER_SECTION_NAME };
            if (this.LoadTypeList.Count > 0)
            {
                strLoaderType = this.LoadTypeList[0];
            }
        }

        private void UpdateJogDistanceCombo()
        {
            this.JogDistanceList = new ObservableCollection<double> { -5, -1, -0.1, 0.1, 1, 5 };
            if (this.JogDistanceList.Count > 0)
            {
                LoaderJogDistance = this.JogDistanceList[0].ToString();
            }
        }

        private void UpdatePLCParameterCombo()
        {
            this.PLCParameterList = new ObservableCollection<string> { 
                                                                       plctypeMapper.StringValue(PARAMETERPLCEnum.parTopConveyorDwell), 
                                                                       plctypeMapper.StringValue(PARAMETERPLCEnum.parBtmConveyorDwell), 
                                                                       plctypeMapper.StringValue(PARAMETERPLCEnum.parMagazineSlot), 
                                                                       plctypeMapper.StringValue(PARAMETERPLCEnum.parMagazinePitch),
                                                                       plctypeMapper.StringValue(PARAMETERPLCEnum.parXPickPos),
                                                                       plctypeMapper.StringValue(PARAMETERPLCEnum.parXLoadPos),
                                                                       plctypeMapper.StringValue(PARAMETERPLCEnum.parZPickPos),
                                                                       plctypeMapper.StringValue(PARAMETERPLCEnum.parZPlacePos),
                                                                       plctypeMapper.StringValue(PARAMETERPLCEnum.parZ1stSlotPos),
                                                                       plctypeMapper.StringValue(PARAMETERPLCEnum.parCurrentXValue), 
                                                                       plctypeMapper.StringValue(PARAMETERPLCEnum.parCurrentZValue), 
                                                                     };
                                                                    
            if (this.PLCParameterList.Count > 0)
            {
                PLCParameterType = this.PLCParameterList[0];
            }
        }

        private void UpdatePLCAlarmCombo()
        {
            this.PLCAlarmList = new ObservableCollection<string> { 
                                                                       alarmtypeMapper.StringValue(AlarmPLCEnum.AlarmOverShootXPlusJam), 
                                                                       alarmtypeMapper.StringValue(AlarmPLCEnum.AlarmOverShootXMinusJam), 
                                                                       alarmtypeMapper.StringValue(AlarmPLCEnum.AlarmOverShootZPlusJam), 
                                                                       alarmtypeMapper.StringValue(AlarmPLCEnum.AlarmOverShootZMinusJam),
                                                                       alarmtypeMapper.StringValue(AlarmPLCEnum.AlarmMagazineDetectedJam),
                                                                       alarmtypeMapper.StringValue(AlarmPLCEnum.AlarmMagazineNotDetectedJam),
                                                                       alarmtypeMapper.StringValue(AlarmPLCEnum.AlarmKickerJam),
                                                                       alarmtypeMapper.StringValue(AlarmPLCEnum.AlarmMotorInterlockJam),
                                                                       alarmtypeMapper.StringValue(AlarmPLCEnum.AlarmSettingInterlockJam),
                                                                       alarmtypeMapper.StringValue(AlarmPLCEnum.AlarmSideDoorOpenJam),
                                                                       alarmtypeMapper.StringValue(AlarmPLCEnum.AlarmMagazineFullJam),
                                                                       alarmtypeMapper.StringValue(AlarmPLCEnum.AlarmTopConveyorTimeOutJam),
                                                                       alarmtypeMapper.StringValue(AlarmPLCEnum.AlarmBottomConveyorTimeOutJam),
                                                                       alarmtypeMapper.StringValue(AlarmPLCEnum.AlarmStripBlockingJam),
                                                                       alarmtypeMapper.StringValue(AlarmPLCEnum.AlarmPinchWheelTimeOutJam),
                                                                       alarmtypeMapper.StringValue(AlarmPLCEnum.AlarmStripDetectMagazineJam),
                                                                  };

            if (this.PLCAlarmList.Count > 0)
            {
                PLCAlarmType = this.PLCAlarmList[0];
            }
        }

        public void LoadType_DropDownClosed()
        {
            strLoadTypeName = strLoaderType + " Setup";

            if (strLoaderType == IniConstData.LOADER_SECTION_NAME)
                iLoadTypeNumber = (int)LOADTYPEEnum.LOADER;
            else
                iLoadTypeNumber = (int)LOADTYPEEnum.UNLOADER;
        }

        public void JogDistance_DropDownClosed()
        {
            Mouse.OverrideCursor = Cursors.Wait;

            if (!IsJogDistanceValid("X"))
            {
                Mouse.OverrideCursor = Cursors.Arrow;
                return;
            }

            if (!IsJogDistanceValid("Z"))
            {
                Mouse.OverrideCursor = Cursors.Arrow;
                return;
            }

            Mouse.OverrideCursor = Cursors.Arrow;
        }  

        private bool IsJogDistanceValid(string strAxis)
        {
            if (!double.TryParse(LoaderJogDistance, out m_dJogDistance))
            {
                MessageBoxView msgBox = new MessageBoxView("Please select a valid Jog Distance!");
                msgBox.ShowDialog();
                return false;
            }

            if (strAxis == "X")
            {
                m_dJogDistance *= dXPulse;

                SetDistance(m_dJogDistance, (int)LOADTYPEEnum.PLUS_X);
                Thread.Sleep(300);
                SetDistance(m_dJogDistance, (int)LOADTYPEEnum.MINUS_X);
                Thread.Sleep(300);
            }
            else
            {
                m_dJogDistance *= dZPulse;

                SetDistance(m_dJogDistance, (int)LOADTYPEEnum.PLUS_Z);
                Thread.Sleep(300);
                SetDistance(m_dJogDistance, (int)LOADTYPEEnum.MINUS_Z);
            }

            return true;
        }

        private void SetDistance(double dDistance, int strDirection)
        {
            int iDistance = Convert.ToInt32(dDistance);

            switch ((LOADTYPEEnum)strDirection)
            {
                case LOADTYPEEnum.PLUS_X:
                {
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, JogPDistanceX);
                    break;
                }

                case LOADTYPEEnum.MINUS_X:
                {
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, JogMDistanceX);
                    break;
                }

                case LOADTYPEEnum.PLUS_Z:
                {
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, JogPDistanceZ);
                    break;
                }

                case LOADTYPEEnum.MINUS_Z:
                {
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, JogMDistanceZ);
                    break;
                }

                default:
                    break;
            }

            plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, Convert.ToString(iDistance));

            this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, iLoadTypeNumber);
        }

        public void Parameter_DropDownClosed()
        {
            switch (iPLCParameter)
            {
                case (int)PARAMETERPLCEnum.parTopConveyorDwell:
                    {
                        strPLCParameterType = TopConveyorDwell;
                        break;
                    }

                case (int)PARAMETERPLCEnum.parBtmConveyorDwell:
                    {
                        strPLCParameterType = BtmConveyorDwell;
                        break;
                    }

                case (int)PARAMETERPLCEnum.parMagazineSlot:
                    {
                        strPLCParameterType = MagazineSlot;
                        break;
                    }

                case (int)PARAMETERPLCEnum.parMagazinePitch:
                    {
                        strPLCParameterType = MagazinePitch;
                        break;
                    }

                case (int)PARAMETERPLCEnum.parXPickPos:
                    {
                        strPLCParameterType = XPickPos;
                        break;
                    }

                case (int)PARAMETERPLCEnum.parXLoadPos:
                    {
                        strPLCParameterType = XLoadPos;
                        break;
                    }

                case (int)PARAMETERPLCEnum.parZPickPos:
                    {
                        strPLCParameterType = ZPickPos;
                        break;
                    }

                case (int)PARAMETERPLCEnum.parZPlacePos:
                    {
                        strPLCParameterType = ZPlacePos;
                        break;
                    }

                case (int)PARAMETERPLCEnum.parZ1stSlotPos:
                    {
                        strPLCParameterType = Z1stSlotPos;
                        break;
                    }

                case (int)PARAMETERPLCEnum.parCurrentXValue:
                    {
                        strPLCParameterType = CurrentXValue;
                        break;
                    }

                case (int)PARAMETERPLCEnum.parCurrentZValue:
                    {
                        strPLCParameterType = CurrentZValue;
                        break;
                    }

                default:
                    break;
            }
        }

        public void Alarm_DropDownClosed()
        {
            switch (iPLCAlarm)
            {
                case (int)AlarmPLCEnum.AlarmOverShootXPlusJam:
                    {
                        strPLCParameterType = OverShootXPlusJam;
                        break;
                    }

                case (int)AlarmPLCEnum.AlarmOverShootXMinusJam:
                    {
                        strPLCParameterType = OverShootXMinusJam;
                        break;
                    }

                case (int)AlarmPLCEnum.AlarmOverShootZPlusJam:
                    {
                        strPLCParameterType = OverShootZPlusJam;
                        break;
                    }

                case (int)AlarmPLCEnum.AlarmOverShootZMinusJam:
                    {
                        strPLCParameterType = OverShootZMinusJam;
                        break;
                    }

                case (int)AlarmPLCEnum.AlarmMagazineDetectedJam:
                    {
                        strPLCParameterType = MagazineDetectedJam;
                        break;
                    }

                case (int)AlarmPLCEnum.AlarmMagazineNotDetectedJam:
                    {
                        strPLCParameterType = MagazineNotDetectedJam;
                        break;
                    }

                case (int)AlarmPLCEnum.AlarmKickerJam:
                    {
                        strPLCParameterType = KickerJam;
                        break;
                    }

                case (int)AlarmPLCEnum.AlarmMotorInterlockJam:
                    {
                        strPLCParameterType = MotorInterlockJam;
                        break;
                    }

                case (int)AlarmPLCEnum.AlarmSettingInterlockJam:
                    {
                        strPLCParameterType = SettingInterlockJam;
                        break;
                    }

                case (int)AlarmPLCEnum.AlarmSideDoorOpenJam:
                    {
                        strPLCParameterType = DoorOpenJam;
                        break;
                    }

                case (int)AlarmPLCEnum.AlarmMagazineFullJam:
                    {
                        strPLCParameterType = MagazineFullJam;
                        break;
                    }

                case (int)AlarmPLCEnum.AlarmTopConveyorTimeOutJam:
                    {
                        strPLCParameterType = TopConveyorTimeOutJam;
                        break;
                    }

                case (int)AlarmPLCEnum.AlarmBottomConveyorTimeOutJam:
                    {
                        strPLCParameterType = BottomConveyorTimeOutJam;
                        break;
                    }

                case (int)AlarmPLCEnum.AlarmStripBlockingJam:
                    {
                        strPLCParameterType = StripBlockingJam;
                        break;
                    }

                case (int)AlarmPLCEnum.AlarmPinchWheelTimeOutJam:
                    {
                        strPLCParameterType = PinchWheelTimeOutJam;
                        break;
                    }

                case (int)AlarmPLCEnum.AlarmStripDetectMagazineJam:
                    {
                        strPLCParameterType = StripDetectMagazineJam;
                        break;
                    }

                default:
                    break;
            }
        }

        private void OnJogXCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, JogX);
            plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);
            
            this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, Convert.ToInt32(LoadType));
        }

        public void OnJogXSet()
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, JogX);
            plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);

            this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, iLoadTypeNumber);
        }

        public void OnJogXReset()
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, JogX);
            plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCReset);

            this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, iLoadTypeNumber);
        }

        private void OnJogZCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, JogZ);
            plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);

            this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, Convert.ToInt32(LoadType));
        }

        public void OnJogZSet()
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, JogZ);
            plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);

            this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, iLoadTypeNumber);
        }

        public void OnJogZReset()
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, JogZ);
            plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCReset);

            this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, iLoadTypeNumber);
        }

        private void OnConnectCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            string csMsg = String.Format("Confirm to Connect Loader Unloader ?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();

            if (confirmMessageBox.DialogResult == true)
            {
                IsConnectEnable = false;
                IsDisconnectEnable = true;

                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_CONNECTION, Convert.ToInt32(LoadType));
            }
        }

        private void OnDisconnectCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            string csMsg = String.Format("Confirm to Disconnect Loader Unloader ?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();

            if (confirmMessageBox.DialogResult == true)
            {
                IsConnectEnable = true;
                IsDisconnectEnable = false;

                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_DISCONNECTION, Convert.ToInt32(LoadType));
            }
        }

        private void OnHomeXCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            string csMsg = String.Format("Confirm to Home " + strLoaderType + " X Axis?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();
            
            if (confirmMessageBox.DialogResult == true)
            {
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, HomeX);
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);

                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, Convert.ToInt32(LoadType));
            }
        }

        private void OnHomeZCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            string csMsg = String.Format("Confirm to Home " + strLoaderType + " Z Axis?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();

            if (confirmMessageBox.DialogResult == true)
            {
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, HomeZ);
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);

                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, Convert.ToInt32(LoadType));
            }
        }

        private void OnHomeXZCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            string csMsg = String.Format("Confirm to Home " + strLoaderType + " X and Z Axis?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();

            if (confirmMessageBox.DialogResult == true)
            {
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, HomeXZ);
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);

                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, Convert.ToInt32(LoadType));
            }
        }

        private void OnZBrakeReleaseCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            string csMsg = String.Format("Confirm to Release " + strLoaderType + " Z Brake Relase?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();

            if (confirmMessageBox.DialogResult == true)
            {
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, ZBrakeRelease);
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);

                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, Convert.ToInt32(LoadType));
            }
        }

        private void OnMoveXToPickPosComand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            string csMsg = String.Format("Confirm " + strLoaderType + " Move to X Pick Pos?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();

            if (confirmMessageBox.DialogResult == true)
            {
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, MoveXToPick);
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);

                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, Convert.ToInt32(LoadType));
            }
        }

        private void OnMoveXToLoadPosCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            string csMsg = String.Format("Confirm " + strLoaderType + " Move to X Load Pos?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();

            if (confirmMessageBox.DialogResult == true)
            {
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, MoveXToLoad);
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);

                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, Convert.ToInt32(LoadType));
            }
        }

        private void OnMoveZToPickPosCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            string csMsg = String.Format("Confirm " + strLoaderType + " Move to Z Pick Pos?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();
           
            if (confirmMessageBox.DialogResult == true)
            {
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, MoveZToPick);
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);

                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, Convert.ToInt32(LoadType));
            }
        }

        private void OnMoveZToPlacePosCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            string csMsg = String.Format("Confirm " + strLoaderType + " Move to Z Place Pos?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();

            if (confirmMessageBox.DialogResult == true)
            {
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, MoveZToPlace);
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);

                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, Convert.ToInt32(LoadType));
            }
        }

        private void OnMoveZTo1stSlotPosCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            string csMsg = String.Format("Confirm " + strLoaderType + " Move to Z 1st Cassette Slot Pos?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();

            if (confirmMessageBox.DialogResult == true)
            {
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, MoveZTo1stSlot);
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);

                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, Convert.ToInt32(LoadType));
            }
        }

        private void OnMoveZToNextSlotPosCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            string csMsg = String.Format("Confirm " + strLoaderType + " Move to Z Next Cassette Slot Pos?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();

            if (confirmMessageBox.DialogResult == true)
            {
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, MoveZToNextSlot);
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);

                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, Convert.ToInt32(LoadType));
            }
        }

        private void OnAlarmClearCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            string csMsg = String.Format("Confirm Alarm Clear at " + strLoaderType + " ?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();

            if (confirmMessageBox.DialogResult == true)
            {
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, AlarmClear);
                plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);

                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, Convert.ToInt32(LoadType));
            }
        }

        private void OnPLCParameterGetCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, strPLCParameterType);

            this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_GET_DEVICE, Convert.ToInt32(LoadType));
        }

        private void OnPLCParameterSaveCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            if (!int.TryParse(PLCParameterValue, out m_iPLCParameter))
            {
                MessageBoxView msgBox = new MessageBoxView("Please select a valid Parameter value!");
                msgBox.ShowDialog();
                return;
            }

            MessageString = "";

            plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, strPLCParameterType);
            plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, Convert.ToString(m_iPLCParameter));

            this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, Convert.ToInt32(LoadType)); 
        }

        private void OnDisplayPLCGetValue(int plc)
        {
                PLCParameterValue = plcIni.GetString(strLoaderType, IniConstData.PLC_VALUE_SET, "0");
        }

        public void UpdateLanguageMenu()
        {
            LGGripper       = "Gripper On";
            LGKicker        = "Kicker On";
            LGTopMotor      = "Top Motor On";
            LGBtmMotor      = "Bottom Motor On";
            LGPWMotor       = "Pinch Wheel Motor On";
            LGPW            = "Pinch Wheel On";
        }

        private void OnGripperCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            string csMsg = String.Format("Confirm " + LGGripper + " ?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();

            if (confirmMessageBox.DialogResult == true)
            {
                if (LGGripper.Contains("On"))
                {
                    LGGripper = "Gripper Off";
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, Gripper);
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);
                }
                else
                {
                    LGGripper = "Gripper On";
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, Gripper);
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCReset);
                
                }
                
                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, Convert.ToInt32(LoadType));
            }
        }

        private void OnKickerCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            string csMsg = String.Format("Confirm " + LGKicker + " ?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();

            if (confirmMessageBox.DialogResult == true)
            {
                if (LGKicker.Contains("On"))
                {
                    LGKicker = "Kicker Off";
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, Kicker);
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);
                }
                else
                {
                    LGKicker = "Kicker On";
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, Kicker);
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCReset);

                }

                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, Convert.ToInt32(LoadType));
            }
        }

        private void OnTopMotorCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            string csMsg = String.Format("Confirm " + LGTopMotor + " ?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();

            if (confirmMessageBox.DialogResult == true)
            {
                if (LGTopMotor.Contains("On"))
                {
                    LGTopMotor = "Top Motor Off";
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, TopMotor);
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);
                }
                else
                {
                    LGTopMotor = "Top Motor On";
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, TopMotor);
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCReset);

                }

                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, Convert.ToInt32(LoadType));
            }
        }

        private void OnBottomMotorCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            string csMsg = String.Format("Confirm " + LGBtmMotor + " ?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();

            if (confirmMessageBox.DialogResult == true)
            {
                if (LGBtmMotor.Contains("On"))
                {
                    LGBtmMotor = "Bottom Motor Off";
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, BottomMotor);
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);
                }
                else
                {
                    LGBtmMotor = "Bottom Motor On";
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, BottomMotor);
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCReset);

                }

                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, Convert.ToInt32(LoadType));
            }
        }

        private void OnPinchWheelMotorCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            string csMsg = String.Format("Confirm " + LGPWMotor + " ?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();

            if (confirmMessageBox.DialogResult == true)
            {
                if (LGPWMotor.Contains("On"))
                {
                    LGPWMotor = "Pinch Wheel Motor Off";
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, PinchWheelMotor);
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);
                }
                else
                {
                    LGPWMotor = "Pinch Wheel Motor On";
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, PinchWheelMotor);
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCReset);

                }

                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, Convert.ToInt32(LoadType));
            }
        }

        private void OnPinchWheelCommand(object LoadType)
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            string csMsg = String.Format("Confirm " + LGPW + " ?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();

            if (confirmMessageBox.DialogResult == true)
            {
                if (LGPW.Contains("On"))
                {
                    LGPW = "Pinch Wheel Off";
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, PinchWheel);
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCSet);
                }
                else
                {
                    LGPW = "Pinch Wheel On";
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_COMMAND_CODE, PinchWheel);
                    plcIni.IniWriteValue(strLoaderType, IniConstData.PLC_VALUE_SET, PLCReset);

                }

                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, Convert.ToInt32(LoadType));
            }
        }
    }
}
