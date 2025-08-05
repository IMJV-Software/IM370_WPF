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
    using System.Threading;
    using MitLib.Infrastructure.SharedMem.Data;

   
    [Export]
    public class WaferTableSetupViewModel : ViewModelBase
    {
        private readonly IMachineService machineService;
        private readonly IMachineDataService<MotorPositionDto> _pkgposservice;
        private readonly IPackageHandler packageHandler;
        private readonly IMachineDataService<MotorDto> motorservice;
        private readonly IEventAggregator eventAggregator;


        private bool handlerInMaintenanceMode = false;
        private double m_dJogDistance;
        private bool m_bMachineStartListen = false;
        private bool m_bMachineListening = false;
        bool showCancelButton;

        private RunModeEnum mRunMode = RunModeEnum.MCIDLE;
        private RunId run = new RunId();
        private int waferrunid = (int)RunClasses.RUN_CLASS_GANTRY_TABLE;
        private IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);
        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
        private GUILogData guilog = new GUILogData("Saving Motor Position Parameters", "Position Name");

        private readonly string[] arrVisTableCentrePos = new string[]
        {
            "Gantry Table Center Y Pos",
            "Gantry Table Center X Pos",
            "Gantry Table Inspect Z Pos"
        };

        private readonly string[] arrMotorName = new string[]
        {
            "Gantry Table Y-Axis Servo Motor",
            "Gantry Table X-Axis Servo Motor",
            "Gantry Table Z-Axis Servo Motor"
        };

        public IList<MotorPositionDto> selectedPkgPosList { get; private set; }
        public ICommand CmdXPlus { get; set; }
        public ICommand CmdXMinus { get; set; }
        public ICommand CmdYPlus { get; set; }
        public ICommand CmdYMinus { get; set; }
        public ICommand CmdZPlus { get; set; }
        public ICommand CmdZMinus { get; set; }
        public ICommand CmdHomeX { get; set; }
        public ICommand CmdHomeY { get; set; }
        public ICommand CmdHomeZ { get; set; }
        public ICommand CmdHomeXYZ { get; set; }
        public ICommand CmdTableCenterPos { get; set; }
        public ICommand CmdInspectZPos { get; set; }
        public ICommand CmdStopAllAxis { get; set; }
        public ICommand CmdInputVisionBarcode { get; set; }
        public ICommand CmdInputVisionBarcode2 { get; set; }
        public ICommand CmdTriggerBarcode { get; set; }
        public ICommand CmdOffTriggerBarcode { get; set; }
        public ICommand CmdInputVisionLive { get; set; }
        public ICommand CmdInputVisionUnLive { get; set; }
        public ICommand CmdInputVisionRequestEncoder { get; set; }
        public ICommand CmdInputVisionFiducial1 { get; set; }
        public ICommand CmdInputVisionFiducial2 { get; set; }
        public ICommand CmdInputVisionTopLeft { get; set; }
        public ICommand CmdInputVisionBottomRight { get; set; }
        public ICommand CmdListening { get; set; }
        public ICommand CmdStopListening { get; set; }
        public ICommand CmdLoadSequence { get; set; }
        public ICommand CmdUnloadSequence { get; set; }
        public ICommand CmdClearAlarm { get; set; }
        public ICommand CmdConveyorOn { get; set; }
        public ICommand CmdConveyorOff { get; set; }
        
        public double XPos
        {
            get { return this.GetValue(() => this.XPos); }
            set { this.SetValue(() => this.XPos, value); }
        }

        public double YPos
        {
            get { return this.GetValue(() => this.YPos); }
            set { this.SetValue(() => this.YPos, value); }
        }

        public double ZPos
        {
            get { return this.GetValue(() => this.ZPos); }
            set { this.SetValue(() => this.ZPos, value); }
        }

        public ObservableCollection<double> JogDistanceList
        {
            get { return this.GetValue(() => this.JogDistanceList); }
            set { this.SetValue(() => this.JogDistanceList, value); }
        }

        public string JogDistance
        {
            get { return this.GetValue(() => this.JogDistance); }
            set { this.SetValue(() => this.JogDistance, value); }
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

        public bool IsMachineStartListenBtnEnable
        {
            get { return this.GetValue(() => this.IsMachineStartListenBtnEnable); }
            set { this.SetValue(() => this.IsMachineStartListenBtnEnable, value); }
        }

        public bool IsMachineStopListenBtnEnable
        {
            get { return this.GetValue(() => this.IsMachineStopListenBtnEnable); }
            set { this.SetValue(() => this.IsMachineStopListenBtnEnable, value); }
        }

        public bool IsPageEnabled
        {
            get { return this.GetValue(() => this.IsPageEnabled); }
            set { this.SetValue(() => this.IsPageEnabled, value); }
        }

        public double VisionCenterXPos
        {
            get { return this.GetValue(() => this.VisionCenterXPos); }
            set { this.SetValue(() => this.VisionCenterXPos, value); }
        }

        public double VisionCenterYPos
        {
            get { return this.GetValue(() => this.VisionCenterYPos); }
            set { this.SetValue(() => this.VisionCenterYPos, value); }
        }

        public double VisionCenterZPos
        {
            get { return this.GetValue(() => this.VisionCenterZPos); }
            set { this.SetValue(() => this.VisionCenterZPos, value); }
        }

        public bool Is3DJigInstalled
        {
            get { return this.GetValue(() => this.Is3DJigInstalled); }
            set 
            {
                this.SetValue(() => this.Is3DJigInstalled, value);
                Is3DJigInstalling(value);
            }
        }

        public bool IsJogWithSnapEncoder
        {
            get { return this.GetValue(() => this.IsJogWithSnapEncoder); }
            set { this.SetValue(() => this.IsJogWithSnapEncoder, value); }
        }

        public string LGLoad
        {
            get { return GetValue(() => LGLoad); }
            set { SetValue(() => LGLoad, value); }
        }

        public string LGUnload
        {
            get { return GetValue(() => LGUnload); }
            set { SetValue(() => LGUnload, value); }
        }

        enum eAXIS
        {
            Y,
            X,
            Z,
            MAX_AXES,
        };

        [ImportingConstructor]
        public WaferTableSetupViewModel(IEventAggregator _eventAggregator, IMachineService _machineService,
            IMachineDataService<MotorDto> _motorservice, IMachineDataService<MotorPositionDto> pkgmotorposservice,
            IPackageHandler _packageHandler)
        {
            this.machineService = _machineService;
            this._pkgposservice = pkgmotorposservice;
            packageHandler = _packageHandler;
            this.motorservice = _motorservice;
            this.eventAggregator = _eventAggregator;

            eventAggregator.GetEvent<MaintenanceMessageDisplayEvent>().Subscribe(this.OnMaintenanceMessage, ThreadOption.UIThread);
            eventAggregator.GetEvent<MMFMotorStatusEvent>().Subscribe(this.OnMotorStatusUpdate, ThreadOption.UIThread);
            eventAggregator.GetEvent<MMFMotionControllerdataStatusEvent>().Subscribe(this.OnMotorDataStatusUpdate, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineOperationModeUpdateEvent>().Subscribe(OnOperationModeStatus, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineControlMessageReceivedEvent>().Subscribe(this.OnMachineControlMessageReceived, ThreadOption.UIThread);
            eventAggregator.GetEvent<SetupLoadedPackageDisplayEvent>().Subscribe(OnUpdatePackage, ThreadOption.UIThread);
            eventAggregator.GetEvent<SetupRequestEncoderEvent>().Subscribe(OnInputVisionRequestEncoderCommand, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeUpdated, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineSetupLoaderUnloaderEvent>().Subscribe(OnLoadUnloadSequence, ThreadOption.UIThread);

            this.CmdXPlus = new DelegateCommand(this.OnXPlusCommand);
            this.CmdXMinus = new DelegateCommand(this.OnXMinusCommand);
            this.CmdYPlus = new DelegateCommand(this.OnYPlusCommand);
            this.CmdYMinus = new DelegateCommand(this.OnYMinusCommand);
            this.CmdZPlus = new DelegateCommand(this.OnZPlusCommand);
            this.CmdZMinus = new DelegateCommand(this.OnZMinusCommand);
            this.CmdHomeX = new DelegateCommand(this.OnHomeXCommand);
            this.CmdHomeY = new DelegateCommand(this.OnHomeYCommand);
            this.CmdHomeZ = new DelegateCommand(this.OnHomeZCommand);
            this.CmdHomeXYZ = new DelegateCommand(this.OnHomeXYZComand);
            this.CmdTableCenterPos = new DelegateCommand(this.OnTableCenterPosCommand);
            this.CmdInspectZPos = new DelegateCommand(this.OnInspectZPosCommand);
            this.CmdStopAllAxis = new DelegateCommand(this.OnStopAllAxisCommand);
            this.CmdInputVisionBarcode = new DelegateCommand(this.OnInputVisionBarcode);
            this.CmdInputVisionBarcode2 = new DelegateCommand(this.OnInputVisionBarcode2);
            this.CmdTriggerBarcode = new DelegateCommand(this.OnTriggerBarcode);
            this.CmdOffTriggerBarcode = new DelegateCommand(this.OffTriggerBarcode);
            this.CmdInputVisionLive = new DelegateCommand(this.OnInputVisionLiveCommand);
            this.CmdInputVisionUnLive = new DelegateCommand(this.OnInputVisionUnLiveCommand);
            this.CmdInputVisionRequestEncoder = new DelegateCommand<object>(this.OnInputVisionRequestEncoderCommand);
            this.CmdInputVisionFiducial1 = new DelegateCommand(this.OnInputVisionFiducial1);
            this.CmdInputVisionFiducial2 = new DelegateCommand(this.OnInputVisionFiducial2);
            this.CmdInputVisionTopLeft = new DelegateCommand(this.OnInputVisionTopLeft);
            this.CmdInputVisionBottomRight = new DelegateCommand(this.OnInputVisionBottomRight);
            this.CmdListening = new DelegateCommand(this.OnStartListeningCommand);
            this.CmdStopListening = new DelegateCommand(this.OnStopListeningCommand);
            this.CmdLoadSequence = new DelegateCommand(this.OnLoadSequenceCommand);
            this.CmdUnloadSequence = new DelegateCommand(this.OnUnloadSequenceCommand);
            this.CmdClearAlarm = new DelegateCommand(this.OnClearAlarmCommand);
            this.CmdConveyorOn = new DelegateCommand(this.OnConveyorOnCommand);
            this.CmdConveyorOff = new DelegateCommand(this.OnConveyorOffCommand);

            UpdateJogDistanceCombo();

            IsBtnEnable = true;
            IsMachineStartListenBtnEnable = false;
            IsMachineStopListenBtnEnable = false;
            IsPageEnabled = false;
            m_bMachineStartListen = false;
            m_bMachineListening = false;

            MessageString = "";
            LGLoad = "Start Load Sequence";
            LGUnload = "Start Unload Sequence";

            Is3DJigInstalled = configIni.GetBool(IniConstData.CONVEYOR_AWA_SECTION_NAME, "Is 3D Jig Installed", "No");

            VisionCenterXPos = 0.0;
            VisionCenterYPos = 0.0;
            VisionCenterZPos = 0.0;
        }

        public string HeaderInfo
        {
            get
            {
                return "Gantry Table and Vision Setup";
            }
        }

        private void OnMaintenanceMessage(string msg)
        {
            MessageString = msg;

            if(!m_bMachineListening)
                IsBtnEnable = true;

            if (m_bMachineStartListen && MessageString == "")
            {
                m_bMachineStartListen           = false;
                IsMachineStartListenBtnEnable   = true;
                IsMachineStopListenBtnEnable    = false;
            }
        }

        private void OnMotorStatusUpdate(List<MotorStatus> motorStatusList)
        {
            foreach (MotorStatus status in motorStatusList)
            {
                string strTemp = status.GetMotorName();

                int nIndex = -1;
                int ni = 0;
                foreach (string motorName in arrMotorName)
                {
                    if (strTemp.Contains(motorName))
                    {
                        // found motor
                        nIndex = ni;
                        break;
                    }
      
                    ni++;
                }

                if (nIndex >= 0)
                {
                    SetMtrPos((eAXIS)nIndex, status.MtrPos);
                }
            }
        }

        private void OnMotorDataStatusUpdate(MotionControllerdataStatus MCdata)
        {
            if (!handlerInMaintenanceMode)
                return;

            for (int i = 0; i < Convert.ToInt16(eAXIS.MAX_AXES); i++)
            {
                SetMtrPos((eAXIS)i, MCdata.GetDoubleCurrentPositionData(i));
            }
        }

        private void SetMtrPos(eAXIS eAxisNumber, double value)
        {
            switch (eAxisNumber)
            {
                case eAXIS.X:
                    this.XPos = value;
                    return;

                case eAXIS.Y:
                    this.YPos = value;
                    return;

                case eAXIS.Z:
                    this.ZPos = value;
                    return;
            }

            return;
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

        private void OnMachineControlMessageReceived(int wp)
        {
            if (wp == (int)MessageConstantData.CONTROL_MSG_ENUM.CTRL_ALL_RUNS_RDY)
            {
                run.Init();
            }
        }

        private void OnUpdatePackage(object updatePackageObj)
        {
            var updatedPackage = updatePackageObj as PackageData;

            DisplayPackageData(updatedPackage.PackageInfo);
        }

        private void DisplayPackageData(PackageInfo selectedPkg)
        {
            // update position
            selectedPkgPosList = _pkgposservice.FindSome("Package Name", selectedPkg.PackageName);
            if (selectedPkgPosList != null)
            {
                foreach (MotorPositionDto pos in selectedPkgPosList)
                {
                    // Vision Centre
                    int index = Array.IndexOf(arrVisTableCentrePos, pos.PositionName);
                    if (index >= 0)
                    {
                        if (index == (int)eAXIS.X)
                        {
                            VisionCenterXPos = pos.ActualValue + pos.OffsetValue;
                        }
                        else if (index == (int)eAXIS.Y)
                        {
                            VisionCenterYPos = pos.ActualValue + pos.OffsetValue;
                        }
                        else if (index == (int)eAXIS.Z)
                        {
                            VisionCenterZPos = pos.ActualValue + pos.OffsetValue;
                        }
                 
                        continue;
                    }
                }
            }
        }

        private bool IsJogDistanceValid()
        {
            if (!double.TryParse(JogDistance, out m_dJogDistance))
            {
                MessageBoxView msgBox = new MessageBoxView("Please enter valid Jog Distance!");
                msgBox.ShowDialog();
                return false;
            }
            return true;
        }

        private void SendMessageToHandlerForJog(int iModule, int iReplymessage, double MoveDistance)
        {
            string csMsg = String.Format("{0}:{1},{2},{3}", StringMessageConstData.MC_MESSAGE_SETUPMODULE, iModule, iReplymessage, MoveDistance);
            this.machineService.SendString(csMsg);
        }

        private void OnXPlusCommand()
        {
            if (!IsJogDistanceValid())
                return;

            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";
            IsMachineStartListenBtnEnable = false;

            if (IsJogWithSnapEncoder)
                SendMessageToHandlerForJog(waferrunid, (int)MessageEnum.SNAP_JOG_X_PLUS, m_dJogDistance);
            else
                SendMessageToHandlerForJog(waferrunid, (int)MessageEnum.JOG_X_PLUS, m_dJogDistance);
        }

        private void OnXMinusCommand()
        {
            if (!IsJogDistanceValid())
                return;

            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";
            IsMachineStartListenBtnEnable = false;
            double reldistance = m_dJogDistance * -1;

            if (IsJogWithSnapEncoder)
                SendMessageToHandlerForJog(waferrunid, (int)MessageEnum.SNAP_JOG_X_MINUS, reldistance);
            else
                SendMessageToHandlerForJog(waferrunid, (int)MessageEnum.JOG_X_MINUS, reldistance);
        }

        private void OnYPlusCommand()
        {
            if (!IsJogDistanceValid())
                return;

            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";
            IsMachineStartListenBtnEnable = false;

            if (IsJogWithSnapEncoder)
                SendMessageToHandlerForJog(waferrunid, (int)MessageEnum.SNAP_JOG_Y_PLUS, m_dJogDistance);
            else
                SendMessageToHandlerForJog(waferrunid, (int)MessageEnum.JOG_Y_PLUS, m_dJogDistance);
        }

        private void OnYMinusCommand()
        {
            if (!IsJogDistanceValid())
                return;

            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";
            IsMachineStartListenBtnEnable = false;
            double reldistance = m_dJogDistance * -1;

            if (IsJogWithSnapEncoder)
                SendMessageToHandlerForJog(waferrunid, (int)MessageEnum.SNAP_JOG_Y_MINUS, reldistance);
            else
                SendMessageToHandlerForJog(waferrunid, (int)MessageEnum.JOG_Y_MINUS, reldistance);
        }

        private void OnZPlusCommand()
        {
            if (!IsJogDistanceValid())
                return;

            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";
            IsMachineStartListenBtnEnable = false;

            if (IsJogWithSnapEncoder)
                SendMessageToHandlerForJog(waferrunid, (int)MessageEnum.SNAP_JOG_Z_PLUS, m_dJogDistance);
            else
                SendMessageToHandlerForJog(waferrunid, (int)MessageEnum.JOG_Z_PLUS, m_dJogDistance);
        }

        private void OnZMinusCommand()
        {
            if (!IsJogDistanceValid())
                return;

            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";
            IsMachineStartListenBtnEnable = false;
            double reldistance = m_dJogDistance * -1;

            if (IsJogWithSnapEncoder)
                SendMessageToHandlerForJog(waferrunid, (int)MessageEnum.SNAP_JOG_Z_MINUS, reldistance);
            else
                SendMessageToHandlerForJog(waferrunid, (int)MessageEnum.JOG_Z_MINUS, reldistance);
        }

        private void OnHomeXCommand()
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";
            string csMsg = String.Format("Confirm to Home Gantry Table X Axis?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();
            if (confirmMessageBox.DialogResult == true)
            {
                this.machineService.SendMessageToHandler(waferrunid, (int)MessageEnum.MAINT_HOME_X);
                IsBtnEnable = false;
                IsMachineStartListenBtnEnable = false;
            }
        }

        private void OnHomeYCommand()
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";
            string csMsg = String.Format("Confirm to Home Gantry Table Y Axis?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();
            if (confirmMessageBox.DialogResult == true)
            {
                this.machineService.SendMessageToHandler(waferrunid, (int)MessageEnum.MAINT_HOME_Y);
                IsBtnEnable = false;
                IsMachineStartListenBtnEnable = false;
            }
        }

        private void OnHomeZCommand()
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";
            string csMsg = String.Format("Confirm to Home Gantry Table Z Axis?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();
            if (confirmMessageBox.DialogResult == true)
            {
                this.machineService.SendMessageToHandler(waferrunid, (int)MessageEnum.MAINT_HOME_Z);
                IsBtnEnable = false;
                IsMachineStartListenBtnEnable = false;
            }
        }

        private void OnHomeXYZComand()
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";
            string csMsg = String.Format("Confirm to Home Gantry Table X, Y, Z Axis?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();
            if (confirmMessageBox.DialogResult == true)
            {
                this.machineService.SendMessageToHandler(waferrunid, (int)MessageEnum.MAINT_HOME_XYZ);
                IsBtnEnable = false;
                IsMachineStartListenBtnEnable = false;
            }
        }

        private void OnTableCenterPosCommand()
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";
            string csMsg = String.Format("Confirm to move Gantry Table to Center Position?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();
            if (confirmMessageBox.DialogResult == true)
            {
                this.machineService.SendMessageToHandler(waferrunid, (int)MessageEnum.MAINT_MV_VIS_CENTER);
                IsBtnEnable = false;
                m_bMachineStartListen = true;
            }
        }

        private void OnInspectZPosCommand()
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";
            string csMsg = String.Format("Confirm to move Gantry Table Z to Inspect Position?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();
            if (confirmMessageBox.DialogResult == true)
            {
                this.machineService.SendMessageToHandler(waferrunid, (int)MessageEnum.MAINT_MV_Z_TO_INSPECT_POS);
                IsBtnEnable = false;
            }
        }

        private void OnStopAllAxisCommand()
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";

            if (!m_bMachineListening)
                IsBtnEnable = true;

            this.machineService.SendMessageToHandler(waferrunid, (int)MessageEnum.MAINT_STOP_ALL_AXIS);
        }

        private double GetMtrPos(eAXIS eAxisNumber)
        {
            switch (eAxisNumber)
            {
                case eAXIS.X:
                    return this.XPos;

                case eAXIS.Y:
                    return this.YPos;

                case eAXIS.Z:
                    return this.ZPos;

            }

            return 0.0;
        }

        private void UpdateJogDistanceCombo()
        {
            this.JogDistanceList = new ObservableCollection<double> { 0.001, 0.01, 0.1, 1, 10, 100 };
            if (this.JogDistanceList.Count > 0)
            {
                JogDistance = this.JogDistanceList[0].ToString();
            }
        }

        private void OnInputVisionBarcode()
        {
            if (!handlerInMaintenanceMode)
                return;

            this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_XYTHETA_VISION, (int)MessageEnum.XYTHETA_TEACH_BARCODE);
        }

        private void OnInputVisionBarcode2()
        {
            if (!handlerInMaintenanceMode)
                return;

            this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_XYTHETA_VISION, (int)MessageEnum.XYTHETA_TEACH_BARCODE_2);
        }

        private void OnTriggerBarcode()
        {
            if (!handlerInMaintenanceMode)
                return;

            this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_XYTHETA_VISION, (int)MessageEnum.XYTHETA_TRIGGER_BARCODE);
        }

        private void OffTriggerBarcode()
        {
            if (!handlerInMaintenanceMode)
                return;

            this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_XYTHETA_VISION, (int)MessageEnum.XYTHETA_TRIGGER_OFF_BARCODE);
        }

        private void OnInputVisionLiveCommand()
        {
            if (!handlerInMaintenanceMode)
                return;

            this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_XYTHETA_VISION, (int)MessageEnum.XYTHETA_LIVE);
        }

        private void OnInputVisionUnLiveCommand()
        {
            if (!handlerInMaintenanceMode)
                return;

            this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_XYTHETA_VISION, (int)MessageEnum.XYTHETA_UNLIVE);
        }

        private void OnInputVisionRequestEncoderCommand(object Auto)
        {
            if (!handlerInMaintenanceMode)
                return;

            this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_XYTHETA_VISION, (int)MessageEnum.XYTHETA_REQUEST_ENCODER);
        }

        private void OnInputVisionFiducial1()
        {
            if (!handlerInMaintenanceMode)
                return;

            this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_XYTHETA_VISION, (int)MessageEnum.XYTHETA_TEACH_FIDUCIAL_1);
        }

        private void OnInputVisionFiducial2()
        {
            if (!handlerInMaintenanceMode)
                return;

            this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_XYTHETA_VISION, (int)MessageEnum.XYTHETA_TEACH_FIDUCIAL_2);
        }

        private void OnInputVisionTopLeft()
        {
            if (!handlerInMaintenanceMode)
                return;

            this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_XYTHETA_VISION, (int)MessageEnum.XYTHETA_TEACH_TOP_LEFT);
        }

        private void OnInputVisionBottomRight()
        {
            if (!handlerInMaintenanceMode)
                return;

            this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_XYTHETA_VISION, (int)MessageEnum.XYTHETA_TEACH_BOTTOM_RIGHT);
        }

        private void OnStartListeningCommand()
        {
            MessageString = "";
            string csMsg = "";

            if (!handlerInMaintenanceMode)
                return;

            if (mRunMode == RunModeEnum.MCIDLE || mRunMode == RunModeEnum.MCINITERROR || mRunMode == RunModeEnum.MCSTOPINI)
            {
                MessageBoxView messageBoxView = new MessageBoxView("Machine not yet Initialized!");
                messageBoxView.ShowDialog();
                return;
            }

            csMsg = String.Format("Confirm to Manually Start Listening Vision Command?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();
            if (confirmMessageBox.DialogResult == true)
            {
                IsBtnEnable                     = false;
                IsMachineStartListenBtnEnable   = false;
                m_bMachineListening             = true;
                IsMachineStopListenBtnEnable    = true;

                // switch to TaskOperation() after Control is ready
                this.machineService.SendString(StringMessageConstData.MC_TASKMODE);
                OperatorProcessEvent(true);
                // allow control to enter taskOperationMode
                Thread.Sleep(1000);

                SendMessageToHandlerForProcess((int)OPERATOR_PROCESS.VISION_SETUP, (int)OPERATOR_PROCESS_STATE.MACHINE_LISTENING_VISION_COMMAND);
            }
        }

        private void OnRunModeUpdated(RunModeEnum runmode)
        {
            mRunMode = runmode;
        }

        private bool SendMessageToHandlerForProcess(int process, int processstate)
        {
            int OperatorProcess = process;

            this.eventAggregator.GetEvent<SetupToTaskOperationEvent>().Publish(true);

            SendMsgToHandlerMessage(RunClasses.RUN_CLASS_GANTRY_TABLE, (int)MessageEnum.OPERATOR_PROCESS_BEGIN, process, processstate);
            SendMsgToHandlerMessage(RunClasses.RUN_CLASS_XYTHETA_VISION, (int)MessageEnum.OPERATOR_PROCESS_BEGIN, process, processstate);
         
            Thread.Sleep(1000);

            return true;
        }

        private void SendMsgToHandlerMessage(RunClasses runclass, int msgid, int operatorprocess, int processstate)
        {
            string csMsg = String.Format("{0}:{1},{2},{3},{4}", StringMessageConstData.MC_MESSAGE_OPERATOR_PROCESS, run.Id(runclass), msgid, operatorprocess, processstate);
            this.machineService.SendString(csMsg);
        }

        private void OperatorProcessEvent(bool bStart)
        {
            this.eventAggregator.GetEvent<OperatorProcessEvent>().Publish(bStart);
        }

        private void OnStopListeningCommand()
        {
            ResetOperatorProcessState();
            this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_GANTRY_TABLE), (int)MessageEnum.OPERATOR_PROCESS_END);
            this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_XYTHETA_VISION), (int)MessageEnum.OPERATOR_PROCESS_END);

            IsBtnEnable                         = true;
            IsMachineStopListenBtnEnable        = false;
            m_bMachineListening                 = false;
            OperatorProcessEvent(false);

            MessageBoxView messageBoxView = new MessageBoxView("Process is Being Terminated Before Completion.\nMachine will be Stop!");
            messageBoxView.ShowDialog();

            this.eventAggregator.GetEvent<SetupToTaskOperationEvent>().Publish(false);

            machineService.SendString(StringMessageConstData.MC_MAINTENANCEMODE);

            //stop
            this.eventAggregator.GetEvent<MachineButtonStopEvent>().Publish("");
        }

        private void ResetOperatorProcessState()
        {
            SendMsgToHandlerMessage(RunClasses.RUN_CLASS_GANTRY_TABLE, (int)MessageEnum.OPERATOR_PROCESS_BEGIN, (int)OPERATOR_PROCESS.NO_PROCESS_ONGOING, (int)OPERATOR_PROCESS_STATE.IDLE);
            SendMsgToHandlerMessage(RunClasses.RUN_CLASS_XYTHETA_VISION, (int)MessageEnum.OPERATOR_PROCESS_BEGIN, (int)OPERATOR_PROCESS.NO_PROCESS_ONGOING, (int)OPERATOR_PROCESS_STATE.IDLE);

            this.machineService.SendString(StringMessageConstData.MC_TASKMODE_RESET);
            Thread.Sleep(500);

            //stop 
            this.eventAggregator.GetEvent<MachineButtonStopEvent>().Publish("");
        }

        private void OnLoadSequenceCommand()
        {
             string csMsg = "";

            if (!handlerInMaintenanceMode)
                return;

            if (mRunMode == RunModeEnum.MCIDLE || mRunMode == RunModeEnum.MCINITERROR || mRunMode == RunModeEnum.MCSTOPINI)
            {
                MessageBoxView messageBoxView = new MessageBoxView("Machine not yet Initialized!");
                messageBoxView.ShowDialog();
                return;
            }

            if (RunTimeData.IsLotOpened())
            {
                MessageBoxView messagebox = new MessageBoxView("Lot Not Close!");
                messagebox.ShowDialog();
                return;
            }

            MessageString = "";
            csMsg = String.Format("Confirm Proceed " + LGLoad + " ?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();

            if (confirmMessageBox.DialogResult == true)
            {
                if (LGLoad.Contains("Start"))
                {
                    LGLoad = "End Load Seqeunce";

                    this.eventAggregator.GetEvent<SetupLoaderUnloaderSequenceLockedEvent>().Publish(true);
                    this.machineService.SendMessageToHandler((int)(RunClasses.RUN_CLASS_LOADER), (int)MessageEnum.USER_START_SETUP_LOAD);
                    this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_CONVEYOR, (int)MessageEnum.USER_START_SETUP_LOAD);
                }
                else
                {
                    LGLoad = "Start Load Seqeunce";

                    if (runtimeIni.GetString(IniConstData.RECIPE_INFO_SECTION_NAME, "Wafer Loading", "") == "Loader-Unloader")
                    {
                        showCancelButton = false;

                        csMsg = "Press to Confirm End Load";
                        ConfirmMessageBoxView Loadmethodmessagebox = new ConfirmMessageBoxView(csMsg, showCancelButton);
                        Loadmethodmessagebox.OKText = "Stop";
                        Loadmethodmessagebox.ShowDialog();

                        if (Loadmethodmessagebox.DialogResult == true)
                        {
                            this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_LOADER, (int)MessageEnum.USER_END_SETUP_LOAD);
                            this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_CONVEYOR, (int)MessageEnum.USER_END_SETUP_LOAD);
                            showCancelButton = true;
                        }
                        else
                            this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_CONVEYOR, (int)MessageEnum.USER_PARTIAL_SETUP_LOAD);
                    }
                    else
                        this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_LOADER, (int)MessageEnum.USER_END_SETUP_LOAD);
                        this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_CONVEYOR, (int)MessageEnum.USER_END_SETUP_LOAD);
                       
                }
            }
        }

        private void OnUnloadSequenceCommand()
        {
            if (!handlerInMaintenanceMode)
                return;

            MessageString = "";
            string csMsg = "";

            if (RunTimeData.IsLotOpened())
            {
                MessageBoxView messagebox = new MessageBoxView("Lot Not Close!");
                messagebox.ShowDialog();
                return;
            }

            csMsg = String.Format("Confirm Proceed " + LGUnload + " ?");
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();

            if (confirmMessageBox.DialogResult == true)
            {
                if (LGUnload.Contains("Start"))
                {
                    LGUnload = "End Unload Seqeunce";
                    this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_CONVEYOR, (int)MessageEnum.USER_START_SETUP_UNLOAD);
                    this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_UNLOADER, (int)MessageEnum.USER_START_SETUP_LOAD);
                }
                else
                {
                    LGUnload = "Start Unload Seqeunce";

                    this.eventAggregator.GetEvent<SetupLoaderUnloaderSequenceLockedEvent>().Publish(false);

                    if (runtimeIni.GetString(IniConstData.RECIPE_INFO_SECTION_NAME, "Wafer Loading", "") == "Loader-Unloader")
                    {
                        showCancelButton = false;

                        csMsg = "Press to Confirm End Unload";
                        ConfirmMessageBoxView Unloadmethodmessagebox = new ConfirmMessageBoxView(csMsg, showCancelButton);
                        Unloadmethodmessagebox.OKText = "Stop";
                        Unloadmethodmessagebox.ShowDialog();

                        if (Unloadmethodmessagebox.DialogResult == true)
                        {
                            this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_CONVEYOR, (int)MessageEnum.USER_END_SETUP_UNLOAD);
                            this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_UNLOADER, (int)MessageEnum.USER_END_SETUP_LOAD);
                            showCancelButton = true;
                        }
                        else
                            this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_CONVEYOR, (int)MessageEnum.USER_PARTIAL_SETUP_UNLOAD);
                    }
                    else
                        this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_CONVEYOR, (int)MessageEnum.USER_END_SETUP_UNLOAD);
                        this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_UNLOADER, (int)MessageEnum.USER_END_SETUP_LOAD);
                }
            }
        }

        private void OnLoadUnloadSequence(int iSequence)
        {
            //Stop Load Sequence
            if (iSequence == 0)
            {
                OnLoadSequenceCommand();
            }
            //Stop Unload Sequence
            else
            {
                OnUnloadSequenceCommand();
            }
        }

        private void Is3DJigInstalling(bool bIs3DJig)
        {
            configIni.IniWriteValue(IniConstData.CONVEYOR_AWA_SECTION_NAME, "Is 3D Jig Installed", bIs3DJig ? "Yes" : "No");
        }

        private void OnClearAlarmCommand()
        {
            machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_CONVEYOR, (int)MessageEnum.CLEAR_ALARM);
            machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_LOADER, (int)MessageEnum.CLEAR_ALARM);
            machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_UNLOADER, (int)MessageEnum.CLEAR_ALARM);
            machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_GANTRY_TABLE, (int)MessageEnum.CLEAR_ALARM);
        }

        private void OnConveyorOnCommand()
        {
            machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_CONVEYOR, (int)MessageEnum.CONVEYOR_ON);
        }

        private void OnConveyorOffCommand()
        {
            machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_CONVEYOR, (int)MessageEnum.CONVEYOR_OFF);
        }
    }
}