namespace MitLib.Modules.Jobs.ViewModels
{
    using Infrastructure.Models;
    using InfrastructureModules.DataConstant;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.PackageDatas;
    using MitLib.Infrastructure.PackageHandlers;
    using MitLib.Infrastructure.RecipeDatas;
    using MitLib.Infrastructure.RecipeHandlers;
    using MitLib.Infrastructure.Services;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.Data;
    using MitLib.InfrastructureModules.Events;
    using MitLib.Utility.IniFiles;
    using MitLib.Utility.ZipUnZipFile;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using System.Windows.Input;
    using WaferMap.Interfaces;
    using MitLib.Infrastructure.RmsHandler;
    using GlobalSingleton;
    using MitLib.InfrastructureModules.DataRunId;
    using GlobalSingleton.ProcessFlow;
    using System.Collections.ObjectModel;
    using MitLib.Modules.WaferMap.Data;
    using MitLib.Infrastructure.Enums.SecsgemEnums;
    using MitLib.Infrastructure.Enums;
    using MitLib.Infrastructure.Logging;
    using MitLib.Modules.SecsGem.Events;
    using MITUserAccounts;

    [Export]
    public class JobsLotsControlViewModel : ViewModelBase
    {
        private readonly IExportImportService exportimportservice;
        private readonly IMachineService machineService;
        private readonly IMachineDataService<LotInfoDto> lotservice;
        private readonly IWaferFactoryService m_waferFactoryService;
        private readonly IEventAggregator eventAggregator;
        private readonly IRecipeHandler recipeHandler;
        private readonly IPackageHandler packageHandler;
        private readonly ILanguageSevice languageservice;
        private readonly IRegionManager regionManager;

        IRmsHandler _rmsHandler;
        private bool _hostlinkRms;
        private bool _CommProtocolContinueStartLot;
        private bool _CommProtocolSendStartLotProcess;
        private bool _CommProtocolRmsProcess;

        private ProgressBarView progressBar;
        private RecipeData _loadedRecipeData;
        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
        private IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);
        private IniFile toHandlerIni = new IniFile(IniConstData.TOHANDLER_INI);
        private RunId run = new RunId();
        private LotInfo lotinfo = new LotInfo();
        private bool _queryRecipeRmtCmdProcess = false;
        private bool IsSoftLotEnd = false;
        private bool IsSecsGemCommunicationEnabled = false;
        private bool m_bRecipeLoadInitializeDone = false;
        private bool bShiftMonitorEnable = false;

        public ICommand cmdStartLot { get; set; }
        public ICommand cmdEndLot { get; set; }

        public string LGLotNumber
        {
            get { return GetValue(() => LGLotNumber); }
            set { SetValue(() => LGLotNumber, value); }
        }

        public string LGRecipe
        {
            get { return GetValue(() => LGRecipe); }
            set { SetValue(() => LGRecipe, value); }
        }

        public string LGPackage
        {
            get { return GetValue(() => LGPackage); }
            set { SetValue(() => LGPackage, value); }
        }

        public string LGOperator
        {
            get { return GetValue(() => LGOperator); }
            set { SetValue(() => LGOperator, value); }
        }

        public string LGProductNumber
        {
            get { return GetValue(() => LGProductNumber); }
            set { SetValue(() => LGProductNumber, value); }
        }

        public string LGMounter
        {
            get { return GetValue(() => LGMounter); }
            set { SetValue(() => LGMounter, value); }
        }

        public string LGPostReFlow
        {
            get { return GetValue(() => LGPostReFlow); }
            set { SetValue(() => LGPostReFlow, value); }
        }

        public string LGInspectionType
        {
            get { return GetValue(() => LGInspectionType); }
            set { SetValue(() => LGInspectionType, value); }
        }

        public string LGReportGenerator
        {
            get { return GetValue(() => LGReportGenerator); }
            set { SetValue(() => LGReportGenerator, value); }
        }

        public bool IsEnableStartLot
        {
            get { return GetValue(() => IsEnableStartLot); }
            set { SetValue(() => IsEnableStartLot, value); }
        }

        public bool IsEnableMounter
        {
            get { return GetValue(() => IsEnableMounter); }
            set { SetValue(() => IsEnableMounter, value); }
        }

        public List<string> LotNumList
        {
            get { return GetValue(() => LotNumList); }
            set { SetValue(() => LotNumList, value); }
        }

        public string SelectedLotNum
        {
            get { return this.GetValue(() => this.SelectedLotNum); }
            set { this.SetValue(() => this.SelectedLotNum, value); }
        }

        public string RecipeName
        {
            get { return this.GetValue(() => this.RecipeName); }
            set { this.SetValue(() => this.RecipeName, value); }
        }

        public string PackageName
        {
            get { return this.GetValue(() => this.PackageName); }
            set { this.SetValue(() => this.PackageName, value); }
        }

        public string NewRecipeName
        {
            get { return this.GetValue(() => this.NewRecipeName); }
            set
            {
                this.SetValue(() => this.NewRecipeName, value);

                if (value != "")
                    ChangeRecipe();
            }
        }

        public string OperatorId
        {
            get { return this.GetValue(() => OperatorId); }
            set { SetValue(() => OperatorId, value); }
        }

        public string ProductNumber
        {
            get { return this.GetValue(() => ProductNumber); }
            set { SetValue(() => ProductNumber, value); }
        }

        public string Mounter
        {
            get { return this.GetValue(() => Mounter); }
            set { SetValue(() => Mounter, value); }
        }

        public List<string> PostReFlowList
        {
            get { return GetValue(() => PostReFlowList); }
            set { SetValue(() => PostReFlowList, value); }
        }

        public string SelectedPostReFlow
        {
            get { return this.GetValue(() => this.SelectedPostReFlow); }
            set 
            { 
                this.SetValue(() => this.SelectedPostReFlow, value);

                if (value != "")
                    MounterSlotEnabling();
            }
        }

        public List<string> InspectionTypeList
        {
            get { return GetValue(() => InspectionTypeList); }
            set { SetValue(() => InspectionTypeList, value); }
        }

        public string SelectedInspectionType
        {
            get { return this.GetValue(() => this.SelectedInspectionType); }
            set { this.SetValue(() => this.SelectedInspectionType, value); }
        }

        public List<string> ReportGeneratorList
        {
            get { return GetValue(() => ReportGeneratorList); }
            set { SetValue(() => ReportGeneratorList, value); }
        }

        public string SelectedReportGenerator
        {
            get { return this.GetValue(() => this.SelectedReportGenerator); }
            set { this.SetValue(() => this.SelectedReportGenerator, value); }
        }

        public string LGStartLot
        {
            get { return GetValue(() => LGStartLot); }
            set { SetValue(() => LGStartLot, value); }
        }

        public string LGEndLot
        {
            get { return GetValue(() => LGEndLot); }
            set { SetValue(() => LGEndLot, value); }
        }

        public bool IsEnableEndLot
        {
            get { return GetValue(() => IsEnableEndLot); }
            set { SetValue(() => IsEnableEndLot, value); }
        }

        public bool IsReportGeneratorVisibile
        {
            get { return GetValue(() => IsReportGeneratorVisibile); }
            set { SetValue(() => IsReportGeneratorVisibile, value); }
        }

        public bool IsSettingBaseOnMachineProcessVisible
        {
            get { return GetValue(() => IsSettingBaseOnMachineProcessVisible); }
            set { SetValue(() => IsSettingBaseOnMachineProcessVisible, value); }
        }

        public string LGLots
        {
            get { return GetValue(() => LGLots); }
            set { SetValue(() => LGLots, value); }
        }

        public string LGReadEMap
        {
            get { return GetValue(() => LGReadEMap); }
            set { SetValue(() => LGReadEMap, value); }
        }

        public bool IsReadEMap
        {
            get { return this.GetValue(() => this.IsReadEMap); }
            set { this.SetValue(() => this.IsReadEMap, value); }
        }

        public string LGProductionType
        {
            get { return GetValue(() => LGProductionType); }
            set { SetValue(() => LGProductionType, value); }
        }

        public string ProductionType
        {
            get { return this.GetValue(() => ProductionType); }
            set { SetValue(() => ProductionType, value); }
        }

        public bool IsCheckEnable
        {
            get { return GetValue(() => IsCheckEnable); }
            set { SetValue(() => IsCheckEnable, value); }
        }

        [ImportingConstructor]
        public JobsLotsControlViewModel(IEventAggregator eventAggregator,
            IExportImportService _exportimportservice,
            IRecipeHandler _recipeHandler,
            IMachineService _machineService, IMachineDataService<LotInfoDto> _lotservice,
            IWaferFactoryService _waferFactService,
            IPackageHandler _packageHandler,
            ILanguageSevice _languageservice,
            IRegionManager regionManager)
        {
            exportimportservice = _exportimportservice;
            machineService = _machineService;
            lotservice = _lotservice;
            m_waferFactoryService = _waferFactService;
            this.eventAggregator = eventAggregator;
            recipeHandler = _recipeHandler;
            packageHandler = _packageHandler;
            this.languageservice = _languageservice;
            this.regionManager = regionManager;

            // RMS
            _rmsHandler = new RmsHandler(_exportimportservice, _recipeHandler, _machineService);
            _rmsHandler.Initialize();
       
            AssignEvents();

            cmdStartLot = new DelegateCommand(OnStartLotCommand);
            cmdEndLot = new DelegateCommand<object>(OnEndLotCommand);

            ReadLotData();
            AddLotNumberToComboBox();
            UpdateComboBox();
            
            bShiftMonitorEnable = configIni.GetBool("Shift Monitor", "Shift Monitor Enable", "No", true);

            IsReadEMap = true;
            _hostlinkRms = false;
            _CommProtocolContinueStartLot = false;
            _CommProtocolSendStartLotProcess = false;
            _CommProtocolRmsProcess = false;
            
            UpdateLanguageMenu();
        }

        private void AssignEvents()
        {
            eventAggregator.GetEvent<RecipeDatabaseUpdatedEvent>().Subscribe(OnRecipeDatabaseUpdatedRecipe, ThreadOption.UIThread);
            eventAggregator.GetEvent<InitializationDoneEvent>().Subscribe(OnInitializationDone, ThreadOption.UIThread);
            eventAggregator.GetEvent<EndLotCompletedEvent>().Subscribe(OnEndLotCompleted, ThreadOption.UIThread);
            eventAggregator.GetEvent<RecipeLoadRequestEvent>().Subscribe(OnJobRecipeChange, ThreadOption.UIThread);
            eventAggregator.GetEvent<EndLotEvent>().Subscribe(OnEndLotRequest, ThreadOption.UIThread);
            eventAggregator.GetEvent<RunTimeDataUpdatedEvent>().Subscribe(OnWriteDataToIniFileDone, ThreadOption.UIThread);
            eventAggregator.GetEvent<LotEndDataUpdateDoneEvent>().Subscribe(OnLotEndDataUpdateDone, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineControlMessageReceivedEvent>().Subscribe(this.OnMachineControlMessageReceived, ThreadOption.UIThread);
            eventAggregator.GetEvent<LotStartEvent>().Subscribe(CallStartLot, ThreadOption.UIThread);
            eventAggregator.GetEvent<SingleStripEndCompletedEvent>().Subscribe(OnSingleStripEndCompleted, ThreadOption.UIThread);
            eventAggregator.GetEvent<CommProtocolReplyDoneEvent>().Subscribe(this.CommProtocolReplyDone, ThreadOption.UIThread);
            eventAggregator.GetEvent<SecsGemRemoteCmdReceivedEvent>().Subscribe(OnReceiveRemotecommand, ThreadOption.UIThread);
            eventAggregator.GetEvent<SecsGemEnableCommStatusEvent>().Subscribe(OnSecsGemEnableCommStatus, ThreadOption.UIThread);
            eventAggregator.GetEvent<RecipeImportedGPZipFileEvent>().Subscribe(OnImportedGPZipFile, ThreadOption.UIThread);
            eventAggregator.GetEvent<SecsGemRecipeRequestEvent>().Subscribe(OnRecipeZipped, ThreadOption.UIThread, false, x => this._queryRecipeRmtCmdProcess);
            eventAggregator.GetEvent<FailStartLotEndLotEvent>().Subscribe(OnEndLotCommand, ThreadOption.UIThread);
            eventAggregator.GetEvent<RecipeLoadFailEvent>().Subscribe(OnNewRecipeEmpty, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
        }

        private void OnRecipeDatabaseUpdatedRecipe(object updatedRecipeObj)
        {
            var updatedrecipe = updatedRecipeObj as RecipeData;
            if (updatedrecipe.RecipeName == RecipeName)
            {
                PackageName = updatedrecipe.PackageName;
            
                eventAggregator.GetEvent<WriteDbToIniFileEvent>().Publish(new Tuple<string, string>(RecipeName, PackageName));

                Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                string msg = String.Format("[{0}] Recipe is updating.Please Wait.....", RecipeName);
                ShowProgressBar(msg);
            }
        }

        private void ShowProgressBar(string msg)
        {
            if (progressBar == null)
            {
                progressBar = new ProgressBarView(msg);
                progressBar.Show();
            }
        }

        private void OnInitializationDone(bool input)
        {
            UpdateLotData();
        }

        private void UpdateLotData()
        {
            if (!RunTimeData.IsLotOpened())
            {
                IsEnableStartLot = true;
                return;
            }

            IsEnableStartLot = false;
            IsEnableEndLot = true;

            SelectedLotNum = lotinfo.LotNumber;
            RecipeName = lotinfo.RecipeName;
            PackageName = lotinfo.PackageName;
            OperatorId = lotinfo.OperatorName;
            ProductNumber = lotinfo.ProductNumber;
            Mounter = lotinfo.Mounter;
            SelectedPostReFlow = lotinfo.PostReFlow;
            SelectedInspectionType = lotinfo.InspectionType;
            SelectedReportGenerator = lotinfo.ReportGenerator;

            //update to header display
            RecipeManagementDto recipedata = new RecipeManagementDto();
            recipedata.RecipeName = RecipeName;
            recipedata.PackageName = PackageName;

            this.eventAggregator.GetEvent<LotStartedEvent>().Publish(lotinfo);
        }

        private void OnEndLotCompleted(bool bSoftLotEnd)
        {
            IsSoftLotEnd = bSoftLotEnd;

            IsEnableEndLot = false;

            GlobalSingleton.Instance.getProcessFlow().resetProcessHandshake();
            lotinfo.EndTime = DateTime.Now.ToString();
            UpdateLotCompletedData();
        }

        private void UpdateLotCompletedData()
        {
            LotInfoDto endlot = GetEndLotData();

            if (endlot == null)
                return;

            this.eventAggregator.GetEvent<LotEndDataUpdateEvent>().Publish(endlot);
        }

        private LotInfoDto GetEndLotData()
        {
            bool bfind = false;
            LotInfoDto endlot = new LotInfoDto();
            if (String.IsNullOrEmpty(lotinfo.LotNumber))
            {
                return null;
            }

            var lotlist = lotservice.FindSome("Lot Number", lotinfo.LotNumber);
            foreach (LotInfoDto lot in lotlist)
            {
                DateTime starttime = Convert.ToDateTime(lot.StartLotTime);
                string lotst = starttime.ToString();
                if (lotst == lotinfo.StartTime)
                {
                    endlot = lot;
                    bfind = true;
                    break;
                }
            }

            if (!bfind)
            {
                // update lot data if can not find inside the database
                endlot.LotNumber = lotinfo.LotNumber;
                endlot.RecipeName = lotinfo.RecipeName;
                endlot.PackageName = lotinfo.PackageName;
                endlot.Operator = lotinfo.OperatorName;
                endlot.ProductNumber = lotinfo.ProductNumber;
                endlot.Mounter = lotinfo.Mounter;
                endlot.PostReFlow = lotinfo.PostReFlow;
                endlot.InspectionType = lotinfo.InspectionType;
                endlot.ReportGenerator = lotinfo.ReportGenerator;
                endlot.StartLotTime = lotinfo.StartTime;
            }
            endlot.EndLotTime = lotinfo.EndTime;

            return endlot;
        }

        private void OnSingleStripEndCompleted(bool bSoftLotEnd)
        {
            GlobalSingleton.Instance.getProcessFlow().resetProcessHandshake();
            lotinfo.EndTime = DateTime.Now.ToString();
            UpdateSingleStripCompletedData();
        }

        private void UpdateSingleStripCompletedData()
        {
            LotInfoDto SingleStrip = GetSingleStripData();

            if (SingleStrip == null)
                return;

            this.eventAggregator.GetEvent<SingleStripEndDataUpdateEvent>().Publish(SingleStrip);
        }

        private LotInfoDto GetSingleStripData()
        {
            bool bfind = false;
            LotInfoDto singlestrip = new LotInfoDto();
            if (String.IsNullOrEmpty(lotinfo.LotNumber))
            {
                return null;
            }

            var lotlist = lotservice.FindSome("Lot Number", lotinfo.LotNumber);
            foreach (LotInfoDto lot in lotlist)
            {
                DateTime starttime = Convert.ToDateTime(lot.StartLotTime);
                string lotst = starttime.ToString();
                if (lotst == lotinfo.StartTime)
                {
                    singlestrip = lot;
                    bfind = true;
                    break;
                }
            }

            if (!bfind)
            {
                // update lot data if can not find inside the database
                singlestrip.LotNumber = lotinfo.LotNumber;
                singlestrip.RecipeName = lotinfo.RecipeName;
                singlestrip.PackageName = lotinfo.PackageName;
                singlestrip.Operator = lotinfo.OperatorName;
                singlestrip.ProductNumber = lotinfo.ProductNumber;
                singlestrip.Mounter = lotinfo.Mounter;
                singlestrip.PostReFlow = lotinfo.PostReFlow;
                singlestrip.InspectionType = lotinfo.InspectionType;
                singlestrip.ReportGenerator = lotinfo.ReportGenerator;
                singlestrip.StartLotTime = lotinfo.StartTime;
            }
            singlestrip.EndLotTime = lotinfo.EndTime;

            return singlestrip;
        }

        private void OnJobRecipeChange(object recipeObj)
        {
            var recipe = recipeObj as RecipeData;
            _loadedRecipeData = recipe;
           
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
     
            RecipeName = recipe.RecipeName;
            PackageName = recipe.PackageName;

            if (configIni.GetString("Machine", "Machine Process", "OQA", true) == "OQA")
                IsSettingBaseOnMachineProcessVisible = false;
            else
                IsSettingBaseOnMachineProcessVisible = true;

            if (recipe.ReportHandler == "By Handler")
                IsReportGeneratorVisibile = true;
            else
                IsReportGeneratorVisibile = false;

            this.eventAggregator.GetEvent<SecsGemVidEvent>().Publish(new Tuple<int, int, string>(Gemcppbase.PackageName, SecsGemConstData.S2_A, PackageName));

            if (IsSecsGemCommunicationEnabled)
            {
                bool bFormattedRecipe = configIni.GetBool("SECSGEM", "FormattedRecipe", "FALSE", true);

                bool bImportFromZip = configIni.GetBool("SECSGEM", "RecipeLoadFromzip", "TRUE", true);
                
                if (configIni.GetString(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "Customer", "STM") == "INARI" && (configIni.GetBool("SECSGEM", "SecsGemCapable", "0", true)))
                    bImportFromZip = false;
               
                if (bImportFromZip)
                {
                    // RMS
                    string recipeName = ((RecipeData)_loadedRecipeData).RecipeName;
                    bool unZipStatus = false;
                    if (bFormattedRecipe)
                    {
                        unZipStatus = _rmsHandler.ExtractFormattedRecipe(recipeName);
                    }
                    else
                    {
                        unZipStatus = _rmsHandler.UnZipRecipe(recipeName);
                    }
                    if (unZipStatus && _rmsHandler.WithVisionOption())// load zip for with or without GP zip file, need to comm with GP for GP zip file
                    {
                        Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                        // RMS
                        _rmsHandler.ImportVision(recipeName);
                        //send inform Handler to GP Zip file ready for import recipe
                        this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_XYTHETA_VISION), (int)MessageEnum.GUI_REQUEST_GP_IMPORT_RECIPE);
                        return;
                    }

                    if (!unZipStatus)
                    {
                        Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                        string msg1 = "Error:Can not unzip the Recipe File From Host!\nPlease Check Recipe Zip File at D:\\PPDIR Folder!";

                        if (bFormattedRecipe)
                        {
                            msg1 = "Error:Can not import the Recipe File From Host!\nPlease Check Recipe RCP File for Formatted Recipe at D:\\PPDIR Folder!";
                        }
                        MessageBoxView msgbox = new MessageBoxView(msg1);
                        msgbox.ShowDialog();

                        this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.PPSelectedFailEvent);

                        return;
                    }
                    if (!recipeHandler.LoadRecipe(recipe.RecipeName))// Note:If Want to overwrite from download recipe, need to take out this line.
                    {
                        OnImportedGPZipFile(0);// overwrite existing recipe with formatted or zip file recipe from host if without gp vision
                        return;
                    }
                }

                this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.PPSelectedEvent);
            }

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
            string msg = String.Format("[{0}] Recipe is loading.Please Wait.....", RecipeName);
            ShowProgressBar(msg);

            // write database data to runtime.ini file
            this.eventAggregator.GetEvent<WriteDbToIniFileEvent>().Publish(new Tuple<string, string>(RecipeName, PackageName));
        }

        public void OnImportedGPZipFile(int lp)
        {
            if (lp > 0)
            {
                return;
            }
            bool bFormattedRecipe = configIni.GetBool("SECSGEM", "FormattedRecipe", "FALSE", true);

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

            // RMS
            bool bStatus = false;
            if (bFormattedRecipe)
            {
                bStatus = _rmsHandler.ImportFormattedRcp(((RecipeData)_loadedRecipeData).RecipeName);
            }
            else
            {
                bStatus = _rmsHandler.ImportMdb(((RecipeData)_loadedRecipeData).RecipeName);
            }
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;

            if (!bStatus)
            {
                eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.PPSelectedFailEvent);

                return;
            }
            else if ((_loadedRecipeData.RecipeName == null))
            {
                eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.PPSelectedFailEvent);

                MessageBoxView msgbox = new MessageBoxView("Error:Can not load the Recipe From Host!\nPlease Check Recipe Zip File at D:\\PPDIR Folder!");
                msgbox.ShowDialog();
                return;
            }
            if (bFormattedRecipe)
            {
                return;
            }
            if (recipeHandler.LoadRecipe(_loadedRecipeData.RecipeName))
            {
                LoadRecipeFile(_loadedRecipeData);
            }

            if (_hostlinkRms)
            {
                LotStart();
            }
        }

        public void LoadRecipeFile(RecipeData recipe)
        {
            string msg = String.Format("[{0}] Recipe is loading.Please Wait.....", recipe.RecipeName);
            ShowProgressBar(msg);

            RecipeName = recipe.RecipeName;
            PackageName = recipe.PackageName;

            if (configIni.GetString("Machine", "Machine Process", "OQA", true) == "OQA")
                IsSettingBaseOnMachineProcessVisible = false;
            else
                IsSettingBaseOnMachineProcessVisible = true;

            if (recipe.ReportHandler == "By Handler")
                IsReportGeneratorVisibile = true;
            else
                IsReportGeneratorVisibile = false;

            this.eventAggregator.GetEvent<WriteDbToIniFileEvent>().Publish(new Tuple<string, string>(RecipeName, PackageName));
        }

        private void OnReceiveRemotecommand(string remoteCmdName)
        {
            if (remoteCmdName == RemoteCommandString.RMD_LOTSTART)
            {
                if (!GlobalSingleton.Instance.getProcessFlow().getProcessHandshake(ProcessFlowBase.ProcessHandshakeEnum.ePPSELECTED))
                {
                    this.eventAggregator.GetEvent<SecsGemSendRemoteCommandAckEvent>().Publish(new Tuple<string, int>(remoteCmdName, (int)SECSGEM_REMOTEACK.EQUIP_REJECT));

                    MessageBoxView msgbox = new MessageBoxView("Recipe Not Yet Selected!");
                    msgbox.ShowDialog();
                    return;
                }

                if (!ReadLotStartParameters(remoteCmdName))
                {
                    this.eventAggregator.GetEvent<SecsGemSendRemoteCommandAckEvent>().Publish(new Tuple<string, int>(remoteCmdName, (int)SECSGEM_REMOTEACK.EQUIP_REJECT));
                    return;
                }
                this.eventAggregator.GetEvent<SecsGemSendRemoteCommandAckEvent>().Publish(new Tuple<string, int>(remoteCmdName, (int)SECSGEM_REMOTEACK.ACCEPT));
                LotStart();
            }
            else if ((remoteCmdName == RemoteCommandString.RMD_LOTEND) || (remoteCmdName == RemoteCommandString.RMD_ENDLOT))
            {
                //send command to control
                this.machineService.SendCommand(CommandString.CMD_CLOSELOT);
                this.eventAggregator.GetEvent<SecsGemSendRemoteCommandAckEvent>().Publish(new Tuple<string, int>(remoteCmdName, (int)SECSGEM_REMOTEACK.ACCEPT));
                IsEnableEndLot = false;
                Thread.Sleep(200);
                this.OnStartCtr();
            }
            else if (remoteCmdName == RemoteCommandString.RMD_WAFERACK)
            {
                // !!! Add handling Here !!!
                if (ProcessWaferAck(remoteCmdName))
                {
                    this.eventAggregator.GetEvent<SecsGemSendRemoteCommandAckEvent>().Publish(new Tuple<string, int>(remoteCmdName, (int)SECSGEM_REMOTEACK.ACCEPT));
                }
                else
                {
                    this.eventAggregator.GetEvent<SecsGemSendRemoteCommandAckEvent>().Publish(new Tuple<string, int>(remoteCmdName, (int)SECSGEM_REMOTEACK.EQUIP_REJECT));
                }
            }
            else if (remoteCmdName == RemoteCommandString.RMD_QUERY_RECIPE)
            { this.Log().InfoFormat("check datavalid done ");
                // !!! Add Handling Here !!!
                ProcessQueryRecipe(remoteCmdName);
            }
        }

        private bool ReadLotStartParameters(string remotename)
        {
            // tentatively preset key,value mapping. to be review to configurable later
            Dictionary<string, string> dictKey = new Dictionary<string, string>
                                                { 
                                                 {"LotName", "LOT_NUMBER"},
                                                 {"OperatorID", "OPERATOR_ID"},
                                                 {"ProductNumber", "PRODUCT_NUMBER"}, 
                                                 {"Mounter", "MOUNTER"}
                                                };

            SelectedLotNum = toHandlerIni.GetString(remotename, dictKey["LotName"], "");
            if (SelectedLotNum == "")
            {
                MessageBoxView messagebox = new MessageBoxView("Lot Number is empty data from host");
                messagebox.ShowDialog();
                return false;
            }

            OperatorId      = toHandlerIni.GetString(remotename, dictKey["OperatorID"], "");
            ProductNumber   = toHandlerIni.GetString(remotename, dictKey["ProductNumber"], "");
            Mounter         = toHandlerIni.GetString(remotename, dictKey["Mounter"], "");
            SelectedPostReFlow = toHandlerIni.GetString(remotename, dictKey["PostReFlow"], "");

            return true;
        }

        private void OnStartCtr()
        {
            // should route thru ControlButtonViewModel to centralise
            this.eventAggregator.GetEvent<MachineButtonStartEvent>().Publish("");
        }

        private bool ProcessWaferAck(string remotecmdname)
        {
            string waferAck = toHandlerIni.GetString(remotecmdname, "WaferAck", "REJECT");

            if (waferAck == "GRANT")
            {
                this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_BARCODE), (int)MessageEnum.REMOTE_COMMAND_WAFERACKGRANT);
                return true;
            }
            else if (waferAck == "REJECT")
            {
                this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_BARCODE), (int)MessageEnum.REMOTE_COMMAND_WAFERACKREJ);
                this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_CASSETTE_ELEVATOR), (int)MessageEnum.REMOTE_COMMAND_WAFERACKREJ);
                this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_FRAME_FEEDER_ARM), (int)MessageEnum.REMOTE_COMMAND_WAFERACKREJ);
                this.machineService.SendMessageToHandler((int)RunClasses.ALL_MODULES, (int)MessageEnum.REJECT_WAFER);
                return true;
            }
            else
            {
                return false;
            }
        }

        private void ProcessQueryRecipe(string remotecmdname)
        {
            // this process will trigger recipe re-zip process
            // will need to delegate to RecipeMgmtViewModel to handle
            // SecsGemAddUserRecipeEvent
            string recipename = toHandlerIni.GetString(remotecmdname, "RecipeName", "");

            this.eventAggregator.GetEvent<SecsGemVidEvent>().Publish(new Tuple<int, int, string>(Gemcppbase.QueryRecipeName, SecsGemConstData.S2_A, recipename));

            if (recipename == String.Empty)
            {
                this.eventAggregator.GetEvent<SecsGemSendRemoteCommandAckEvent>().Publish(new Tuple<string, int>(remotecmdname, (int)SECSGEM_REMOTEACK.EQUIP_REJECT));
                return;
            }

            GlobalSingleton.Instance.getProcessFlow().setProcessHandshake(ProcessFlowBase.ProcessHandshakeEnum.eQUERY_RECIPE_DONE, true);
            // accept remote command
            _queryRecipeRmtCmdProcess = true;  // to activate subscriber
            this.eventAggregator.GetEvent<SecsGemAddUserRecipeEvent>().Publish(recipename);
        }

        private void OnSecsGemEnableCommStatus(Tuple<bool, bool> secsgedata)
        {
            IsSecsGemCommunicationEnabled = secsgedata.Item1;
        }

        private void OnEndLotRequest(string str)
        {
            //send command to control
            this.machineService.SendCommand(CommandString.CMD_CLOSELOT);
            IsEnableEndLot = false;
        }

        private void OnWriteDataToIniFileDone(string str)
        {
            this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_WAFER_TABLE), (int)MessageEnum.RECIPE_CHANGED);

            this.eventAggregator.GetEvent<SecsGemVidEvent>().Publish(new Tuple<int, int, string>(Gemcppbase.GemPPExecName, SecsGemConstData.S2_A, RecipeName));
            this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.LoadPackageEvent);
            HideProgressBar();
            m_bRecipeLoadInitializeDone = true;
        }

        private void HideProgressBar()
        {
            if (progressBar != null)
            {
                progressBar.Close();
                progressBar = null;
            }
        }

        private void OnLotEndDataUpdateDone(string str)
        {
            AddLotNumberToComboBox();
            IsEnableStartLot = true;
            runtimeIni.IniWriteValue(IniConstData.LOT_INFORMATION_SECTION_NAME, "LotOpened", "FALSE");

            lotinfo.LotNumber = "Lot Not Open";

            // clear all alram and warning message.
            AlarmInfo alarmInfo = new AlarmInfo(-1, 0);
            this.eventAggregator.GetEvent<AlarmUpdateEvent>().Publish(alarmInfo);

            this.eventAggregator.GetEvent<RMSEndLotEvent>().Publish(1);
            
            this.eventAggregator.GetEvent<LotStartedEvent>().Publish(lotinfo);
            this.eventAggregator.GetEvent<SecsGemVidEvent>().Publish(new Tuple<int, int, string>(Gemcppbase.LotRptPath, SecsGemConstData.S2_STRING, configIni.GetString(IniConstData.LOT_REPORT_SECTION_NAME, "Csv Lot Report Upload Path", "D:\\Machine\\Report\\Upload")));
            this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.LotCompleteEvent);
            

            SendDataToHandlerForDisplay();
        }

        public void AddLotNumberToComboBox()
        {
            LotNumList = lotservice.FindColumn("Lot Number").OfType<string>().ToList();
        }

        private void UpdateComboBox()
        {
            List<string> ReportList = new List<string>();
            ReportList.Add("Every Single Strip");
            ReportList.Add("Full Lot Complete");
            ReportGeneratorList = new List<string>(ReportList);

            List<string> InspectionList = new List<string>();
            InspectionList.Add("Top");
            InspectionList.Add("Bottom");
            InspectionTypeList = new List<string>(InspectionList);

            List<string> PostReflowingList = new List<string>();
            PostReflowingList.Add("Yes");
            PostReflowingList.Add("No");
            PostReFlowList = new List<string>(PostReflowingList);

            SelectedInspectionType = "Top";
            SelectedReportGenerator = "Full Lot Complete";
            SelectedPostReFlow = "No";
        }

        private void SendDataToHandlerForDisplay()
        {
            this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.PROMPT_CLOSE_LOT_COMPLETE, 1);

            SelectedLotNum = NewRecipeName = OperatorId = ProductNumber = Mounter = ProductionType = "";
            IsReadEMap = true;

            string msg = "End Lot is successfully completed!";
            MessageBoxView messagebox = new MessageBoxView(msg);
            messagebox.ShowDialog();

            this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.PROMPT_CLOSE_LOT_COMPLETE, 0);
        }

        private void OnMachineControlMessageReceived(int wp)
        {
            if (wp == (int)MessageConstantData.CONTROL_MSG_ENUM.CTRL_ALL_RUNS_RDY)
            {
                run.Init();
            }
           
            else if (wp == (int)MessageConstantData.CONTROL_MSG_ENUM.CTRL_INITPARAMS_DONE)
            {
                if (m_bRecipeLoadInitializeDone)
                {
                    m_bRecipeLoadInitializeDone = false;
                    this.eventAggregator.GetEvent<RecipeLoadedEvent>().Publish(new Tuple<string, string>(RecipeName, PackageName));
                    this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_XYTHETA_VISION), (int)MessageEnum.GUI_INFORM_CHANGE_RECIPE_PACKAGE);

                    this.machineService.SendPostWinMsgToHandler(MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_CONNECTION, 0);
                }
            }
        }

        private void CallStartLot(bool bPPSelectSuccessful)
        {
            if (bPPSelectSuccessful)
                LotStart();
            else
                IsEnableStartLot = true;
        }

        private bool LotStart()
        {
            AddNewLot();

            if (!AddLotDataToDatabase() || !ProcessMasterMapFile())
            {
                this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.LotOpenFailEvent);

                return false;
            }

            runtimeIni.IniWriteValue(IniConstData.LOT_INFORMATION_SECTION_NAME, "LotOpened", "TRUE");

            // trigger initParameters to control to initi LotOpened Status
            this.machineService.SendCommand(CommandString.CMD_INITPARAMETERS);
            
            if (!IsSoftLotEnd)
            {
                this.machineService.SendCommand(CommandString.CMD_OPENLOT);
            }
            else
            {
                // copy interprocess file to new lot folder
                SoftLotStart(lotinfo.LotNumber);

                this.machineService.SendPostWinMsgToHandler(MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_SOFT_LOT_START, 1);
                this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_WAFER_TABLE), (int)MessageEnum.GUI_SOFT_LOT_START);
                this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_REJECT_TRAY), (int)MessageEnum.GUI_SOFT_LOT_START);
            }

            // enable disable button
            string recipename = runtimeIni.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "Recipe", "Recipe");
            this.eventAggregator.GetEvent<SecsGemVidEvent>().Publish(new Tuple<int, int, string>(Gemcppbase.Recipe_Name, SecsGemConstData.S2_A, recipename));

            IsEnableStartLot = false;
            IsEnableEndLot = true;
            this.eventAggregator.GetEvent<LotStartedEvent>().Publish(lotinfo);
            this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.LotOpenSucceedEvent);

            if (!IsSoftLotEnd && !(configIni.GetString(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "Customer", "STM") == "PTI"))
            {
                GPOpenLotPrompt();
            }

            GlobalSingleton.Instance.getProcessFlow().setProcessHandshake(ProcessFlowBase.ProcessHandshakeEnum.eLOT_STARTED, true);
            return true;
        }

        private void AddNewLot()
        {
            lotinfo.LotNumber = SelectedLotNum;
            lotinfo.RecipeName = RecipeName;
            lotinfo.PackageName = PackageName;
            lotinfo.OperatorName = OperatorId;
            lotinfo.ProductNumber = ProductNumber;
            lotinfo.Mounter = Mounter;
            lotinfo.PostReFlow = SelectedPostReFlow;
            lotinfo.InspectionType = SelectedInspectionType;
            lotinfo.ReportGenerator = SelectedReportGenerator;
            lotinfo.StartTime = DateTime.Now.ToString();

            WriteLotData(IniConstData.LOT_INFORMATION_SECTION_NAME);

            this.eventAggregator.GetEvent<SecsGemVidEvent>().Publish(new Tuple<int, int, string>(Gemcppbase.LotNumber, SecsGemConstData.S2_A, SelectedLotNum));
            this.eventAggregator.GetEvent<SecsGemVidEvent>().Publish(new Tuple<int, int, string>(Gemcppbase.OperatorID, SecsGemConstData.S2_A, OperatorId));
        }

        private void WriteLotData(string strSection)
        {
            if (strSection == IniConstData.LOT_INFORMATION_SECTION_NAME)
            {
                runtimeIni.IniWriteValue(strSection, "LotName", lotinfo.LotNumber);
                runtimeIni.IniWriteValue(strSection, "Recipe", lotinfo.RecipeName);
                runtimeIni.IniWriteValue(strSection, "Package", lotinfo.PackageName);
                runtimeIni.IniWriteValue(strSection, "OperatorID", lotinfo.OperatorName);
                runtimeIni.IniWriteValue(strSection, "ProductNumber", lotinfo.ProductNumber);
                runtimeIni.IniWriteValue(strSection, "Mounter", lotinfo.Mounter);
                runtimeIni.IniWriteValue(strSection, "PostReFlow", lotinfo.PostReFlow);
                runtimeIni.IniWriteValue(strSection, "InspectionType", lotinfo.InspectionType);
                runtimeIni.IniWriteValue(strSection, "ReportGenerator", lotinfo.ReportGenerator);
                runtimeIni.IniWriteValue(strSection, "StartTime", lotinfo.GetDateTimeStrInDMY());
            }
            else if (strSection == IniConstData.SECSGEM_SECTION_NAME)
            {
                configIni.IniWriteValue(strSection, "LotName", lotinfo.LotNumber);
                configIni.IniWriteValue(strSection, "Recipe", lotinfo.RecipeName);
                configIni.IniWriteValue(strSection, "Package", lotinfo.PackageName);
                configIni.IniWriteValue(strSection, "OperatorID", lotinfo.OperatorName);
                configIni.IniWriteValue(strSection, "ProductNumber", lotinfo.ProductNumber);
            }
        }

        private bool AddLotDataToDatabase()
        {
            LotInfoDto newlot = new LotInfoDto();

            newlot.LotNumber = lotinfo.LotNumber;
            newlot.RecipeName = lotinfo.RecipeName;
            newlot.PackageName = lotinfo.PackageName;
            newlot.Operator = lotinfo.OperatorName;
            newlot.ProductNumber = lotinfo.ProductNumber;
            newlot.Mounter = lotinfo.Mounter;
            newlot.PostReFlow = lotinfo.PostReFlow;
            newlot.InspectionType = lotinfo.InspectionType;
            newlot.ReportGenerator = lotinfo.ReportGenerator;
            newlot.StartLotTime = lotinfo.StartTime;
            newlot.EndLotTime = lotinfo.StartTime;
           
            int ret = lotservice.AddItem(newlot);
            if (ret == 0)
            {
                string msg = String.Format("Fail to add new recipe {0} to lot info database!", lotinfo.RecipeName);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return false;
            }

            return true;
        }

        private bool ProcessMasterMapFile()
        {
            if (!configIni.GetBool("Lot Info", "Process Master File Upon Lot Open", "No"))
                return true;

            // pass running package info for validation against map 
            var packageInfo = ((PackageData)packageHandler.GetPackageData()).PackageInfo;
            m_waferFactoryService.WaferMapObj.PkgMapData = new MapData();
            m_waferFactoryService.WaferMapObj.PkgMapData.device.devicesizeX = packageInfo.DieSizeX;
            m_waferFactoryService.WaferMapObj.PkgMapData.device.devicesizeY = packageInfo.DieSizeY;
            m_waferFactoryService.WaferMapObj.PkgMapData.device.wafersize = packageInfo.WaferSize;
            m_waferFactoryService.WaferMapObj.PkgMapData.device.columns = packageInfo.NumofWaferCol;
            m_waferFactoryService.WaferMapObj.PkgMapData.device.rows = packageInfo.NumofWaferRow;
            m_waferFactoryService.WaferMapObj.PkgMapData.NotchOrientation = GetSetupOrientation(0);
           
            bool bStatus = m_waferFactoryService.ConvertMasterMapFile(SelectedLotNum, true);
            if (!bStatus)
            {
                string msg = String.Format("Master File Error\nCannot start lot [{0}] !", SelectedLotNum);
                if (!String.IsNullOrEmpty(m_waferFactoryService.WaferMapObj.ErrorMessage))
                {
                    msg += "\n" + m_waferFactoryService.WaferMapObj.ErrorMessage;
                }

                MessageBoxView msgbox = new MessageBoxView(msg);
                msgbox.ShowDialog();
            }
            return bStatus;
        }

        int GetSetupOrientation(double dWaferOrientation)
        {
            int iSetupDegree = 0;

            if ((dWaferOrientation > 80.0) &&
                (dWaferOrientation < 100.0))
            {
                iSetupDegree = 90;
            }
            else if ((dWaferOrientation > 170.0) &&
                     (dWaferOrientation < 190.0))
            {
                iSetupDegree = 180;
            }
            else if ((dWaferOrientation > 260.0) &&
                     (dWaferOrientation < 280.0))
            {
                iSetupDegree = 270;
            }
            else
            {
                iSetupDegree = 000;
            }

            return iSetupDegree;
        }

        private bool SoftLotStart(string newLotName)
        {
            //Wafer Map
            string fbmProcessedFile = ReadFile(InterProcessData.IPC_FBM_INPUT_PROCESSED);

            char[] trimNullSpace = { '\0', ' ', '\r', '\n' };
            fbmProcessedFile = fbmProcessedFile.Trim(trimNullSpace);

            if (!File.Exists(fbmProcessedFile))
            {
                return false;
            }

            string destPath = InterProcessData.IPC_FBM_INPUT_PATH + "\\" + newLotName + "\\";

            if (!Directory.Exists(destPath))
            {
                Directory.CreateDirectory(destPath);
            }

            string filename = Path.GetFileName(fbmProcessedFile);
            string destFilename = destPath + filename;

            CopyFile(fbmProcessedFile, destFilename, false);
            WriteToFile(InterProcessData.IPC_FBM_INPUT_CONVERTED, destFilename);

            //Reject Map
            string fbmProcessedRejectFile = ReadFile(InterProcessData.IPC_FBM_REJECT_PROCESSED);

            char[] RejecttrimNullSpace = { '\0', ' ', '\r', '\n' };
            fbmProcessedRejectFile = fbmProcessedRejectFile.Trim(RejecttrimNullSpace);

            if (!File.Exists(fbmProcessedRejectFile))
            {
                return false;
            }

            string RejectdestPath = InterProcessData.IPC_FBM_REJECT_PATH + "\\" + newLotName + "\\";

            if (!Directory.Exists(RejectdestPath))
            {
                Directory.CreateDirectory(RejectdestPath);
            }

            string Rejectfilename = Path.GetFileName(fbmProcessedRejectFile);
            string RejectdestFilename = RejectdestPath + Rejectfilename;

            CopyFile(fbmProcessedRejectFile, RejectdestFilename, false);
            WriteToFile(InterProcessData.IPC_FBM_REJECT_CONVERTED, RejectdestFilename);

            return true; ;
        }

        private string ReadFile(string filepath)
        {
            string oneLine = "";
            StreamReader fp;
            if (File.Exists(filepath))
            {
                using (fp = new StreamReader(filepath, System.Text.Encoding.Default))
                {

                    oneLine = fp.ReadLine();
                    fp.Close();
                }
            }

            return oneLine;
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

        private void WriteToFile(string filepath, string content)
        {
            StreamWriter fp;
            using (fp = new StreamWriter(filepath, false, System.Text.Encoding.Default, 256))
            {
                fp.WriteLine(content);

                fp.Close();
            }
        }

        private string GetArmDisable(string strSection, int nMaxArm)
        {
            List<string> disabledIndex = new List<string>();

            int nArm;
            string csKey;

            for (nArm = 1; nArm <= nMaxArm; nArm++)
            {
                csKey = String.Format("Arm {0} Enable", nArm);
                if (!runtimeIni.GetBool(strSection, csKey, "No"))
                {
                    disabledIndex.Add(nArm.ToString());
                }
            }

            return String.Join(",", disabledIndex);
        }

        private void GPOpenLotPrompt()
        {
            MessageBoxView msgbox = new MessageBoxView("Vision Open Lot In Progress!\nPlease Wait ...");
            msgbox.ShowDialog();
        }

        private void OnRecipeZipped(Tuple<string, RecipeStatus> status)
        {
            _queryRecipeRmtCmdProcess = false;
        
            if (status.Item2 == RecipeStatus.Fail)
            {
                this.eventAggregator.GetEvent<SecsGemSendRemoteCommandAckEvent>().Publish(new Tuple<string, int>(RemoteCommandString.RMD_QUERY_RECIPE, (int)SECSGEM_REMOTEACK.EQUIP_REJECT));
                return;
            }

            this.eventAggregator.GetEvent<SecsGemSendRemoteCommandAckEvent>().Publish(new Tuple<string, int>(RemoteCommandString.RMD_QUERY_RECIPE, (int)SECSGEM_REMOTEACK.ACCEPT));
            this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.QueryRecipeDoneEvent);
        }

        private void OnStartLotCommand()
        {
            if (!CheckOkToShiftMonitor())
            {
                return;
            }

            if (IfNeedToMaintMc())
            {
                return;
            }

            if (!CheckDataValid())
            {
                return;
            }

            if (!WriteLotDataToTextFile())
            {
                return;
            }

            // trigger hostlink RMS
            if (_hostlinkRms)
            {
                StartHostLinkRMS();
                return;
            }

            if (configIni.GetBool(IniConstData.SECSGEM_SECTION_NAME, " Enable", "0", true) && !_CommProtocolSendStartLotProcess)
            {
                _CommProtocolContinueStartLot = true;

                Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

                //copy lot info
                WriteLotData(IniConstData.SECSGEM_SECTION_NAME);
                this.eventAggregator.GetEvent<RMSStartLotEvent>().Publish(1);

                return;
            }

            if (configIni.GetBool(IniConstData.SECSGEM_SECTION_NAME, " Enable", "0", true) && !_CommProtocolRmsProcess)
            {
                _CommProtocolContinueStartLot = true;

                Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

                configIni.IniWriteValue(IniConstData.SECSGEM_SECTION_NAME, "RMS Download Recipe Name", NewRecipeName);

                this.eventAggregator.GetEvent<RMSDownloadEvent>().Publish(3);

                return;
            }

            LotStart();

            _CommProtocolSendStartLotProcess = false;
            _CommProtocolRmsProcess = false;
        }

        public void CommProtocolReplyDone(Tuple<int, string> iRMS)
        {
            string strItem = "";

            if (_CommProtocolContinueStartLot)
            {
                _CommProtocolContinueStartLot = false;

                switch(iRMS.Item1)
                {
                    case 0:
                    {
                        strItem = "Recipe Name Fail Received\n" + iRMS.Item2;
                        _CommProtocolSendStartLotProcess = false;
                        break; 
                    }

                    case 1:
                    {
                        strItem = "RMS Download";
                        _CommProtocolRmsProcess = true;
                        break; 
                    }

                    case 2:
                    {
                        strItem = "Recipe Name Received";
                        _CommProtocolSendStartLotProcess = true;
                        break; 
                    }

                    case 3:
                    {
                        strItem = "Lot Detail Error";
                        _CommProtocolSendStartLotProcess = false;
                        break;
                    }

                    case 4:
                    {
                        strItem = "Recipe Fail Download";
                        _CommProtocolSendStartLotProcess = false;
                        _CommProtocolRmsProcess = false;
                        break; 
                    }

                    default:
                        break;
                }

                Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;

                MessageBoxView msgBox = new MessageBoxView("Press Start Lot Again After " + strItem);
                msgBox.ShowDialog();
            }

            return;
        }

        private bool CheckOkToShiftMonitor()
        {
            if (bShiftMonitorEnable)
            {
                int iError = runtimeIni.GetInteger("Shift Monitor", "Init Error", 0);
                if (iError != 0)
                {
                    string msg = "Shift Monitor Configuration Error!\n\n";
                    if ((iError & (int)ShiftMonitor.INIT_ERROR_SHIFT_TOTAL) != 0)
                    {
                        msg += ShiftMonitor.INIT_ERROR_SHIFT_TOTAL.ToDescription() + ", ";
                    }

                    if ((iError & (int)ShiftMonitor.INIT_ERROR_SHIFT_NAME) != 0)
                    {
                        msg += ShiftMonitor.INIT_ERROR_SHIFT_NAME.ToDescription() + ", ";
                    }

                    if ((iError & (int)ShiftMonitor.INIT_ERROR_SHIFT_TIME_START) != 0)
                    {
                        msg += ShiftMonitor.INIT_ERROR_SHIFT_TIME_START.ToDescription() + ", ";
                    }

                    if ((iError & (int)ShiftMonitor.INIT_ERROR_SHIFT_TIME_END) != 0)
                    {
                        msg += ShiftMonitor.INIT_ERROR_SHIFT_TIME_END.ToDescription() + ", ";
                    }

                    if ((iError & (int)ShiftMonitor.INIT_ERROR_SHIFT_TIME_24HRS) != 0)
                    {
                        msg += ShiftMonitor.INIT_ERROR_SHIFT_TIME_24HRS.ToDescription();
                    }
                    msg = msg.TrimEnd(new char[] { ',', ' ' });
                    msg += ".";

                    MessageBoxView msgView = new MessageBoxView(msg);
                    msgView.ShowDialog();
                    return false;
                }
            }
            return true;
        }

        private bool IfNeedToMaintMc()
        {
            string EnableCheck = configIni.GetString("Machine Maintenance", "Machine Maintenance Monitor Enable", "Yes");
  
            if (EnableCheck.ToLower() != "yes")
            {
                return false;
            }

            DateTime odtCurrentDate;
            int odtMaintDate;
            string odtMaintDateNormal;
            int iAdvWarn = 0;

            odtCurrentDate = DateTime.Now;
            odtMaintDate = configIni.GetInteger("Machine Maintenance", "Machine Maintenance Monitor Warning Date", (int)odtCurrentDate.DayOfYear);
            odtMaintDateNormal = configIni.GetString("Machine Maintenance", "Machine Maintenance Monitor Warning Date Normal Format", odtCurrentDate.ToString());

            iAdvWarn = configIni.GetInteger("Machine Maintenance", "Machine Maintenance Monitor Advance Warning", 1);
            string msg = "";
            if (odtCurrentDate.DayOfYear > odtMaintDate)
            {
                msg = String.Format("Cannot Start Lot! The Machine Maintenance Date Is {0}.\nPlease Do Maintenance!", odtMaintDateNormal);
                WriteToMaintRecordFile(msg);
                MessageBoxView msgbox = new MessageBoxView(msg);
                msgbox.ShowDialog();
                return true;
            }
            else if (odtCurrentDate.DayOfYear > (odtMaintDate - iAdvWarn))
            {
                msg = String.Format("The Machine Maintenance Date Is {0}.\nPlease Do Maintenance!", odtMaintDateNormal);
                WriteToMaintRecordFile(msg);
                MessageBoxView msgbox = new MessageBoxView(msg);
                msgbox.ShowDialog();
                return true;
            }

            return false;
        }

        private void WriteToMaintRecordFile(string csMsg)
        {
            DateTime odtCurrentDate;
            // Get Current Date
            odtCurrentDate = DateTime.Now;
            string filename = IniConstData.REPORT_PATH + @"\MaintRecord.txt";

            if (!Directory.Exists(IniConstData.REPORT_PATH))
            {
                Directory.CreateDirectory(IniConstData.REPORT_PATH);
            }

            StreamWriter fp;

            fp = new StreamWriter(filename, true);

            string csText;
            fp.WriteLine("\n");
            csText = String.Format("Updating is on {0}. \n", odtCurrentDate.ToString());
            fp.WriteLine(csText);
            fp.WriteLine(csMsg);
            fp.WriteLine("\n");

            // Close the stream:
            fp.Close();
        }

        private bool CheckDataValid()
        {
            string msg = "";

            if (String.IsNullOrEmpty(SelectedLotNum))
            {
                msg = "Lot Number is empty.Please Key in lot number!";
            }
            else if (SelectedLotNum.Contains('/') || SelectedLotNum.Contains('\\'))
            {
                msg = "Lot Number cannot contain '/' or '\\'.\nPlease re-Key in lot number!";
            }
            else if (String.IsNullOrEmpty(NewRecipeName))
            {
                msg = "Recipe Name is empty.Please Key in Recipe Name!";
            }
            else if (String.IsNullOrEmpty(OperatorId))
            {
                msg = "Operator Id is empty.Please Key in Operator ID!";
            }
            else if (String.IsNullOrEmpty(ProductNumber))
            {
                msg = "Product Number is empty.Please Key in Product Number!";
            }
            else if (IsSettingBaseOnMachineProcessVisible && SelectedPostReFlow == "Yes" && String.IsNullOrEmpty(Mounter))
            {
                msg = "Mounter is empty.Please Key in Mounter!";
            }

            if (msg != String.Empty)
            {
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return false;
            }

            return true;
        }

        private bool StartHostLinkRMS()
        {
            // RMS
            string recipeName = ((RecipeData)_loadedRecipeData).RecipeName;
            bool unZipStatus = _rmsHandler.UnZipRecipe(recipeName);

            if (unZipStatus && _rmsHandler.WithVisionOption())// load zip for with or without GP zip file, need to comm with GP for GP zip file
            {
                Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                // RMS
                _rmsHandler.ImportVision(recipeName);
                //send inform Handler to GP Zip file ready for import recipe
                this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_XYTHETA_VISION), (int)MessageEnum.GUI_REQUEST_GP_IMPORT_RECIPE);
                // after vision reply, trigger LotStart()
                return true;
            }

            return false;
        }

        public bool WriteLotDataToTextFile()
        {
            string VisionShareFilePath = configIni.GetString(IniConstData.GP_VISION_SECTION_NAME, "Vision Share Folder Path", IniConstData.VisionShareFilePath_INI);
            string strFileName = VisionShareFilePath + "LotInfo.txt";
            FileStream stream = File.Create(strFileName);
            if (stream == null)
            {
                MessageBoxView messagebox = new MessageBoxView("Generate " + strFileName + " file Error!");
                messagebox.ShowDialog();
                return false;
            }
            stream.Close();

            //Write to Map file
            StreamWriter file = new StreamWriter(strFileName);

            file.WriteLine("LOT INFO DATA:");
            file.WriteLine("");

            file.WriteLine(String.Format("Lot Number               = {0}", SelectedLotNum));
            file.WriteLine(String.Format("Recipe Name              = {0}", RecipeName));
            file.WriteLine(String.Format("Package Name             = {0}", PackageName));
            file.WriteLine(String.Format("Operator ID              = {0}", OperatorId));
            file.WriteLine(String.Format("Product Number           = {0}", ProductNumber));
            file.WriteLine(String.Format("Mounter                  = {0}", Mounter));
            file.WriteLine(String.Format("Post Re-Flow             = {0}", SelectedPostReFlow));
            file.WriteLine(String.Format("Inspection Type          = {0}", SelectedInspectionType));
            file.WriteLine(String.Format("Report Generator Type    = {0}", SelectedReportGenerator));
            file.WriteLine(String.Format("E-Map                    = {0}", IsReadEMap == true ? "Yes" : "No"));
            file.WriteLine(String.Format("Production Type          = {0}", ProductionType));

            file.Flush();
            file.Close();

            return true;
        }

        private bool SendOpenLotMsgToNetworkHost()
        {
            if (configIni.GetString(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "Customer", "STM") != "INARI" || !(configIni.GetBool("SECSGEM", "SecsGemCapable", "0", true)))
                return false;

            this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.LotOpenEvent);
            this.eventAggregator.GetEvent<MachineControlMessageDisplayEvent>().Publish(CommandString.CMD_NETWORK_WAIT_HOST);
            IsEnableStartLot = false;
            return true;
        }

        private void OnEndLotCommand(object LotType)
        {
            string msg = "";
            string TypeOfLot = Convert.ToString(LotType);

            if (TypeOfLot == "close")
            {
                ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView("Do you want to close lot!");
                confirmmessagebox.ShowDialog();
                if (confirmmessagebox.DialogResult == false)
                {
                    return;
                }
            }

            if (TypeOfLot == "close")
                msg = " Please Click the Start button to complete close lot!";
            else
                msg = " Please Click the Start button due to fail open lot!";

            MessageBoxView msgbox = new MessageBoxView(msg);
            msgbox.ShowDialog();

            configIni.IniWriteValue(IniConstData.SECSGEM_SECTION_NAME, "Lot Map Path", "");
            configIni.IniWriteValue(IniConstData.SECSGEM_SECTION_NAME, "Lot Map Name", "");
      
            OnEndLotRequest("");
        }

        private void ReadLotData()
        {
            lotinfo.LotNumber = RunTimeData.GetLotNumber();
            lotinfo.RecipeName = RunTimeData.GetRecipeName();
            lotinfo.PackageName = RunTimeData.GetPackageName();
            lotinfo.OperatorName = RunTimeData.GetOperatorID();
            lotinfo.ProductNumber = RunTimeData.GetProductNumber();
            lotinfo.Mounter = RunTimeData.GetMounter();
            lotinfo.PostReFlow = RunTimeData.GetPostReFlow();
            lotinfo.InspectionType = RunTimeData.GetInspectionType();
            lotinfo.ReportGenerator = RunTimeData.GetReportGenerator();
            lotinfo.StartTime = runtimeIni.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "StartTime", lotinfo.GetDateTimeStrInDMY());
        }

        public void UpdateLanguageMenu()
        {
            LGLots = languageservice.GetJobsLanguageName("Lot");
            LGLotNumber = languageservice.GetJobsLanguageName("Lot Number");
            LGRecipe = languageservice.GetJobsLanguageName("Recipe Name");
            LGPackage = languageservice.GetJobsLanguageName("Package Name");
            LGOperator = languageservice.GetJobsLanguageName("Operator");
            LGProductNumber = languageservice.GetJobsLanguageName("Product Number");
            LGMounter = languageservice.GetJobsLanguageName("Mounter");
            LGPostReFlow = languageservice.GetJobsLanguageName("Post Re-Flow");
            LGInspectionType = languageservice.GetJobsLanguageName("Inspection Type");
            LGReportGenerator = languageservice.GetJobsLanguageName("Report Generator");
            LGEndLot = languageservice.GetJobsLanguageName("End Lot");
            LGStartLot = languageservice.GetJobsLanguageName("Start Lot");
            LGReadEMap = languageservice.GetJobsLanguageName("E-Map");
            LGProductionType = languageservice.GetJobsLanguageName("Production Type");
        }

        public void ChangeRecipe()
        {
            eventAggregator.GetEvent<JobLotChangeRecipeEvent>().Publish(NewRecipeName);
        }

        private void OnNewRecipeEmpty(string bNew)
        {
            NewRecipeName = bNew;
        }

        private void MounterSlotEnabling()
        {
            if (SelectedPostReFlow == "No")
            {
                Mounter = "";
                IsEnableMounter = false;
            }
            else
                IsEnableMounter = true;
        }

        public void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;

            if ((int)user.m_nAccountType < (int)User.USER_TYPE.USER_ENGINEER)
            {
                IsCheckEnable = false;
            }
            else
            {
                IsCheckEnable = true;
            }
        }

    }
}
