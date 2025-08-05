// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ReelAutoChangerSetupViewModel.cs" company="MIT">
//
// </copyright>
// <summary>
//   The ReelAutoChangerSetupViewModel.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.ReelAutoChanger.ViewModels
{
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
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Timers;
    using System.Windows.Input;
    using System.Threading;
    using MitLib.Modules.ReelAutoChanger.Data;
    using Infrastructure.Models;

    [Export]
    public class ReelAutoChangerSetupViewModel : ViewModelBase, IHeaderInfoProvider<string>, IActiveAware
    {
        #region Private Field

        /// <summary>
        /// Send command to Handler
        /// </summary>
        private readonly IMachineService machineService;
        private IniFile configinifile = new IniFile(IniConstData.CONFIG_INI);
        private IniFile runinifile = new IniFile(IniConstData.RUNTIME_INI);

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        #endregion Private Field

        #region Constructors and Destructors

        /// <summary>
        /// ReelAutoChangerSetupViewModel
        /// </summary>
        /// <param name="eventAggregator"></param>
        /// <param name="_machineService"></param>
        [ImportingConstructor]
        public ReelAutoChangerSetupViewModel(IEventAggregator _eventAggregator, IMachineService _machineService)
        {
            this.machineService = _machineService;
            this.eventAggregator = _eventAggregator;

            this.eventAggregator.GetEvent<MaintenanceMessageDisplayEvent>().Subscribe(this.OnMaintenanceMessage, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(this.OnRunModeStatus, ThreadOption.UIThread);

            System.Timers.Timer myTimer = new System.Timers.Timer();
            myTimer.Elapsed += new ElapsedEventHandler(OnTimer);
            myTimer.Interval = 2000;
            myTimer.Enabled = true;
            myTimer.AutoReset = true;

            cmdStartStandaloneRun = new DelegateCommand(OnStartStandaloneRun);
            cmdStopStandaloneRun = new DelegateCommand(OnStopStandaloneRun);
            cmdAbortStandaloneRun = new DelegateCommand(OnAbortStandaloneRun);
            cmdCutTape = new DelegateCommand(OnCutTapeStandaloneRun); 
            CmdConnect = new DelegateCommand(OnConnect);
            CmdDisconnect = new DelegateCommand(OnDisconnect);
            CmdReadBarcode = new DelegateCommand(OnReadBarcode);
            cmdLoadPage = new DelegateCommand(OnLoadPage);
            cmdUnLoadPage = new DelegateCommand(OnUnloadPage);

            BarcodeReading = "";
            m_bStandaloneRunInProgress = false;
            IsLoadUnloadReelOnly = false;
            IsCutStickerOnly = false;
            IsPeelSampleEnable = false;
            IsButtonEnabled = false;

        }

        #endregion Constructors and Destructors

        #region Active Page Properties and function

        private bool m_active;
        private bool m_bStandaloneRunInProgress;

        public event EventHandler IsActiveChanged;

        public ICommand cmdLoadPage { get; set; }
        public ICommand cmdUnLoadPage { get; set; }

        public bool IsActive
        {
            get { return m_active; }
            set
            {
                m_active = value;
                if (value)
                {
                    MessageString = "";
                    OnActive(value);
                }
            }
        }

        private void OnActive(bool active)
        {
            if (active)
            {
                UpdateTorqueData();
            }
        }

        private void OnLoadPage()
        {
            if (IsActive)
            {
                if (RunTimeData.IsLotOpened())  // if lot is opened, cannot perform standalone run
                {
                    IsButtonEnabled = false;
                }
                else
                {
                    // if standalone run activated, must switch back to Task Mode Operation after load page
                    if (m_bStandaloneRunInProgress)
                    {
                        this.machineService.SendString(StringMessageConstData.MC_MAINTENANCEMODE_RESET);

                        // allow control to enter taskOperationMode
                        Thread.Sleep(500);

                        this.machineService.SendString(StringMessageConstData.MC_TASKMODE);
                    }
                    else
                    {
                        if ((RunMode == RunModeEnum.MCINITIALIZING) || (RunMode == RunModeEnum.MCSTOPINI) ||
                            (RunMode == RunModeEnum.MCINITERROR) || (RunMode == RunModeEnum.MCIDLE)) // make sure MC is initialized
                        {
                            IsButtonEnabled = false;
                        }
                        else
                        {
                            IsButtonEnabled = true;
                        }
                    }
                }

                UpdateTorqueData();
            }
            //
        }

        private void OnUnloadPage()
        {
            // No need this interlock as most of the navigation views are locked when RaC Task Operation is in progress
            //// Must abort RaC Standalone Run once user click out from the setup page
            //if (m_bStandaloneRunInProgress)
            //{
            //    int iModule = IsRaC1Check ? (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_1 : (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_2;

            //    m_bStandaloneRunInProgress = false;
            //    this.machineService.SendString(StringMessageConstData.MC_TASKMODE_RESET);
            //    Thread.Sleep(500);
            //    this.machineService.SendMessageToHandler(iModule, (int)MessageEnum.MAINT_RAC_ABORT_STANDALONE_RUN);
            //}
        }

        #endregion Active Page Properties and function

        #region Public Properties

        public string HeaderInfo
        {
            get
            {
                return "Reel Auto Changer Setup";
            }
        }

        /// <summary>
        ///  Gets or sets the MessageString.
        /// </summary>
        public string MessageString
        {
            get
            {
                return this.GetValue(() => this.MessageString);
            }

            set
            {
                this.SetValue(() => this.MessageString, value);
            }
        }

        /// </summary>
        /// Barcode reading Status
        /// </summary>
        public string BarcodeReading
        {
            get { return this.GetValue(() => this.BarcodeReading); }

            set
            {
                this.SetValue(() => this.BarcodeReading, value);
            }
        }

        /// <summary>
        ///  Gets or sets the IsRaC1Check.
        /// </summary>
        public bool IsRaC1Check
        {
            get
            {
                return this.GetValue(() => this.IsRaC1Check);
            }

            set
            {
                BarcodeReading = "";

                // Only able to change RaC if standalone run is aborted
                if (!m_bStandaloneRunInProgress)
                    this.SetValue(() => this.IsRaC1Check, value);
            }
        }

        /// <summary>
        ///  Gets or sets the IsRaC1Installed.
        /// </summary>
        public bool IsRaC1Installed
        {
            get
            {
                return this.GetValue(() => this.IsRaC1Installed);
            }

            set
            {
                this.SetValue(() => this.IsRaC1Installed, value);
            }
        }

        /// <summary>
        ///  Gets or sets the IsRaC2Installed.
        /// </summary>
        public bool IsRaC2Installed
        {
            get
            {
                return this.GetValue(() => this.IsRaC2Installed);
            }

            set
            {
                this.SetValue(() => this.IsRaC2Installed, value);
            }
        }

        /// <summary>
        ///  Gets or sets the IsLoadUnloadReelOnly.
        /// </summary>
        public bool IsLoadUnloadReelOnly
        {
            get
            {
                return this.GetValue(() => this.IsLoadUnloadReelOnly);
            }

            set
            {
                this.SetValue(() => this.IsLoadUnloadReelOnly, value);
            }
        }

        /// <summary>
        ///  Gets or sets the IsCutStickerOnly.
        /// </summary>
        public bool IsCutStickerOnly
        {
            get
            {
                return this.GetValue(() => this.IsCutStickerOnly);
            }

            set
            {
                this.SetValue(() => this.IsCutStickerOnly, value);
            }
        }

        /// <summary>
        ///  Gets or sets the IsPeelSampleEnable.
        /// </summary>
        public bool IsPeelSampleEnable
        {
            get
            {
                return this.GetValue(() => this.IsPeelSampleEnable);
            }

            set
            {
                if (m_bStandaloneRunInProgress)
                {
                    ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView("Standalone Run is already started.\n Please enable/disable before start Standalone Run!");
                    confirmmessagebox.ShowDialog();
                    return;
                }

                int iModule = IsRaC1Check ? (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_1 : (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_2;

                if (value)  // Allow to enable peel sample only if standlone run not yet started
                {
                    // Load Unload Reel & Cut Sticker Mode does not require peel sample
                    if (IsLoadUnloadReelOnly ||
                        IsCutStickerOnly)
                    {
                        ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView("Load Unload Reel & Cut Sticker Mode does not require Peel Sample.\n Please disable it!");
                        confirmmessagebox.ShowDialog();
                        return;
                    }

                    this.machineService.SendMessageToHandler(iModule, (int)MessageEnum.MAINT_RAC_STANDALONE_RUN_WITH_PEEL_SAMPLE);
                }
                else
                {
                    // Always allow peel sample to disable
                    this.machineService.SendMessageToHandler(iModule, (int)MessageEnum.MAINT_RAC_STANDALONE_RUN_WITHOUT_PEEL_SAMPLE);
                }

                this.SetValue(() => this.IsPeelSampleEnable, value);
            }
        }

        /// <summary>
        ///  Gets or sets the IsButtonEnabled.
        /// </summary>
        public bool IsButtonEnabled
        {
            get
            {
                return this.GetValue(() => this.IsButtonEnabled);
            }

            set
            {
                this.SetValue(() => this.IsButtonEnabled, value);
            }
        }

        /// <summary>
        ///     Gets or sets the TorqueValue.
        /// </summary>
        public double TorqueValue
        {
            get
            {
                return this.GetValue(() => this.TorqueValue);
            }

            set
            {
                if (value < 0)
                {
                    value = 0;
                    this.SetValue(() => this.TorqueValue, value);
                }
                else
                {
                    this.SetValue(() => this.TorqueValue, value);

                    int iModule = IsRaC1Check ? (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_1 : (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_2;

                    string strKeyName = (IsRaC1Check ? "RaC 1" : "RaC 2") + " Torque Volt";
                    string strValue = value.ToString("F4");
                    runinifile.IniWriteValue(IniConstData.PRESSURE_REGULATOR_SECTION_NAME, strKeyName, strValue);

                    // Clear updated key value before start handshake
                    strKeyName = strKeyName + " Updated";
                    runinifile.IniWriteValue(IniConstData.PRESSURE_REGULATOR_SECTION_NAME, strKeyName, "0.0");

                    this.machineService.SendMessageToHandler(iModule, (int)MessageEnum.MAINT_SET_PICK_PRESSURE_FORCE_VOLT);
                }
            }
        }

        /// <summary>
        ///     Gets or sets the StartStandaloneRun command.
        /// </summary>
        public ICommand cmdStartStandaloneRun { get; set; }

        /// <summary>
        ///     Gets or sets the StopStandaloneRun command.
        /// </summary>
        public ICommand cmdStopStandaloneRun { get; set; }

        /// <summary>
        ///     Gets or sets the AbortStandaloneRun command.
        /// </summary>
        public ICommand cmdAbortStandaloneRun { get; set; }

        /// <summary>
        ///     Gets or sets the CutTapeStandaloneRun command.
        /// </summary>
        public ICommand cmdCutTape { get; set; }

        /// <summary>
        /// Gets or sets the connect barcode command.
        /// </summary>
        public ICommand CmdConnect { get; set; }

        /// <summary>
        /// Gets or sets the disconnect barcode command.
        /// </summary>
        public ICommand CmdDisconnect { get; set; }

        /// <summary>
        /// Gets or sets the resd barcode command.
        /// </summary>
        public ICommand CmdReadBarcode { get; set; }

        public RunModeEnum RunMode = new RunModeEnum();

        #endregion Public Properties

        #region Public Methods

        /// <summary>
        /// On Timer
        /// </summary>
        /// <param name="source"></param>
        /// <param name="e"></param>
        public void OnTimer(Object source, ElapsedEventArgs e)
        {
            if (IsActive)
            {
            }
        }

        /// <summary>
        /// Receive maintenance message from handler
        /// </summary>
        /// <param name="msg"></param>
        public void OnMaintenanceMessage(string msg)
        {
            MessageString = msg;
        }

        public void UpdateTorqueData()
        {
            string strKeyName = IsRaC1Check ? "RaC 1" : "RaC 2" + " Torque Volt Updated";
            TorqueValue = runinifile.GetDouble(IniConstData.PRESSURE_REGULATOR_SECTION_NAME, strKeyName, 0.0);
        }

        #endregion Public Methods
        
        #region Private Methods

        private void OnRunModeStatus(RunModeEnum runmode)
        {
            RunMode = runmode;
            if ((runmode == RunModeEnum.MCINITIALIZING) || (runmode == RunModeEnum.MCSTOPINI) ||
                (runmode == RunModeEnum.MCINITERROR) || (runmode == RunModeEnum.MCIDLE) // make sure MC is initialized
                || RunTimeData.IsLotOpened())                                           // if lot is opened, cannot perform standalone run
            {
                IsButtonEnabled = false;
            }
            else
            {
                IsButtonEnabled = true;
            }
        }

        /// <summary>
        /// Receive cmdStartStandaloneRun command
        /// </summary>
        private void OnStartStandaloneRun()
        {
            if (!m_bStandaloneRunInProgress)
            {
                int iModule = IsRaC1Check ? (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_1 : (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_2;
                int iMsg = (int)MessageEnum.MAINT_RAC_STANDALONE_RUN_FULL;
                    
                if (IsLoadUnloadReelOnly)
                {
                    iMsg = (int)MessageEnum.MAINT_RAC_STANDALONE_RUN_WITH_LOAD_UNLOAD_REEL;
                }
                else if (IsCutStickerOnly)
                {
                    //iMsg = (int)MessageEnum.MAINT_RAC_STANDALONE_RUN_WITH_CUT_STICKER;
                    return;
                }

                string strMsg = string.Format("Do you want to start RaC {0} standalone run ?", IsRaC1Check ? 1 : 2);
                ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(strMsg);
                confirmmessagebox.ShowDialog();
                if (confirmmessagebox.DialogResult == false)
                {
                    return;
                }

                this.machineService.SendMessageToHandler(iModule, iMsg);
            }

            m_bStandaloneRunInProgress = true;

            this.machineService.SendString(StringMessageConstData.MC_MAINTENANCEMODE_RESET);

            // allow control to enter taskOperationMode
            Thread.Sleep(1000);

            this.machineService.SendString(StringMessageConstData.MC_TASKMODE);

            // allow control to enter taskOperationMode
            Thread.Sleep(1000);  // 500ms intermittent prompt lot not open upon trigger start

            // inform main navigation that Setup Task Operation is in progress. Lock the main navigation functionality until Setup Task Operation is completed
            this.eventAggregator.GetEvent<SetupTaskOperationEvent>().Publish(true);

            // start the control
            OnStartCtr();
        }

        /// <summary>
        /// start machine
        /// </summary>
        private void OnStartCtr()
        {
            // should route thru ControlButtonViewModel to centralise
            this.eventAggregator.GetEvent<MachineButtonStartEvent>().Publish("");
        }

        /// <summary>
        /// stop machine
        /// </summary>
        private void OnStopCtr()
        {
            // should route thru ControlButtonViewModel to centralise
            this.eventAggregator.GetEvent<MachineButtonStopEvent>().Publish("");
        }

        /// <summary>
        /// restart machine
        /// </summary>
        private void OnRestartCtr()
        {
            // should route thru ControlButtonViewModel to centralise
            this.eventAggregator.GetEvent<MachineButtonRestartEvent>().Publish("");
        }

        /// <summary>
        /// Receive cmdStopStandaloneRun command
        /// </summary>
        private void OnStopStandaloneRun()
        {
            OnStopCtr();
        }

        /// <summary>
        /// Receive cmdAbortStandaloneRun command
        /// </summary>
        private void OnAbortStandaloneRun()
        {
            int iModule = IsRaC1Check ? (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_1 : (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_2;
            string strMsg = string.Format("Do you want to abort RaC {0} standalone run ?", IsRaC1Check ? 1 : 2);
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(strMsg);
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == true)
            {
                m_bStandaloneRunInProgress = false;
                IsLoadUnloadReelOnly = false;
                IsCutStickerOnly = false;
                IsPeelSampleEnable = false;
                this.machineService.SendString(StringMessageConstData.MC_TASKMODE_RESET);
                Thread.Sleep(500);
                this.machineService.SendMessageToHandler(iModule, (int)MessageEnum.MAINT_RAC_ABORT_STANDALONE_RUN);
                Thread.Sleep(500);

                this.eventAggregator.GetEvent<SetupTaskOperationEvent>().Publish(false);

                // restart MC after abort standalone run
                OnRestartCtr();
            }
        }

        /// <summary>
        /// Receive cmdCutTapeStandaloneRun command
        /// </summary>
        private void OnCutTapeStandaloneRun()
        {
            int iModule = IsRaC1Check ? (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_1 : (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_2;
            int iSelectedTnR = IsRaC1Check ? (int)RunClasses.RUN_CLASS_TAPE_AND_REEL_1 : (int)RunClasses.RUN_CLASS_TAPE_AND_REEL_2;
            string csMsg = String.Format("RaC {0}: Do you really want to CUT TAPE?", IsRaC1Check ? 1 : 2);
            bool result = this.machineService.DisplayConfirmMessageBox("OK", "Cancel", csMsg);
            if (result == true)
            {
                this.machineService.SendMessageToHandler(iSelectedTnR, (int)MessageEnum.TNR_CUT_TAPE);
            }
        }

        /// <summary>
        /// Connect Barcode command
        /// </summary>
        private void OnConnect()
        {
            BarcodeReading = "";
            int iModule = IsRaC1Check ? (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_1 : (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_2;
            string csMsg = String.Format("Confirm to Connect RaC {0} Barcode?", IsRaC1Check ? 1 : 2);
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(csMsg);
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == true)
            {
                this.machineService.SendMessageToHandler(iModule, (int)MessageEnum.MAINT_RAC_CONNECT_BARCODE);
            }
        }

        /// <summary>
        /// DisConnect Barcode command
        /// </summary>
        private void OnDisconnect()
        {
            int iModule = IsRaC1Check ? (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_1 : (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_2;
            string csMsg = String.Format("Confirm to Disconnect RaC {0} Barcode?", IsRaC1Check ? 1 : 2);
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(csMsg);
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == true)
            {
                this.machineService.SendMessageToHandler(iModule, (int)MessageEnum.MAINT_RAC_DISCONNECT_BARCODE);
            }

            BarcodeReading = runinifile.GetString(IsRaC1Check ? IniConstData.RAC1_SECTION_NAME : IniConstData.RAC2_SECTION_NAME, IniConstData.RAC_REEL_ID, "");
        }

        /// <summary>
        /// Read Barcode command
        /// </summary>
        private void OnReadBarcode()
        {
            int iModule = IsRaC1Check ? (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_1 : (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_2;
            string csMsg = String.Format("Confirm to Read RaC {0} Barcode?", IsRaC1Check ? 1 : 2);
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(csMsg);
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == true)
            {
                this.machineService.SendMessageToHandler(iModule, (int)MessageEnum.MAINT_RAC_READ_BARCODE);
            }
        }

        #endregion
    }
}