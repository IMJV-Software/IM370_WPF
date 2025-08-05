// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemService.cs" company="">
//
// </copyright>
// <summary>
//   The secs gem service.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.SecsGem.Services
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Behavior;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.Data;
    using MitLib.Modules.SecsGem.Data;
    using MitLib.Modules.SecsGem.Events;
    using MitLib.Modules.SecsGem.Interfaces;
    using MitLib.Modules.SecsGem.Models;
    using MitLib.Utility.IniFiles;
    using MitLib.Utility.TCPIP;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.Composition;
    using System.Diagnostics;
    using System.Globalization;
    using System.Linq;
    using System.Threading;
    using System.Windows;
    using MitLib.Infrastructure.Enums.SecsgemEnums;

    /// <summary>
    ///     The secs gem service.
    /// </summary>
    [Export(typeof(ISecsGemService))]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public class SecsGemService : ISecsGemService
    {
        #region Constants
        private IniFile secsgemconfIni = new IniFile(IniConstData.SECSGEM_CONFIG_INI);
        /// <summary>
        ///     The message end.
        /// </summary>
        private const string MessageEnd = "\n";

        private bool bRemoteAck = false;

        #endregion Constants

        #region Fields

        private bool bPreviousStatus = false;

        private List<Tuple<string, int>> downloadmodulelist = new List<Tuple<string, int>>();
        private List<Tuple<string, int>> uploadmodulelist = new List<Tuple<string, int>>();
        private List<Tuple<string, int>> uploaddatasetmodulelist = new List<Tuple<string, int>>();

        private bool bSendWarning = false;
        private IniFile guiinifile = new IniFile(IniConstData.GUIDLL_INI);

        private IMachineService machineService;

        /// <summary>
        ///     The client.
        /// </summary>
        private readonly Client client = new Client();

        /// <summary>
        ///     The control state mapper.
        /// </summary>
        private readonly EnumMapper<SGControlStateEnum> controlStateMapper = new EnumMapper<SGControlStateEnum>();

        /// <summary>
        ///     The e 10 state mapper.
        /// </summary>
        private readonly EnumMapper<SGE10StateEnum> e10StateMapper = new EnumMapper<SGE10StateEnum>();

        /// <summary>
        ///     The enable for all mode.
        /// </summary>
        private readonly int enableForAllMode;

        /// <summary>
        ///     The link state mapper.
        /// </summary>
        private readonly EnumMapper<SGLinkStateEnum> linkStateMapper = new EnumMapper<SGLinkStateEnum>();

        /// <summary>
        ///     The log.
        /// </summary>
        private readonly ILogger log = LogManager.GetLogger<SecsGemService>();

        /// <summary>
        ///     The main mode mapper.
        /// </summary>
        private readonly EnumMapper<SGMainModeEnum> mainModeMapper = new EnumMapper<SGMainModeEnum>();

        /// <summary>
        ///     The mapping.
        /// </summary>
        private readonly Dictionary<string, OnCommandDelegate> mapping;

        /// <summary>
        ///     The process state mapper.
        /// </summary>
        private readonly EnumMapper<SGProcessStateEnum> processStateMapper = new EnumMapper<SGProcessStateEnum>();

        /// <summary>
        ///     The secs gem thread.
        /// </summary>
        private readonly Thread secsGemThread;

        /// <summary>
        ///     The spool state mapper.
        /// </summary>
        private readonly EnumMapper<SGSpoolStateEnum> spoolStateMapper = new EnumMapper<SGSpoolStateEnum>();

        /// <summary>
        ///     The user level mapper.
        /// </summary>
        private readonly EnumMapper<SGUserLevelEnum> userLevelMapper = new EnumMapper<SGUserLevelEnum>();

        /// <summary>
        ///     The control state.
        /// </summary>
        private SGControlStateEnum controlState;

        /// <summary>
        ///     The e 10 state.
        /// </summary>
        private SGE10StateEnum e10State;

        /// <summary>
        ///     The end work.
        /// </summary>
        private bool endWork;

        /// <summary>
        ///     The enum sg login user.
        /// </summary>
        private SGUserLevelEnum enumSgLoginUser;

        /// <summary>
        ///     The enum sg main mode.
        /// </summary>
        private SGMainModeEnum enumSgMainMode;

        /// <summary>
        ///     The hander link state.
        /// </summary>
        private SGHandlerLinkStateEnum handerLinkState;

        /// <summary>
        ///     The link state.
        /// </summary>
        private SGLinkStateEnum linkState;

        /// <summary>
        ///     The server addrress.
        /// </summary>
        private string serverAddrress = "127.0.0.1";

        /// <summary>
        ///     The server port.
        /// </summary>
        private string serverPort = "2000";

        /// <summary>
        ///     The sgstate.
        /// </summary>
        private SGState sgstate;

        /// <summary>
        ///     The spool state.
        /// </summary>
        private SGSpoolStateEnum spoolState;

        private bool iswafermapuploaded = false;

        private bool iswafermapdownloaded = false;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SecsGemService"/> class.
        /// </summary>
        /// <param name="eventAggregator">
        /// The event aggregator.
        /// </param>
        [ImportingConstructor]
        public SecsGemService(IEventAggregator eventAggregator, IMachineService _machineService)
        {
            this.machineService = _machineService;
            this.EventAggregator = eventAggregator;
            this.sgstate = SGState.IDLE;

            this.ControlState = SGControlStateEnum.SG_SecsGemOffline;
            this.LinkState = SGLinkStateEnum.SG_Disabled;
            this.SpoolState = SGSpoolStateEnum.SG_SpoolInactive;
            this.E10State = SGE10StateEnum.SG_Standby;

            this.mapping = new Dictionary<string, OnCommandDelegate>
                               {
                                   {
                                       SecsGemCommand.CMD_S2H_CONTROLSTATE,
                                       x =>
                                       this.ControlState =
                                       this.controlStateMapper.EnumValue(x.GetArg(0))
                                   },
                                   {
                                       SecsGemCommand.CMD_S2H_LINKSTATE,
                                       x => this.LinkState = this.linkStateMapper.EnumValue(x.GetArg(0))
                                   },
                                   {
                                       SecsGemCommand.CMD_S2H_SPOOLSTATE,
                                       x =>
                                       this.SpoolState = this.spoolStateMapper.EnumValue(x.GetArg(0))
                                   },
                                   {
                                       SecsGemCommand.CMD_S2H_E10STATE,
                                       x => this.E10State = this.e10StateMapper.EnumValue(x.GetArg(0))
                                   },
                                   {
                                       SecsGemCommand.CMD_S2H_WAFERMAP_DOWNLOADED,
                                       this.OnWaferMapDownloaded
                                   },
                                   {
                                       SecsGemCommand.CMD_S2H_STRIPMAP_DOWNLOADED,
                                       this.OnStripMapDownloaded
                                   },
                                   {
                                       SecsGemCommand.CMD_S2H_WAFERMAP_UPLOADED, this.OnWaferMapUploaded
                                   },
                                   {
                                       SecsGemCommand.CMD_S2H_RECIPE_DOWNLOADED, this.OnRecipeDownloaded
                                   },
                                   { SecsGemCommand.CMD_S2H_RECIPE_UPLOADED, this.OnRecipeUploaded },
                                   { SecsGemCommand.CMD_S2H_RECIPE_DELETED, this.OnRecipeDeleted },
                                   { SecsGemCommand.CMD_S2H_ADDED_RECIPE, this.OnRecipeAdded },
                                   { SecsGemCommand.CMD_S2H_DATASET_UPLOADED, this.OnDataSetUploaded },
                                   {
                                       SecsGemCommand.CMD_S2H_DATASET_DOWNLOADED,
                                       this.OnDataSetDownloaded
                                   },
                                   { SecsGemCommand.CMD_S2H_UPDATED_RECIPE_LIST, this.OnRecipeList },
                                   {
                                       SecsGemCommand.CMD_S2H_REMOTE_CMD_RECEIVED,
                                       this.OnRemoteCmdReceived
                                   },
                                   { SecsGemCommand.CMD_S2H_RECIPE_EDITED, this.OnRecipeEdited },
                                   {
                                       SecsGemCommand.CMD_S2H_ALL_RECIPE_DELETED,
                                       this.OnRecipeAllDeleted
                                   },
                                   { SecsGemCommand.CMD_S2H_EC_CHANGED, this.OnEcidChanged },
                                   { SecsGemCommand.CMD_GENERAL_MSG_RECEIVED, this.OnGeneralMessageReceived }
                               };

            // callback function
            this.client.m_pfnProcessMessageCallBack = this.ProcessMessageClient1;
            this.client.m_pfnUpdateMessageCallBack = this.UpdateMessageNetwork;

            this.endWork = false;
            this.secsGemThread = new Thread(this.SecsGemStartClosedThread) { IsBackground = true };
            this.secsGemThread.Start();

            this.enableForAllMode = 0;
            this.enumSgMainMode = SGMainModeEnum.NOMATERIAL;
            this.enumSgLoginUser = SGUserLevelEnum.OPERATOR;

            this.EventAggregator.GetEvent<SecsGemWaferDownloadRequestEvent>().Subscribe(OnWaferDownloadRequest, ThreadOption.UIThread);
            this.EventAggregator.GetEvent<SecsGemWaferUploadRequestEvent>().Subscribe(OnWaferUploadRequest, ThreadOption.UIThread);
            this.EventAggregator.GetEvent<SecsGemDataSetUploadRequestEvent>().Subscribe(OnDataSetUploadRequest, ThreadOption.UIThread);

            this.EventAggregator.GetEvent<SecsGemClosedAppEvent>().Subscribe(OnCloseSecsgemApp, ThreadOption.UIThread);
            this.EventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeUpdated, ThreadOption.UIThread);
            this.EventAggregator.GetEvent<SecsGemModeChangedEvent>().Subscribe(this.OnMainModeChange, ThreadOption.UIThread);
            this.EventAggregator.GetEvent<SecsGemSendEvent>().Subscribe(this.OnSendEventToHost, ThreadOption.UIThread);
            this.EventAggregator.GetEvent<SecsGemVidEvent>().Subscribe(this.OnSendVidToHost, ThreadOption.UIThread);
            this.EventAggregator.GetEvent<SecsgemSendMapManualRequest>().Subscribe(this.OnSendMapManualRequest, ThreadOption.UIThread);
            this.EventAggregator.GetEvent<MachineControlMessageReceivedEvent>().Subscribe(this.OnMachineControlMessageReceived, ThreadOption.UIThread);

            this.EventAggregator.GetEvent<AlarmDisplayEvent>().Subscribe(AlarmUpdateEventReceived, ThreadOption.UIThread);

            this.EventAggregator.GetEvent<SecsGemSendRemoteCommandAckEvent>().Subscribe(this.OnSendRemoteCommandAckToHost, ThreadOption.UIThread);

            MainModeState = this.enumSgMainMode;

            bSendWarning = guiinifile.GetBool("SecsGem", "SecsgemWarningEnable", "FALSE", true);
            bRemoteAck = secsgemconfIni.GetBool("REMOTECMD", "SendHandlerAcknowledgeEnable", "0");
        }

        /// <summary>
        ///     Finalizes an instance of the <see cref="SecsGemService" /> class.
        ///     Class Destructor: closed secsgem application
        /// </summary>
        ~SecsGemService()
        {
            // this.SendMessage(SecsGemCommand.CMD_H2S_CLOSE_SG_APPLN);
        }

        #endregion Constructors and Destructors

        #region Delegates

        /// <summary>
        ///     The setter.
        /// </summary>
        /// <param name="msg">
        ///     The msg.
        /// </param>
        public delegate void OnCommandDelegate(SecsGemServerMessage msg);

        #endregion Delegates

        #region Public Properties

        /// <summary>
        ///     Gets or sets the main mode state.
        /// </summary>
        public SGMainModeEnum MainModeState { get; set; }

        public bool IsManualTrigger = false;
        public bool IsWaferMapDownloading = false;
        public bool IsWaferMapUploading = false;
        public bool IsDataSetUploading = false;

        public bool IsDataSetUploaded = false;

        /// <summary>
        ///     control state properties
        /// </summary>
        public bool IsWaferMapDownloaded
        {
            get
            {
                return this.iswafermapdownloaded;
            }

            set
            {
                this.iswafermapdownloaded = value;
            }
        }

        /// <summary>
        ///     control state properties
        /// </summary>
        public bool IsWaferMapUploaded
        {
            get
            {
                return this.iswafermapuploaded;
            }

            set
            {
                this.iswafermapuploaded = value;
            }
        }

        /// <summary>
        ///     control state properties
        /// </summary>
        public SGControlStateEnum ControlState
        {
            get
            {
                return this.controlState;
            }

            set
            {
                if (this.controlState == value)
                {
                    return;
                }

                this.controlState = value;
                this.EventAggregator.GetEvent<SecsGemControlStateEvent>().Publish(this.controlState);
                bool bOnlineLocal = false;
                bool bOnlineRemote = false;
                if (this.controlState == SGControlStateEnum.SG_OnlineLocal)
                {
                    bOnlineLocal = true;
                }
                else if (this.controlState == SGControlStateEnum.SG_OnlineRemote)
                {
                    bOnlineRemote = true;
                }
                this.EventAggregator.GetEvent<SecsgemOnlineLocalRemoteStatusEvent>().Publish(new Tuple<bool, bool>(bOnlineLocal, bOnlineRemote));

            }
        }

        /// <summary>
        ///     E10 State properties
        /// </summary>
        public SGE10StateEnum E10State
        {
            get
            {
                return this.e10State;
            }

            set
            {
                if (this.e10State == value)
                {
                    return;
                }

                this.e10State = value;
                this.EventAggregator.GetEvent<SecsGemE10StateEvent>().Publish(this.e10State);
            }
        }

        /// <summary>
        ///     E10 State properties
        /// </summary>
        public SGHandlerLinkStateEnum HanderLinkState
        {
            get
            {
                return this.handerLinkState;
            }

            set
            {
                /*   if (this.handerLinkState == value)
                   {
                       return;
                   }*/

                this.handerLinkState = value;
                this.EventAggregator.GetEvent<SecsGemConnectedEvent>().Publish(this.handerLinkState);
                bool bConnect = (this.handerLinkState == SGHandlerLinkStateEnum.SG_Connected ? true : false);
                this.EventAggregator.GetEvent<SecsgemConnectStatusEvent>().Publish(bConnect);
            }
        }

        /// <summary>
        ///     Link state properties
        /// </summary>
        public SGLinkStateEnum LinkState
        {
            get
            {
                return this.linkState;
            }

            set
            {
                if (this.linkState == value)
                {
                    return;
                }

                this.linkState = value;
                this.EventAggregator.GetEvent<SecsGemLinkStateEvent>().Publish(this.linkState);

                bool bCommunicating = false;
                bool bDisable = false;
                if (this.linkState == SGLinkStateEnum.SG_Communicating)
                {
                    bCommunicating = true;
                }
                else if (this.linkState == SGLinkStateEnum.SG_Disabled)
                {
                    bDisable = true;
                }
                this.EventAggregator.GetEvent<SecsGemEnableCommStatusEvent>().Publish(new Tuple<bool, bool>(bCommunicating, bDisable));
            }
        }

        /// <summary>
        ///     Spool State properties
        /// </summary>
        public SGSpoolStateEnum SpoolState
        {
            get
            {
                return this.spoolState;
            }

            set
            {
                if (this.spoolState == value)
                {
                    return;
                }

                this.spoolState = value;
                this.EventAggregator.GetEvent<SecsGemSpoolStateEvent>().Publish(this.spoolState);
            }
        }

        #endregion Public Properties

        #region Properties

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator EventAggregator { get; set; }

        #endregion Properties

        #region Public Methods and Operators

        /// <summary>
        ///     Connect to Secsgem
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public bool Connect()
        {
            if (this.client.IsConnected())
            {
                return true;
            }

            // Init Socket with this PC IP address
            try
            {
                return this.client.InitSocket(false, this.serverAddrress, Convert.ToInt32(this.serverPort));
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        ///     The disconnect.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public bool Disconnect()
        {
            if (this.client.IsConnected())
            {
                this.client.m_clientSocket.Disconnect(true);
            }

            return true;
        }

        /// <summary>
        ///     The dispose.
        /// </summary>
        public void Dispose()
        {
            this.SendMessage(SecsGemCommand.CMD_H2S_CLOSE_SG_APPLN);
            this.endWork = true;
            this.secsGemThread.Join();
        }

        /// <summary>
        ///     Check connection
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public bool IsConnected()
        {
            return this.client.IsConnected();
        }

        /// <summary>
        /// The is process open.
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool IsProcessOpen(string name)
        {
            return Process.GetProcesses().Any(clsProcess => clsProcess.ProcessName.Contains(name));
        }

        /// <summary>
        /// send event for Data set download
        /// </summary>
        /// <param name="message">
        /// </param>
        public void OnDataSetDownloaded(SecsGemServerMessage message)
        {
            var dataSetDownloaded = new SecsGemReplyMessage(message);

            if (IsManualTrigger)
            {
                IsManualTrigger = false;
                this.EventAggregator.GetEvent<SecsGemDataSetDownloadedEvent>().Publish(dataSetDownloaded);
            }
            else
            {
                int lp = 0;
                if (dataSetDownloaded.message != SecsGemConstData.FAILED)
                {
                    lp = 1;
                }
                this.machineService.SendPostWinMsgToHandler(MessageConstantData.WM_ON_GUI_TO_HANDLER, MessageConstantData.GUI_TO_HANDLER_SECSGEM_DATASET_DOWNLOADED, lp);
            }
        }

        /// <summary>
        /// send event for Data set upload
        /// </summary>
        /// <param name="message">
        /// </param>
        public void OnDataSetUploaded(SecsGemServerMessage message)
        {
            IsDataSetUploaded = true;
            var datasetUploaded = new SecsGemReplyMessage(message);
            if (IsManualTrigger)
            {
                IsManualTrigger = false;
                this.EventAggregator.GetEvent<SecsGemDataSetUploadedEvent>().Publish(datasetUploaded);
            }
            else
            {
                if (uploaddatasetmodulelist.Count > 0)
                {
                    this.EventAggregator.GetEvent<SecsGemDataSetAutoUploadedEvent>().Publish(new Tuple<string, int>(datasetUploaded.message, uploaddatasetmodulelist[0].Item2));
                    uploaddatasetmodulelist.RemoveAt(0);
                }
            }
            IsDataSetUploading = false;
        }

        /// <summary>
        /// ECID change
        /// </summary>
        /// <param name="message">
        /// </param>
        public void OnEcidChanged(SecsGemServerMessage message)
        {
            var ecidChanged = new SecsGemReplyMessage(message);
            this.EventAggregator.GetEvent<SecsGemECIDChangedEvent>().Publish(ecidChanged);
        }

        /// <summary>
        /// General message received
        /// </summary>
        /// <param name="message"></param>
        public void OnGeneralMessageReceived(SecsGemServerMessage message)
        {
            var msg = new SecsGemReplyMessage(message);
            if (msg.message == "S9F9")
            {
                this.machineService.SendCommand(CommandString.CMD_STOP);
            }
        }

        /// <summary>
        /// send event for Recipe added
        /// </summary>
        /// <param name="message">
        /// </param>
        public void OnRecipeAdded(SecsGemServerMessage message)
        {
            var recipeAdded = new SecsGemReplyMessage(message);
            this.EventAggregator.GetEvent<SecsGemRecipeAddedEvent>().Publish(recipeAdded);
        }

        /// <summary>
        /// send event for Recipe all deleted
        /// </summary>
        /// <param name="x">
        /// </param>
        public void OnRecipeAllDeleted(SecsGemServerMessage x)
        {
            var recipeAllDeleteded = new SecsGemReplyMessage(x);
            this.EventAggregator.GetEvent<SecsGemRecipeAllDeletedEvent>().Publish(recipeAllDeleteded);
        }

        /// <summary>
        /// send event for Recipe deleted
        /// </summary>
        /// <param name="message">
        /// </param>
        public void OnRecipeDeleted(SecsGemServerMessage message)
        {
            var recipeDeleteded = new SecsGemReplyMessage(message);
            this.EventAggregator.GetEvent<SecsGemRecipeDeletedEvent>().Publish(recipeDeleteded.message);
            this.SendUpdateRecipeList();
        }

        /// <summary>
        /// send event for Recipe download
        /// </summary>
        /// <param name="message">
        /// </param>
        public void OnRecipeDownloaded(SecsGemServerMessage message)
        {
            var recipeDownloaded = new SecsGemReplyMessage(message);
            this.EventAggregator.GetEvent<SecsGemRecipeDownloadedEvent>().Publish(recipeDownloaded);
        }

        /// <summary>
        /// send event for Recipe edit
        /// </summary>
        /// <param name="message">
        /// </param>
        public void OnRecipeEdited(SecsGemServerMessage message)
        {
            var recipeEdited = new SecsGemReplyMessage(message);
            this.EventAggregator.GetEvent<SecsGemRecipeEditedEvent>().Publish(recipeEdited);
        }

        /// <summary>
        /// Get Recipe List from secsgem
        /// </summary>
        /// <param name="message">
        /// </param>
        public void OnRecipeList(SecsGemServerMessage message)
        {
            var recipelist = new SecsGemRecipeList(message);
            this.EventAggregator.GetEvent<SecsGemRecipeListEvent>().Publish(recipelist);
        }

        /// <summary>
        /// send event for Recipe upload
        /// </summary>
        /// <param name="message">
        /// </param>
        public void OnRecipeUploaded(SecsGemServerMessage message)
        {
            var recipeUploaded = new SecsGemReplyMessage(message);
            this.EventAggregator.GetEvent<SecsGemRecipeUploadedEvent>().Publish(recipeUploaded);
        }

        /// <summary>
        /// send event for remote command receive
        /// </summary>
        /// <param name="message">
        /// </param>
        public void OnRemoteCmdReceived(SecsGemServerMessage message)
        {
            var remoteCmdReceived = new SecsGemReplyMessage(message);
            if (remoteCmdReceived.message == "GOLOCAL")
            {
                SecsGemServiceExtensions.SendGoLocal(this);
            }
            else if (remoteCmdReceived.message == "GOREMOTE")
            {
                SecsGemServiceExtensions.SendGoRemote(this);
            }
            else
            {
                this.EventAggregator.GetEvent<SecsGemRemoteCmdReceivedEvent>().Publish(remoteCmdReceived.message);
            }
        }

        /// <summary>
        /// send event for strip map download
        /// </summary>
        /// <param name="message">
        /// </param>
        public void OnStripMapDownloaded(SecsGemServerMessage message)
        {
            var stripMapDownloaded = new SecsGemReplyMessage(message);
            if (IsManualTrigger)
            {
                IsManualTrigger = false;
                this.EventAggregator.GetEvent<SecsGemStripMapDownloadedEvent>().Publish(stripMapDownloaded);
            }
            else
            {
                int lp = 0;
                if (stripMapDownloaded.message != SecsGemConstData.FAILED)
                {
                    lp = 1;
                }
                this.machineService.SendPostWinMsgToHandler(MessageConstantData.WM_ON_GUI_TO_HANDLER, MessageConstantData.GUI_TO_HANDLER_SECSGEM_STRIPMAP_DOWNLOADED, lp);
            }
        }

        /// <summary>
        /// send event for wafer map download
        /// </summary>
        /// <param name="message">
        /// </param>
        public void OnWaferMapDownloaded(SecsGemServerMessage message)
        {
            IsWaferMapDownloaded = true;
            var waferMapDownloaded = new SecsGemReplyMessage(message);
            if (IsManualTrigger)
            {
                IsManualTrigger = false;
                this.EventAggregator.GetEvent<SecsGemWaferMapDownloadedEvent>().Publish(waferMapDownloaded);
            }
            else
            {
                if (downloadmodulelist.Count > 0)
                {
                    this.EventAggregator.GetEvent<SecsGemWaferMapAutoDownloadedEvent>().Publish(new Tuple<string, int>(waferMapDownloaded.message, downloadmodulelist[0].Item2));
                    downloadmodulelist.RemoveAt(0);
                }
            }
            IsWaferMapDownloading = false;
        }

        /// <summary>
        /// send event for wafer map upload
        /// </summary>
        /// <param name="message">
        /// </param>
        public void OnWaferMapUploaded(SecsGemServerMessage message)
        {
            IsWaferMapUploaded = true;
            var waferMapUploaded = new SecsGemReplyMessage(message);
            if (IsManualTrigger)
            {
                IsManualTrigger = false;
                this.EventAggregator.GetEvent<SecsGemWaferMapUploadedEvent>().Publish(waferMapUploaded);
            }
            else
            {
                if (uploadmodulelist.Count > 0)
                {
                    this.EventAggregator.GetEvent<SecsGemWaferMapAutoUploadedEvent>().Publish(new Tuple<string, int>(waferMapUploaded.message, uploadmodulelist[0].Item2));
                    uploadmodulelist.RemoveAt(0);
                }
            }
            IsWaferMapUploading = false;
        }

        /// <summary>
        /// Send Alarn Off
        /// </summary>
        /// <param name="alarmId">
        /// </param>
        /// <param name="alarmText">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool SendAlarmOff(uint alarmId, string alarmText)
        {
            if (alarmId == 0)
            {
                return false;
            }

            if (this.enableForAllMode == 0)
            {
                if (this.enumSgMainMode != SGMainModeEnum.PRODUCTION)
                {
                    return false;
                }
            }

            if (string.IsNullOrEmpty(alarmText))
            {
                return this.SendMessage(SecsGemCommand.CMD_H2S_SEND_ALARM, alarmId.ToString(CultureInfo.InvariantCulture), "OFF");
            }

            return this.SendMessage(SecsGemCommand.CMD_H2S_SEND_ALARM, alarmId.ToString(CultureInfo.InvariantCulture), "OFF", alarmText);
        }

        /// <summary>
        /// Send Alarn On
        /// </summary>
        /// <param name="alarmId">
        /// </param>
        /// <param name="alarmText">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool SendAlarmOn(uint alarmId, string alarmText)
        {
            if (alarmId == 0)
            {
                return false;
            }

            if (this.enableForAllMode == 0)
            {
                if (this.enumSgMainMode != SGMainModeEnum.PRODUCTION)
                {
                    return false;
                }
            }

            // #H2S_SEND_ALARM,<nAlarmID>,ON,<sAlarmText><CR>
            if (alarmText == string.Empty)
            {
                return this.SendMessage(SecsGemCommand.CMD_H2S_SEND_ALARM, alarmId.ToString(CultureInfo.InvariantCulture), "ON");
            }

            return this.SendMessage(SecsGemCommand.CMD_H2S_SEND_ALARM, alarmId.ToString(CultureInfo.InvariantCulture), "ON", alarmText);
        }

        /// <summary>
        ///     Closed secsgem Application,CMD_H2S_CLOSE_SG_APPLN
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public bool SendClosedSecsGemApplication()
        {
            if (this.SendMessage(SecsGemCommand.CMD_H2S_CLOSE_SG_APPLN))
            {
                this.sgstate = SGState.CLOSING;
                return true;
            }

            return false;
        }

        /// <summary>
        /// The send data.
        /// </summary>
        /// <param name="data">
        /// The data.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool SendData(string data)
        {
            return this.client.Send(data + MessageEnd);
        }

        /// <summary>
        /// Send Event,CMD_H2S_SEND_EVENT
        /// </summary>
        /// <param name="eventId">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool SendEvent(uint eventId)
        {
            if (eventId == 0)
            {
                return false;
            }

            if (this.enableForAllMode != 0)
            {
                return this.SendMessage(SecsGemCommand.CMD_H2S_SEND_EVENT, eventId.ToString(CultureInfo.InvariantCulture));
            }

            if (this.enumSgMainMode != SGMainModeEnum.PRODUCTION)
            {
                return false;
            }
            if (this.enumSgMainMode != SGMainModeEnum.PRODUCTION)
            {
                return false;
            }

            return this.SendMessage(SecsGemCommand.CMD_H2S_SEND_EVENT, eventId.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Send main Mode
        /// </summary>
        /// <param name="mainMode">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool SendMainMode(SGMainModeEnum mainMode)
        {
            if (!IsMainMode(mainMode))
            {
                return false;
            }

            this.enumSgMainMode = mainMode;
            bool bRet = false;
            bRet = this.SendMessage(SecsGemCommand.CMD_H2S_MAINMODE, this.mainModeMapper.StringValue(mainMode));
            if (bRet)
            {
                this.EventAggregator.GetEvent<SecsGemModeChangedEvent>().Publish(mainMode);
            }
            return bRet;
        }

        /// <summary>
        /// Send Process State
        /// </summary>
        /// <param name="processState">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool SendProcessState(string porcessstate)
        {
            return this.SendMessage(SecsGemCommand.CMD_H2S_MACHINE_STATE, porcessstate);
        }

        /// <summary>
        ///     Send Current Machine state
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public bool SendUpdateCurrentParameters()
        {
            bool res = true;
            int i = 0;
            while (res)
            {
                switch (i)
                {
                    case 0:
                        res = this.SendMessage(
                            SecsGemCommand.CMD_H2S_CURRENT_MAINMODE,
                            this.mainModeMapper.StringValue(this.enumSgMainMode));
                        break;

                    case 1:
                        res = this.SendMessage(
                            SecsGemCommand.CMD_H2S_CURRENT_USERLEVEL,
                            this.userLevelMapper.StringValue(this.enumSgLoginUser));
                        break;

                    case 2:
                        return this.SendMessage(
                            SecsGemCommand.CMD_H2S_CURRENT_MACHINE_STATE, "IDLE");
                }

                i++;
                if (i > 3)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Send User Level
        /// </summary>
        /// <param name="userLevel">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool SendUserLevel(SGUserLevelEnum userLevel)
        {
            if (IsUserLevel(userLevel))
            {
                this.enumSgLoginUser = userLevel;
                return this.SendMessage(SecsGemCommand.CMD_H2S_USERLEVEL, this.userLevelMapper.StringValue(userLevel));
            }

            return false;
        }

        /// <summary>
        /// OnCommand secsgem Ip address and Port
        /// </summary>
        /// <param name="strPort">
        /// </param>
        /// <param name="strIpAdress">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool SetSecsGemIpAddressAndPort(string strPort, string strIpAdress)
        {
            int portNumber = Convert.ToInt32(strPort);
            if (portNumber < 0 || portNumber > 9999)
            {
                this.serverPort = "2000";
            }
            else
            {
                this.serverPort = strPort;
            }

            this.serverAddrress = strIpAdress;
            this.log.Info("OnCommand SecsGemIP and Port:" + this.serverAddrress + "," + this.serverPort);

            return true;
        }

        /// <summary>
        ///     Start Secsgem
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public bool Start()
        {
            IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
            bool bSecsGemCapable = configIni.GetBool("SECSGEM", "SecsGemCapable", "0", true);

            if (!bSecsGemCapable)
            {
                //MessageBoxView msgbox = new MessageBoxView("SecsGem Capable is disable in Config.ini file!");
                //msgbox.ShowDialog();
                return false;
            }
            try
            {
                this.SetSecsGemIpAddressAndPort("2000", "127.0.0.1");
                this.sgstate = SGState.STARTING;
                this.log.Info("TiSecsGem Application Start!");
                return true;
            }
            catch (Exception ex)
            {
                // Console.WriteLine(ex.Message);
                MessageBox.Show("TiSecsGem Application Start Error:" + ex.Message);
                this.OnSecsGemInitialStateUpdate();
                this.log.Error("TiSecsGem Application Start Error:", ex);
            }

            return false;
        }

        #endregion Public Methods and Operators

        #region Methods

        /// <summary>
        /// Check main mode
        /// </summary>
        /// <param name="mainMode">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        private static bool IsMainMode(SGMainModeEnum mainMode)
        {
            switch (mainMode)
            {
                case SGMainModeEnum.ENGINEERING:
                case SGMainModeEnum.NOMATERIAL:
                case SGMainModeEnum.NONSCHEDULED:
                case SGMainModeEnum.PRODUCTION:
                case SGMainModeEnum.SCHEDULED:
                    return true;

                default:
                    return false;
            }
        }

        /// <summary>
        /// Check process state
        /// </summary>
        /// <param name="processState">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        private static bool IsProcessState(SGProcessStateEnum processState)
        {
            switch (processState)
            {
                case SGProcessStateEnum.ENGINEERING:
                case SGProcessStateEnum.ESTOP:
                case SGProcessStateEnum.IDLE:
                case SGProcessStateEnum.INITERROR:
                case SGProcessStateEnum.INITIALIZED:
                case SGProcessStateEnum.INITIALIZING:
                case SGProcessStateEnum.INITSTOP:
                case SGProcessStateEnum.JAM:
                case SGProcessStateEnum.RUNNING:
                case SGProcessStateEnum.SCHEDULE:
                case SGProcessStateEnum.STOP:
                    return true;

                default:
                    return false;
            }
        }

        /// <summary>
        /// Check User Level
        /// </summary>
        /// <param name="userLevel">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        private static bool IsUserLevel(SGUserLevelEnum userLevel)
        {
            switch (userLevel)
            {
                case SGUserLevelEnum.ENGINEER:
                case SGUserLevelEnum.OPERATOR:
                case SGUserLevelEnum.SUPERUSER:
                case SGUserLevelEnum.TECHNICIAN:
                    return true;

                default:
                    return false;
            }
        }

        /// <summary>
        /// Mapping function
        /// </summary>
        /// <param name="key">
        /// </param>
        /// <param name="message">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        private bool OnCommand(string key, SecsGemServerMessage message)
        {
            if (!this.mapping.ContainsKey(key))
            {
                return false;
            }

            var onCommand = this.mapping[key];
            onCommand(message);

            return true;
        }

        /// <summary>
        ///     Initial secsgem state
        /// </summary>
        private void OnSecsGemInitialStateUpdate()
        {
            this.ControlState = SGControlStateEnum.SG_SecsGemOffline;
            this.LinkState = SGLinkStateEnum.SG_Disabled;
            this.SpoolState = SGSpoolStateEnum.SG_SpoolInactive;
            this.E10State = SGE10StateEnum.SG_Standby;
            this.HanderLinkState = SGHandlerLinkStateEnum.SG_NotConnected;
        }

        /// <summary>
        /// Received message from Secsgem
        /// </summary>
        /// <param name="strMessage">
        /// </param>
        private void ProcessMessageClient1(string strMessage)
        {
            var msg = new SecsGemServerMessage(strMessage);
            if (!this.OnCommand(msg.Command, msg))
            {
                this.log.ErrorFormat("Unknown command received: {0}", msg.Command);
            }
        }

        /// <summary>
        ///     The secs gem start closed thread.
        /// </summary>
        private void SecsGemStartClosedThread()
        {
            Thread.Sleep(2000);
            var oldState = SGState.IDLE;
            int count = 0;
            while (!this.endWork)
            {
                if (oldState != this.sgstate)
                {
                    count = 0;
                    oldState = this.sgstate;
                }

                switch (this.sgstate)
                {
                    case SGState.IDLE:

                        break;

                    case SGState.STARTING:
                        {
                            if (count == 0)
                            {
                                try
                                {
                                    Process.Start(SecsGemConstData.TISECSGEM_EXE);
                                }
                                catch (Win32Exception e)
                                {
                                    this.log.ErrorFormat("Process.Start({0}) failed!", SecsGemConstData.TISECSGEM_EXE, e);
                                    this.OnSecsGemInitialStateUpdate();
                                    this.sgstate = SGState.IDLE;
                                    this.log.Warn("Fail to connect to TisecsGem Application!");
                                    break;
                                }

                                Thread.Sleep(2000);
                            }

                            count++;
                            if (count > 50)
                            {
                                count = 0;
                                this.OnSecsGemInitialStateUpdate();
                                this.sgstate = SGState.IDLE;
                                this.log.Warn("Fail to connect to TisecsGem Application!");
                                break;
                            }

                            if (this.Connect())
                            {
                                count = 0;
                                this.HanderLinkState = SGHandlerLinkStateEnum.SG_Connected;
                                this.SendUpdateCurrentParameters();
                                this.sgstate = SGState.IDLE;
                                this.log.Info("TisecsGem Application is successful started!");
                            }

                            break;
                        }

                    case SGState.CLOSING:
                        {
                            count++;
                            if (count > 50)
                            {
                                count = 0;
                                // this.OnSecsGemInitialStateUpdate();
                                // this.sgstate = SGState.IDLE;
                                this.log.Warn("Fail to Close TiSecsgem Application, timeout error!");
                                //MessageBoxView messagebox = new MessageBoxView("Fail to Close TiSecsgem Application, timeout error!");
                                // messagebox.ShowDialog();
                                break;
                            }

                            if (!this.IsProcessOpen("MIT-Ti SecsGem"))
                            {
                                this.OnSecsGemInitialStateUpdate();
                                this.sgstate = SGState.IDLE;
                                this.log.Info("TisecsGem Application is successful closed!");
                            }

                            break;
                        }
                    case SGState.WAFERMAPDOWNLOADING:
                        {
                            count++;
                            if (count > 200)
                            {
                                count = 0;
                                this.sgstate = SGState.IDLE;
                                this.log.Warn("Fail to download wafer map!Timeout Error!");

                                string str = SecsGemCommand.CMD_S2H_WAFERMAP_DOWNLOADED + "," + SecsGemReplyMessage.TIMEOUT;
                                SecsGemServerMessage message = new SecsGemServerMessage(str);
                                SecsGemReplyMessage waferMapDownloaded = new SecsGemReplyMessage(message);
                                if (IsManualTrigger)
                                {
                                    IsManualTrigger = false;
                                    this.EventAggregator.GetEvent<SecsGemWaferMapDownloadedEvent>().Publish(waferMapDownloaded);
                                }
                                else
                                {
                                    if (downloadmodulelist.Count > 0)
                                    {
                                        this.EventAggregator.GetEvent<SecsGemWaferMapAutoDownloadedEvent>().Publish(new Tuple<string, int>(waferMapDownloaded.message, downloadmodulelist[0].Item2));
                                        downloadmodulelist.RemoveAt(0);
                                    }
                                    IsWaferMapDownloaded = false;
                                    IsWaferMapDownloading = false;
                                }
                                break;
                            }

                            if (IsWaferMapDownloaded)
                            {
                                IsWaferMapDownloaded = false;
                                count = 0;
                                this.sgstate = SGState.IDLE;
                                this.log.Info("Wafer map down load is successful");
                            }
                            break;
                        }
                    case SGState.WAFERMAPUPLOADING:
                        {
                            count++;
                            if (count > 200)
                            {
                                count = 0;
                                this.sgstate = SGState.IDLE;
                                this.log.Warn("Fail to upload wafer map!Timeout Error!");

                                string str = SecsGemCommand.CMD_S2H_WAFERMAP_UPLOADED + "," + SecsGemReplyMessage.TIMEOUT;
                                SecsGemServerMessage message = new SecsGemServerMessage(str);
                                SecsGemReplyMessage waferMapUploaded = new SecsGemReplyMessage(message);
                                if (IsManualTrigger)
                                {
                                    IsManualTrigger = false;
                                    this.EventAggregator.GetEvent<SecsGemWaferMapUploadedEvent>().Publish(waferMapUploaded);
                                }
                                else
                                {
                                    if (uploadmodulelist.Count > 0)
                                    {
                                        this.EventAggregator.GetEvent<SecsGemWaferMapAutoUploadedEvent>().Publish(new Tuple<string, int>(waferMapUploaded.message, uploadmodulelist[0].Item2));
                                    }
                                    uploadmodulelist.RemoveAt(0);
                                    IsWaferMapUploaded = false;
                                    IsWaferMapUploading = false;
                                }
                                break;
                            }

                            if (IsWaferMapUploaded)
                            {
                                IsWaferMapUploaded = false;
                                count = 0;
                                this.sgstate = SGState.IDLE;
                                this.log.Info("Wafer map up load is successful");
                            }
                            break;
                        }
                    case SGState.DATASETUPLOADING:
                        {
                            count++;
                            if (count > 200)
                            {
                                count = 0;
                                this.sgstate = SGState.IDLE;
                                this.log.Warn("Fail to upload dataset!Timeout Error!");

                                string str = SecsGemCommand.CMD_S2H_DATASET_UPLOADED + "," + SecsGemReplyMessage.TIMEOUT;
                                SecsGemServerMessage message = new SecsGemServerMessage(str);
                                SecsGemReplyMessage datasetUploaded = new SecsGemReplyMessage(message);
                                if (IsManualTrigger)
                                {
                                    IsManualTrigger = false;
                                    this.EventAggregator.GetEvent<SecsGemDataSetUploadedEvent>().Publish(datasetUploaded);
                                }
                                else
                                {
                                    if (uploaddatasetmodulelist.Count > 0)
                                    {
                                        this.EventAggregator.GetEvent<SecsGemDataSetAutoUploadedEvent>().Publish(new Tuple<string, int>(datasetUploaded.message, uploaddatasetmodulelist[0].Item2));
                                    }
                                    uploaddatasetmodulelist.RemoveAt(0);
                                    IsDataSetUploaded = false;
                                    IsDataSetUploading = false;
                                }
                                break;
                            }

                            if (IsDataSetUploaded)
                            {
                                IsDataSetUploaded = false;
                                count = 0;
                                this.sgstate = SGState.IDLE;
                                this.log.Info("DataSet up load is successful");
                            }
                            break;
                        }
                }
                if (downloadmodulelist.Count > 0)
                {
                    if (!IsWaferMapDownloading)
                    {
                        WaferMapDownload(downloadmodulelist[0]);
                    }
                }
                else if (uploadmodulelist.Count > 0)
                {
                    if (!IsWaferMapUploading)
                    {
                        WaferMapUpload(uploadmodulelist[0]);
                    }
                }
                else if (uploaddatasetmodulelist.Count > 0)
                {
                    if (!IsDataSetUploading)
                    {
                        DataSetUpload(uploaddatasetmodulelist[0]);
                    }
                }

                if ((this.sgstate != SGState.STARTING) && (this.sgstate != SGState.CLOSING))
                {
                    bool bCurrentStatus = this.IsConnected();
                    if (bCurrentStatus != bPreviousStatus)
                    {
                        bPreviousStatus = bCurrentStatus;

                        var handersegemconnect = bCurrentStatus ? SGHandlerLinkStateEnum.SG_Connected : SGHandlerLinkStateEnum.SG_NotConnected;
                        // this.HanderLinkState = handersegemconnect;
                        if (!bCurrentStatus)
                        {
                            this.OnSecsGemInitialStateUpdate();
                        }
                    }
                }
                Thread.Sleep(100);
            }
        }

        /// <summary>
        /// Call back function for network connect error
        /// </summary>
        /// <param name="strMessage">
        /// </param>
        private void UpdateMessageNetwork(string strMessage)
        {
            // write to log file.
            this.log.Debug(strMessage);
        }

        /// <summary>
        /// Secsgem upload wafer map request function
        /// </summary>
        /// <param name="?"></param>
        public void OnWaferUploadRequest(Tuple<string, int> waferdata)
        {
            uploadmodulelist.Add(waferdata);
        }

        /// <summary>
        /// OnDataSetUploadRequest
        /// </summary>
        /// <param name="datasetdata"></param>
        public void OnDataSetUploadRequest(Tuple<string, int> datasetdata)
        {
            uploaddatasetmodulelist.Add(datasetdata);
        }

        /// <summary>
        /// WaferMapUpload
        /// </summary>
        /// <param name="waferdata"></param>
        public void WaferMapUpload(Tuple<string, int> waferdata)
        {
            IsManualTrigger = false;
            IsWaferMapUploaded = false;
            IsWaferMapUploading = true;

            if (string.IsNullOrEmpty(waferdata.Item1))
            {
                uploadmodulelist.RemoveAt(0);

                ShowMessageBox("Error:Upload Wafer Map file name is empty!");
                return;
            }
            SecsGemServiceExtensions.SendUploadWaferMap(this, waferdata.Item1);
            this.sgstate = SGState.WAFERMAPUPLOADING;
        }

        /// <summary>
        /// DataSetUpload
        /// </summary>
        /// <param name="uploddataset"></param>
        public void DataSetUpload(Tuple<string, int> uploddataset)
        {
            IsManualTrigger = false;
            IsDataSetUploaded = false;
            IsDataSetUploading = true;

            if (string.IsNullOrEmpty(uploddataset.Item1))
            {
                uploaddatasetmodulelist.RemoveAt(0);

                ShowMessageBox("Error: Upload DataSet file name is empty!");

                return;
            }
            SecsGemServiceExtensions.SendUploadData(this, uploddataset.Item1);
            this.sgstate = SGState.DATASETUPLOADING;
        }

        /// <summary>
        /// secsgrem upload wafer map request function
        /// </summary>
        /// <param name="?"></param>
        public void OnWaferDownloadRequest(Tuple<string, int> waferdata)
        {
            downloadmodulelist.Add(waferdata);
        }

        /// <summary>
        ///
        /// </summary>
        public void WaferMapDownload(Tuple<string, int> waferdata)
        {
            IsManualTrigger = false;
            IsWaferMapDownloaded = false;
            IsWaferMapDownloading = true;

            var wafermap = new SecsGemWaferMap();
            wafermap.sWaferMapID = waferdata.Item1;
            wafermap.strFNLoc = "0";
            wafermap.strRotAngle = "0";
            wafermap.strOrgLoc = "0";
            wafermap.strBinCodeEq = "1";
            wafermap.strNullBinCodeEq = ".";

            if (string.IsNullOrEmpty(wafermap.sWaferMapID))
            {
                ShowMessageBox("Error:Download Wafer Map ID is empty!");
                return;
            }

            SecsGemServiceExtensions.SendDownloadWaferMap(this, wafermap);
            this.sgstate = SGState.WAFERMAPDOWNLOADING;
        }

        /// <summary>
        /// Closed secsgem application
        /// </summary>
        /// <param name="?"></param>
        public void OnCloseSecsgemApp(string str)
        {
            this.SendMessage(SecsGemCommand.CMD_H2S_CLOSE_SG_APPLN);
        }

        /// <summary>
        /// On Run Mode Updated
        /// </summary>
        /// <param name="runmode"></param>
        private void OnRunModeUpdated(RunModeEnum runmode)
        {
            string mcstate = GetMachineStateNumeric(runmode);
            this.SendProcessState(mcstate);
        }

        /// <summary>
        /// OnMainModeChange
        /// </summary>
        /// <param name="enumMainMode"></param>
        public void OnMainModeChange(SGMainModeEnum enumMainMode)
        {
            this.MainModeState = enumMainMode;
        }

        /// <summary>
        /// Get Machine State Numeric
        /// </summary>
        /// <param name="runmode"></param>
        /// <returns></returns>
        public string GetMachineStateNumeric(RunModeEnum runmode)
        {
            string machinestate = "IDLE";
            switch (runmode)
            {
                case RunModeEnum.MCIDLE:
                    {
                        machinestate = "IDLE";
                        break;
                    }
                case RunModeEnum.MCINITIALIZING:
                    {
                        machinestate = "INITIALIZING";
                        break;
                    }
                case RunModeEnum.MCINITIALIZED:
                    {
                        machinestate = "INITIALIZED";
                        break;
                    }
                case RunModeEnum.MCRUNNING:
                    {
                        machinestate = "RUNNING";
                        break;
                    }
                case RunModeEnum.MCSTOPINI:
                    {
                        machinestate = "INIT STOP";
                        break;
                    }
                case RunModeEnum.MCINITERROR:
                    {
                        machinestate = "INIT ERROR";
                        break;
                    }
                case RunModeEnum.MCSTOPRUN:
                    {
                        machinestate = "STOP";
                        break;
                    }
                case RunModeEnum.MCRUNJAM:
                    {
                        machinestate = "JAM";
                        break;
                    }
                case RunModeEnum.ESTOP:
                    {
                        machinestate = "ESTOP";
                        break;
                    }
            }
            return machinestate;
        }

        public void OnSendRemoteCommandAckToHost(Tuple<string, int> remoteack)
        {
            if (HanderLinkState == SGHandlerLinkStateEnum.SG_NotConnected)
            {
                return;
            }
            if (bRemoteAck)
            {
                this.SendAcknowledgeRemoteCommand(remoteack.Item1, remoteack.Item2);
            }

            if (remoteack.Item2 == (int)SECSGEM_REMOTEACK.ACCEPT)
            {
                SendEvent(Gemcppbase.RmtCmdAcceptEvent);
            }
            else
            {            
                SendEvent(Gemcppbase.RmtCmdRejectEvent);
            }
        }
        /// <summary>
        /// Send Event To Host
        /// </summary>
        /// <param name="ievent"></param>
        public void OnSendEventToHost(uint eventid)
        {
            if (HanderLinkState == SGHandlerLinkStateEnum.SG_NotConnected)
            {
                return;
            }
            SendEvent(eventid);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="viddata"></param>
        public void OnSendVidToHost(Tuple<int, int, string> viddata)
        {
            if (HanderLinkState == SGHandlerLinkStateEnum.SG_NotConnected)
            {
                return;
            }
            int vidid = viddata.Item1;
            int format = viddata.Item2;
            string data = viddata.Item3;
            this.SendVariableValue(vidid, format, data);
        }

        /// <summary>
        ///
        /// </summary>
        public void OnSendMapManualRequest(bool bmanual)
        {
            IsManualTrigger = bmanual;
        }

        /// <summary>
        /// AlarmUpdateEventReceived
        /// </summary>
        /// <param name="alarmInfo"></param>
        public void AlarmUpdateEventReceived(AlarmInfo alarmInfo)
        {
            if ((alarmInfo.Id == -1) || (alarmInfo.Id == -2))// for reset alarm button for clear all alarm message
            {
                this.SendClearAllAlarms();
                return;
            }

            if (alarmInfo.AlarmDto == null)
            {
                return;
            }
            if (alarmInfo.AlarmDto.AlarmType != AlarmType.Jam)//Warning
            {
                if (!bSendWarning)
                {
                    return;
                }
            }

            if (alarmInfo.State == 1)
            {
                SendAlarmOn((uint)alarmInfo.Id, "");
            }
            //else
            //{
            //    SendAlarmOff((uint)alarmInfo.Id, "");
            //}
        }

        /// <summary>
        /// ShowErrorMessage
        /// </summary>
        /// <param name="msg"></param>
        public void ShowMessageBox(string msg)
        {
            MessageBoxView msgbox = new MessageBoxView(msg);
            msgbox.ShowDialog();
        }

        /// <summary>
        /// OnMachineControlMessageReceived
        /// </summary>
        /// <param name="wp"></param>
        private void OnMachineControlMessageReceived(int wp)
        {
            if (wp == (int)MessageConstantData.CONTROL_MSG_ENUM.CTRL_ALL_RUNS_RDY)
            {
                IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
                bool bSecsgemAutoConnect = configIni.GetBool("SECSGEM", "AutoConnect", "0");
                if (!bSecsgemAutoConnect)
                {
                    return;
                }
                Start();
            }
        }

        #endregion Methods
    }
}