#define USE_TCP

namespace MitLib.Modules.Core.ViewModels
{
    using nsPnPStnConfig;
    using MitLib.Infrastructure.PnPStnConfig;
    using MitLib.Infrastructure.RecipeDatas;
    using MitLib.Infrastructure.RecipeHandlers;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Models;
    using MitLib.Infrastructure.Views;
    using MitLib.Modules.Core.Interfaces;
    using MitLib.Modules.SecsGem.Events;
    using MitLib.Modules.SecsGem.Data;
    using MitLib.UserInterface.CustomGroupedComponents.Core.UIObjectDataClasses;
    using MitLib.Utility.IniFiles;
    using MITUserAccounts;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Threading;
    using System.Windows.Input;
    using GlobalSingleton;
    using MitLib.InfrastructureModules.Data;
    using System.Collections.Concurrent;
    using MitLib.Infrastructure.DataEnum;
    using MitLib.InfrastructureModules.DataRunId;
    using MitLib.Modules.UserAccount.Interfaces;

    [Export]
    public class ControlButtonViewModel : ViewModelBase
    {
#if (USE_TCP)
        private readonly IMachineService machineService;
#else
        private readonly IControlService controlService;
#endif
        private readonly IUserAccountService m_UserAccountService;
        private readonly IOutputMotorStateChangeService opmotorchangeservice;
        private readonly object lockObject = new object();

        private IEventAggregator eventAggregator { get; set; }
        public ConcurrentQueue<PostMessageDisplay> msg_q = new ConcurrentQueue<PostMessageDisplay>();
        private User CurentUser = new User();
        public IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);
        private IniFile guiWPFIni = new MitLib.Utility.IniFiles.IniFile(IniConstData.GUIWPF_INI);
        private IniFile configIni = new MitLib.Utility.IniFiles.IniFile(IniConstData.CONFIG_INI);
        private IniFile plcIni = new IniFile(IniConstData.PLC_INI);

        private bool bCheckOperatorAndEngineeringSwitch = false;
        private bool bStateOperatorAndEngineeringSwitch = false;
        private bool isDoorSwitchedOpened = false;
        private bool IsSecsgemDisable = true;
        private bool IsNoMaterialMode = true;
        private bool IsSecsgemEnableCommunation = false;

        private RunId run = new RunId();
        private User.USER_TYPE PurgeButtonUserLevel;
        private bool IsPurgeTrigger = false;
        private bool IsSoftLotEnd = false;
        private bool bEngineeringMode = false;

        private bool bLoaderReset = false;
        private bool bUnloaderReset = false;

        private PnPStnConfiguration pnpconfig = new PnPStnConfiguration();
        private readonly IRecipeHandler recipeHandler;

        private readonly IMachineDataService<MotorProfileDto> _profileservice;
        public IList<MotorProfileDto> motorProfilelist { get; private set; }

        [ImportingConstructor]
#if (USE_TCP)
        public ControlButtonViewModel(IEventAggregator _eventAggregator, IMachineService machineService, IOutputMotorStateChangeService _opmotorchangeservice, IRecipeHandler _recipeHandler
            , IMachineDataService<MotorProfileDto> profileservice
            , IUserAccountService useraccountservice)
#else
        public ControlButtonViewModel(IControlService controlservice)
#endif
        {
#if (USE_TCP)
            this.machineService = machineService;
#else
           this.controlService = controlservice;
#endif
            _profileservice = profileservice;
            opmotorchangeservice = _opmotorchangeservice;
            eventAggregator = _eventAggregator;

            recipeHandler = _recipeHandler;
            m_UserAccountService = useraccountservice;

            List<MotorProfileDto> motorprofilelist = new List<MotorProfileDto>();
            motorProfilelist = _profileservice.FindAll();

            MainControlButtonsData = new MainControlButtonsData();
            MainControlButtonsData.StartButton.Command = new DelegateCommand(Start);
            MainControlButtonsData.StopButton.Command = new DelegateCommand(Stop);
            MainControlButtonsData.ResetButton.Command = new DelegateCommand(Reset);
            MainControlButtonsData.RestartButton.Command = new DelegateCommand(Restart);
            MainControlButtonsData.RejectInputButton.Command = new DelegateCommand(RejectInput); 
            MainControlButtonsData.JogButton.PropertyChanged += JogButton_PropertyChanged;

            /// events
            this.eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineOperationModeUpdateEvent>().Subscribe(OnOperationModeStatus, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineMainButtonUpdateEvent>().Subscribe(OnMachineMainButtonStatus, ThreadOption.UIThread);

            this.eventAggregator.GetEvent<MachineButtonStartEvent>().Subscribe(this.OnStart, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineButtonStopEvent>().Subscribe(this.OnStop, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineButtonResetEvent>().Subscribe(this.OnReset, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineButtonRestartEvent>().Subscribe(this.OnRestart, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<RecipeLoadedEvent>().Subscribe(OnLoadedRecipe, ThreadOption.UIThread);

            this.eventAggregator.GetEvent<MachineSecsgemMainPageDisplayEvent>().Subscribe(NoMaterialMode, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SecsGemEnableCommStatusEvent>().Subscribe(OnSecsGemEnableCommStatus, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);

            this.eventAggregator.GetEvent<MachineControlMessageReceivedEvent>().Subscribe(this.OnMachineControlMessageReceived, ThreadOption.UIThread);

            this.eventAggregator.GetEvent<EndLotCompletedEvent>().Subscribe(OnEndLotCompleted, ThreadOption.UIThread);

            eventAggregator.GetEvent<MachinePurgeCompletedEvent>().Subscribe(OnPurgeCompleted, ThreadOption.UIThread);

            this.eventAggregator.GetEvent<AlarmUpdateEvent>().Subscribe(OnAlarmUpdate, ThreadOption.UIThread, false, x => (x.Id == (int)SYSTEM_WARNING.SYSTEM_ENGINEERING_MODE_ACTIVATE_WARN));

            // RMS - tentatively use SecsGemEnableCommStatusEvent. ?? what if Online Local mode?
            eventAggregator.GetEvent<SecsGemControlStateEvent>().Subscribe(this.OnControlStateChange, ThreadOption.UIThread);
            //eventAggregator.GetEvent<SecsGemLinkStateEvent>().Subscribe(this.OnLinkStateChange, ThreadOption.UIThread);
            //eventAggregator.GetEvent<SecsGemConnectedEvent>().Subscribe(this.OnHandlerSecsgemConnected, ThreadOption.UIThread);

            eventAggregator.GetEvent<SetupToTaskOperationEvent>().Subscribe(this.OnSetupToTaskOperation, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachinePLCResetEvent>().Subscribe(this.PLCResetAlarm, ThreadOption.UIThread);

            this.eventAggregator.GetEvent<MachineAutoRejectEvent>().Subscribe(this.AutoRejectInput, ThreadOption.UIThread);

            RunMode = RunModeEnum.MCIDLE;
            LoadedRecipeName = "";
            IsJogMode = false;
            isvisiblebutton = true;
            isstartenabled = true;
            isenabled = false;
            MainControlButtonsData.StartButton.IsEnabled = false;
            PurgeButtonUserLevel = (User.USER_TYPE)guiWPFIni.GetInteger(IniConstData.GUI_CONTROL_BUTTON_VIEW_SECTION_NAME, "Purge Button User Level", (int)User.USER_TYPE.USER_ENGINEER, true);
            bCheckOperatorAndEngineeringSwitch = configIni.GetBool("Machine", "Check Operator And Engineering Switch", "No", true);
            GlobalSingleton.Instance.getProcessFlow().resetProcessHandshake();

            bLoaderReset = false;
            bUnloaderReset = false;
        }

        private void JogButton_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "IsChecked")
            {
#if (USE_TCP)
                this.machineService.SendCommand(CommandString.CMD_JOG);
#else
                this.controlService.SendCommand(CommandString.CMD_JOG);
#endif
            }
        }

        public MainControlButtonsData MainControlButtonsData
        {
            get { return GetValue(() => MainControlButtonsData); }
            set { SetValue(() => MainControlButtonsData, value); }
        }

        public void Start()
        {
            if (CheckOperatorAndEngineeringSwitch())
                return;

            bool bypassdoorsensor = configIni.GetBool("Safety", "DoorAlarm Bypass", "Yes");
            if (isDoorSwitchedOpened && !bypassdoorsensor)
            {
                MessageBoxView messagebox = new MessageBoxView("Door Open! Please close all doors!");
                messagebox.ShowDialog();
                return;
            }
            if (!IsSecsgemDisable && (this._ControlState != SGControlStateEnum.SG_SecsGemOffline && this._ControlState != SGControlStateEnum.SG_EquipOffline && this._ControlState != SGControlStateEnum.SG_HostOffline))
            {
                if (IsNoMaterialMode)
                {
                    this.eventAggregator.GetEvent<MachineSecsgemMainPageDisplayEvent>().Publish(true);
                    MessageBoxView messagebox = new MessageBoxView("Machine can not be run at No Material Mode!!!Please Select the Secsgem Main Mode!!!");
                    messagebox.ShowDialog();
                    return;
                }
                if (!IsSecsgemEnableCommunation)
                {
                    MessageBoxView messagebox = new MessageBoxView("Secsgem Mode is active.But Secsgem is no communicated to Host!!!Please check host communication with sesgem!!!");
                    messagebox.ShowDialog();
                    return;
                }
            }

            if (RunMode == RunModeEnum.MCRUNNING)
            {
                return;
            }
            lock (this.lockObject)
            {
                if (RunMode == RunModeEnum.MCIDLE)
                {
                    if (LoadedRecipeName == "")
                    {
                        MessageBoxView messagebox = new MessageBoxView("Recipe is not loaded Yet. Please Select the Recipe to Load!!!");
                        messagebox.ShowDialog();
                        this.eventAggregator.GetEvent<MachineJobPageDisplayEvent>().Publish("");
                        return;
                    }

                    ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView("Do you Want to initialise machine?");
                    confirmmessagebox.ShowDialog();
                    if (confirmmessagebox.DialogResult == false)
                    {
                        return;
                    }
                    IsPurgeTrigger = false;
                    IsSoftLotEnd = false;
                }
                else if ((RunMode == RunModeEnum.MCINITERROR) || (RunMode == RunModeEnum.MCRUNJAM))
                {
                    MessageBoxView messagebox = new MessageBoxView("Machine have jam! or Error! Please clear jam and click the Reset button.");
                    messagebox.ShowDialog();
                    return;
                }
                else if ((RunMode == RunModeEnum.MCINITIALIZED) || (RunMode == RunModeEnum.MCSTOPRUN))
                {
                    if (!IsPurgeTrigger)
                    {
                        if (!RunTimeData.IsLotOpened() && !IsSetupToOperationMode)
                        {
                            MessageBoxView messagebox = new MessageBoxView("Lot is not opened yet! Please open the new lot in Job Page!!!");
                            messagebox.ShowDialog();

                            this.eventAggregator.GetEvent<MachineJobPageDisplayEvent>().Publish("");

                            return;
                        }
                    }
                }

                // check maintenance mode pos and out put changes
                if (!opmotorchangeservice.CheckOpMtrStateChange())
                {
                    return;
                }

                // this trigger is to switch to DatalogWafer Page
                this.eventAggregator.GetEvent<MachineStartRunEvent>().Publish("");

                Thread.Sleep(500);
#if (USE_TCP)
                AlarmInfo alarmInfo = new AlarmInfo(-2, 0);
                this.eventAggregator.GetEvent<AlarmUpdateEvent>().Publish(alarmInfo);// reset jam message
                this.machineService.SendCommand(CommandString.CMD_START);

                if (motorProfilelist[0].CardType >= (long)MotorProfileDto.ControllerEnum.ACS_CONTROLLER)
                    this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_SYSTEM), (int)MessageEnum.UPDATE_SYSTEM_START);
#else
            this.controlService.SendCommand(CommandString.CMD_START);
#endif
            }
        }

        private bool CheckOperatorAndEngineeringSwitch()
        {
            if (!bCheckOperatorAndEngineeringSwitch)
            {
                return false;
            }

            if (bStateOperatorAndEngineeringSwitch)
            {
                return false;
            }

            if (CurentUser.m_nAccountType == User.USER_TYPE.USER_OPERATOR && bEngineeringMode)
            {
                bStateOperatorAndEngineeringSwitch = true;
                Stop();
                MessageBoxView msg = new MessageBoxView("User Operator With Engineering Switch ON!\nPlease Set Engineering Switch To OFF.");
                msg.ShowDialog();
                bStateOperatorAndEngineeringSwitch = false;
                return true;
            }
            return false;
        }

        public SGControlStateEnum _ControlState { get; set; }

        public RunModeEnum RunMode
        {
            get { return GetValue(() => RunMode); }
            set { SetValue(() => RunMode, value); }
        }

        private void PLCResetAlarm(int iPLC)
        {
            if (iPLC == 0)
                bLoaderReset = true;
            else if (iPLC == 1)
                bUnloaderReset = true;
        }











       
        
        
        

        #region Public Properties

        public bool bEnableJog = false;

        /// <summary>
        ///     Gets or sets the Group box header.
        /// </summary>
        public bool IsJogMode
        {
            get { return this.GetValue(() => this.IsJogMode); }
            set { this.SetValue(() => this.IsJogMode, value); }
        }

        public string LoadedRecipeName { get; set; }

        /// <summary>
        /// Gets or sets the purge command.
        /// </summary>
        public ICommand PurgeCommand { get; set; }

        /// <summary>
        /// Gets or sets the reset command.
        /// </summary>
        public ICommand ResetCommand { get; set; }

        /// <summary>
        /// Gets or sets the restart command.
        /// </summary>
        public ICommand RestartCommand { get; set; }

        /// <summary>
        /// Gets or sets the start command.
        /// </summary>
        public ICommand StartCommand { get; set; }

        /// <summary>
        /// Gets or sets the stop command.
        /// </summary>
        public ICommand StopCommand { get; set; }

        /// <summary>
        /// is visible all button
        /// </summary>
        public bool isvisiblebutton
        {
            get { return GetValue(() => isvisiblebutton); }
            set { SetValue(() => isvisiblebutton, value); }
        }

        /// <summary>
        /// restart,purge and job button enable
        /// </summary>
        public bool isenabled
        {
            get { return GetValue(() => isenabled); }
            set { SetValue(() => isenabled, value); }
        }

        /// <summary>
        /// start button enable
        /// </summary>
        public bool isstartenabled
        {
            get { return GetValue(() => isstartenabled); }
            set { SetValue(() => isstartenabled, value); }
        }

       

        /// <summary>
        /// operation mode
        /// </summary>
        public int OperationMode
        {
            get { return GetValue(() => OperationMode); }
            set { SetValue(() => OperationMode, value); }
        }

        public bool IsSetupToOperationMode
        {
            get { return GetValue(() => IsSetupToOperationMode); }
            set { SetValue(() => IsSetupToOperationMode, value); }
        }

        #endregion Public Properties

        #region Public Methods and Operators

        /// <summary>
        ///  current Load Recipe name
        /// </summary>
        /// <param name="rcp"></param>
        public void OnLoadedRecipe(Tuple<string, string> rcp)
        {
            if (rcp != null)
            {
                LoadedRecipeName = rcp.Item1;
            }

            if (!IsSecsgemDisable
                && IsSecsgemEnableCommunation) // SecsGem : Enable & communicating. ?? need to check Connected status btwn ui & TiSecsGem ?
            {
                // for RMS, don't prompt restart
                return;
            }

            if (!RunTimeData.IsLotOpened()  // lot is closed
                && RunMode != RunModeEnum.MCIDLE)
            {
                this.Restart();
            }
        }

        public void RejectInput()
        {
            var loadedRecipe = (RecipeData)recipeHandler.GetRecipeData();

            if (!IsSoftLotEnd && !RunTimeData.IsLotOpened())
            {
                MessageBoxView msgbox = new MessageBoxView("Lot is not opened yet.Please open lot for unload function!");
                msgbox.ShowDialog();
                return;
            }

            string strmsg = "";
            strmsg = String.Format("Which Action To Proceed?");
            MessageBoxSelectedEnum UserDecide = DisplayPromptMessageBox(strmsg, MessageBoxTypeEnum.MESSAGE_TYPE_2, "Unload Strip", "Empty Strip");

            switch (UserDecide)
            {
                //Unload Strip
                case MessageBoxSelectedEnum.USER_SELECT_YES:
                    {
                        ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView("Confirm to Unload Strip?");
                        confirmmessagebox.ShowDialog();
                        if (confirmmessagebox.DialogResult == false)
                        {
                            return;
                        }

#if (USE_TCP)
                        this.eventAggregator.GetEvent<MachineButtonPurgeProcessEvent>().Publish("");
                        IsPurgeTrigger = IsSoftLotEnd;
#else
            this.controlService.SendCommand(CommandString.CMD_PURGE);
#endif

                        break;
                    }

                //Empty Strip
                case MessageBoxSelectedEnum.USER_SELECT_NO:
                    {
                        bool bRetry = false;

                        do
                        {
                            bRetry = false;
                            ConfirmMessageBoxView confirmEmessagebox = new ConfirmMessageBoxView("Confirm to Empty Strip?");
                            confirmEmessagebox.ShowDialog();
                            if (confirmEmessagebox.DialogResult == true)
                            {
                                if (!m_UserAccountService.IsUserAccountLoginOK())
                                    bRetry = true;
                                else
                                {
                                    PLCCommand();
                                    machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_CONVEYOR), (int)MessageEnum.EMPTY_STRIP_ACTION);
                                }
                            }
                        } while (bRetry);

                        break;
                    }
            }
        }

        public void AutoRejectInput(string msg)
        {
            var loadedRecipe = (RecipeData)recipeHandler.GetRecipeData();

            if (!IsSoftLotEnd && !RunTimeData.IsLotOpened())
                return;

            MessageBoxView messagebox = new MessageBoxView("Got Command From Host! Machine will Auto Proceed Unload!");
            messagebox.ShowDialog();

#if (USE_TCP)
            this.eventAggregator.GetEvent<MachineButtonPurgeProcessEvent>().Publish("");
            IsPurgeTrigger = IsSoftLotEnd;
#else
            this.controlService.SendCommand(CommandString.CMD_PURGE);
#endif   
        }

        private void PLCCommand()
        {
            plcIni.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, IniConstData.PLC_COMMAND_CODE, "M14");
            plcIni.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, IniConstData.PLC_VALUE_SET, "1");

            this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, 2);
            Thread.Sleep(500);
        }

        private MessageBoxSelectedEnum DisplayPromptMessageBox(string strmsg, MessageBoxTypeEnum MsgType, string YesText = "Yes", string NoText = "No", string CancelText = "Cancel")
        {
            PromptMessageBoxView promptmessagebox = new PromptMessageBoxView(strmsg, MsgType);
            promptmessagebox.YesText = YesText;
            promptmessagebox.NoText = NoText;
            promptmessagebox.CancelText = CancelText;
            promptmessagebox.ShowDialog();
            return (MessageBoxSelectedEnum)promptmessagebox.UserSelected;
        }

        /// <summary>
        /// The reset.
        /// </summary>
        public void Reset()
        {
            ///Testing Code
            ///
            // soft lot end testing !!!! do not delete
             //sendDataTest((int)MessageEnum.GUI_PROMPT_NUM_OF_REEL_COMPLETED,1, true);
             //return;
            //if (!bTestOpendoor)// for debug testing.!!!! do not delete
            //{
            //    sendDataTest((int)CommonSwitch.SWITCH_CUSTOM1, 1);
            //    bTestOpendoor = true;
            //    return;
            //}
            //else
            //{
            //    sendDataTest((int)CommonSwitch.SWITCH_CUSTOM1, 0);
            //    bTestOpendoor = false;
            //    return;
            //}
            ////Testing Code

            if ((RunMode == RunModeEnum.MCRUNJAM) || (RunMode == RunModeEnum.MCINITERROR) || (RunMode == RunModeEnum.MCSTOPPING))
            {
#if (USE_TCP)
                this.machineService.SendCommand(CommandString.CMD_RESET);
                /* string msg = string.Format("{0},{1},{2},{3}",StringMessageConstData.MC_MESSAGE_DISPLAY, (int)MessageEnum.SYSTEM_RESET_PRESSED,0,0);
                 StringMachineMessage message = new StringMachineMessage(msg);
                 this.eventAggregator.GetEvent<MachineMessageReceivedEvent>().Publish(message);*/

                if (motorProfilelist[0].CardType >= (long)MotorProfileDto.ControllerEnum.ACS_CONTROLLER)
                    this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_SYSTEM), (int)MessageEnum.UPDATE_SYSTEM_RESET);

                if (bLoaderReset)
                {
                    bLoaderReset = false;

                    plcIni.IniWriteValue(IniConstData.LOADER_SECTION_NAME, IniConstData.PLC_COMMAND_CODE, "M5");
                    plcIni.IniWriteValue(IniConstData.LOADER_SECTION_NAME, IniConstData.PLC_VALUE_SET, "1");

                    this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, 1);
                
                }
                else if (bUnloaderReset)
                {
                    bUnloaderReset = false;

                    plcIni.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, IniConstData.PLC_COMMAND_CODE, "M5");
                    plcIni.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, IniConstData.PLC_VALUE_SET, "1");

                    this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, 2);
                }

#else
            this.controlService.SendCommand(CommandString.CMD_RESET);
#endif
            }
        }

        /// <summary>
        /// The restart.
        /// </summary>
        public void Restart()
        {
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView("Confirm to restart machine?");
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }
            IsPurgeTrigger = false;
            IsSoftLotEnd = false;
            RestartCmd();
        }

        /// <summary>
        /// send "RESTART" to handler
        /// </summary>
        private void RestartCmd()
        {
            opmotorchangeservice.ResetMcStopList();
            AlarmInfo alarmInfo = new AlarmInfo(-1, 0);
            this.eventAggregator.GetEvent<AlarmUpdateEvent>().Publish(alarmInfo);
            this.machineService.SendCommand(CommandString.CMD_RESTART);
            GlobalSingleton.Instance.getProcessFlow().resetProcessHandshake();

            if (motorProfilelist[0].CardType >= (long)MotorProfileDto.ControllerEnum.ACS_CONTROLLER)
                this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_SYSTEM), (int)MessageEnum.UPDATE_SYSTEM_RESTART);
        }

        /// <summary>
        /// The start.
        /// </summary>
        

        /// <summary>
        /// The stop.
        /// </summary>
        public void Stop()
        {
            if ((RunMode == RunModeEnum.MCSTOPINI) || (RunMode == RunModeEnum.MCSTOPPING) || (RunMode == RunModeEnum.MCSTOPRUN))
            {
                return;
            }
#if (USE_TCP)
            this.machineService.SendCommand(CommandString.CMD_STOP);
#else
           this.controlService.SendCommand(CommandString.CMD_STOP);
#endif
            if (motorProfilelist[0].CardType >= (long)MotorProfileDto.ControllerEnum.ACS_CONTROLLER)
                this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_SYSTEM), (int)MessageEnum.UPDATE_SYSTEM_STOP);
        }

        /// <summary>
        /// Get Run mode Status
        /// </summary>
        /// <param name="runmode"></param>
        public void OnRunModeStatus(RunModeEnum runmode)
        {
            RunMode = runmode;
            UpdateButtonState();
            //if ((runmode == RunModeEnum.MCINITIALIZING) || (runmode == RunModeEnum.MCRUNNING))
            //{
            //    SetButtonEnable(false);
            //    //MainControlButtonsData.SetButtonEnabled(false);
            //}
            //else if ((runmode < RunModeEnum.MCINITIALIZED) || (runmode == RunModeEnum.MCINITERROR) /*|| (runmode == RunModeEnum.MCSTOPINI)*/)
            //{
            //    SetButtonEnable(false);
            //    //isstartenabled = true;
            //    //MainControlButtonsData.SetButtonEnabled(false);
            //    MainControlButtonsData.StartButton.IsEnabled = true;
            //}
            //else
            //{
            //    SetButtonEnable(true);
            //    //MainControlButtonsData.SetButtonEnabled(true);
            //}
        }

        /// <summary>
        /// Get Run mode Status
        /// </summary>
        /// <param name="runmode"></param>
        public void OnOperationModeStatus(int mode)
        {
            OperationMode = mode;
        }

        public void OnSetupToTaskOperation(bool mode)
        {
            IsSetupToOperationMode = mode;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="runmode"></param>
        public void OnMachineMainButtonStatus(string status)
        {
            if (status == "Enable")
            {
                //SetButtonEnable(true);
                MainControlButtonsData.SetButtonEnabled(true);
                isDoorSwitchedOpened = false;
                UpdateButtonState();
            }
            else
            {
                //SetButtonEnable(false);
                MainControlButtonsData.SetButtonEnabled(false);
                isDoorSwitchedOpened = true;
                UpdateButtonState();
            }
        }

        /// <summary>
        /// Start hardware button
        /// </summary>
        /// <param name="msg"></param>
        public void OnStart(string msg)
        {
            this.Start();
        }

        /// <summary>
        /// Stop hardware button
        /// </summary>
        /// <param name="msg"></param>
        public void OnStop(string msg)
        {
            this.Stop();
        }

        /// <summary>
        /// Reset hardware button
        /// </summary>
        /// <param name="msg"></param>
        public void OnReset(string msg)
        {
            this.Reset();
        }

        /// <summary>
        /// Restart button
        /// </summary>
        /// <param name="msg"></param>
        public void OnRestart(string msg)
        {
            this.RestartCmd();
        }

        /// <summary>
        /// NoMaterial Mode
        /// </summary>
        /// <param name="str"></param>
        public void NoMaterialMode(bool bnomaterial)
        {
            IsNoMaterialMode = bnomaterial;
            isvisiblebutton = !IsNoMaterialMode;
        }

        /// <summary>
        /// Secsgrem Enable communication status
        /// </summary>
        /// <param name="isconnect"></param>
        private void OnSecsGemEnableCommStatus(Tuple<bool, bool> secsgedata)
        {
            IsSecsgemEnableCommunation = secsgedata.Item1;
            IsSecsgemDisable = secsgedata.Item2;
        }

        /// <summary>
        /// User Log In change trigger event
        /// </summary>
        /// <param name="sublist"></param>
        public void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            CurentUser = Datalist.Item1;
            //if (RunMode == RunModeEnum.MCIDLE)
            //{
            //    return;
            //}
            //SetButtonEnable(isstartenabled);
            //SetButtonEnable(MainControlButtonsData.StartButton.IsEnabled);

            if (CheckOperatorAndEngineeringSwitch())
                return;

            UpdateButtonState();
        }

        public void UpdateButtonState()
        {
            MainControlButtonsData.StartButton.IsEnabled =
                (RunMode != RunModeEnum.MCINITIALIZING && RunMode != RunModeEnum.MCRUNNING) &&
                !isDoorSwitchedOpened;

            MainControlButtonsData.RestartButton.IsEnabled =
                (RunMode != RunModeEnum.MCINITIALIZING && RunMode != RunModeEnum.MCRUNNING) &&
                (RunMode >= RunModeEnum.MCINITIALIZED && RunMode != RunModeEnum.MCINITERROR) &&
                (CurentUser.m_nAccountType >= User.USER_TYPE.USER_ENGINEER) &&
                !isDoorSwitchedOpened;

            MainControlButtonsData.RejectInputButton.IsEnabled =
                (RunMode != RunModeEnum.MCINITIALIZING && RunMode != RunModeEnum.MCRUNNING) &&
                (RunMode >= RunModeEnum.MCINITIALIZED && RunMode != RunModeEnum.MCINITERROR) &&
                (CurentUser.m_nAccountType >= PurgeButtonUserLevel) &&
                !isDoorSwitchedOpened;

            MainControlButtonsData.JogButton.IsEnabled =
               (RunMode != RunModeEnum.MCINITIALIZING && RunMode != RunModeEnum.MCRUNNING) &&
               (RunMode >= RunModeEnum.MCINITIALIZED && RunMode != RunModeEnum.MCINITERROR) &&
               (CurentUser.m_nAccountType >= User.USER_TYPE.USER_ENGINEER) &&
               !isDoorSwitchedOpened;
        }

        /// <summary>
        ///
        /// </summOnMachineControlMessageReceivedary>
        /// <param name="lp"></param>
        public void OnMachineControlMessageReceived(int wp)
        {
            if (wp == (int)MessageConstantData.CONTROL_MSG_ENUM.CTRL_INITPARAMS_DONE)
            {
                //isstartenabled = true;
                //MainControlButtonsData.StartButton.IsEnabled = true;
                UpdateButtonState();
            }
            else if (wp == (int)MessageConstantData.CONTROL_MSG_ENUM.CTRL_RESTART_DONE)
            {
                if (RunMode == RunModeEnum.MCIDLE)
                {
                    return;
                }
                //MainControlButtonsData.RestartButton.IsEnabled = CurentUser.m_nAccountType >= User.USER_TYPE.USER_ENGINEER ? true : false;
                UpdateButtonState();
            }
        }

        /// <summary>
        /// OnAlarmUpdate
        /// </summary>
        /// <param name="alarmInfo"></param>
        public void OnAlarmUpdate(AlarmInfo alarmInfo)
        {
            bEngineeringMode = alarmInfo.State == 1 ? true : false;

            if (CheckOperatorAndEngineeringSwitch())
                return;
        }

        public void sendDataTest(int wp, int lp, bool bGeneralMsg = false)// for debug testing
        {
            PostMessageDisplay msg = new PostMessageDisplay();
            if(bGeneralMsg)
            {
                msg.MsgNo = MessageConstantData.WM_ON_GENERAL_MESSAGE;
            }
            else
            {
                msg.MsgNo = MessageConstantData.WM_ON_SWITCH_DOWN;
            }
            msg.wp = wp;
            msg.lp = lp;
            msg_q.Enqueue(msg);
            if (bGeneralMsg)
            {
                this.eventAggregator.GetEvent<MachineMessageDisplayEvent>().Publish(msg_q);
            }
            else
            {
                this.eventAggregator.GetEvent<MachineMessageOthersDisplayEvent>().Publish(msg);
            }
        }
           /// <summary>
        /// End Lot Completed event
        /// </summary>
        /// <param name="str"></param>
        private void OnEndLotCompleted(bool bSoftLotEnd)
        {
            IsSoftLotEnd = bSoftLotEnd;
            IsPurgeTrigger = false;
        }

        private void OnPurgeCompleted(string str)
        {
            IsPurgeTrigger = false;
        }

        public void OnControlStateChange(SGControlStateEnum enumControl)
        {
            this._ControlState = enumControl;
        }
        #endregion Public Methods and Operators
    }
    public struct LpMiscID_Test// for testing
    {
        /// <summary>
        /// 1st byte
        /// </summary>
        public int Option { get; set; }

        /// <summary>
        /// 2nd byte
        /// </summary>
        public int App { get; set; }

        /// <summary>
        /// 4th byte
        /// </summary>
        public int Run { get; set; }

        public LpMiscID_Test(int option, int app, int run)
            : this()
        {
            Option = option;
            App = app;
            Run = run;
        }
    }
}