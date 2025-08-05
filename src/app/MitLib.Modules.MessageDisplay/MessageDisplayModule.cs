namespace MitLib.Modules.MessageDisplay
{
    using Infrastructure.Models;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Modularity;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.DataEnum;
    using MitLib.Infrastructure.Enums;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Initialization;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.PackageDatas;
    using MitLib.Infrastructure.SharedMem.Data;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.Data;
    using MitLib.InfrastructureModules.DataConstant;
    using MitLib.InfrastructureModules.DataModuleEnum;
    using MitLib.InfrastructureModules.Events;
    using MitLib.Infrastructure.Behavior;
    using MitLib.Modules.UserAccount.Interfaces;
    using MitLib.Modules.WaferMap.Interfaces;
    using MitLib.Utility.IniFiles;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.IO;
    using System.Threading;
    using System.Windows.Forms;
    using System.Windows.Threading;
    using Utility;
    using WaferMap.Data;
    using MitLib.InfrastructureModules.DataRunId;
    using System.Windows;
    using MitLib.Infrastructure;
    using System.ComponentModel;
    using MitLib.Infrastructure.PathConfigs;
    using System.Collections.Concurrent;
    using GlobalSingleton;
    using System.Windows.Input;
    using MitLib.Modules.SecsGem.Events;
    
    [CustomModuleExport(typeof(MessageDisplayModule), ModuleNameEnum.InfraModuleNames)]
    public class MessageDisplayModule : IModule
    {
        #region Field
        private bool IsSoftLotEnd = false;
        private bool bEnter = false;
        private Mutex muxProcessMsgBox = new Mutex();

        private RunModeEnum mRunMode = RunModeEnum.MCIDLE;

        private bool bMessageDisplay = false;
        // Config info
        private readonly IUserAccountService m_UserAccountService;

        private readonly IRegionManager regionManager;
        private readonly IWaferFactoryService m_waferconversionservice;
        private readonly ISharedMemService m_sharedMemService;

        private PackageData _loadedPkg;

        private const int ACTIVATE = 1;
        private const int DEACTIVATE = 0;
        private const int CLOSE = 1;
        private const int OPEN = 0;

        private bool IsSecsgemEnableCommunation = false;
        private bool IsSecsgemConnected = false;

        private RunId run = new RunId();
        private IniFile plcIni = new IniFile(IniConstData.PLC_INI);

        private bool IsDisplayStatusBoxRelocated = false;
        private readonly double DISPLAY_DIALOG_STATUS_X = 710.0;
        private readonly double DISPLAY_DIALOG_STATUS_Y = 630.0;

        private string strCurrentCmd;
        struct stProgressMsg {
            public string displayMsg;
            public int replyId;
        };

        /// Lookup table
        /// <summary>
        ///  CommandString, stProgressMsg Lookup table
        ///  - update this table for future close loop handling
        /// </summary>
        readonly Dictionary<string, stProgressMsg> progressMsg = new Dictionary<string, stProgressMsg> 
        { 
            // item#1
            { 
                CommandString.CMD_INITPARAMETERS, 
                new stProgressMsg 
                { 
                    displayMsg = "Machine is Initializing Parameters.Please Wait.....", 
                    replyId = (int)MessageConstantData.CONTROL_MSG_ENUM.CTRL_INITPARAMS_DONE 
                }
            },
 
            // item#2
            { 
                CommandString.CMD_RESTART, 
                new stProgressMsg
                { 
                    displayMsg = "Machine is Restarting.Please Wait.....", 
                    replyId = (int)MessageConstantData.CONTROL_MSG_ENUM.CTRL_RESTART_DONE 
                }
            }, 
            
            // item#3
            { 
                CommandString.CMD_OPENLOT, 
                new stProgressMsg
                {
                    displayMsg = "Machine is Opening Lot.Please Wait.....", 
                    replyId = (int)MessageConstantData.CONTROL_MSG_ENUM.CTRL_OPEN_LOT_COMPLETE 
                }
            }
        };

        /// <summary>
        /// Custom Messages for progress bar
        /// </summary>
        readonly Dictionary<string, string> CustomProgressMsg = new Dictionary<string, string> 
        { 
            // item#1
            { 
                CommandString.CMD_NETWORK_WAIT_HOST, "Machine is Waiting for Network Host Reply.Please Wait....."
            }
        };

        private readonly Dictionary<char, string> _dictFailCodeTxt = new Dictionary<char, string>
                                            { 
                                                { 'A', "Die Match" }, 
                                                { 'B', "Fiducial" }, 
                                                { 'C', "Unit Edge 1" }, 
                                                { 'D', "Unit Edge 2" }, 
                                                { 'E', "Cap 2 Unit Edge 1" }, 
                                                { 'F', "Cap2 Unit Edge 2" }, 
                                                { 'G', "AP" }, 
                                                { 'H', "OCR" }, 
                                                { 'I', "2DID" }, 
                                                { 'J', "Misallignment" }, 
                                                { 'K', "scratches" }, 
                                                { 'L', "Chip" }, 
                                                { 'M', "Top Contamination" }, 
                                                { 'N', "TM Expose Copper cap1" }, 
                                                { 'O', "Top Mold Void" },
                                                { 'Q', "Edge Contam" }, 
                                                { 'R', "TM Expose Copper cap2" }, 
                                            };

        private readonly Dictionary<CommonSwitch, SYSTEM_WARNING> dictSwitchWarnId = new Dictionary<CommonSwitch, SYSTEM_WARNING>
        {
              { CommonSwitch.SWITCH_DOOR, SYSTEM_WARNING.SYSTEM_DOOR_OPEN_WARN },
              { CommonSwitch.SWITCH_ESTOP,SYSTEM_WARNING.SYSTEM_ESTOP_ACTIVATE_WARN },
              { CommonSwitch.SWITCH_VACUUM, SYSTEM_WARNING.SYSTEM_VACUUM_LOW_WARN },
              { CommonSwitch.SWITCH_AIR, SYSTEM_WARNING.SYSTEM_AIR_LOW_WARN },
              { CommonSwitch.SWITCH_CURTAIN, SYSTEM_WARNING.SYSTEM_CURTAIN_ACTIVATE_WARN },
              { CommonSwitch.SWITCH_ENGINEERING, SYSTEM_WARNING.SYSTEM_ENGINEERING_MODE_ACTIVATE_WARN },
              { CommonSwitch.SWITCH_CUSTOM1, SYSTEM_WARNING.SYSTEM_DOOR1_FRONT_OPEN_WARN },
              //{ CommonSwitch.SWITCH_CUSTOM2, SYSTEM_WARNING.SYSTEM_DOOR2_REAR_OPEN_WARN },
              //{ CommonSwitch.SWITCH_CUSTOM3, SYSTEM_WARNING.SYSTEM_DOOR3_REAR_LEFT_SIDE_OPEN_WARN },
              //{ CommonSwitch.SWITCH_CUSTOM4, SYSTEM_WARNING.SYSTEM_DOOR4_FRONT_LEFT_SIDE_OPEN_WARN},
              //{ CommonSwitch.SWITCH_CUSTOM5, SYSTEM_WARNING.SYSTEM_DOOR5_FRONT_RIGHT_OPEN_WARN},
              //{ CommonSwitch.SWITCH_CUSTOM6, SYSTEM_WARNING.SYSTEM_DOOR6_REAR_BOTTOM_OPEN_WARN}
                    
        };

        // list of switch with active low logic
        private readonly int[] arrActiveLowSwitch = new int[]
        {
            (int)CommonSwitch.SWITCH_VACUUM,
            (int)CommonSwitch.SWITCH_AIR,
            (int)CommonSwitch.SWITCH_DOOR,
            (int)CommonSwitch.SWITCH_CURTAIN,
        };

        // list of switch trigger to auto stop machine
        // <Switch, Activated state>
        private Dictionary<int, bool> dictAutoMcStopSwitch = new Dictionary<int, bool>
        {
            { (int)CommonSwitch.SWITCH_DOOR, false },
            { (int)CommonSwitch.SWITCH_ESTOP, false },
            { (int)CommonSwitch.SWITCH_VACUUM, false },
            { (int)CommonSwitch.SWITCH_AIR, false },
            { (int)CommonSwitch.SWITCH_CURTAIN, false },
            //(int)CommonSwitch.SWITCH_ENGINEERING, false },

            //  add 10 customized switch
            { (int)CommonSwitch.SWITCH_CUSTOM1, false },  // SYSTEM_IP_DOOR1_UPPER_FRONT_OPEN

             /*

            { (int)CommonSwitch.SWITCH_CUSTOM2, false },  // SYSTEM_IP_DOOR2_LOWER_FRONT_OPEN
            { (int)CommonSwitch.SWITCH_CUSTOM3, false },  // SYSTEM_IP_DOOR3_REAR_LEFT_OPEN
            { (int)CommonSwitch.SWITCH_CUSTOM4, false },  // SYSTEM_IP_DOOR4_FRONT_LEFT_OPEN
            { (int)CommonSwitch.SWITCH_CUSTOM5, false },  // SYSTEM_IP_DOOR5_FRONT_RIGHT_OPEN
            { (int)CommonSwitch.SWITCH_CUSTOM6, false },  // SYSTEM_IP_DOOR6_REAR_BOTTOM_OPEN
            { (int)CommonSwitch.SWITCH_CUSTOM7, false },  // spare
            { (int)CommonSwitch.SWITCH_CUSTOM8, false },  // spare
            { (int)CommonSwitch.SWITCH_CUSTOM9, false },  // spare
            { (int)CommonSwitch.SWITCH_CUSTOM10, false } // SYSTEM_GROUND_MASTER_ALARM (Option)
            //{ (int)CommonSwitch.SWITCH_SYSTEM, false },
            //{ (int)CommonSwitch.SWITCH_DOOR_LOCK, false },


            */
        };
        

        /// <summary>
        ///     The log.
        /// </summary>
        private readonly ILogger log = LogManager.GetLogger<MessageDisplayModule>();

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        /// <summary>
        /// machine service
        /// </summary>
        private readonly IMachineService machineService;
        private IniFile mitviewerbinIni = new IniFile(IniConstData.MITVIEWER_BINCODE_INI);
        private IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);
        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
        private bool m_bSecsGemAutoConnect = false;
        private bool m_bSecsGemCapable = false;
        private string LoadedPackageName = "";
        private bool bSecsgemFailRejectWafer = false;
        private bool bDisableButton = false;
        private bool m_bIsShowingProgress = false;
        private bool m_bSelectFirstDieToPickIsEnable = false;
        private bool m_bSelectFirstDieToPickPassword = false;
        private bool m_bAutoStartUponStop = false;
        private PathConfig mapPathConfig = new PathConfig();

        private WaferInfoStatus waferinfo = new WaferInfoStatus();
        private WaferInfoStatus rejecttrayinfo = new WaferInfoStatus();
        private WaferInfoStatus outputtrayinfo = new WaferInfoStatus();
        private ProgressStatusWindow m_progressWnd;
        private ProgressBarView progressBar = null;
        private InformTypeMessageBoxView InformTypeMessage = null;

        private DispatcherTimer progressBarTimeOutTimer = new DispatcherTimer { Interval = System.TimeSpan.FromSeconds(10), IsEnabled = false };
        enum TNR_APP
        {
            TAPE_POS,
            POCKET_POS,
            INTAPE,
            EMPTY,
            OUT_OF_POCKET,
            POSTSEAL_1,
            POSTSEAL_2,
            INKDOT,
            OUT_OF_POCKET_PRE,
        }

        private readonly Dictionary<TNR_APP, string> TnRAppNames = new Dictionary<TNR_APP, string>
            {
                {TNR_APP.TAPE_POS, "Tape Position" },
                {TNR_APP.POCKET_POS, "Pocket Position" },
                {TNR_APP.INTAPE, "In Tape" },
                {TNR_APP.EMPTY, "Empty Pocket" },
                {TNR_APP.OUT_OF_POCKET, "Out-Of-Pocket" },
                {TNR_APP.POSTSEAL_1, "Post Seal #1" },
                {TNR_APP.POSTSEAL_2, "Post Seal #2" },
                {TNR_APP.INKDOT, "Ink Dot" },
                {TNR_APP.OUT_OF_POCKET_PRE, "Out-Of-Pocket Pre" }
            };
        private string m_MapViewerMapPath = "";

        private readonly IMachineDataService<MotorProfileDto> _profileservice;
        public IList<MotorProfileDto> motorProfilelist { get; private set; }

        #endregion Field

        [ImportingConstructor]
        public MessageDisplayModule(IRegionManager _regionManager, IEventAggregator _eventAggregator,
            IMachineDataService<MotorProfileDto> profileservice,
            IUserAccountService useraccountservice, IMachineService _machineService, IWaferFactoryService waferconversionservice, ISharedMemService _sharedMemService)
        {
            m_UserAccountService = useraccountservice;
            this.regionManager = _regionManager;
            m_waferconversionservice = waferconversionservice;
            machineService = _machineService;
            m_sharedMemService = _sharedMemService;
            eventAggregator = _eventAggregator;
            _profileservice = profileservice;

            List<MotorProfileDto> motorprofilelist = new List<MotorProfileDto>();
            motorProfilelist = _profileservice.FindAll();

            eventAggregator.GetEvent<InitializationDoneEvent>().Subscribe(OnInitializationDone, ThreadOption.UIThread);
            eventAggregator.GetEvent<SecsGemRemoteCmdReceivedEvent>().Subscribe(OnReceiveRemotecommand, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineMessageDisplayEvent>().Subscribe(this.OnShowMessageBox, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineMessageOthersDisplayEvent>().Subscribe(this.OnOthersProcess, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineMessageUpdateDisplayEvent>().Subscribe(this.OnUpdateDisplay, ThreadOption.UIThread);
            eventAggregator.GetEvent<MMFWaferInfoStatusEvent>().Subscribe(this.OnWaferInfoData, ThreadOption.UIThread);
            eventAggregator.GetEvent<RecipeLoadedEvent>().Subscribe(OnRecipeLoaded, ThreadOption.UIThread);
            eventAggregator.GetEvent<SecsgemConnectStatusEvent>().Subscribe(OnSecsGemConnectStatus, ThreadOption.UIThread);
            eventAggregator.GetEvent<SecsGemEnableCommStatusEvent>().Subscribe(OnSecsGemEnableCommStatus, ThreadOption.UIThread);
            eventAggregator.GetEvent<SecsGemWaferMapAutoDownloadedEvent>().Subscribe(OnWaferMapDownloadedFromHost, ThreadOption.UIThread);
            eventAggregator.GetEvent<SecsGemWaferMapAutoUploadedEvent>().Subscribe(OnWaferMapUploadedToHost, ThreadOption.UIThread);
            eventAggregator.GetEvent<DataLogLoadedPackageDisplayEvent>().Subscribe(OnSelectedPkgToDisplay, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeUpdated, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineButtonPurgeProcessEvent>().Subscribe(OnPurgeButtonProcess, ThreadOption.UIThread);
            eventAggregator.GetEvent<AlarmIDMissingEvent>().Subscribe(OnAlarmIDMissing, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineControlMessageDisplayEvent>().Subscribe(OnControlMessageDisplay, ThreadOption.UIThread);
            eventAggregator.GetEvent<RecipePPSelectLoadDoneEvent>().Subscribe(ResetCustomMessageProgressBar, ThreadOption.UIThread);
            eventAggregator.GetEvent<AutoLoadStripMapEvent>().Subscribe(AutoGetSameMapFile, ThreadOption.UIThread);

            progressBarTimeOutTimer.Tick += ProgressBarTimeOutTimer_Elapsed;

            m_bSecsGemAutoConnect = configIni.GetBool("SECSGEM", "AutoConnect", "1", true);
            m_bSecsGemCapable = configIni.GetBool("SECSGEM", "SecsGemCapable", "1", true);
            bSecsgemFailRejectWafer = configIni.GetBool(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "SecsgemFailRejectWafer", "No");

            m_bSelectFirstDieToPickIsEnable = configIni.GetBool(IniConstData.WAFER_TABLE_SECTION_NAME, "Option User Pick Start Die", "No", true);
            m_bSelectFirstDieToPickPassword = configIni.GetBool(IniConstData.WAFER_TABLE_SECTION_NAME, "Password Control For User Pick Start Die", "Yes", true);
           
            IsDisplayStatusBoxRelocated = DetermineDisplayStatusBoxRelocation();

            m_MapViewerMapPath = GetMapViewermapPath();
        }

        #region Interface Implementation

        /// <summary>
        /// The initialize.
        /// </summary>
        public void Initialize()
        {
        }

        #endregion Interface Implementation
        #region Private Methods and Operators

        #region Event Subscriber

        private void OnInitializationDone(bool input)
        {
            UploadMapDataForBackup();
        }

        private void UploadMapDataForBackup()
        {
            if (RunTimeData.IsLotOpened())
            {
                BackupExistingMapFile();
                UploadNetworkWaferMap();
            }
        }

        public void BackupExistingMapFile()
        {
            string csPath = GetUploadMapFilePath();
            if (String.IsNullOrEmpty(csPath))
            {
                return;
            }

            string filename = GetDestFileName(csPath, true, false);
            if (String.IsNullOrEmpty(filename))
            {
                return;
            }

            string desfilename = filename.Replace(".fbm", "_backup.fbm");
            if (File.Exists(filename))
            {
                CopyFile(filename, desfilename, true);
            }
            // backup customer map
            string customerExt = m_waferconversionservice.GetCustomerMapExtension();
            if (customerExt == ".fbm")
            {
                // mit file. no need to backup
                return;
            }

            if (customerExt.Contains("."))
            {
                // remove dot from extension
                customerExt = customerExt.Replace(".", "");
            }

            string custexet = String.Format(".{0}", customerExt);
            string backupext = String.Format("_Backup.{0}", customerExt);
            var custfile = filename.Replace(".fbm", custexet);
            string custdesfilename = filename.Replace(".fbm", backupext);

            // if exist <waferid>.ext, backup a copy under <waferid>_backup.ext
            if (File.Exists(custfile))
            {
                // backup customer file
                CopyFile(custfile, custdesfilename, true);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        private void OnAlarmIDMissing(int id)
        {
            string msg = String.Format("Missing Alarm:Alarm Id [{0}] is not inside the MitJamInfoDB.mdb Database!Please check Jam Database!", id);
            DisplayMessageBox(msg);
        }

        /// <summary>
        /// Remote Command Process
        /// </summary>
        /// <param name="remotecommandname"></param>
        private void OnReceiveRemotecommand(string remotecommandname)
        {
            if (remotecommandname == RemoteCommandString.RMD_START)
            {
                this.OnStartCtr();
                this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.RmtCmdAcceptEvent);
            }
            else if (remotecommandname == RemoteCommandString.RMD_STOP)
            {
                this.OnStopCtr();
                this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.RmtCmdAcceptEvent);
            }
            else if (remotecommandname == RemoteCommandString.RMD_RESET)
            {
                this.OnResetCtr();
                this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.RmtCmdAcceptEvent);
            }
        }

        private void OnWaferInfoData(Tuple<WaferInfoStatus, WaferInfoStatus, WaferInfoStatus> _waferinfo)
        {
            waferinfo           = _waferinfo.Item1;
            rejecttrayinfo      = _waferinfo.Item2;
            outputtrayinfo      = _waferinfo.Item3;
        }

        /// <summary>
        /// recipe loaded
        /// </summary>
        /// <param name="module">
        /// </param>
        private void OnRecipeLoaded(Tuple<string, string> recipe)
        {
            if (recipe == null)
            {
                return;
            }
            LoadedPackageName = recipe.Item2;
        }

        private void OnPurgeButtonProcess(string str)
        {
            this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_GANTRY_TABLE), (int)MessageEnum.REJECT_WAFER);
        }

        /// <summary>
        /// Secsgem Connect status
        /// </summary>
        /// <param name="isconnect"></param>
        private void OnSecsGemConnectStatus(bool isconnect)
        {
            IsSecsgemConnected = isconnect;
        }

        /// <summary>
        /// copy file
        /// </summary>
        /// <param name="srcFile"></param>
        /// <param name="destFile"></param>
        /// <returns></returns>
        private bool CopyFile(string srcFile, string destFile, bool overwrite = false, bool promptIfFail = false)
        {
            try
            {
                File.Copy(srcFile, destFile, overwrite);
            }
            catch (IOException copyError)
            {
                this.Log().Error("CopyFile() : " + copyError.Message);

                //Console.WriteLine(copyError.Message);
                if (promptIfFail)
                {
                    string msg = String.Format("{0}!\nPlease Check File!", copyError.Message);
                    this.Log().Info(msg);
                    MessageBoxView msgbox = new MessageBoxView(msg);
                    msgbox.ShowDialog();
                }

                return false;
            }

            return true;
        }

        /// <summary>
        /// Secsgrem Enable communication status
        /// </summary>
        /// <param name="isconnect"></param>
        private void OnSecsGemEnableCommStatus(Tuple<bool, bool> secsgedata)
        {
            IsSecsgemEnableCommunation = secsgedata.Item1;
        }

        private void OnWaferMapDownloadedFromHost(Tuple<string, int> msgdata)
        {
            string csMapFile = msgdata.Item1;
            int nModuleId = msgdata.Item2;

            string ModuleName;
            if (nModuleId == run.Id(RunClasses.RUN_CLASS_REJECT_TRAY))
                ModuleName = "Reject";
            else if (nModuleId == run.Id(RunClasses.RUN_CLASS_OUTPUT_TRAY))
                ModuleName = "Output";
            else
                ModuleName = "Input";

            string csWaferID = runtimeIni.GetString(IniConstData.BARCODE_SECTION_NAME, IniConstData.BARCODE_ID, "");

            string csSecsGemDownloadPath = mapPathConfig.secsgemDownloadMapPath;
            //
            ///
            if ((csMapFile == "FAILED") || (csMapFile == "TIMEOUT"))
            {
                string msgPrompt = bSecsgemFailRejectWafer
                                    ? String.Format("Download Map From Secsgem Failed!\nPlease choose to Retry or Reject the Wafer?")
                                    : String.Format("Download Map From Secsgem Failed!\nPlease choose to retry or manual load Map File?");

                bool bRetry = bSecsgemFailRejectWafer
                                ? ShowRejectWaferDisplayBox(msgPrompt, nModuleId)
                                : ShowManualLoadmapDisplayBox(msgPrompt, nModuleId);

                if (bRetry)
                {
                    SendSecsgemDownloadMapFromHost(csWaferID);
                }

                return;
            }

            /// Download success
            //Convert full map from D:\SecsGemMapData\LotXXXX\ to D:\Machine\MapData\UserMap
            if (WriteWaferMapFileInfo(1, ModuleName, csMapFile))
            {
                // success
                NewMapFileLoaded(); // inform ocr reader module new map file loaded
            }
            else
            {
                //csMapFile = csSecsGemDownloadPath + csWaferID + MitMap.MitMapExt;
                string msgPrompt = bSecsgemFailRejectWafer
                                    ? String.Format("Error loading map file {0} through SecsGem!\nPlease choose to Retry or Reject the Wafer?", csMapFile)
                                    : String.Format("Error loading map file {0} through SecsGem!\nPlease choose to retry or manual load Map File?", csMapFile);

                bool bRetry = bSecsgemFailRejectWafer
                                ? ShowRejectWaferDisplayBox(msgPrompt, nModuleId)
                                : ShowManualLoadmapDisplayBox(msgPrompt, nModuleId);

                if (bRetry)
                {
                    SendSecsgemDownloadMapFromHost(csWaferID);
                }
            }
        }

        private void OnWaferMapUploadedToHost(Tuple<string, int> msgdata)
        {
            int ModuleId = msgdata.Item2;
            if (msgdata.Item1 != "FAILED")
            {
                //this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.WaferMapUploadEvent);
                this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_WAFER_TABLE), (int)MessageEnum.ABORT_UPLOAD_WAFER_MAP_FILE);
            }
            else
            {
                WaferTableFailedToUploadMapFile();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="loadedPackageObj"></param>
        private void OnSelectedPkgToDisplay(object loadedPackageObj)
        {
            _loadedPkg = loadedPackageObj as PackageData;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runmode"></param>
        private void OnRunModeUpdated(RunModeEnum runmode)
        {
            eventAggregator.GetEvent<MachineMainDiplayUpdateEvent>().Publish(new Tuple<bool, string>(false, "MACHINE IS STOPPING..."));
            mRunMode = runmode;
            if (runmode == RunModeEnum.MCINITIALIZING)
            {
                m_bAutoStartUponStop = false;

                if (bMessageDisplay)
                {
                    return;
                }
                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.MACHINE_INITIALISING, 1);
                DisplayStatus(true, true, "Machine Initialisation in progress.\nPlease wait....");
            }
            else if (runmode == RunModeEnum.MCSTOPINI || runmode == RunModeEnum.MCINITIALIZED || runmode == RunModeEnum.MCINITERROR)
            {
                this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.MACHINE_INITIALISING, 0);
                DisplayStatus(false, false, null);
            }
            else if (runmode == RunModeEnum.MCSTOPRUN)
            {
                if (m_bAutoStartUponStop)
                {
                    this.OnStartCtr();
                }
            }
            else if (runmode == RunModeEnum.MCRUNNING)
            {
                m_bAutoStartUponStop = false;
            }
        }

        #endregion Event Subscriber

        private bool DetermineDisplayStatusBoxRelocation()
        {
            double screen_size_X = 0.0;
            double screen_size_Y = 0.0;

            screen_size_X = System.Windows.SystemParameters.PrimaryScreenWidth;
            screen_size_Y = System.Windows.SystemParameters.PrimaryScreenHeight;

            if ((screen_size_X >= 1250) && (screen_size_X <= 1280) &&
                (screen_size_Y >= 1020) && (screen_size_Y <= 1050))
                return true;

            return false;
        }

        private void OnShowMessageBox(ConcurrentQueue<PostMessageDisplay> msg_q)
        {
            if (msg_q.Count == 0)
                return;
            if (!bEnter)
            {
                bEnter = true;
                while (msg_q.Count != 0)
                {
                    PostMessageDisplay msg;
                    if (msg_q.TryDequeue(out msg))
                    {
                        //Console.WriteLine("OnShowMessageBox msg_q.Count= {3} msg={0},wp={1},lp={2}", msg.MsgNo, msg.wp, msg.lp, msg_q.Count);
                        muxProcessMsgBox.WaitOne();

                        ProcessMessageBox(msg);

                        muxProcessMsgBox.ReleaseMutex();
                    }
                }
                bEnter = false;
            }
        }
        private void ProcessMessageBox(PostMessageDisplay msg)
        {
            if (msg == null)
            {
                this.Log().Debug("ProcessMessageBox() function has (msg == null)");
                return;
            }
            if (msg.MsgNo == MessageConstantData.WM_ON_GENERAL_MESSAGE)
            {
                //
                if (!UpdateMessageData(msg.wp, msg.lp))
                {
                    if (progressBar != null)
                    {
                        progressBar.Close();
                        progressBar = null;
                        progressBarTimeOutTimer.Stop();
                    }
                    DisplayStatus(false, false, null);
                    // not yet process message, use below routine to process 
                    bMessageDisplay = true;

                    DisplayMessageData(msg.wp, msg.lp);
                    bMessageDisplay = false;
                    //OnRunModeUpdated(mRunMode);
                }
            }
        }
        private void OnOthersProcess(PostMessageDisplay msg)
        {
            if (msg.MsgNo == MessageConstantData.WM_THIRDPARTY_MESSAGE)
            {
                if (msg.lp == (int)MessageConstantData.WM_DATALOG_OPERATOR_PROCESS_BEGIN)
                {
                    DisplayMessageBox("Operator Process Begin");
                }
                return;
            }
            else if (msg.MsgNo == MessageConstantData.WM_ON_SWITCH_DOWN)
            {
                if (msg.wp == (int)CommonSwitch.SWITCH_SYSTEM)
                {
                    return;
                }
                SwitchToMachineButton(msg);
                return;
            }
            else if (msg.MsgNo == MessageConstantData.WM_ON_JAM_RESET)
            {
                return;
            }
            else if (msg.MsgNo == MessageConstantData.WM_ON_OPEN_LOT_COMPLETE)
            {
                // !! Add handling HERE !!!
                return;
            }
            else if (msg.MsgNo == MessageConstantData.WM_ON_CLOSE_LOT_COMPLETE)
            {
                IsSoftLotEnd = false;
                OnStopCtr();
                this.eventAggregator.GetEvent<EndLotCompletedEvent>().Publish(false);
                return;
            }
            else if (msg.MsgNo == MessageConstantData.WM_ON_CONTROL_MESSAGE)
            {
                switch (msg.wp)
                {
                    case (int)MessageConstantData.CONTROL_MSG_ENUM.CTRL_ALL_RUNS_RDY:
                    case (int)MessageConstantData.CONTROL_MSG_ENUM.CTRL_INITPARAMS_DONE:
                    case (int)MessageConstantData.CONTROL_MSG_ENUM.CTRL_RESTART_DONE:
                    case (int)MessageConstantData.CONTROL_MSG_ENUM.CTRL_OPEN_LOT_COMPLETE:
                        {
                            MessageConstantData.CONTROL_MSG_ENUM eCtrlMsg = (MessageConstantData.CONTROL_MSG_ENUM)msg.wp;

                            this.Log().DebugFormat("Received Reply From Handler:{0}", eCtrlMsg.ToString());
                            //
                            if (msg.wp == (int)MessageConstantData.CONTROL_MSG_ENUM.CTRL_ALL_RUNS_RDY)
                            {
                                // init run.Id
                                run.Init();
                            }
                            //
                            this.eventAggregator.GetEvent<MachineControlMessageReceivedEvent>().Publish(msg.wp);

                            ResetMessageProgressBar(msg.wp);

                            break;
                        }
                }
            }
        }

        /// <summary>
        /// For any display realtime update mechanism
        /// - wp : 800 - 899 reserved for display update process
        /// </summary>
        /// <param name="msg"></param>
        private void OnUpdateDisplay(PostMessageDisplay msg)
        {
            //
            MessageEnum eMsg = (MessageEnum)msg.wp;
            switch (eMsg)
            {
                case MessageEnum.GUI_ANIMATE_PNP_ROTATE:
                    {
                        this.eventAggregator.GetEvent<MachinePNPOnFullStepEvent>().Publish(true);
                        break;
                    }
            }
        }

        /// <summary>
        /// ResetMessageProgressBar
        /// </summary>
        private void ResetMessageProgressBar(int replyId)
        {
            foreach (var item in progressMsg)
            {
                if (item.Value.replyId == replyId)
                {
                    // have progress prompt
                    Dispatcher.CurrentDispatcher.Invoke(new Action(() =>
                    {
                        if (progressBar != null)
                        {
                            progressBar.Close();
                            progressBarTimeOutTimer.Stop();
                        }
                    }));

                    return;
                }
            }
        }

        /// <summary>
        /// ResetCustomMessageProgressBar
        /// </summary>
        private void ResetCustomMessageProgressBar(int nRes)
        {
            Dispatcher.CurrentDispatcher.Invoke(new Action(() =>
            {
                if (progressBar != null)
                {
                    if (strCurrentCmd == CommandString.CMD_NETWORK_WAIT_HOST)
                    {
                        if (nRes == (int)MessageConstantData.CUSTOM_MSG_RES_ENUM.CUSTOM_MSG_RES_PASS)
                            this.eventAggregator.GetEvent<LotStartEvent>().Publish(true);
                        else if (nRes == (int)MessageConstantData.CUSTOM_MSG_RES_ENUM.CUSTOM_MSG_RES_FAIL)
                            this.eventAggregator.GetEvent<LotStartEvent>().Publish(false);

                        progressBar.Close();
                        progressBarTimeOutTimer.Stop();
                    }
                }
            }));
        }

        /// <summary>
        /// OnControlMessageDisplay
        /// </summary>
        /// <param name="msg"></param>
        private void OnControlMessageDisplay(string msg)
        {
            if (msg == CommandString.CMD_STOP &&
               (mRunMode == RunModeEnum.MCRUNNING || mRunMode == RunModeEnum.MCINITIALIZING))
            {
                eventAggregator.GetEvent<MachineMainDiplayUpdateEvent>().Publish(new Tuple<bool, string>(true, "MACHINE IS STOPPING..."));
                return;
            }

            stProgressMsg pMsg;
            if (!progressMsg.TryGetValue(msg, out pMsg))
            {
                if (!CustomProgressMsg.TryGetValue(msg, out pMsg.displayMsg))
                return;
            }
            if (msg == CommandString.CMD_RESTART)
            {
                // backup map datasender
                UploadMapDataForBackup();
            }

            strCurrentCmd = msg;
            // have progress prompt to display
            bool bTest = true;
            Dispatcher.CurrentDispatcher.Invoke(new Action(() =>
            {
                if (progressBar != null)
                    progressBar.Close();
                //
                progressBar = new ProgressBarView(pMsg.displayMsg);
                progressBar.Show();
                progressBarTimeOutTimer.Start();
            }));
        }

        /// <summary>
        /// timeout handling of progress OnControlMessageDisplay prompt
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ProgressBarTimeOutTimer_Elapsed(object sender, EventArgs e)
        {
                if (progressBar != null)
            {
                    progressBar.Close();
                progressBarTimeOutTimer.Stop();
            }
            MessageBoxView messagebox = new MessageBoxView(GetTimeoutMessage());
                messagebox.ShowDialog();
        }

        /// <summary>
        /// Get Timeout Message
        /// </summary>
        private string GetTimeoutMessage()
        {
            string strRet;
            switch (strCurrentCmd)
            {
                case CommandString.CMD_NETWORK_WAIT_HOST:
                    {   
                        this.eventAggregator.GetEvent<LotStartEvent>().Publish(false); //Reenable Start Lot Button
                        strRet = "Reply from Host Time Out. Please Check Connection to Host.";
                        break;
                    }
                default:
                    {
                        strRet = "Fail to Receive Control Message Reply from handler. Please Check handler is running!!!";
                        break;
                    }
            }
            return strRet;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="iope"></param>
        private void OPEProcessDataStatus(int iope)
        {
            switch ((MessageConstantData.OPE_MACHINE_STATUS)iope)
            {
                case MessageConstantData.OPE_MACHINE_STATUS.OPE_APPLICATION_START:
                    {
                        break;
                    }
                case MessageConstantData.OPE_MACHINE_STATUS.OPE_IDLE:
                    {
                        break;
                    }
                case MessageConstantData.OPE_MACHINE_STATUS.OPE_LOT_OPEN:
                    {
                        break;
                    }
                case MessageConstantData.OPE_MACHINE_STATUS.OPE_LOT_CLOSE:
                    {
                        break;
                    }
                case MessageConstantData.OPE_MACHINE_STATUS.OPE_MC_START:
                    {
                        break;
                    }
                case MessageConstantData.OPE_MACHINE_STATUS.OPE_MC_AUTO_STOP:
                    {
                        break;
                    }
                case MessageConstantData.OPE_MACHINE_STATUS.OPE_MC_MANUAL_STOP:
                    {
                        break;
                    }
                case MessageConstantData.OPE_MACHINE_STATUS.OPE_MC_JAM_STOP:
                    {
                        break;
                    }
                case MessageConstantData.OPE_MACHINE_STATUS.OPE_MC_EMERGENCY_STOP:
                    {
                        break;
                    }
                case MessageConstantData.OPE_MACHINE_STATUS.OPE_MC_JAM:
                    {
                        break;
                    }
                case MessageConstantData.OPE_MACHINE_STATUS.OPE_MC_JAM_RESET:
                    {
                        break;
                    }
                case MessageConstantData.OPE_MACHINE_STATUS.OPE_MC_STOP_DUE_TO_WARNING:
                    {
                        break;
                    }
                case MessageConstantData.OPE_MACHINE_STATUS.OPE_NO_MATERIAL_MODE:
                    {
                        break;
                    }
                case MessageConstantData.OPE_MACHINE_STATUS.OPE_PRODUCTION_MODE:
                    {
                        break;
                    }
                case MessageConstantData.OPE_MACHINE_STATUS.OPE_SCHEDULED_ACTIVITY_MODE:
                    {
                        break;
                    }
                case MessageConstantData.OPE_MACHINE_STATUS.OPE_ENGINEERING_MODE:
                    {
                        break;
                    }
            }
        }

        private void SwitchToMachineButton(PostMessageDisplay msg)
        {
            if (msg.wp < (int)CommonSwitch.SWITCH_DOOR)
            {
                //SWITCH_START,
                //SWITCH_STOP,
                //SWITCH_RESET,

                if (bDisableButton)
                {
                    if (msg.lp == 1)// disable hardware button
                    {
                        return;
                    }
                }
            }
            else
            {
                // decode switch activation state
                bool switchActivate = GetSwitchActivateState((CommonSwitch)msg.wp, msg.lp);

                // send warning
                SendSystemWarning(switchActivate);  // this control the towerlight state
                SendWarningMsg(msg.wp, switchActivate);

                // auto stop machine
                AutoMcStopSw((CommonSwitch)msg.wp, switchActivate);
            }

            // process individual switch function
            switch ((CommonSwitch)msg.wp)
            {
                case CommonSwitch.SWITCH_START:
                    {
                        this.OnStartCtr();
                        break;
                    }
                case CommonSwitch.SWITCH_STOP:
                    {
                        this.OnStopCtr(true);
                        break;
                    }
                case CommonSwitch.SWITCH_RESET:
                    {
                        this.OnResetCtr();
                        break;
                    }
              
                default:
                    {
                        break;
                    }
            }
        }

        private bool GetSwitchActivateState(CommonSwitch switchNumber, int state)
        {
            if (Array.IndexOf(arrActiveLowSwitch, (int)switchNumber) >= 0) // active low logic group
            {
                return (state == 0 ? true : false);// reverse logic
            }
            else
            {
                return (state == 1 ? true : false);
            }
        }

        private void AutoMcStopSw(CommonSwitch switchNum, bool state)
        {
            if (!dictAutoMcStopSwitch.ContainsKey((int)switchNum))
            {
                // not door switch
                return;
            }

            // door related switches
            // update new state
            dictAutoMcStopSwitch[(int)switchNum] = state;

            bool autoStopMc = dictAutoMcStopSwitch.ContainsValue(true);

            if (autoStopMc)
            {
                OnStopCtr(true);
                bDisableButton = true;
                this.eventAggregator.GetEvent<MachineMainButtonUpdateEvent>().Publish("Disable");
            }
            else
            {
                bDisableButton = false;
                this.eventAggregator.GetEvent<MachineMainMessageUpdateEvent>().Publish("");
                this.eventAggregator.GetEvent<MachineMainButtonUpdateEvent>().Publish("Enable");
            }
        }

        /// <summary>
        /// MUST stop
        /// Prompt display message
        /// </summary>
        /// <param name="wp"></param>
        /// <param name="lp"></param>
        private void DisplayMessageData(int wp, int lp)
        {
            SwitchWaferMapPage(wp);// show to wafer amp Page

            string strmsg = "";
            OnStopCtr();

            switch ((MessageEnum)wp)
            {
                case MessageEnum.GUI_GET_MAP_FILE:
                    {
                        this.eventAggregator.GetEvent<UpdateStripInfoEvent>().Publish(lp);
                        break;
                    }
                case MessageEnum.GUI_PROMPT_SECSGEM_LINK_DISCONNECTED:
                    {
                        // SecsgemLinkDisconnectedPrompt();
                        strmsg = String.Format("Need to do!!Received MSG:MessageEnum.SECSGEM_LINK_DISCONNECTED_PROMPT:{0}", wp);
                        DisplayMessageBox(strmsg);

                        break;
                    }

                #region Prompt Message

                #region GP Message

                case MessageEnum.GP_DISCONNECTED:
                    {
                        DisplayMessageBox("Vision Fail to Connect.\nPlease check!");
                        break;
                    }

                case MessageEnum.MAINT_XYTHETA_REQUEST_ENCODER:
                    {
                        eventAggregator.GetEvent<SetupRequestEncoderEvent>().Publish(0);
                        break;
                    }

                case MessageEnum.VISION_5S_NOT_READY:
                    {
                        DisplayMessageBox("5S Vision Not Ready.\nPlease check!");
                        break;
                    }

                case MessageEnum.VISION_REJECT_TRAY_NOT_READY:
                    {
                        DisplayMessageBox("Reject Tray Vision Not Ready.\nPlease check!");
                        break;
                    }

                case MessageEnum.GP_OPEN_LOT_FAIL:
                    {
                        GPLotPrompt(true);
                        break;
                    }
                case MessageEnum.GP_CLOSE_LOT_FAIL:
                    {
                        GPLotPrompt(false);
                        break;
                    }

                case MessageEnum.GP_INFORM_LOAD_RECIPE_STATUS:
                    {
                        string csMessage = "Fail To Send Recipe/Package to Vision.\nPlease Reset Manually.";
                        DisplayMessageBox(csMessage);

                        break;
                    }

                #endregion GP Message

                case MessageEnum.GUI_PROMPT_SYSTEM_ALARM_STOP_MC:
                    {
                        eventAggregator.GetEvent<MachineReceivedAlarmWarningEvent>().Publish("");
                        break;
                    }
                case MessageEnum.GUI_PROMPT_SYSTEM_TL_FAIL_LIMIT_ALARM_STOP_MC:
                    {
                        eventAggregator.GetEvent<MachineReceivedAlarmWarningEvent>().Publish("");
                        machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_ALERT_USER_TOOLLIFE_LIMIT, 1);
                        PromptUserTLFailLimit(lp);
                        machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_ALERT_USER_TOOLLIFE_LIMIT, 0);
                        break;
                    }
                case MessageEnum.GUI_PROMPT_SYSTEM_TL_FAIL_WARNING_LIMIT_ALARM_STOP_MC:
                    {
                        eventAggregator.GetEvent<MachineReceivedAlarmWarningEvent>().Publish("");
                        machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_ALERT_USER_TOOLLIFE_LIMIT, 1);
                        PromptUserTLFailWarningLimit(lp);
                        machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_ALERT_USER_TOOLLIFE_LIMIT, 0);
                        break;
                    }


                case MessageEnum.GUI_PROMPT_BARCODER_SCANNER_TIMEOUT:
                    {
                        strmsg = "Bottom Barcode Scanner Scanning TimeOut!";
                        DisplayMessageBox(strmsg);
                        break;
                    }
           
                case MessageEnum.GUI_PROMPT_REMOVE_CASSETTE:
                    {
                        this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_ALERT_REMOVE_CASSETTE, 1);
                        ElevatorRemoveCassette(lp);
                        this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_ALERT_REMOVE_CASSETTE, 0);

                        break;
                    }
                case MessageEnum.GUI_PROMPT_PUT_BACK_CASSETTE:
                    {
                        strmsg = "Please Put Back The Cassette!";
                        DisplayMessageBox(strmsg);
                        machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_CASSETTE_ELEVATOR), (int)MessageEnum.CHECK_CASSETTE_PUT_BACK);
                        break;
                    }
                case MessageEnum.GUI_PROMPT_CONVEYOR_REMOVE_STRIP:
                    {
                        if(lp == 0)
                            strmsg = "Please Remove Strip From Conveyor If Any!";
                        else
                            strmsg = "Conveyor Detect Strip At Stop Sensor Position!";

                        DisplayMessageBox(strmsg);

                        if(lp != 2)
                            machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_CONVEYOR), (int)MessageEnum.CHECK_CONVEYOR_REMOVE_STRIP);

                        break;
                    }
                case MessageEnum.GUI_PROMPT_LOADER_JAM:
                    {
                        strmsg = "Loader Jam! Please Check and Clear Alarm in Setup Page!";
                        DisplayMessageBox(strmsg);
                        break;
                    }
                case MessageEnum.GUI_PROMPT_UNLOADER_JAM:
                    {
                        strmsg = "Unloader Jam! Please Check and Clear Alarm in Setup Page!";
                        DisplayMessageBox(strmsg);
                        break;
                    }
                case MessageEnum.GUI_PROMPT_ELEVATOR_MSG_WAFER_IN_CASSETTE_SLANTED:
                    {
                        strmsg = "Current wafer is placed cross slots! Please place properly before continue!";
                        DisplayMessageBox(strmsg);
                        machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_CASSETTE_ELEVATOR), (int)MessageEnum.CHECK_WAFER_IN_CASSETTE_IS_SLANT);
                        break;
                    }
                case MessageEnum.GUI_PROMPT_ELEVATOR_MSG_PROTRUDE_SENSOR_IS_BLOCKED:
                    {
                        PromptElevatorProtrudeSensorIsBlocked();
                        break;
                    }

                case MessageEnum.GUI_PROMPT_CONVEYOR_EMPTY_STRIP_SEQUENCE:
                    {
                        PromptEmptyStripMessage(lp);
                        break;
                    }

                case MessageEnum.GUI_PROMPT_WAFER_TABLE_FAILED_TO_UPLOAD_MAP_FILE:
                    {
                        WaferTableFailedToUploadMapFile();
                        break;
                    }
              
                case MessageEnum.GUI_PROMPT_WAFER_TABLE_INIT_WAFER_MAP_ERROR:
                    {
                        WaferTablePromptInitWaferMapError();
                        break;
                    }
          
                case MessageEnum.GUI_PROMPT_VISION_REJECT_TRAY_CONSECUTIVE_FAIL:
                    {
                        strmsg = "Reject Tray Placing Die Inspection Consecutive Fail Reached, Please Check it!";
                        DisplayMessageBox(strmsg);
                        break;
                    }
                case MessageEnum.GUI_PROMPT_VISION_REJECT_TRAY_INSPECTION_FAILED:
                    {
                        strmsg = "Reject Tray Placing Die Inspection Fail Reached!";
                        DisplayMessageBox(strmsg);
                        break;
                    }
                case MessageEnum.GUI_PROMPT_VISION_REJECT_TRAY_OFFSET_EXCEEDS_TOL:
                    {
                        strmsg = "Reject Tray Placing Die Offset Exceed Tolerance!";
                        DisplayMessageBox(strmsg);
                        break;
                    }

                case MessageEnum.GUI_GET_PLC_VALUE:
                    {
                        eventAggregator.GetEvent<MachinePLCGetDeviceValueEvent>().Publish(1);
                        break;
                    }

                case MessageEnum.GUI_PROMPT_FORCE_REALIGN_WAFER_DUE_TO_UNEXPECTED_ERROR:
                    {
                        if(lp == 0)
                            strmsg = "Unexpected Error Occured!\n MC will perform Realign Input Wafer!";
                        else
                            strmsg = "Unexpected Error Occured!\n MC will perform Realign Reject Tray Wafer!";

                        DisplayMessageBox(strmsg);
                        break;
                    }

                case MessageEnum.GUI_PROMPT_SETUP_LOADER_UNLOADER:
                    {
                        eventAggregator.GetEvent<MachineSetupLoaderUnloaderEvent>().Publish(lp);
                        break;
                    }
                case MessageEnum.GUI_PROMPT_GRIPPER_USER_PUSH_BACK_WAFER:
                    {
                        strmsg = "Please Push Back The Wafer Into Cassette!\n And Make Sure The Feeder Arm Path Is Clear!";
                        DisplayMessageBox(strmsg);
                        machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_FRAME_FEEDER_ARM), (int)MessageEnum.GRIPPER_MSG_USER_PUSH_BACK_WAFER_REPLY);
                        break;
                    }

                case MessageEnum.GUI_STOP_MC:
                    {
                        break;
                    }

                case MessageEnum.GUI_GP_INFORM_IMPORT_RECIPE_STATUS:
                    {
                        LpMiscID lpmisc = MessageLpBytes(lp);
                        GPInformImportRecipeStatus(lpmisc.Option);
                        break;
                    }

                case MessageEnum.GUI_GP_INFORM_EXPORT_RECIPE_STATUS:
                    {
                        LpMiscID lpmisc = MessageLpBytes(lp);
                        GPInformExportRecipeStatus(lpmisc.Option);
                        break;
                    }

                case MessageEnum.GUI_PROMPT_LOADER_MAGAZINE_ORIENTATION:
                    {
                        MagazineOrientationWrong();
                        break;
                    }

                case MessageEnum.USER_ACK_CLEAR_CASSETTE_PRESENT:
                    {
                        if (lp == 0)
                            strmsg = "Please Remove Cassette From Loader!";
                        else
                            strmsg = "Please Remove Cassette From Unloader!";

                        DisplayMessageBox(strmsg);

                        if (lp == 0)
                            machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_LOADER), (int)MessageEnum.CHECK_USER_REMOVE_CASSETTE);
                        else
                            machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_UNLOADER), (int)MessageEnum.CHECK_USER_REMOVE_CASSETTE);

                        break;
                    }

                case MessageEnum.GUI_PROMPT_TOP_CONVEYOR_CASSETTE_MAGAZINE_FULL:
                    {
                        if (lp == 0)
                            strmsg = "Please Remove Cassette From Loader Top Conveyor!";
                        else
                            strmsg = "Please Remove Cassette From Unloader Top Conveyor!";

                        DisplayMessageBox(strmsg);
                        break;
                    }

                case MessageEnum.GUI_PROMPT_BOTTOM_CONVEYOR_CASSETTE_MAGAZINE_FULL:
                    {
                        if (lp == 0)
                            strmsg = "Please Remove Cassette From Loader Bottom Conveyor!";
                        else
                            strmsg = "Please Remove Cassette From Unloader Bottom Conveyor!";

                        DisplayMessageBox(strmsg);
                        break;
                    }

                case MessageEnum.GUI_PROMPT_DECISION_CASSETTE_SLOT_PRESENT:
                    {
                        PromptCassetteSlotDecision(lp);
                        break;
                    }
          
                #endregion Prompt Message

                default:
                    {
                        strmsg = String.Format("On General Message Received: wp[{0}] and lp [{1}]", wp, lp);
                        DisplayMessageBox(strmsg);
                        break;
                    }
            }
            this.eventAggregator.GetEvent<DataLogDisplayWaferMapPromptEvent>().Publish(false);
        }

        /// <summary>
        /// update data
        /// optional
        /// - prompt Message
        /// - to stop machine
        /// </summary>
        /// <param name="wp"></param>
        /// <param name="lp"></param>
        /// <returns>true : message processed</returns>
        private bool UpdateMessageData(int wp, int lp)
        {
            switch ((MessageEnum)wp)
            {
                case MessageEnum.GUI_UPDATE_WAFER_LEVEL_LOG_RECORD:
                    {
                        bool m_bOptionLogOnEveryWafer = configIni.GetBool("Lot Report", "Log on every wafer", "No");

                        // EPCOS
                        if (m_bOptionLogOnEveryWafer)
                        {
                            // Only log upon wafer completion
                            // Lot customer report log file
                            string strWaferId = runtimeIni.GetString(IniConstData.TNR_COMMON_SECTION_NAME, "Reel Wafer ID", "");
                            string strLotNum = RunTimeData.GetLotNumber();
                            // Setup filter key// phyu
                            /*  std::vector<std::string> vecFilter;
                              vecFilter.push_back(strWaferId);
                              COleDateTime odtWaferStartTime = CShareData::m_pRuntimeData->GetWaferLoadTime();
                              // Add secondary filter key (wafer start time)
                              vecFilter.push_back((LPCSTR) odtWaferStartTime.Format("%d/%m/%Y %H:%M:%S"));
                              //
                              MergeXmlReelRpt(strLotNum, vecFilter);*/
                        }
                        return true;
                    }
               

                case MessageEnum.GUI_RESUME_RUN:
                    {
                        OnStartCtr();
                        return true;
                    }
                case MessageEnum.GUI_WAFER_TABLE_UPDATE_CUSTOMER_WAFER_MAP:
                    {
                        UpdateCustomerWaferMap();
                        return true;
                    }
                case MessageEnum.GUI_INIT_PARAMETER:
                    {
                        this.machineService.SendCommand(CommandString.CMD_INITPARAMETERS);
                        return true;
                    }
                case MessageEnum.GUI_WAFER_TABLE_UPLOAD_CUSTOMER_WAFER_MAP:
                    {
                        UploadCustomerWaferMap();
                        return true;
                    }
        
                case MessageEnum.GUI_WAFER_LEVEL_VIS_REPORT:
                    {
                        bool bCreateCsvWaferReport = configIni.GetBool(IniConstData.LOT_REPORT_SECTION_NAME, "Create Csv Wafer Report", "No");
                        if (bCreateCsvWaferReport)
                        {
                            // Generate csv wafer report here
                            this.eventAggregator.GetEvent<WaferReportEvent>().Publish("");
                        }

                        return true;
                    }

                case MessageEnum.GUI_PROMPT_GENENRATING_MAP:
                    {
                        PromptGeneratingMap(lp);
                        return true;
                    }

                case MessageEnum.GUI_PROMPT_UPDATE_SINGLE_REPORT:
                    {
                        this.eventAggregator.GetEvent<SingleStripEndCompletedEvent>().Publish(false);
                        return true;
                    } 

                case MessageEnum.GUI_TRACK_STRIP_PRESENT_DISPLAY:
                    {
                        if (lp == 0)
                            this.eventAggregator.GetEvent<MachineTrackHandlerEvent>().Publish(new Tuple<string, bool>("Loader", true));
                        else if (lp == 1)
                            this.eventAggregator.GetEvent<MachineTrackHandlerEvent>().Publish(new Tuple<string, bool>("Loader", false));
                        else if (lp == 2)
                            this.eventAggregator.GetEvent<MachineTrackHandlerEvent>().Publish(new Tuple<string, bool>("Conveyor", true));
                        else if (lp == 3)
                            this.eventAggregator.GetEvent<MachineTrackHandlerEvent>().Publish(new Tuple<string, bool>("Conveyor", false));
                        else if (lp == 4)
                            this.eventAggregator.GetEvent<MachineTrackHandlerEvent>().Publish(new Tuple<string, bool>("Unloader", true));
                        else if (lp == 5)
                            this.eventAggregator.GetEvent<MachineTrackHandlerEvent>().Publish(new Tuple<string, bool>("Unloader", false));

                        return true;
                    }

                case MessageEnum.GUI_CLEAR_LOADER_ALARM:
                    {
                        this.eventAggregator.GetEvent<MachinePLCResetEvent>().Publish(0);
                        return true;
                    }

                case MessageEnum.GUI_CLEAR_UNLOADER_ALARM:
                    {
                        this.eventAggregator.GetEvent<MachinePLCResetEvent>().Publish(1);
                        return true;
                    }

                case MessageEnum.GUI_RMS_COMMUNICATION:
                    {
                        switch (lp)
                        {
                            case 0:
                                {
                                    this.eventAggregator.GetEvent<RMSUploadEvent>().Publish(2);
                                    break;
                                }

                            case 1:
                                {
                                    this.eventAggregator.GetEvent<RMSErrorEvent>().Publish(2);

                                    string strmsg = String.Format("RMS Recipe Upload Fail!");
                                    DisplayMessageBox(strmsg);
                                    break;
                                }

                            case 2:
                                {
                                    this.eventAggregator.GetEvent<CommProtocolReplyDoneEvent>().Publish(new Tuple<int, string>(4, ""));
                                    break;
                                }

                            case 3:
                                {
                                    this.eventAggregator.GetEvent<CommProtocolReplyDoneEvent>().Publish(new Tuple<int, string>(1, ""));
                                    break;
                                }

                            default:
                                break;
                        }

                        return true;
                    }

                case MessageEnum.GUI_PROTOCOL_COMMUNICATION_BARCODE_ID:
                    {
                        this.eventAggregator.GetEvent<SecsgemBarcodeIDEvent>().Publish(lp);
                        return true;
                    }

            }
            return false;
        }

        private void DisplayStatus(bool isShow, bool modalBox, string msg)
        {
            if (isShow)
            {
                if (m_bIsShowingProgress == false)
                {
                    if (m_progressWnd != null)
                        m_progressWnd.Close();

                    m_bIsShowingProgress = true;

                    m_progressWnd = new ProgressStatusWindow(msg, -1, true);
                    /*  if (modalBox == true)
                      {
                          m_progressWnd.ShowDialog();
                      }
                      else
                      {
                          m_progressWnd.Show();
                      }*/

                    if (IsDisplayStatusBoxRelocated == true)
                    {
                        m_progressWnd.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
                        m_progressWnd.Left = DISPLAY_DIALOG_STATUS_X;
                        m_progressWnd.Top = DISPLAY_DIALOG_STATUS_Y;
                    }

                    if (modalBox == false)
                    {
                        m_progressWnd.SetButtonData(true, "Abort", eventAggregator, (int)ProgressBarButtonReplyEnum.ABORT_PEEL_SAMPLE);
                        m_progressWnd.SetConfirmMessageData(true, "Do you really want to ABORT PEEL SAMPLE?", "Abort Peel Sample. Please Wait......");
                        m_progressWnd.ShowDialog();
                    }
                    else
                    {
                        m_progressWnd.Show();// must use this, so can click stop button for emergency use.
                    }
                }
            }
            else
            {
                if (m_progressWnd != null)
                    m_progressWnd.Close();

                m_bIsShowingProgress = false;
            }
        }

        #region Message Process Functions

        private void PromptUserTLFailLimit(int lp)
        {
            this.eventAggregator.GetEvent<UserToolLifeFailLimiEvent>().Publish(lp);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="lp"></param>
        private void PromptUserTLFailWarningLimit(int lp)
        {
            this.eventAggregator.GetEvent<UserTLFailWarningLimitEvent>().Publish(lp);
        }

        enum BC_PROCESS
        {
            [Description("Wafer ID")]
            BC_WAFER_ID,

            [Description("Die Qty")]
            BC_DIE_QTY
        }
        /// <summary>
        /// MessageEnum.BARCODE_FAIL_TO_CONNECT_COMM:
        /// </summary>
        /// <param name="lp"></param>
        private void BarcodeFailToConnectComm(int lp)
        {
            string strmsg = "";
            BC_PROCESS bcProcess = (BC_PROCESS)runtimeIni.GetInteger(IniConstData.BARCODE_SECTION_NAME, "Barcode Process", 0);
            bool bManualKeyIn = configIni.GetBool(IniConstData.BARCODE_SECTION_NAME, "Manual Key Barcode On Barcode Scan Failed", "Yes", true);

            if (lp == 0)
            {
                strmsg = "Comm Connection Fail!";

                if (bManualKeyIn)
                {
                    strmsg += " Please choose to retry or manually key in barcode!";
                }
            }
            else
            {
                strmsg = String.Format("{0} Barcode Scan Fail!", bcProcess.ToDescription());

                if (bManualKeyIn)
                {
                    strmsg += " Please choose to retry or manually key in barcode!";
                }
            }

            bool isConfirm = DisplayConfirmMessageBox(strmsg, "Retry", (bManualKeyIn ? "Manual Key Barcode" : "Reject Wafer"));
            if (isConfirm)
                machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_BARCODE), (int)MessageEnum.RETRY_COMM_CONNECTION_OR_READ_BARCODE);
            else
            {
                if (bManualKeyIn)
                {
                    machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_BARCODE), (int)MessageEnum.MANUALLY_KEY_IN_BARCODE);
                }
                else
                {
                    machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_BARCODE), (int)MessageEnum.BARCODE_REJECT_WAFER);
                }
            }
        }

        /// <summary>
        /// MessageEnum.BARCODE_FAIL_IF_MANUAL_KEY_IN:
        /// //Add here
        /// (1) check if checksum = enabled then
        ///                prompt for checksum enable/disable
        ///                (2) in prompt, select Yes or No.
        ///                    Yes -> Checksum no change (enable)
        ///                    No  -> Checksum = disable
        /// and set checksum state accordingly
        /// </summary>
        private void BarcodeReadingFailWhatDoNext()
        {
            string strmsg = "";
            bool isConfirm;
            BC_PROCESS bcProcess = (BC_PROCESS)runtimeIni.GetInteger(IniConstData.BARCODE_SECTION_NAME, "Barcode Process", 0);

            if (bcProcess == BC_PROCESS.BC_WAFER_ID)
            {
                bool bEnable = runtimeIni.GetBool(IniConstData.BARCODE_SECTION_NAME, "Barcode Checksum Enabled", "No");
                if (bEnable)
                {
                    strmsg = "Please confirm the Barcode with Checksum.\n";
                    strmsg += "Press Cancel to Disable Checksum for the Lot.";
                    isConfirm = DisplayConfirmMessageBox(strmsg);

                    if (!isConfirm)
                    {
                        // disable checksum
                        runtimeIni.IniWriteValue(IniConstData.BARCODE_SECTION_NAME, "Barcode Checksum Enabled", "No");
                    }
                }
            }

            //
            strmsg = "Press Ok button to select Manually Key in Barcode String.\n";
            strmsg += "Press Cancel to Reject Wafer.";
            isConfirm = DisplayConfirmMessageBox(strmsg);

            if (isConfirm)
            {
                if (bcProcess == BC_PROCESS.BC_DIE_QTY)
                {
                    PromptManualBarcodeID(bcProcess.ToDescription(), IniConstData.BARCODE_SECTION_NAME, IniConstData.BARCODE_DATA);
                }
                else
                {
                    PromptManualBarcodeID(bcProcess.ToDescription(), IniConstData.BARCODE_SECTION_NAME, IniConstData.BARCODE_ID);
                }
            }
            else
            {
                machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_BARCODE), (int)MessageEnum.BARCODE_REJECT_WAFER);
            }
        }

        /// <summary>
        /// PromptManualBarcodeID
        /// </summary>
        private void PromptManualBarcodeID(string strText, string strSectionName, string strKeyName)
        {
            string strManualEntry = "";
        RETRY:
            PromptManualKeyinWindow Prompt = new PromptManualKeyinWindow(strText, strSectionName, strKeyName);
            Prompt.ShowDialog();
            if (Prompt.DialogResult == true)
            {
                strManualEntry = Prompt.KeyInID;
                if (String.IsNullOrEmpty(strManualEntry))
                {
                    string msg = String.Format("{0} is empty! Do you want to Retry to key in {1} or Cancel to reject wafer", strText, strText);
                    bool isConfirm = DisplayConfirmMessageBox(msg, "Retry");

                    if (isConfirm)
                    {
                        goto RETRY;
                    }
                    else
                    {
                        machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_BARCODE), (int)MessageEnum.BARCODE_REJECT_WAFER);
                    }
                }
                runtimeIni.IniWriteValue(strSectionName, strKeyName, strManualEntry);
                machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_BARCODE), (int)MessageEnum.BARCODE_MANUAL_BARCODE_WAFER_SUCCESS);
                OnStartCtr();
            }
            else
            {
                machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_BARCODE), (int)MessageEnum.BARCODE_REJECT_WAFER);
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="lp"></param>
        private void ElevatorRemoveCassette(int lp)
        {
            string strmsg = "";
            if (lp == 0)
            {
                strmsg = "Please Remove The Cassette!";
            }
            else
            {
                strmsg = "Wrong Cassette! Please Remove The Cassette!";
            }
            DisplayMessageBox(strmsg);
            machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_CASSETTE_ELEVATOR), (int)MessageEnum.CHECK_CASSETTE_REMOVE_AGAIN);
        }

        private void PromptGeneratingMap(int lp)
        {
            string msg = "";

            if (lp == 0)
            {
                msg = "Generate Map with Inspection Result...";

                Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
                ShowInformTypeMessage(msg);

                this.eventAggregator.GetEvent<MapControlComboBoxEvent>().Publish(false);
            }
            else 
            {
                HideInformTypeMessage();
                Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;

                this.eventAggregator.GetEvent<MapControlComboBoxEvent>().Publish(true);
            }
        }

        private void ShowInformTypeMessage(string msg)
        {
            if (InformTypeMessage == null)
            {
                InformTypeMessage = new InformTypeMessageBoxView(msg);
                InformTypeMessage.Show();
            }
        }

        private void HideInformTypeMessage()
        {
            if (InformTypeMessage != null)
            {
                InformTypeMessage.Close();
                InformTypeMessage = null;
            }
        }

        /// <summary>
        /// MessageEnum.GRIPPER_NOT_SAFETY_GO_DOWN:
        /// </summary>
        /// <param name="lp"></param>
        private void GripperNotSafetyGoDown(int lp)
        {
            string strmsg = "";
            switch (lp)
            {
                case 0:
                    {
                        strmsg = "Feeder Arm Cannot Move Down! Please Clear The Protrude Sensor!";
                        break;
                    }

                case 1:
                    {
                        strmsg = "Feeder Arm Cannot Move Down! Please Remove The Wafer From Table!";
                        break;
                    }

                case 2:
                    {
                        strmsg = "Feeder Arm Cannot Move Down! Please Move Wafer Table To Load Position!";
                        break;
                    }

                case 3:
                    {
                        strmsg = "Feeder Arm Cannot Move Down! Please Manually Move Gripper To Standby Position And Move Down!";
                        break;
                    }

                default:
                    {
                        strmsg = "No message";
                        break;
                    }
            }
            DisplayMessageBox(strmsg);
            machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_FRAME_FEEDER_ARM), (int)MessageEnum.CHECK_GRIPPER_MOVE_DOWN);
        }

        private void PromptCassetteSlotDecision(int lp)
        {
            string csMsg = "Cassette Strip Not Detect! \nPlease confirm strip Present or Empty!";
            bool bRetry = false;

            do
            {
                bRetry = false;
                bool isConfirm = DisplayConfirmMessageBox(csMsg, "Present\nContinue", "Empty Slot");

                if (isConfirm)
                {
                    machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_LOADER), (int)MessageEnum.USER_SLOT_STRIP_PRESENT);
                }
                else
                {
                    if (!m_UserAccountService.IsUserAccountLoginOK())
                    {
                        bRetry = true;
                    }
                    else
                    {
                        machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_LOADER), (int)MessageEnum.USER_SLOT_STRIP_ABSENT);
                    }
                }
            } while (bRetry);
        }

        private void PromptEmptyStripMessage(int lp)
        {
            string csMsg;

            if (lp == 0)
            {
                csMsg = "Gripper Open";
            }
            else if (lp == 1)
            {
                csMsg = "Gripper Close";
            }
            else if (lp == 2)
            {
                csMsg = "Unloader Homing";
            }
            else
                return;

            bool isConfirm = DisplayConfirmMessageBox("Empty Strip Operation", csMsg);
            if (isConfirm)
            {
                PLCCommand(lp);

                if (lp == 0)
                    machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_CONVEYOR), (int)MessageEnum.EMPTY_STRIP_GRIPPER_OPEN_DONE);
                else if (lp == 1)
                    machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_CONVEYOR), (int)MessageEnum.EMPTY_STRIP_GRIPPER_CLOSE_DONE);
                else if (lp == 2)
                    machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_CONVEYOR), (int)MessageEnum.EMPTY_STRIP_HOME_RECEIVE);
                else
                    return;
            }
            else
                machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_CONVEYOR), (int)MessageEnum.EMPTY_STRIP_USER_SELECT_RETURN);
        }

        private void PLCCommand(int lp)
        {
            if (lp == 0)
            {
                plcIni.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, IniConstData.PLC_COMMAND_CODE, "M57");
                plcIni.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, IniConstData.PLC_VALUE_SET, "1");
            }
            else if (lp == 1)
            {
                plcIni.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, IniConstData.PLC_COMMAND_CODE, "M57");
                plcIni.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, IniConstData.PLC_VALUE_SET, "0");
            }
            else if (lp == 2)
            {
                plcIni.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, IniConstData.PLC_COMMAND_CODE, "M2");
                plcIni.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, IniConstData.PLC_VALUE_SET, "1");
            }
            else
                return;

            this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, 2);
            Thread.Sleep(500);
        }

        private void GPLotPrompt(bool bOpen)
        {
            string csMessage;
            if (bOpen)
            {
                csMessage = "Vision App Fail to Open Lot.\nPlease Open Lot Manually at GP before running.";
                this.eventAggregator.GetEvent<FailStartLotEndLotEvent>().Publish("openfail");
            }
            else
            {
                csMessage = "Vision App Fail to Close Lot.\nPlease Close Lot Manually.";
            }
            DisplayMessageBox(csMessage);
        }

        /// <summary>
        /// GetMapViewermapPath
        /// </summary>
        /// <returns></returns>
        private string GetMapViewermapPath()
        {
            string MapViewerPath = mitviewerbinIni.GetString("Auto Save Feature", "Processed Map Directory", "D:\\Map\\");

            string csLotNumber = RunTimeData.GetLotNumber();

            if (!Directory.Exists(MapViewerPath))
            {
                Directory.CreateDirectory(MapViewerPath);
            }

            string ultmappath = IniConstData.ULT_MAP_PATH;

            if (!Directory.Exists(ultmappath))
            {
                Directory.CreateDirectory(ultmappath);
            }
            return MapViewerPath;
        }

        private bool CopyToMapViewerFolder(bool bProcessedMap = true)
        {
            if (!ConfigData.IsMapViewerEnable)
            {
                return true;
            }
            string csPath = "";

            string csLotNumber = RunTimeData.GetLotNumber();

            csPath = m_MapViewerMapPath + csLotNumber + "\\";

            if (!Directory.Exists(csPath))
            {
                Directory.CreateDirectory(csPath);
            }

            if (!Directory.Exists(csPath))
            {
                this.Log().DebugFormat("Fail to create Folder[{0}] for map viewer!", csPath);
                return false;
            }

            //copy processed fbm file to conver image file
            string destfilename = GetDestFileName(csPath, bProcessedMap);
            if (destfilename == "")
            {
                return false;
            }

            if (!File.Exists(destfilename))
            {
                this.Log().DebugFormat("File Not Exist[{0}] for map viewer.", destfilename);
                return false;
            }

            if (bProcessedMap)
            {
                string mapfilename = Path.GetFileNameWithoutExtension(destfilename);
                mapfilename = mapfilename.Replace("_Processed","");
                // ULT map copy
                IniFile ultIni = new IniFile(IniConstData.ULT_INI);
                bool groupByLot = ultIni.GetBool("ULT", "Ult Map Group By Lot", "Yes");
                string ultParentPath = IniConstData.ULT_MAP_PATH;
                if (groupByLot)
                {
                    ultParentPath += csLotNumber + "\\";
                }
                string ultmapfile = ultParentPath + mapfilename + ".fbu";
         
                string desfilePath = Path.GetDirectoryName(destfilename);
                string desfilename = desfilePath + "\\" + mapfilename + ".fbu";
                CopyFile(ultmapfile, desfilename, false);
            }

            return true;
        }

        private void UploadCustomerWaferMap()
        {
            bool bsuccess = CopyToMapViewerFolder();
            if (!bsuccess)
            {
                string fbmprocessedfile = GetFbmProcessFileName(InterProcessData.IPC_FBM_INPUT_PROCESSED);
                this.Log().DebugFormat("Fail to Copy Process Map file[{0}] to Map Viewer file Folder for Comvert Image Map!;", fbmprocessedfile);   
            }

            bool bResult = false;
            string csMapLocation = runtimeIni.GetString(IniConstData.RECIPE_INFO_SECTION_NAME, "Map Location", "Prompt Map");

            if (csMapLocation == "SecGem")
            {
                UploadSecsGemWaferMap();
            }
            else
            {
                bResult = UploadNetworkWaferMap();

                if (bResult)
                {
                    // Upload completed
                    this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_GANTRY_TABLE), (int)MessageEnum.ABORT_UPLOAD_WAFER_MAP_FILE);
                }
                else
                {
                    WaferTableFailedToUploadMapFile();
                }
            }
        }

        private bool UploadNetworkWaferMap()
        {
            string csPath = "";

            //get upload folder from config
            csPath = GetUploadMapFilePath();
            //copy processed fbm file to upload file folder
            string destfilename = CopyFbmToUploadDest(csPath);
            if (String.IsNullOrEmpty(destfilename))
            {
                return false;
            }

            //convert processed fbm to customer map and save in upload file folder
            string filename = destfilename;
            if (m_waferconversionservice.ConvertToCustomerMapData("", destfilename))
            {
                filename = m_waferconversionservice.WaferMapObj.OutputFilename;
                if (destfilename != filename)
                {
                    // remove tmp fbm file to avoid cluttering customer network folder
                    File.Delete(destfilename);
                }
            }
            //
            runtimeIni.IniWriteValue(IniConstData.WAFER_MAP_FILE_SECTION_NAME, IniConstData.UPLOAD_MAP_FILE_NAME_KEYNAME, filename);

            return true;
        }

        public string GetUploadMapFilePath()
        {
            string csPath = "";
            // update runtime data
            mapPathConfig.SetKeyValue("{recipe}", RunTimeData.GetRecipeName());
            mapPathConfig.SetKeyValue("{package}", RunTimeData.GetPackageName());
            mapPathConfig.SetKeyValue("{lotname}", RunTimeData.GetLotNumber());
        
            if (mapPathConfig.isEnable)
            {

                csPath = mapPathConfig.uploadMapPath;
                bool bStatus = mapPathConfig.createPath(csPath);

                return csPath;
            }

            //get upload folder from config
            string csUploadCustProcessedMapPath = configIni.GetString(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "Upload Customer Processed Map Path", "D:\\MapData\\");

            string csLotNumber = RunTimeData.GetLotNumber();

            if (configIni.GetBool(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "Group Map File By Lot", "No"))
            {
                csPath = csUploadCustProcessedMapPath + "\\" + csLotNumber + "\\";
            }
            else
            {
                csPath = csUploadCustProcessedMapPath + "\\";
            }

            bool bStatusOK = mapPathConfig.createPath(csPath);

            return csPath;
        }

        private bool UploadSecsGemWaferMap()
        {
            if (!IsSecsgemEnableCommunation)
            {
                DisplayMessageBox("Fail to upload the wafer map. SecsGem is not running or disabled!");
                return false;
            }
           
            // communicating
            string csDefaultFile = "";
            string csWaferID = runtimeIni.GetString(IniConstData.BARCODE_SECTION_NAME, IniConstData.BARCODE_ID, "");

            //get upload file directory from config
            //string fileDirectory = GetMapFileDirectory(true);
            // standardise to D:\MapData\Upload\[{LotName}\]
            string fileDirectory = mapPathConfig.secsgemUploadMapPath;
            bool status = mapPathConfig.createPath(fileDirectory);
            //Default path of D:\Mapdata or D:\Mapdata\LotXXX
            csDefaultFile = fileDirectory + csWaferID + MitMap.MitMapExt; //.fbm

            if (csDefaultFile == "")
            {
                DisplayMessageBox("Fail to upload the wafer map. Wafer map file name is empty!");
                return false;
            }

            //copy processed file to sesgem upload files folder
            string destfilename = CopyFbmToUploadDest(fileDirectory);
            if (destfilename == "")
            {
                return false;
            }

            //generate .map from .fbm to upload
            if (m_waferconversionservice.ConvertFbmToLegacy(destfilename))
            {
                //csDefaultFile = m_waferconversionservice.WaferMapObj.OutputFilename;
                // tentatively, secsgem only handle .map
                csDefaultFile = destfilename.Replace(".fbm", ".map");
            }

            // BackUp a copy to network
            if (!UploadNetworkWaferMap())
            {
                return false;
            }
            //  this.eventAggregator.GetEvent<SecsGemWaferUploadRequestEvent>().Publish(csDefaultFile);
            int ModuleId = (int)RunClasses.RUN_CLASS_WAFER_TABLE;
            this.eventAggregator.GetEvent<SecsGemWaferUploadRequestEvent>().Publish(new Tuple<string, int>(csDefaultFile, ModuleId));

            return true;
        }

        private string GetDestFileName(string desfilepath, bool bProcessedMap = true,bool bcopy = true)
        {
            //get processed file path from processed.txt
            string fbmprocessedfile = "";

            string ipcProcessed = InterProcessData.IPC_FBM_INPUT_PROCESSED;
            string ipcConverted = InterProcessData.IPC_FBM_INPUT_CONVERTED;
           
            if (bProcessedMap)
            {
                fbmprocessedfile = GetFbmProcessFileName(ipcProcessed);
            }
            else
            {
                fbmprocessedfile = GetFbmProcessFileName(ipcConverted);
            }

            fbmprocessedfile = fbmprocessedfile.Replace("\0", string.Empty);
            fbmprocessedfile = fbmprocessedfile.Replace("\n", string.Empty);
            fbmprocessedfile = fbmprocessedfile.Replace("\r", string.Empty);
            if (!File.Exists(fbmprocessedfile))
            {
                return "";
            }

            string destfilename = "";
            string filename = Path.GetFileName(fbmprocessedfile);
            destfilename = desfilepath + filename;
            if (bcopy)
            {
                if (bProcessedMap)
                {
                    destfilename = destfilename.Replace(".fbm", "_Processed.fbm");
                }
                else
                {
                    destfilename = destfilename.Replace(".fbm", "_Original.fbm");
                }
                //copy processed file to upload file folder
           
                CopyFile(fbmprocessedfile, destfilename, false);
            }

            return destfilename;
        }

        private string CopyFbmToUploadDest(string desfilepath)
        {
            string fbmprocessedfile = GetFbmProcessFileName(InterProcessData.IPC_FBM_INPUT_PROCESSED);
            
            fbmprocessedfile = fbmprocessedfile.Replace("\0", string.Empty);
            fbmprocessedfile = fbmprocessedfile.Replace("\n", string.Empty);
            fbmprocessedfile = fbmprocessedfile.Replace("\r", string.Empty);
            if (!File.Exists(fbmprocessedfile))
            {
                DisplayMessageBox("Fail to upload the fbm map.\nUpload file is missing!");
                return "";
            }

            string destfilename = "";
            string filename = Path.GetFileName(fbmprocessedfile);
            destfilename = desfilepath + filename;

            //copy processed file to upload file folder
            CopyFile(fbmprocessedfile, destfilename, true);

            return destfilename;
        }

        private string GetFbmProcessFileName(string filepath)
        {
            string filename = "";
            if (File.Exists(filepath))
            {
                using (StreamReader fp = new StreamReader(filepath, true))
                { 
                    filename = fp.ReadToEnd();
                    fp.Close();
                }
            }

            return filename;
        }

        private void WaferTableFailedToUploadMapFile()
        {
            string csMessage = runtimeIni.GetString(IniConstData.SESGEM_RECIPE_SECTION_NAME, "Upload Map File Name", "");
            string strmsg = "Failed To Upload Wafer Map File to " + csMessage + "! Click Ok to Retry. Click Cancel to Abort upload Wafer Map File!";
            bool isConfirm = DisplayConfirmMessageBox(strmsg);
            if (isConfirm)
                machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_GANTRY_TABLE), (int)MessageEnum.RETRY_UPLOAD_WAFER_MAP_FILE);
            else
                machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_GANTRY_TABLE), (int)MessageEnum.ABORT_UPLOAD_WAFER_MAP_FILE);
        }

        private void GetMapFile(int nModuleId, int nMethod)
        {
            switch ((WaferMapEnum)nMethod)
            {
                case WaferMapEnum.MANUAL_PROMPT_MAP:
                    {
                        ManualGetMapFile(nModuleId);
                        break;
                    }

                case WaferMapEnum.AUTO_LOAD_SAME_MAP:
                    {
                        AutoGetSameMapFile(nModuleId);
                        break;
                    }

                case WaferMapEnum.SECGEM_LOAD_MAP:
                    {
                        SecsGemLoadMap(nModuleId);

                        break;
                    }

                default:
                    {
                        string strmsg = String.Format("Need to do!!GetMapFile:Received default message lp:{0}", nMethod);
                        DisplayMessageBox(strmsg);

                        break;
                    }
            }
        }

        /// <summary>
        /// MessageEnum.ELEVATOR_MSG_PROTRUDE_SENSOR_IS_BLOCKED
        /// </summary>
        private void PromptElevatorProtrudeSensorIsBlocked()
        {
            string strmsg = "The Protrude Sensor Is Blocked, Please Clear It!";

            DisplayConfirmMessageBox(strmsg);
            machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_CASSETTE_ELEVATOR), (int)MessageEnum.CHECK_ELEVATOR_MSG_PROTRUDE_SENSOR_IS_BLOCKED);
        }

        /// <summary>
        /// PromptLoginAfterSampleReel
        /// </summary>
        private void PromptLoginAfterSampleReel(int lp)
        {
            bool bRetry = false;
            do
            {
                bRetry = false;
                //
                string msg = "Please Login As Engineer To Resume Production Run After Finish Sample Reel!";
                DisplayMessageBox(AddTNRMessagePrefix(msg, MessageLpBytes(lp).Run));
                //Tto make sure prompt user to login with higher user level.
                if (!m_UserAccountService.IsUserAccountLoginOK())
                {
                    bRetry = true;
                }
            } while (bRetry);
        }

        /// <summary>
        /// PromptWaferIdCassetteSlotMismatch
        /// </summary>
        private void PromptWaferIdCassetteSlotMismatch()
        {
            OnStopCtr();
            //

            string strWaferId = runtimeIni.GetString(IniConstData.BARCODE_SECTION_NAME, IniConstData.BARCODE_ID, "");
            int nCurrentCassetteSlot = runtimeIni.GetInteger("RunElevator", "Current Cassette Slot", 0);

            string strmsg = String.Format("Current Cassette Slot #{0} Mismatched!\nWafer ID is {1}\n\nClick Ok to Reject Wafer.", nCurrentCassetteSlot, strWaferId);

            DisplayMessageBox(strmsg);
        }

        #region ManualGetMapFile region

        private void ManualGetMapFile(int nModuleId)
        {
            bool bSuccess = false;
            string csMessage = "";
            string csMessageAgain = "";
            string module = "";

            if (nModuleId == run.Id(RunClasses.RUN_CLASS_REJECT_TRAY))
                module = "Reject";
            else if (nModuleId == run.Id(RunClasses.RUN_CLASS_OUTPUT_TRAY))
                module = "Output";
            else
                module = "Input";

            csMessage = "Press Ok button to select (" + module + ") Wafer Map file.\n";
            csMessage += "Press Cancel to Reject (" + module + ") Wafer.";
            csMessageAgain = "Press Ok button to select (" + module + ") Map file again.\n";
            csMessageAgain += "Press Cancel to Reject (" + module + ") Wafer.";

            bool isConfirm = DisplayConfirmMessageBox(csMessage);
            if (isConfirm)
            {
            RETRY:
                bSuccess = ReadWaferMapFile(module);

                if (bSuccess)
                {
                    NewMapFileLoaded();
                }
                else
                {
                    isConfirm = DisplayConfirmMessageBox(csMessageAgain);
                    if (isConfirm)
                    {
                        goto RETRY;
                    }
                    else
                    {
                        PromptFailToGetMap(nModuleId);
                    }
                }
            }
            else
            {
                PromptFailToGetMap(nModuleId);
            }
        }

        private void AutoGetSameMapFile(int nIsland)
        {
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

            string ModuleName = "Island " + nIsland;

            int lProcessedStripCount = runtimeIni.GetInteger(IniConstData.CONVEYOR_AWA_SECTION_NAME, "Processed Strip Count", 0);
            string BarcodeID = runtimeIni.GetString(IniConstData.BARCODE_SECTION_NAME, IniConstData.BARCODE_ID, "");
            string Path = MapDataConstant.USER_WAFER_MAP_PATH;
            string filePath = Path + "\\" + BarcodeID + "_" + lProcessedStripCount + "_" + nIsland + ".fbm";
            int MaxIsland = _loadedPkg.PackageInfo.NumOfIsland;

            if (!File.Exists(filePath))
            {
                // can't find the map file
                string Msg = String.Format("Strip Map File Not Able to Read: {0}", filePath);
                DisplayMessageBox(Msg);
                
                this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_GANTRY_TABLE), (int)MessageEnum.ABORT_GET_MAP_FILE);

                Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                return;
            }
            else
            {
                if (WriteWaferMapFileInfo(nIsland, ModuleName, filePath))
                {
                    if(nIsland == MaxIsland)
                        NewMapFileLoaded();
                }
                else
                {
                    // can't find the map file
                    string Msg = String.Format("Strip Map File Not Able to Read: {0}", filePath);
                    DisplayMessageBox(Msg);

                    this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_GANTRY_TABLE), (int)MessageEnum.ABORT_GET_MAP_FILE);

                    Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                    return;
                }
            }
        }

        private void SecsGemLoadMap(int nModuleId)
        {
            string msg;
            string ModuleName;

            if (nModuleId == run.Id(RunClasses.RUN_CLASS_REJECT_TRAY))
                ModuleName = "Reject";
            else if (nModuleId == run.Id(RunClasses.RUN_CLASS_OUTPUT_TRAY))
                ModuleName = "Output";
            else
                ModuleName = "Input";

            string csWaferID = runtimeIni.GetString(IniConstData.BARCODE_SECTION_NAME, IniConstData.BARCODE_ID, "");
            string csSecsGemDownloadPath = mapPathConfig.secsgemDownloadMapPath;

            bool bPromptLoadPartialProcessedWaferMap = configIni.GetBool(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "Prompt Load Partial Processed Wafer Map", "No");
            //Await user decision to load wafer map from SecsGem for full map or from interprocess for Partial wafer map
            if (bPromptLoadPartialProcessedWaferMap)
            {
                // check interprocess fbm_inmap folder
                string csLotMapFile = mapPathConfig.processedMapPath + csWaferID + ".fbm";
                if (!IsGetMapFromSecGem(csLotMapFile, csWaferID))
                {
                    if (WriteWaferMapFileInfo(1, ModuleName, csLotMapFile))
                    {
                        NewMapFileLoaded(); // inform ocr reader module new map file loaded
                    }
                    else
                    {
                        msg = String.Format("Error loading map file {0}! Please manual load Map File!", csLotMapFile);
                        DisplayMessageBox(msg);
                        ManualGetMapFile(nModuleId);
                    }
                    return;
                }
            }

        RETRY:
            if (m_bSecsGemCapable)
            {
                if (IsSecsgemConnected
                    && IsSecsgemEnableCommunation)
                {
                    // happy path : trigger Download
                    SendSecsgemDownloadMapFromHost(csWaferID);
                    return;
                }
                // process recovery condition
                string msgStatus;
                if (!IsSecsgemConnected)
                {
                    msgStatus = "SecsGem is not running or disconnected!";
                }
                else if (!IsSecsgemEnableCommunation)
                {
                    msgStatus = "SecsGem is not Communicating with Host or disabled!";
                }
                else 
                {
                    // default
                    msgStatus = "SecsGem is not running or disconnected!";
                }

                string msgAction = bSecsgemFailRejectWafer
                                   ? "Please choose to Retry or Reject the Wafer?"
                                   : "Please choose to retry or manual load Map File?";
                //
                string msgPrompt = msgStatus + "\n" + msgAction;
                bool bRetry = bSecsgemFailRejectWafer
                                ? ShowRejectWaferDisplayBox(msgPrompt, nModuleId)
                                : ShowManualLoadmapDisplayBox(msgPrompt, nModuleId);

                if (bRetry)
                {
                    goto RETRY;
                }

                return;
                //
            }
            else
            {
                if (bSecsgemFailRejectWafer)
                {
                    msg = String.Format("Please Reject the Wafer!");
                    DisplayMessageBox(msg);
                    //
                    PromptFailToGetMap(nModuleId);

                    machineService.SendMessageToHandler((int)RunClasses.ALL_MODULES, (int)MessageEnum.REJECT_WAFER);
                    return;
                }
                else
                {
                    msg = String.Format("Please manual load Map File!");
                    DisplayMessageBox(msg);
                    ManualGetMapFile(nModuleId);
                    return;
                }
            }
        }

        /// <summary>
        /// Download wafter map from host
        /// </summary>
        /// <param name="wafermapid"></param>
        private void SendSecsgemDownloadMapFromHost(string wafermapid)
        {
            //  eventAggregator.GetEvent<SecsGemWaferDownloadRequestEvent>().Publish(wafermapid);
            int module = (int)RunClasses.RUN_CLASS_WAFER_TABLE;
            eventAggregator.GetEvent<SecsGemWaferDownloadRequestEvent>().Publish(new Tuple<string, int>(wafermapid, module));
        }

        private bool ShowRejectWaferDisplayBox(string msg, int Moduleid)
        {
            bool isConfirm = DisplayConfirmMessageBox(msg, "Retry", "Reject Wafer");
            if (isConfirm)
            {
                return true;
            }
            else
            {

                PromptFailToGetMap(Moduleid);
                machineService.SendMessageToHandler((int)RunClasses.ALL_MODULES, (int)MessageEnum.REJECT_WAFER);
                return false;
            }
        }

        /// <summary>
        /// show error for retry or load manual map.
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        private bool ShowManualLoadmapDisplayBox(string msg, int nModuleId)
        {
            bool isConfirm = DisplayConfirmMessageBox(msg, "Retry", "Manual Load Map");
            if (isConfirm)
            {
                return true;
            }
            ManualGetMapFile(nModuleId);
            return false;
        }

        private void PromptFailToGetMap(int nModuleid)
        {
            this.machineService.SendMessageToHandler(nModuleid, (int)MessageEnum.ABORT_GET_MAP_FILE);
        
            this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.WaferMapFailEvent);
        }

        private void NewMapFileLoaded()
        {
            this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_GANTRY_TABLE), (int)MessageEnum.NEW_MAP_FILE);
    
            this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.WaferMapSuccessfulEvent);

            Thread.Sleep(1000);
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;

            OnStartCtr(true);
        }

        /// if wafer has been processed before prompt user to load wafer map from sec gem or load partial
        /// processed wafer map
        private bool IsGetMapFromSecGem(string csFilename, string csWaferID)
        {
            if (File.Exists(csFilename))
            {
                string csMsg = String.Format("Wafer ID {0} has been processed before. Click OK to load map from sec gem. Click Cancel to load partial processed wafer map.", csWaferID);
                bool isConfirm = DisplayConfirmMessageBox(csMsg);

                if (!isConfirm)
                {
                    return false;
                }
            }
            return true;
        }

        private bool ReadWaferMapFile(string ModuleName)
        {
            OpenFileDialog file = new OpenFileDialog();
            if (file.ShowDialog() != System.Windows.Forms.DialogResult.OK)
            {
                return false;
            }
            
            if (String.IsNullOrEmpty(file.FileName))
            {
                return false;
            }

            if (!WriteWaferMapFileInfo(1, ModuleName, file.FileName))
            {
                return false;
            }

            string csBarcode = Path.GetFileNameWithoutExtension(file.FileName);
            runtimeIni.IniWriteValue(IniConstData.BARCODE_SECTION_NAME, IniConstData.BARCODE_ID, csBarcode);

            return true;
        }

        private bool WriteWaferMapFileInfo(int nIsland, string ModuleName, string csFileName)
        {
            Thread.Sleep(2000);

            string filename = "";
            string strmsg;
            string ext = Path.GetExtension(csFileName);

         
            if (!ConvertWaferMapFile(csFileName))
            {
                strmsg = "Load (" + ModuleName + ") Map failed.";
                DisplayMessageBox(strmsg);
                return false;
            }

            filename = csFileName.Replace(ext, ".fbm");

            if (!CheckCorrectMapFileForRunPackage(ModuleName, filename))
            {
                return false;
            }

            LoadFileInfo loadFileWithResult = new LoadFileInfo(filename, true);

            if (!loadFileWithResult.LoadResult)
            {
                return false;
            }

            this.eventAggregator.GetEvent<MachineWaferMapLoadedEvent>().Publish(new Tuple<LoadFileInfo, int, bool>(loadFileWithResult, nIsland, false));

            UpdateConvertedMapFilePath(nIsland, filename);

            bool bsuccess = CopyToMapViewerFolder(false);
            if (!bsuccess)
            {
                string fbmprocessedfile = GetFbmProcessFileName(InterProcessData.IPC_FBM_INPUT_CONVERTED);
                this.Log().DebugFormat("Fail to Copy Origional Map file[{0}] to Map Viewer file Folder for Comvert Image Map!;", fbmprocessedfile);
            }

            return true;
        }

        private bool CheckCorrectMapFileForRunPackage(string ModuleName, string strfilename)
        {
            bool bCorrectMapFile = true;
            if (_loadedPkg == null)
            {
                MessageBoxView messagebox = new MessageBoxView("Load (" + ModuleName + ") failed. Because Loaded package is null!");
                messagebox.ShowDialog();
                return false;
            }

            var mapdata = MitMap.ReadMITWaferMap(strfilename);

            if (mapdata == null)
            {
                MessageBoxView messagebox = new MessageBoxView("Load (" + ModuleName + ") Map failed.\n" + strfilename);
                messagebox.ShowDialog();
                
                return false;
            }

            // check row / col
            int loadedCols = mapdata.device.columns;
            int loadedRows = mapdata.device.rows;
            int pkgrow = _loadedPkg.PackageInfo.NumofWaferRow;
            int pkgcol = _loadedPkg.PackageInfo.NumofWaferCol;

            if ((loadedCols != pkgcol) || (loadedRows != pkgrow))
            {
                bCorrectMapFile = false;
            }

            if (!bCorrectMapFile)
            {
                string strwaferdata = GetMapDataErrorInfo(ModuleName, mapdata);
                MessageBoxView messagebox = new MessageBoxView(strwaferdata);
                messagebox.ShowDialog();
            }

            return bCorrectMapFile;
        }

        private string GetMapDataErrorInfo(string ModuleName, MapData mapdata)
        {

            int numOfWaferRow, numOfWaferCol;

            string strwaferdata = "Load (" + ModuleName + ") Map failed.\n\nPlease verify if:";

            numOfWaferRow = _loadedPkg.PackageInfo.NumofWaferRow;
            numOfWaferCol = _loadedPkg.PackageInfo.NumofWaferCol;
            
            if (mapdata.shortarraymap.Count == 0)
            {
                strwaferdata += "\nMap Reference data not valid.\n\nChoose the valid Map Data.";
            }
            else
            {
                int i = 1;
                strwaferdata += "\nMap Data is not consistent with package setting.\n   ";

                if (mapdata.device.rows != numOfWaferRow)
                {
                    strwaferdata += String.Format("\n {0}. Wafer Row does not match", i++) +
                                    String.Format("\n      (Package Setting - {0}, Map - {1}) \n   ", numOfWaferRow, mapdata.device.rows);
                }

                if (mapdata.device.columns != numOfWaferCol)
                {
                    strwaferdata += String.Format("\n {0}. Wafer Column does not match", i++) +
                                    String.Format("\n      (Package Setting - {0}, Map - {1}) \n   ", numOfWaferCol, mapdata.device.columns);
                }
            }
            return strwaferdata;
        }

        private bool ConvertWaferMapFile(string csFileName)
        {
            if (m_waferconversionservice.IsFbmFile(csFileName))
            {
                //is fbm file
                return true;
            }

            return false;
        }

        private void UpdateConvertedMapFilePath(int nIsland, string filename)
        {
            string convertedfilename, convertedTxtFilePath;
            bool AppendLine = false;

            PrepareInterprocessFolder();

            mapPathConfig.SetKeyValue("{lotname}", RunTimeData.GetLotNumber());

            convertedfilename = mapPathConfig.interprocessInMapPath + Path.GetFileName(filename);
            convertedTxtFilePath = InterProcessData.IPC_FBM_INPUT_CONVERTED;

            if (!String.Equals(filename, convertedfilename, StringComparison.OrdinalIgnoreCase))
            {
                CopyFile(filename, convertedfilename, true);
            }

            if (nIsland != 1)
                AppendLine = true;

            // update path to text file to inform handler file location
            WriteToConvertedFile(convertedTxtFilePath, convertedfilename, AppendLine);
        }

        private void PrepareInterprocessFolder()
        {
            mapPathConfig.createPath(InterProcessData.IPC_FBM_INPUT_PATH);

            mapPathConfig.SetKeyValue("{lotname}", RunTimeData.GetLotNumber());

            string intMapLotPath = mapPathConfig.interprocessInMapPath;
            mapPathConfig.createPath(intMapLotPath);
        }

        private void WriteToConvertedFile(string filepath, string content, bool AppendLine)
        {
            using (StreamWriter fp = new StreamWriter(filepath, AppendLine))
            {
                fp.WriteLine(content);
                fp.Close();
            }
        }

        #endregion ManualGetMapFile region

        private void SendSystemWarning(bool state)
        {
            string strWarningMessage = "";
            if (state)
            {
                //  m_runCtrl->SetSystemWarning(TRUE);
                strWarningMessage = String.Format("{0}:1", StringMessageConstData.SET_SYSTEM_WARNING);
            }
            else
            {
                //  m_runCtrl->SetSystemWarning(FALSE);
                strWarningMessage = String.Format("{0}:0", StringMessageConstData.SET_SYSTEM_WARNING);
            }

            this.machineService.SendString(strWarningMessage);

        }

        private void WaferTablePromptInitWaferMapError()
        {
            DisplayMessageBox("Init Strip Map Error!");
        }
     
        /// <summary>
        /// Stop command send to handler
        /// </summary>
        private void OnStopCtr(bool bRouteThruCtrlBtnView = false)
        {
            if (bRouteThruCtrlBtnView)
            {
                // route thru ControlButtonViewModel to avoid clogging the TCP queue with STOP messages
                this.eventAggregator.GetEvent<MachineButtonStopEvent>().Publish("");
            }
            else
            {
                // due to ui message queueing, machine will not immediate stop. Thus, directly send the command to stop
                this.machineService.SendCommand(CommandString.CMD_STOP);

                if (motorProfilelist[0].CardType >= (long)MotorProfileDto.ControllerEnum.ACS_CONTROLLER)
                    this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_SYSTEM), (int)MessageEnum.UPDATE_SYSTEM_STOP);
            }
        }

        /// <summary>
        /// Start command send to handler
        /// </summary>
        private void OnStartCtr(bool bAutoStartUponStop = false)
        {
            if (bAutoStartUponStop
                && mRunMode != RunModeEnum.MCSTOPRUN)
            {
                m_bAutoStartUponStop = true;
            }
            else
            {
                m_bAutoStartUponStop = false;
                // should route thru ControlButtonViewModel to centralise
                this.eventAggregator.GetEvent<MachineButtonStartEvent>().Publish("");
            }
        }

        /// <summary>
        /// Start command send to handler
        /// </summary>
        private void OnResetCtr()
        {
            // should route thru ControlButtonViewModel to centralise
            this.eventAggregator.GetEvent<MachineButtonResetEvent>().Publish("");
        }                                

        private void UpdateCustomerWaferMap()
        {
            this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_GANTRY_TABLE), (int)MessageEnum.UPDATE_WAFER_MAP_FILE_COMPLETE);
        }

        /// <summary>
        /// set system warning display
        /// </summary>
        /// <param name="switchId"></param>
        /// <param name="state"></param>
        private void SendWarningMsg(int switchId, bool bstate)
        {
            int warnId = GetWarningMsgId((CommonSwitch)switchId);
            if (warnId == -1)
            {
                return;
            }
            int state = (bstate ? 1 : 0);
            AlarmInfo alarmInfo = new AlarmInfo(warnId, state);
            this.eventAggregator.GetEvent<AlarmUpdateEvent>().Publish(alarmInfo);
        }

        /// <summary>
        /// convert to warning msg id
        /// </summary>
        /// <param name="iswitchid"></param>
        /// <returns></returns>
        private int GetWarningMsgId(CommonSwitch switchId)
        {
            SYSTEM_WARNING warnId;
            if (dictSwitchWarnId.TryGetValue(switchId, out warnId))
            {
                return (int)warnId;
            }

            return -1;
        }

        private void OnLotEndCtr()
        {
            eventAggregator.GetEvent<EndLotEvent>().Publish("");
        }

        private void SwitchWaferMapPage(int wp)
        {
            switch ((MessageEnum)wp)
            {
                case MessageEnum.GUI_GET_MAP_FILE:
                case MessageEnum.GUI_PROMPT_WAFER_TABLE_USER_VERIFY_TARGET_DIE:
                case MessageEnum.GUI_PROMPT_WAFER_TABLE_USER_VERIFY_FIRST_DIE:
                case MessageEnum.GUI_PROMPT_WAFER_TABLE_USER_SELECT_FIRST_VERIFY_DIE:
                case MessageEnum.GUI_PROMPT_WAFER_TABLE_INIT_WAFER_MAP_ERROR:
                    {
                        this.eventAggregator.GetEvent<DataLogDisplayWaferMapPromptEvent>().Publish(true);
                        this.eventAggregator.GetEvent<NavigateToDatalogViewEvent>().Publish("DataLogWaferMapView");
                    }
                    break;
            };
        }

        private void MagazineOrientationWrong()
        {
            bool bRetry = false; 
            string csMessage = "Orientation of Loader Magazine Not Tally with Lot Setting!";

            do
            {
                bool isConfirm = DisplayConfirmMessageBox(csMessage, "Unload", "Continue Load");

                if (isConfirm)
                {
                    machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_CONVEYOR), (int)MessageEnum.USER_DISCONTINUE_LOADER);
                }
                else
                {
                    if (!m_UserAccountService.IsUserAccountLoginOK())
                        bRetry = true;
                    else
                        machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_CONVEYOR), (int)MessageEnum.USER_CONTINUE_LOADER);
                }
            } while (bRetry);

            OnStartCtr();
        }

        #endregion Message Process Functions

        #region others

        /// <summary>
        /// diplay message box
        /// </summary>
        private void DisplayMessageBox(string strmsg)
        {
            MessageBoxView messagebox = new MessageBoxView(strmsg);
            messagebox.ShowDialog();
        }

        private bool DisplayConfirmMessageBox(string strmsg, string OKText = "OK", string CancelText = "Cancel")
        {
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(strmsg);
            confirmmessagebox.OKText = OKText;
            confirmmessagebox.CancelText = CancelText;
            confirmmessagebox.ShowDialog();
            return (bool)confirmmessagebox.DialogResult;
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
        /// 
        /// </summary>
        /// <param name="lpMiscId"></param>
        /// <returns></returns>
        private LpMiscID MessageLpBytes(int lpMiscId)
        {
            byte[] lp = BitConverter.GetBytes(lpMiscId);
            return new LpMiscID(lp[0], lp[1], lp[3]);
        }

        /// <summary>
        /// MessageEnum.GUI_GP_INFORM_IMPORT_RECIPE_STATUS
        /// </summary>
        /// <param name="lp"></param>
        private void GPInformImportRecipeStatus(int lp)
        {
            this.eventAggregator.GetEvent<RecipeImportedGPZipFileEvent>().Publish(lp);

            switch (lp)
            {
                case 0: //GP Recipe is loaded in successfully
                    {
                        // this.eventAggregator.GetEvent<RecipeImportedGPZipFileEvent>().Publish(lp);
                        break;
                    }

                case 1: //GP Recipe is not loaded in successfully
                    {
                        //Load GP Vision Recipe Failed, reply host LoadRecipeFailEvent
                        string msg = String.Format("Load Recipe To GP Vision Failed!!");
                        if (m_bSecsGemCapable && IsSecsgemConnected && IsSecsgemEnableCommunation
                            && (configIni.GetString(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "Customer", "STM") == "PTI"))
                        {
                            //PTI request if reomote control by host, no need to prompt load recipe fail direct send fail event.
                        }
                        else
                        {
                            MessageBoxView messagebox = new MessageBoxView(msg);
                            messagebox.ShowDialog();
                        }
                        this.eventAggregator.GetEvent<SecsGemVidEvent>().Publish(new Tuple<int, int, string>(Gemcppbase.MessageString, SecsGemConstData.S2_A, msg));

                        this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.LoadPkgFailEvent);

                        break;
                    }

                case 2: // cannot copy file from
                    {
                        string msg = String.Format("Load Recipe To GP Vision Failed because Cannot copying GP Recipe zip file!!");
                        MessageBoxView messagebox = new MessageBoxView(msg);
                        messagebox.ShowDialog();


                        string csRmtCmdRejectMsg = "Load recipe to GP Vision failed because Cannot copying GP Recipe zip file";

                        this.eventAggregator.GetEvent<SecsGemVidEvent>().Publish(new Tuple<int, int, string>(Gemcppbase.MessageString, SecsGemConstData.S2_A, csRmtCmdRejectMsg));

                        this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.LoadPkgFailEvent);

                        break;
                    }
            }
        }

        /// <summary>
        /// GPInformExportRecipeStatus
        /// </summary>
        /// <param name="lp"></param>
        private void GPInformExportRecipeStatus(int lp)
        {
            this.eventAggregator.GetEvent<RecipeExportedGPZipFileEvent>().Publish(lp);
            switch (lp)
            {
                case 0: //GP Recipe is created successfully and put to share drive
                    {
                        // this.eventAggregator.GetEvent<RecipeExportedGPZipFileEvent>().Publish(lp);
                        break;
                    }

                case 1: //Fail to export GP Recipe
                    {
                        //Load GP Vision Recipe Failed, reply host LoadRecipeFailEvent
                        string msg = String.Format("Fail to add User Recipe because Export GP Recipe Failed!!");
                        MessageBoxView messagebox = new MessageBoxView(msg);
                        messagebox.ShowDialog();
                        break;
                    }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="run.Id"></param>
        /// <returns></returns>
        private string AddTNRMessagePrefix(string msg, int runNum)
        {
            
                return String.Empty;
        }
        #endregion others

        #endregion Private Methods and Operators

        public struct LpMiscID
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

            public LpMiscID(int option, int app, int run) : this()
            {
                Option = option;
                App = app;
                Run = run;
            }
        }
    }
}