namespace MitLib.Modules.SecsGem.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Win32;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Views;
    using MitLib.Modules.SecsGem.Data;
    using MitLib.Modules.SecsGem.Events;
    using MitLib.Modules.SecsGem.Interfaces;
    using MitLib.Modules.SecsGem.Models;
    using MitLib.Modules.SecsGem.Services;
    using System;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.IO;
    using System.Windows.Input;
    using MitLib.Infrastructure.RecipeHandlers;
    using MitLib.Infrastructure.RecipeDatas;
    using MitLib.Utility.IniFiles;
    using MitLib.Infrastructure.IniFile;
    using Microsoft.Practices.Prism;
    using MitLib.Infrastructure.Models;

    using MitLib.Infrastructure.Interfaces;
    using MitLib.InfrastructureModules.DataRunId;
    using MitLib.InfrastructureModules.Data;
    using MitLib.Utility.ZipUnZipFile;
    using Utility;
    using System.Runtime.InteropServices;
    using System.Windows.Interop;

    using MitLib.Utility.TCPIP;
    using System.Threading;
    using System.Windows;
    using MitLib.Infrastructure.Behavior;
    using MitLib.Infrastructure.DataEnum;
    using MitLib.Infrastructure.Enums;
    using MitLib.Infrastructure.Logging;

    [Export]
    public class SecsGemRecipeViewModel : ViewModelBase, IActiveAware
    {
        private readonly IMachineService machineService;
        private RunId run = new RunId();
        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
        private IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);
        private const string PKG_DATA_PATH = @"D:\Machine\Database\MitPkg.mdb";

        private readonly Client client = new Client();

        private bool IsEnableCommunicatingStatus = false;
        private bool IsConnectedStatus = false;

        private bool bDeleteRecipe = false;
        private bool bAddRecipe = false;

        /// <summary>
        ///     The _mylist.
        /// </summary>
        private readonly ObservableCollection<string> _mylist = new ObservableCollection<string>();
        private readonly ObservableCollection<string> _myaddlist = new ObservableCollection<string>();
        /// <summary>
        ///     The m_ secsgem service.
        /// </summary>
        private readonly ISecsGemService m_SecsgemService;

        /// <summary>
        /// Recipe Handler
        /// </summary>
        private readonly IRecipeHandler _recipeHandler;
        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator _eventAggregator { get; set; }

        private IniFile confinifile = new IniFile(IniConstData.CONFIG_INI);

        [ImportingConstructor]
        public SecsGemRecipeViewModel(IMachineService _machineService, IEventAggregator eventAggregator, ISecsGemService secsgemService, IRecipeHandler recipeHandler)
        {
            this.machineService = _machineService;
            this.m_SecsgemService = secsgemService;
            this._recipeHandler = recipeHandler;
            this._eventAggregator = eventAggregator;

            this.UploadRecipeCommand = new DelegateCommand<object>(this.SecsGemUploadRecipe);
            this.DownloadRecipeCommand = new DelegateCommand<object>(this.SecsGemDownloadRecipe);
            this._eventAggregator.GetEvent<RMSUploadEvent>().Subscribe(this.SecsGemUploadRecipe, ThreadOption.BackgroundThread);
            this._eventAggregator.GetEvent<RMSDownloadEvent>().Subscribe(this.SecsGemDownloadRecipe, ThreadOption.BackgroundThread);
            this._eventAggregator.GetEvent<RMSStartLotEvent>().Subscribe(this.SecsGemStartLot, ThreadOption.BackgroundThread);
            this._eventAggregator.GetEvent<RMSEndLotEvent>().Subscribe(this.SecsGemEndtLot, ThreadOption.BackgroundThread);
            this._eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            this._eventAggregator.GetEvent<SecsgemAlarmEvent>().Subscribe(SecsGemAlarm, ThreadOption.BackgroundThread);
            this._eventAggregator.GetEvent<SecsgemBarcodeIDEvent>().Subscribe(SecsGemBarcode, ThreadOption.UIThread);
            this._eventAggregator.GetEvent<RMSErrorEvent>().Subscribe(SecsGemError, ThreadOption.UIThread);
            this._eventAggregator.GetEvent<SecsgemParameterChangeEvent>().Subscribe(SecsGemParameterChange, ThreadOption.UIThread);

            this.UpdateRecipeListCommand = new DelegateCommand(this.SecsGemUpdateRecipeList);
            this.AddRecipeCommand = new DelegateCommand(this.SecsGemAddRecipe);
            this.DeleteRecipeCommand = new DelegateCommand(this.SecsGemDeleteRecipe);
            this.AddUserRecipeCommand = new DelegateCommand(this.SecsGemAddUserRecipe);
            this.cmdLoadedCommand = new DelegateCommand(this.onLoaded);
            this.cmdUnLoadedCommand = new DelegateCommand(this.onUnloaded);

            this._eventAggregator.GetEvent<SecsGemRecipeAddedEvent>().Subscribe(this.OnRecipeAdded, ThreadOption.UIThread);
            this._eventAggregator.GetEvent<SecsGemRecipeListEvent>().Subscribe(this.OnRecipeList, ThreadOption.UIThread);
            this._eventAggregator.GetEvent<SecsGemRecipeDeletedEvent>().Subscribe(this.OnRecipeDeleted, ThreadOption.UIThread);
            this._eventAggregator.GetEvent<SecsGemRecipeDownloadedEvent>().Subscribe(this.OnRecipeDownloaded, ThreadOption.UIThread);
            this._eventAggregator.GetEvent<SecsGemRecipeUploadedEvent>().Subscribe(this.OnRecipeUploaded, ThreadOption.UIThread);
            this._eventAggregator.GetEvent<SecsGemConnectedEvent>().Subscribe(this.OnHandlerLinkState, ThreadOption.UIThread);
            this._eventAggregator.GetEvent<SecsGemRecipeRequestEvent>().Subscribe(this.OnRecipeRequest, ThreadOption.UIThread);
            this._eventAggregator.GetEvent<EndLotCompletedEvent>().Subscribe(this.OnBtnStatusUpdate, ThreadOption.UIThread);
            this._eventAggregator.GetEvent<LotStartedEvent>().Subscribe(OnLotStarted, ThreadOption.UIThread);
            this._eventAggregator.GetEvent<SecsGemLinkStateEvent>().Subscribe(this.OnLinkStateChange, ThreadOption.UIThread);

            this.SecsGemUpdateRecipeList();
            IsUserRecipeEnable = confinifile.GetBool("SECSGEM", "RecipeLoadFromzip", "TRUE", true);

            if (configIni.GetString(IniConstData.SECSGEM_SECTION_NAME, "Enable", "", false) == "Yes")
            {
                IsSecsEnable = true;

                if (configIni.GetString(IniConstData.SECSGEM_SECTION_NAME, "Bench Debug ", "", false) == "No")
                {
                    serverAddrress = configIni.GetString(IniConstData.SECSGEM_SECTION_NAME, "IP Address", "", false);
                    serverPort = configIni.GetString(IniConstData.SECSGEM_SECTION_NAME, "Port No", "", false);
                }

                this.client.m_pfnProcessMessageCallBack = this.ProcessMessageClient1;
                this.client.m_pfnReturnMessageCallBack = this.ReturnMessageClient1;
                this.client.m_pfnUpdateMessageCallBack = this.UpdateMessageNetwork;
                Connect();
                Start();
            }
            else
                IsSecsEnable = false;
        }

        private bool m_active;
        public event EventHandler IsActiveChanged;
        public bool IsActive
        {
            get { return m_active; }
            set
            {
                m_active = value;
                if(value)
                {
                }
            }
        }
        public void onLoaded()
        {
            if (IsActive)
            {
                this.UpdateRecipeList();
                this.SecsGemUpdateRecipeList();
            }
        }
        public void onUnloaded()
        {
        }


        #region Public Properties
        /// <summary>
        /// Gets or sets the Loaded Command.
        /// </summary>
        public ICommand cmdLoadedCommand { get; set; }
        /// <summary>
        /// Gets or sets the Loaded Command.
        /// </summary>
        public ICommand cmdUnLoadedCommand { get; set; }

        /// <summary>
        ///     Gets or sets the add recipe command.
        /// </summary>
        public ICommand AddRecipeCommand { get; set; }

        public ICommand AddUserRecipeCommand { get; set; }

        /// <summary>
        ///     Gets or sets the delete recipe command.
        /// </summary>
        public ICommand DeleteRecipeCommand { get; set; }

        /// <summary>
        ///     Gets or sets the download recipe command.
        /// </summary>
        public ICommand DownloadRecipeCommand { get; set; }

        /// <summary>
        ///     Gets or sets the download recipe name.
        /// </summary>
        public string DownloadRecipeName { get; set; }
        
        public bool IsUserRecipeEnable
        {
            get
            {
                return this.GetValue(() => this.IsUserRecipeEnable);
            }

            set
            {
                this.SetValue(() => this.IsUserRecipeEnable, value);
            }
        }
        /// <summary>
        ///     Gets or sets a value indicating whether is connected.
        /// </summary>
        public bool IsConnected
        {
            get
            {
                return this.GetValue(() => this.IsConnected);
            }

            set
            {
                this.SetValue(() => this.IsConnected, value);
            }
        }
         /// <summary>
        /// Is online communicating
        /// </summary>
        public bool IsEnableCommunicating
        {
            get
            {
                return this.GetValue(() => this.IsEnableCommunicating);
            }

            set
            {
                this.SetValue(() => this.IsEnableCommunicating, value);
            }
        }
        
        /// <summary>
        ///     Gets or sets the recipe list box_ selected.
        /// </summary>
        public string RecipeListBox_Selected { get; set; }

        /// <summary>
        ///     Gets the recipe list data.
        /// </summary>
        public ObservableCollection<string> RecipeListData
        {
            get
            {
                return this._mylist;
            }
        }
        /// <summary>
        /// AddRecipeListBox_Selected
        /// </summary>
        public string AddRecipeListBox_Selected { get; set; }
        /// <summary>
        /// AddRecipeListData
        /// </summary>
        public ObservableCollection<string> AddRecipeListData
        {
            get
            {
                return this._myaddlist;
            }
        }
        /// <summary>
        ///     Button click
        /// </summary>
        public ICommand UpdateRecipeListCommand { get; set; }

        /// <summary>
        ///     Gets or sets the upload recipe command.
        /// </summary>
        public ICommand UploadRecipeCommand { get; set; }

        #endregion Public Properties

        /// <summary>
        /// Link state change
        /// </summary>
        /// <param name="enumHandlerLink">
        /// The enum Handler Link.
        /// </param>
        public void OnHandlerLinkState(SGHandlerLinkStateEnum enumHandlerLink)
        {
            if (enumHandlerLink == SGHandlerLinkStateEnum.SG_Connected)
            {
                this.IsConnectedStatus = true;
            }
            else
            {
                this.IsConnectedStatus = false;
            }
            this.IsConnected = RunTimeData.IsLotOpened() ? false : IsConnectedStatus;
        }

        /// <summary>
        /// Link state change
        /// </summary>
        /// <param name="enumLink">
        /// </param>
        public void OnLinkStateChange(SGLinkStateEnum enumLink)
        {
            if (enumLink == SGLinkStateEnum.SG_Communicating)
            {
                IsEnableCommunicatingStatus = true;
            }
            else
            {
                IsEnableCommunicatingStatus = false;
            }
            IsEnableCommunicating = RunTimeData.IsLotOpened() ? false : IsEnableCommunicatingStatus;
        }
        /// <summary>
        /// OnBtnStatusUpdate
        /// </summary>
        /// <param name="str"></param>
        public void OnBtnStatusUpdate(bool bSoftLotEnd)
        {
            this.IsConnected = RunTimeData.IsLotOpened() ? false : IsConnectedStatus;
            this.IsEnableCommunicating = RunTimeData.IsLotOpened() ? false : this.IsEnableCommunicatingStatus;
        }

        /// <summary>
        /// OnLotStarted
        /// </summary>
        /// <param name="lotinfo"></param>
        public void OnLotStarted(LotInfo lotinfo)
        {
            OnBtnStatusUpdate(false);
        }
        /// <summary>
        /// The on recipe added.
        /// </summary>
        /// <param name="replymessage">
        /// The replymessage.
        /// </param>
        public void OnRecipeAdded(SecsGemReplyMessage replymessage)
        {
            if (replymessage.message == SecsGemReplyMessage.FAILED)
            {
                MessageBoxView msgbox = new MessageBoxView("Fail to add recipe!");
                msgbox.ShowDialog();
                return;
            }

            this.m_SecsgemService.SendUpdateRecipeList();
            if (bAddRecipe)
            {
                bAddRecipe = false;

                string msg = "Recipe [" + replymessage.message + "] is added successful!";
                MessageBoxView msgbox = new MessageBoxView(msg);
                msgbox.ShowDialog();
            }
        }

        /// <summary>
        /// The on recipe deleted.
        /// </summary>
        /// <param name="replymessage">
        /// The replymessage.
        /// </param>
        public void OnRecipeDeleted(string replymessage)
        {
            if (bDeleteRecipe)
            {
                bDeleteRecipe = false;

                if (replymessage == SecsGemReplyMessage.FAILED)
                {
                    MessageBoxView msgbox = new MessageBoxView("Fail to delete recipe!");
                    msgbox.ShowDialog();
                    return;
                }

                this.m_SecsgemService.SendUpdateRecipeList();
                string msg = "Recipe [" + replymessage + "] is deleteded successful!";
                MessageBoxView msgbox1 = new MessageBoxView(msg);
                msgbox1.ShowDialog();
            }
        }

        /// <summary>
        /// The on recipe downloaded.
        /// </summary>
        /// <param name="replymessage">
        /// The replymessage.
        /// </param>
        public void OnRecipeDownloaded(SecsGemReplyMessage replymessage)
        {
            if (replymessage.message == SecsGemReplyMessage.FAILED)
            {
                MessageBoxView msgbox = new MessageBoxView("Fail to download recipe!");
                msgbox.ShowDialog();
                return;
            }

            this.m_SecsgemService.SendUpdateRecipeList();
            string msg = "Recipe [" + replymessage.message + "] is downloaded successful!";
            MessageBoxView msgbox1 = new MessageBoxView(msg);
            msgbox1.ShowDialog();
        }

        /// <summary>
        /// The on recipe list.
        /// </summary>
        /// <param name="recipelist">
        /// The recipelist.
        /// </param>
        public void OnRecipeList(SecsGemRecipeList recipelist)
        {
            // string strTemp;
            this.RecipeListData.Clear();
            int numofrecipe = recipelist.getcount;
            for (int i = 0; i < numofrecipe; i++)
            {
                this.RecipeListData.Add(recipelist.GetName(i));
            }
        }

        /// <summary>
        /// The on recipe uploaded.
        /// </summary>
        /// <param name="replymessage">
        /// The replymessage.
        /// </param>
        public void OnRecipeUploaded(SecsGemReplyMessage replymessage)
        {
            if (replymessage.message == SecsGemReplyMessage.FAILED)
            {
                MessageBoxView msgbox = new MessageBoxView("Fail to upload recipe!");
                msgbox.ShowDialog();
                return;
            }

            this.m_SecsgemService.SendUpdateRecipeList();
            string msg = "Recipe [" + replymessage.message + "] is uploaded successful!";
            MessageBoxView msgbox1 = new MessageBoxView(msg);
            msgbox1.ShowDialog();
        }

        /// <summary>
        ///     The secs gem add recipe.
        /// </summary>
        public void SecsGemAddRecipe()
        {
            string msg = "";
            var myDialog = new OpenFileDialog();
            myDialog.Filter = "Recipe Files(*.zip)|*.zip";
            myDialog.CheckFileExists = true;
            myDialog.Multiselect = false;
            myDialog.InitialDirectory = FolderConstData.PPDIR_FOLDER;
            if (myDialog.ShowDialog() != true)
            {
                msg = "Please select the reipe file from dialog box to add!";
                MessageBoxView msgbox1 = new MessageBoxView(msg);
                msgbox1.ShowDialog();
                return;
            }

            string cmdStr = myDialog.FileName;
            string FilePath = Path.GetDirectoryName(cmdStr);

            if (FilePath != FolderConstData.PPDIR_FOLDER)
            {
                msg = "Select Wrong Folder! Please select the reipe file from [D:\\PPDIR] folder!";
                MessageBoxView msgbox1 = new MessageBoxView(msg);
                msgbox1.ShowDialog();
                return;
            }
            string ext = Path.GetExtension(cmdStr);
            if (ext.ToLower() != ".zip")
            {
                msg = "Select Wrong Extension! Please select the reipe file from [D:\\PPDIR] folder with [.zip] extension!";
                MessageBoxView msgbox1 = new MessageBoxView(msg);
                msgbox1.ShowDialog();
                return;
            }

            string recipename = Path.GetFileNameWithoutExtension(cmdStr);

            if (recipename != "")
            {
                bAddRecipe = true;
                this.m_SecsgemService.SendAddRecipe(recipename, false);
            }
        }

        /// <summary>
        /// Add Recipe Request
        /// </summary>
        /// <param name="recipename"></param>
        public void OnRecipeRequest(Tuple<string, RecipeStatus> recipedata)
        {
            string recipename = recipedata.Item1;
            RecipeStatus recipestatus = recipedata.Item2;
            if (recipestatus == RecipeStatus.Add)
            {
                this.m_SecsgemService.SendAddRecipe(recipename, false);
            }
            else if (recipestatus == RecipeStatus.Delete)
            {
                this.m_SecsgemService.SendDeleteRecipe(recipename);
            }
        }

        /// <summary>
        ///     The secs gem delete recipe.
        /// </summary>
        public void SecsGemDeleteRecipe()
        {
            if (string.IsNullOrEmpty(this.RecipeListBox_Selected))
            {
                MessageBoxView msgbox1 = new MessageBoxView("Please select the reipe name from recipe list to delete!");
                msgbox1.ShowDialog();
                return;
            }

            string msg = "Do you want to delete selected recipe [" + this.RecipeListBox_Selected + "]?";
            ConfirmMessageBoxView confirmMsg = new ConfirmMessageBoxView(msg);
            confirmMsg.ShowDialog();
            if (confirmMsg.DialogResult == false)
            {
                return;
            }
            bDeleteRecipe = true;
            this.m_SecsgemService.SendDeleteRecipe(this.RecipeListBox_Selected);
        }

        public void SecsGemUpdateRecipeList()
        {
            if (this.IsConnected)
            {
                this.m_SecsgemService.SendUpdateRecipeList();
            }
        }

        /// <summary>
        /// SecsGemAddRecipeZip
        /// </summary>
        public void SecsGemAddUserRecipe()
        {
            if (String.IsNullOrEmpty(this.AddRecipeListBox_Selected))
            {
                MessageBoxView msgbox1 = new MessageBoxView("Please select a recipe name to add zip recipe!");
                msgbox1.ShowDialog();
                return;
            }
            string msg = "Do you want to add selected recipe [" + this.AddRecipeListBox_Selected + "]?";
            ConfirmMessageBoxView confirmMsg = new ConfirmMessageBoxView(msg);
            confirmMsg.ShowDialog();
            if (confirmMsg.DialogResult == false)
            {
                return;
            }
            //
            this._eventAggregator.GetEvent<SecsGemAddUserRecipeEvent>().Publish(this.AddRecipeListBox_Selected);
        }

        /// <summary>
        /// 
        /// </summary>
        public void UpdateRecipeList()
        {
            var recipelist = _recipeHandler.GetAllRecipe();
            if (recipelist == null)
            {
                return;
            }
            AddRecipeListData.Clear();
            foreach (RecipeData recipe in recipelist)
            {
                AddRecipeListData.Add(recipe.RecipeName);
            }
        }












        private string serverAddrress = "127.0.0.1";
        private string serverPort = "800";
        private string csReceiveRMSDownloadFolder = "";
        private string csReceiveDownloadRecipeName = "";
        private string csReceiveUploadRecipeName = "";
        private string csReceiveStartLotRecipeName = "";
        private string csReceiveStartLotRecipeMessage = "";
        private string csReceiveStopMessage = "";
        private string m_runMode = "Idle";
        private Thread workerThread;
        private bool endWork;
        private readonly EnumMapper<RunModeEnum> runmodeStateMapper = new EnumMapper<RunModeEnum>();
        private readonly ILogger log = LogManager.GetLogger<SecsGemService>();
        private bool m_UploadButton = false;

        public bool IsSecsEnable
        {
            get { return GetValue(() => IsSecsEnable); }
            set { SetValue(() => IsSecsEnable, value); }
        }

        ~SecsGemRecipeViewModel()
        {
            if (IsSecsEnable)
            {
                Stop();
                this.Disconnect();
            }
        }

        private void OnRunModeStatus(RunModeEnum runmode)
        {
            m_runMode = this.runmodeStateMapper.StringValue(runmode);
        }

        public void Start()
        {
            this.workerThread = new Thread(this.MainWorker) { IsBackground = true };
            this.workerThread.Start();
        }

        public bool Stop()
        {
            this.endWork = true;
            const int MillisecondsTimeout = 100;
            return JoinThread(this.workerThread, MillisecondsTimeout);
        }

        private static bool JoinThread(Thread thread, int millisecondsTimeout)
        {
            return thread == null || thread.Join(millisecondsTimeout);
        }

        private void MainWorker()
        {
            while (!this.endWork)
            {
                string csMachineID = configIni.GetString("MachineSetting", "Machine ID", "");

                if(m_runMode != null)
                    SendMessage("THERES1STE" + m_runMode + "&" + csMachineID);

                Thread.Sleep(3000);
            }
        }

        private void ProcessMessageClient1(string strMessage)
        {
            if (strMessage != "")
            {
                this.client.Send(strMessage);
            }
        }

        private void ReturnMessageClient1(string strMessage)
        {
            if (strMessage != "")
            {
                switch (strMessage.Substring(0, 4))
                {
                    case "RCPU":
                        {
                            csReceiveUploadRecipeName = strMessage.Substring(4, strMessage.Length - 4);
                            this.log.Debug("csReceiveUploadRecipeName = " + csReceiveUploadRecipeName);

                            configIni.IniWriteValue(IniConstData.SECSGEM_SECTION_NAME, "RMS Upload Recipe Name", csReceiveUploadRecipeName);
                            this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_XYTHETA_VISION), (int)MessageEnum.GUI_RMS_TRIGGER_RECIPE_UPLOAD);

                            break;
                        }

                    case "RCPD":
                        {
                            string strFeeback = strMessage.Substring(4, strMessage.Length - 4);
                            string[] vecKey = strFeeback.Split(',');

                            csReceiveRMSDownloadFolder = vecKey[0];
                            this.log.Debug("csReceiveRMSDownloadFolder = " + csReceiveRMSDownloadFolder);
                            csReceiveDownloadRecipeName = vecKey[1];
                            this.log.Debug("csReceiveDownloadRecipeName = " + csReceiveDownloadRecipeName);

                            SecsGemDownloadRecipe(2);

                            break;
                        }

                    case "RCPN":
                        {
                            csReceiveStartLotRecipeName = strMessage.Substring(4, strMessage.Length - 4);
                            this.log.Debug("csReceiveStartLotRecipeName = " + csReceiveStartLotRecipeName);

                            if (csReceiveStartLotRecipeName != "")
                                this._eventAggregator.GetEvent<CommProtocolReplyDoneEvent>().Publish(new Tuple<int, string>(2, ""));
                            else
                                this._eventAggregator.GetEvent<CommProtocolReplyDoneEvent>().Publish(new Tuple<int, string>(0, ""));

                            break;
                        }

                    case "RCPM":
                        {
                            csReceiveStartLotRecipeMessage = strMessage.Substring(4, strMessage.Length - 4);
                            this.log.Debug("csReceiveStartLotRecipeMessage = " + csReceiveStartLotRecipeMessage);

                            this._eventAggregator.GetEvent<CommProtocolReplyDoneEvent>().Publish(new Tuple<int, string>(0, csReceiveStartLotRecipeMessage));

                            break;
                        }

                    case "STOP":
                        {
                            csReceiveStopMessage = strMessage.Substring(4, strMessage.Length - 4);
                            this.log.Debug("csReceiveStopMessage = " + csReceiveStopMessage);

                            SendMessage("S1STOPOK");

                            this._eventAggregator.GetEvent<MachineButtonStopEvent>().Publish("");
                            this._eventAggregator.GetEvent<MachineAutoRejectEvent>().Publish("");

                            break;
                        }

                    default:
                        break;
                }
            }
        }

        private void UpdateMessageNetwork(string strMessage)
        {
            // write to log file.
            this.log.Debug(strMessage);
        }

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

        public bool Disconnect()
        {
            if (this.client != null)
            {
                Thread.Sleep(500);
                if (this.client.IsConnected())
                {
                    if (this.client != null)
                    {
                        this.client.m_clientSocket.Disconnect(true);
                    }
                }
            }

            return true;
        }

        public bool SendMessage(string strData)
        {
            if (!IsSecsEnable)
                return false;

            if (!this.client.IsConnected())
            {
                Connect();
            }

            return this.client.Send(strData + "\n");
        }

        private bool CopyFile(string srcFile, string destFile, bool overwrite = false, bool promptIfFail = false)
        {
            try
            {
                File.Copy(srcFile, destFile, overwrite);
            }
            catch (IOException copyError)
            {
                if (promptIfFail)
                {
                    string msg = String.Format("{0}!\nPlease Check File!", copyError.Message);
                    MessageBoxView msgbox = new MessageBoxView(msg);
                    msgbox.ShowDialog();
                }

                return false;
            }

            return true;
        }

        public void SecsGemDownloadRecipe(object objDownload)
        {
            if (Convert.ToInt32(objDownload) == 1)
            {
                if (string.IsNullOrEmpty(this.DownloadRecipeName))
                {
                    Application.Current.Dispatcher.Invoke((Action)delegate
                    {
                        MessageBoxView msgbox1st = new MessageBoxView("Please enter the reipe name! Recipe name is empty!!");
                        msgbox1st.ShowDialog();
                    });

                    return;
                }

                SendMessage("S1RCPDOWNLOAD" + configIni.GetString("MachineSetting", "Machine ID", "", false) + "&" + DownloadRecipeName);
                return;
            }

            if (Convert.ToInt32(objDownload) == 3)
            {
                SendMessage("S1RCPDOWNLOAD" + configIni.GetString("MachineSetting", "Machine ID", "", false) + "&" + configIni.GetString(IniConstData.SECSGEM_SECTION_NAME, "RMS Download Recipe Name", "", false));
                return;
            }

            string csRMSDownloadFolder = csReceiveRMSDownloadFolder;
            string csDownloadRecipeName = csReceiveDownloadRecipeName;
            string csRMSDownloadFile = csRMSDownloadFolder + "\\" + csDownloadRecipeName + ".zip";
            string csHandlerandVisionRMSFolderPath = configIni.GetString(IniConstData.SECSGEM_SECTION_NAME, "Handler and Vision RMS Folder", "");
            string csHanlderandVisionDownloadFile = csHandlerandVisionRMSFolderPath + "\\" + csDownloadRecipeName + ".zip";
            string csPkgFile = csHandlerandVisionRMSFolderPath + "\\" + csDownloadRecipeName + "\\MitPkg.mdb";

            //check file
            if (!File.Exists(csRMSDownloadFile))
            {
                Application.Current.Dispatcher.Invoke((Action)delegate
                {
                    if (Convert.ToInt32(objDownload) == 2)
                        this._eventAggregator.GetEvent<CommProtocolReplyDoneEvent>().Publish(new Tuple<int, string>(4, ""));

                    Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                    MessageBoxView msgBox2nd = new MessageBoxView("Zip File Not Found!");
                    msgBox2nd.ShowDialog();
                });

                return;
            }

            //Copy zip file
            bool isDCompleted = MethodPool.ExecuteSynchronouslyWithTimeLimit(TimeSpan.FromMilliseconds(600), () => CopyFile(csRMSDownloadFile, csHanlderandVisionDownloadFile, false));

            if (!isDCompleted)
            {
                Application.Current.Dispatcher.Invoke((Action)delegate
                {
                    if (Convert.ToInt32(objDownload) == 2)
                        this._eventAggregator.GetEvent<CommProtocolReplyDoneEvent>().Publish(new Tuple<int, string>(4, ""));

                    Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                    MessageBoxView msgBox3rd = new MessageBoxView("Copy System Files Timeout");
                    msgBox3rd.ShowDialog();
                });

                return;
            }

            //no need delete from Host
            /*
            else
                File.Delete(csRMSDownloadFile);
            */

            //unzip
            ZipUnZipFile zipUnZipFile = new ZipUnZipFile();
            isDCompleted = MethodPool.ExecuteSynchronouslyWithTimeLimit(TimeSpan.FromMilliseconds(600), () => zipUnZipFile.ExtractZipFile(csHanlderandVisionDownloadFile, csHandlerandVisionRMSFolderPath));

            if (!isDCompleted)
            {
                Application.Current.Dispatcher.Invoke((Action)delegate
                {
                    if (Convert.ToInt32(objDownload) == 2)
                        this._eventAggregator.GetEvent<CommProtocolReplyDoneEvent>().Publish(new Tuple<int, string>(4, ""));

                    Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                    MessageBoxView msgBox4th = new MessageBoxView("Unzip System Files Timeout");
                    msgBox4th.ShowDialog();
                });

                return;
            }

            //temp no need delete
            /*
            else
                File.Delete(csHanlderandVisionDownloadFile);
            */

            //copy mdb file
            isDCompleted = MethodPool.ExecuteSynchronouslyWithTimeLimit(TimeSpan.FromMilliseconds(600), () => CopyFile(csPkgFile, PKG_DATA_PATH, true));

            if (!isDCompleted)
            {
                Application.Current.Dispatcher.Invoke((Action)delegate
                {
                    if (Convert.ToInt32(objDownload) == 2)
                        this._eventAggregator.GetEvent<CommProtocolReplyDoneEvent>().Publish(new Tuple<int, string>(4, ""));

                    Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                    MessageBoxView msgBox5th = new MessageBoxView("Copy System Files Timeout");
                    msgBox5th.ShowDialog();
                });

                return;
            }
            else
                File.Delete(csPkgFile);


            Application.Current.Dispatcher.Invoke((Action)delegate
            {
                MessageBoxView msgbox6th = new MessageBoxView("Recipe Download Completed!");
                msgbox6th.ShowDialog();
            });

            this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_XYTHETA_VISION), (int)MessageEnum.GUI_RMS_RECIPE_READY_FOR_VISION);
           
            return;
        }

        public void SecsGemUploadRecipe(object objUpload)
        {
            ZipUnZipFile zipUnZipFile = new ZipUnZipFile();

            if (Convert.ToInt32(objUpload) == 1)
            {
                if (string.IsNullOrEmpty(this.DownloadRecipeName))
                {
                    Application.Current.Dispatcher.Invoke((Action)delegate
                    {
                        MessageBoxView msgbox1 = new MessageBoxView("Please enter the reipe name! Recipe name is empty!!");
                        msgbox1.ShowDialog();
                    });

                    return;
                }

                m_UploadButton = true;

                configIni.IniWriteValue(IniConstData.SECSGEM_SECTION_NAME, "RMS Upload Recipe Name", DownloadRecipeName);
                csReceiveUploadRecipeName = DownloadRecipeName;
                this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_XYTHETA_VISION), (int)MessageEnum.GUI_RMS_TRIGGER_RECIPE_UPLOAD);

                return;
            }

            string csUploadRecipeName = csReceiveUploadRecipeName;
            string csHandlerandVisionRMSFolderPath = configIni.GetString(IniConstData.SECSGEM_SECTION_NAME, "Handler and Vision RMS Folder", "");
            string csHandlerandVisionRMSAddFolder = csHandlerandVisionRMSFolderPath + "\\" + csUploadRecipeName;
            string csHandlerandVisionRMSFile = csHandlerandVisionRMSAddFolder + "\\MitPkg.mdb";
            string csHandlerandVsionZipFile = csHandlerandVisionRMSAddFolder + ".zip";
            string csRMSFolderPath = configIni.GetString(IniConstData.SECSGEM_SECTION_NAME, "RMS Upload Folder", "");
            string csRMSFolderZipFile = csRMSFolderPath + "\\" + csUploadRecipeName + ".zip";

            //check path
            if (!Directory.Exists(csHandlerandVisionRMSAddFolder))
            {
                Application.Current.Dispatcher.Invoke((Action)delegate
                {
                    MessageBoxView msgBox = new MessageBoxView("Recipe Folder in Internal Share Path Not Found!");
                    msgBox.ShowDialog();
                });

                if (Convert.ToInt32(objUpload) == 2)
                    SecsGemError(2);

                return;
            }

            //delete the same name recipe zipfile
            if (File.Exists(csRMSFolderZipFile))
            {
                File.Delete(csRMSFolderZipFile);
            }

            //Copy mdb
            CopyFile(PKG_DATA_PATH, csHandlerandVisionRMSFile, false);

            //Zip folder
            bool isCompleted = MethodPool.ExecuteSynchronouslyWithTimeLimit(TimeSpan.FromMilliseconds(600), () => zipUnZipFile.CreateZipFolder(csHandlerandVisionRMSAddFolder, csHandlerandVsionZipFile));
            if (!isCompleted)
            {
                Application.Current.Dispatcher.Invoke((Action)delegate
                {
                    MessageBoxView msgBox = new MessageBoxView("Backup System Files Timeout");
                    msgBox.ShowDialog();
                });

                SecsGemError(2);

                return;
            }
            else
                File.Delete(csHandlerandVisionRMSFile);

            //Copy Folder
            bool isLCompleted = MethodPool.ExecuteSynchronouslyWithTimeLimit(TimeSpan.FromMilliseconds(600), () => CopyFile(csHandlerandVsionZipFile, csRMSFolderZipFile, false));

            if (!isLCompleted)
            {
                Application.Current.Dispatcher.Invoke((Action)delegate
                {
                    MessageBoxView msgBox = new MessageBoxView("Backup System Files Timeout");
                    msgBox.ShowDialog();
                });

                SecsGemError(2);
              
                return;
            }
            else
            {
                File.Delete(csHandlerandVsionZipFile);
                Directory.Delete(csHandlerandVisionRMSAddFolder, true);
            }

            if (Convert.ToInt32(objUpload) == 2)
            {
                SendMessage("S1RCPU" + csRMSFolderPath + "&" + csUploadRecipeName);
            }

            Application.Current.Dispatcher.Invoke((Action)delegate
            {
                MessageBoxView msgboxlast = new MessageBoxView("Recipe Upload Completed!");
                msgboxlast.ShowDialog();
            });

            return;
        }

        private void SecsGemError(int iError)
        {
            SendMessage("S1RCPUError");
        }

        public void SecsGemStartLot(object objLot)
        {
            string VisionShareFilePath = configIni.GetString(IniConstData.GP_VISION_SECTION_NAME, "Vision Share Folder Path", IniConstData.VisionShareFilePath_INI);
            string strFileName = VisionShareFilePath + "LotInfo.txt";

            if (!File.Exists(strFileName))
            {
                this._eventAggregator.GetEvent<CommProtocolReplyDoneEvent>().Publish(new Tuple<int, string>(3, ""));
                return;
            }

            string m_stext = System.IO.File.ReadAllText(strFileName);
            string m_stextdetail = m_stext.Replace("\n", "");
            string[] m_stextline = m_stextdetail.Split('\r');
            string[] m_LotName = m_stextline[2].Split('=');
            string[] m_RecipeName = m_stextline[3].Split('=');
            string[] m_PackageName = m_stextline[4].Split('=');
            string[] m_OperatorID = m_stextline[5].Split('=');
            string[] m_ProductNo = m_stextline[6].Split('=');

            string csMachineID = configIni.GetString("MachineSetting", "Machine ID", "");
            string csLotName = m_LotName[1];
            string csRecipeName = m_RecipeName[1];
            string csPackageName = m_PackageName[1];
            string csOperatorID = m_OperatorID[1];
            string csProductNo = m_ProductNo[1];

            SendMessage("S1LOTID" + csLotName 
                + "&" + csMachineID
                + "&" + csOperatorID
                + "&" + csRecipeName
                + "&" + csPackageName
                + "&" + csProductNo);
        }

        public void SecsGemEndtLot(object objLot)
        {
            string csLotName = runtimeIni.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "LotName", "");
            string csMachineID = configIni.GetString("MachineSetting", "Machine ID", "");
            string csProductNo = runtimeIni.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "ProductNumber", "");

            SendMessage("S1PATH" + csLotName
                        + "&" + csProductNo
                        + "&" + csMachineID 
                        + SecsgemMapInfo()
                       );
        }

        private string SecsgemMapInfo()
        {
            string strInfo = "";

            string csPath = configIni.GetString(IniConstData.SECSGEM_SECTION_NAME, "Lot Map Path", "");
            string csName = configIni.GetString(IniConstData.SECSGEM_SECTION_NAME, "Lot Map Name", "");

            if(csPath != "" && csName != "")
                strInfo = "&" + csPath + "&" + csName;

            return strInfo;
        }

        public void SecsGemAlarm(Tuple<string, string> alarmInfo)
        {
            string csMachineID = configIni.GetString("MachineSetting", "Machine ID", "");

            SendMessage("S1STE" + m_runMode
                + "&" + csMachineID
                + "S1ALM"
                + alarmInfo.Item1
                + "&" + alarmInfo.Item2
                );
        }

        public void SecsGemBarcode(object objBarcodeID)
        {
            string csMessage = "";
            string csMachineID = configIni.GetString("MachineSetting", "Machine ID", "");
            string csLotName = runtimeIni.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "LotName", "");

            if (Convert.ToInt32(objBarcodeID) == 1)
                csMessage = "S1ENDLOT" + csLotName
                            + "&" + RunTimeData.GetWaferId()
                            + "&" + csMachineID;
            else
                csMessage = "S1TRACE" + csLotName
                            + "&" + RunTimeData.GetWaferId()
                            + "&" + csMachineID;

            SendMessage(csMessage);

            if (Convert.ToInt32(objBarcodeID) == 1)
            {
                SendMessage("S1LOTINFO" + csLotName
                            + "&" + RunTimeData.GetWaferId()
                            + "&" + csMachineID
                            + "&" + GetVisionLotInfo("Lot Cycle Time")
                            + "&" + GetVisionLotInfo("Lot Unit Quantity")
                            + "&" + GetVisionLotInfo("Average Unit Cycle Time")
                            + "&" + GetVisionLotInfo("Average UPH")
                           );

                SendMessage("S1MAPINPUT" + csLotName
                            + "&" + RunTimeData.GetWaferId()
                            + "&" + csMachineID
                            + "&" + GetVisionLotInfo("Input Emap Path")
                            + "&" + GetVisionLotInfo("Input Emap Name"));

                SendMessage("S1MAPOUTPUT" + csLotName
                            + "&" + RunTimeData.GetWaferId()
                            + "&" + csMachineID
                            + "&" + GetVisionLotInfo("Output Emap Path")
                            + "&" + GetVisionLotInfo("Output Emap Name"));
            }
        }

        public void SecsGemParameterChange(Tuple<string, string, object, object> cParameter)
        {
            string csMachineID = configIni.GetString("MachineSetting", "Machine ID", "");
            string csLotName = runtimeIni.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "LotName", "");

            SendMessage("S1CPRPINFO" + csLotName
                               + "&" + cParameter.Item1
                               + "&" + csMachineID
                               + "&" + cParameter.Item2
                               + "&" + cParameter.Item3
                               + "&" + cParameter.Item4
                               );
        
        }

        private string GetVisionLotInfo(string strVisonLotInfo)
        {
            string VisionShareFilePath = VisionShareFilePath = configIni.GetString(IniConstData.GP_VISION_SECTION_NAME, "Vision Share Folder Path", IniConstData.VisionShareFilePath_INI);
            string VisionLotShareFolderFile = VisionShareFilePath + "LotInfoOutput.txt";
            FileInfo VisionLotFileinfo = new FileInfo(VisionLotShareFolderFile);

            if (!File.Exists(VisionLotShareFolderFile))
            {
                return "";
            }
            else
            {
                string m_stext = System.IO.File.ReadAllText(VisionLotShareFolderFile);
                string m_stextdetail = m_stext.Replace("\n", "");
                string[] m_stextline = m_stextdetail.Split('\r');

                switch (strVisonLotInfo)
                {
                    case "Lot Cycle Time":
                        {
                            string[] m_strResult = m_stextline[1].Split('=');
                            return m_strResult[1];
                        };

                    case "Lot Unit Quantity":
                        {
                            string[] m_strResult = m_stextline[2].Split('=');
                            return m_strResult[1];
                        };

                    case "Average Unit Cycle Time":
                        {
                            string[] m_strResult = m_stextline[3].Split('=');
                            return m_strResult[1];
                        };

                    case "Average UPH":
                        {
                            string[] m_strResult = m_stextline[4].Split('=');
                            return m_strResult[1];
                        };

                    case "Input Emap Path":
                        {
                            string[] m_strResult = m_stextline[7].Split('=');
                            return m_strResult[1];
                        };

                    case "Input Emap Name":
                        {
                            string[] m_strResult = m_stextline[8].Split('=');
                            return m_strResult[1];
                        };

                    case "Output Emap Path":
                        {
                            string[] m_strResult = m_stextline[9].Split('=');
                            return m_strResult[1];
                        };

                    case "Output Emap Name":
                        {
                            string[] m_strResult = m_stextline[10].Split('=');
                            return m_strResult[1];
                        };

                    default:
                        {
                            return "";
                        };
                }
            }
        }
    }
}