namespace MitLib.Modules.ReelAutoChanger.ViewModels
{
    using Infrastructure.Events;
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Models;
    using MitLib.Infrastructure.RecipeHandlers;
    using MitLib.Infrastructure.RecipeDatas;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.Data;
    using MitLib.InfrastructureModules.DataRunId;
    using MitLib.InfrastructureModules.Events;
    using MitLib.Utility.IniFiles;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Windows.Input;

    [Export]
    public class DatalogReelAutoChangerOperatorViewModel : ViewModelBase, IHeaderInfoProvider<string>, IActiveAware
    {
        #region Private Fields
        //private RunId run = new RunId();
        private readonly IMachineService machineService;
        private IEventAggregator eventAggregator { get; set; }
        private readonly IRecipeHandler recipeHandler;

        private IniFile configinifile = new IniFile(IniConstData.CONFIG_INI);
        private IniFile runinifile = new IniFile(IniConstData.RUNTIME_INI);
        #endregion Private Fields

        #region Constructor & Destructor
        [ImportingConstructor]
        public DatalogReelAutoChangerOperatorViewModel(IMachineService _machineService, IEventAggregator _eventAggregator, IRecipeHandler _recipeHandler)
        {
            machineService = _machineService;
            eventAggregator = _eventAggregator;
            recipeHandler = _recipeHandler;

            this.eventAggregator.GetEvent<MaintenanceMessageDisplayEvent>().Subscribe(this.OnMaintenanceMessage, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(this.OnRunModeStatus, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MMFInputStatusEvent>().Subscribe(this.OnInputStatusUpdate, ThreadOption.UIThread, false, x => this.IsActive);

            cmdStartStandaloneRun = new DelegateCommand(OnStartStandaloneRun);
            cmdStopStandaloneRun = new DelegateCommand(OnStopStandaloneRun);
            cmdAbortStandaloneRun = new DelegateCommand(OnAbortStandaloneRun);
            cmdLoadPage = new DelegateCommand(OnLoadPage);
            cmdUnLoadPage = new DelegateCommand(OnUnloadPage);

            m_bStandaloneRunInProgress = false;

            IsButtonEnabled = false;
            IsStandaloneRunStartEnable = true;
            IsStandaloneRunStopEnable = false;
            IsCutStickerOnly = true;
           
        }
        #endregion Constructor & Destructor

        #region Active Page Properties and function

        public event EventHandler IsActiveChanged;

        public ICommand cmdLoadPage { get; set; }
        public ICommand cmdUnLoadPage { get; set; }

        private bool m_active;
        private bool m_bStandaloneRunInProgress;

        public bool IsActive
        {
            get { return m_active; }
            set
            {
                m_active = value;
                if (value)
                {
                    MessageString = "";
                }
            }
        }

        private void OnLoadPage()
        {
            if (IsActive)
            {
                this.eventAggregator.GetEvent<MachineInputIODisplayEvent>().Publish(true);
                //Trigger IO monitoring based on machine Run State
                OnRunModeStatus(RunMode); 
                // if standalone run activated, allow user to stop process
                if (m_bStandaloneRunInProgress)
                    IsButtonEnabled = true;
            }
        }

        private void OnUnloadPage()
        {
            this.machineService.SendString(StringMessageConstData.MC_MAINTENANCEMODE_RESET);
            this.eventAggregator.GetEvent<MachineInputIODisplayEvent>().Publish(false);
            StartRefreshIO(false);
        }
        #endregion Active Page Properties and function

        #region Public Properties
        /// <summary>
        ///  Gets or sets the HeaderInfo.
        /// </summary>
        public string HeaderInfo { get { return "Reel Auto Changer"; } }

        /// <summary>
        ///  Gets or sets the MessageString.
        /// </summary>
        public string MessageString
        {
            get{ return this.GetValue(() => this.MessageString); }
            set{ this.SetValue(() => this.MessageString, value); }
        }

        /// <summary>
        ///  Gets or sets the IsRaC1Check.
        /// </summary>
        public bool IsRaC1Check
        {
            get{ return this.GetValue(() => this.IsRaC1Check); }
            set
            {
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
            get{ return this.GetValue(() => this.IsRaC1Installed); }
            set{ this.SetValue(() => this.IsRaC1Installed, value); }
        }

        /// <summary>
        ///  Gets or sets the IsRaC2Installed.
        /// </summary>
        public bool IsRaC2Installed
        {
            get{ return this.GetValue(() => this.IsRaC2Installed); }
            set{ this.SetValue(() => this.IsRaC2Installed, value); }
        }

        /// <summary>
        ///  Gets or sets the IsCutStickerOnly.
        /// </summary>
        public bool IsCutStickerOnly
        {
            get{ return this.GetValue(() => this.IsCutStickerOnly); }
            set{ this.SetValue(() => this.IsCutStickerOnly, value); }
        }

        /// <summary>
        ///  Gets or sets the IsButtonEnabled.
        /// </summary>
        public bool IsButtonEnabled
        {
            get{ return this.GetValue(() => this.IsButtonEnabled); }
            set
            { 
                this.SetValue(() => this.IsButtonEnabled, value);
                IsStandaloneRunStartEnable = true;
                IsStandaloneRunStopEnable = false;
            }
        }

        /// <summary>
        ///  Gets or sets the IsStandaloneRunStartEnable.
        /// </summary>
        public bool IsStandaloneRunStartEnable
        {
            get { return this.GetValue(() => (this.IsStandaloneRunStartEnable)); }
            set { this.SetValue(() => this.IsStandaloneRunStartEnable, value && this.IsButtonEnabled && (!IsThereTapeAtTapeEnd || IsTrackCoverRetracted)); }
        }

        /// <summary>
        ///  Gets or sets the IsStandaloneRunStartEnable.
        /// </summary>
        public bool IsStandaloneRunStopEnable
        {
            get { return this.GetValue(() => (this.IsStandaloneRunStopEnable)); }
            set { this.SetValue(() => this.IsStandaloneRunStopEnable, value && this.IsButtonEnabled && (!IsThereTapeAtTapeEnd || IsTrackCoverRetracted)); }
        }

        /// <summary>
        /// IsThereTapeAtTapeEnd
        /// </summary>
        public bool IsThereTapeAtTapeEnd
        {
            get { return GetValue(() => IsThereTapeAtTapeEnd); }
            set { SetValue(() => IsThereTapeAtTapeEnd, value); }
        }

        /// <summary>
        /// IsTrackCoverExtend
        /// </summary>
        public bool IsTrackCoverRetracted
        {
            get { return GetValue(() => IsTrackCoverRetracted); }
            set { SetValue(() => IsTrackCoverRetracted, value); }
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
        ///     Gets or sets the Run Mode of the machine.
        /// </summary>
        public RunModeEnum RunMode = new RunModeEnum();
        #endregion Public Properties

        #region Public Methods
        /// <summary>
        /// Receive maintenance message from handler
        /// </summary>
        /// <param name="msg"></param>
        public void OnMaintenanceMessage(string msg)
        {
            m_bStandaloneRunInProgress = false;
            MessageString = msg;
            IsButtonEnabled = true;
            IsStandaloneRunStartEnable = true;
            IsStandaloneRunStopEnable = false;
        }
        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Receive Run Mode Change Status command
        /// </summary>
        private void OnRunModeStatus(RunModeEnum runmode)
        {
            RunMode = runmode;
            if ((RunMode < RunModeEnum.MCINITIALIZED) || (RunMode == RunModeEnum.MCRUNNING)
             || (RunMode == RunModeEnum.MCINITERROR) || (RunMode == RunModeEnum.MCSTOPINI))
            {
                IsButtonEnabled = false;
                if (IsActive)
                    StartRefreshIO(false);
            }
            else
            {
                IsButtonEnabled = true;
                if (IsActive)
                    StartRefreshIO(true);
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
                int iMsg = (int)MessageEnum.MAINT_RAC_STANDALONE_RUN_WITH_CUT_STICKER; // Cater future messages
                if (IsCutStickerOnly)
                {
                    iMsg = (int)MessageEnum.MAINT_RAC_STANDALONE_RUN_WITH_CUT_STICKER;
                }

                string strMsg = string.Format("Do you want to start RaC {0} standalone run ?", IsRaC1Check ? 1 : 2);
                ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(strMsg);
                confirmmessagebox.ShowDialog();
                if (confirmmessagebox.DialogResult == true)
                {
                    IsStandaloneRunStartEnable = false;
                    IsStandaloneRunStopEnable = true;
                    m_bStandaloneRunInProgress = true;

                    this.machineService.SendString(StringMessageConstData.MC_MAINTENANCEMODE);
                    MessageString = " ";
                    this.machineService.SendMessageToHandler(iModule, iMsg);
                }
            }
        }

        /// <summary>
        /// Receive cmdStopStandaloneRun command
        /// </summary>
        private void OnStopStandaloneRun()
        {
            if (m_bStandaloneRunInProgress)
            {
                int iModule = IsRaC1Check ? (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_1 : (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_2;
                this.machineService.SendMessageToHandler(iModule, (int)MessageEnum.MAINT_RAC_STOP_DATALOG_STANDALONE_RUN);
            }
        }

        /// <summary>
        /// Receive cmdAbortStandaloneRun command
        /// </summary>
        private void OnAbortStandaloneRun()
        {
            if (m_bStandaloneRunInProgress)
            {
                int iModule = IsRaC1Check ? (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_1 : (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_2;
                this.machineService.SendMessageToHandler(iModule, (int)MessageEnum.MAINT_RAC_STOP_DATALOG_STANDALONE_RUN);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="inputlist"></param>
        private void OnInputStatusUpdate(List<InputStatus> inputlist)
        {
            int n = inputlist.FindIndex(x => x.GetInputName().Contains("Tape End"));
            if (n >= 0)
                IsThereTapeAtTapeEnd = (Convert.ToBoolean(inputlist[n].Status) == true ? true : false);

            n = inputlist.FindIndex(x => x.GetInputName().Contains("Track Cover Retract"));
            if (n >= 0)
                IsTrackCoverRetracted = (Convert.ToBoolean(inputlist[n].Status) == true ? true : false);


            if (IsThereTapeAtTapeEnd && !IsTrackCoverRetracted) //If tape suddenly detected at tape end, it will stop this task
                OnStopStandaloneRun();

            if (!m_bStandaloneRunInProgress)
            {
                IsStandaloneRunStartEnable = true;
                IsStandaloneRunStopEnable = false;
            }
        }

        /// <summary>
        /// trigger control to start / stop update io to shm
        /// </summary>
        /// <param name="bStart"></param>
        private void StartRefreshIO(bool bStart)
        {
            machineService.SendPostWinMsgToHandler(MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_REFRESH_INPUTS, bStart ? 1 : 0);
        }
        #endregion Private Methods
    }
}