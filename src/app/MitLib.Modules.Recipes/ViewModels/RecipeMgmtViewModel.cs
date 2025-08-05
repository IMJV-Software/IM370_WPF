// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RecipeMgmtViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The Recipe Management view model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Recipes.ViewModels
{
    using Infrastructure.Models;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.RecipeDatas;
    using MitLib.Infrastructure.RecipeHandlers;
    using MitLib.Infrastructure.Services;
    using MitLib.Infrastructure.Views;
    using MitLib.Modules.Recipes.Properties;
    using MitLib.Utility.IniFiles;
    using MitLib.Utility.ZipUnZipFile;
    using MITUserAccounts;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using System.Windows.Input;
    using MitLib.InfrastructureModules.Data;
    using MitLib.Infrastructure.RmsHandler;
    using MitLib.InfrastructureModules.DataRunId;
    using Microsoft.Practices.Prism;

    [Export]
    public class RecipeMgmtViewModel : ViewModelBase, IActiveAware
    {
        #region Constructors and Destructors

        [ImportingConstructor]
        public RecipeMgmtViewModel(IEventAggregator _eventAggregator, IExportImportService _exportimportservice
            , IMachineService _mcService 
            , IRecipeHandler _recipeHandler)
        {
            //this.service = _service; //Jannex
            exportimportservice = _exportimportservice;
            recipeHandler = _recipeHandler;
            eventAggregator = _eventAggregator;
            machineService = _mcService;

            // RMS
            _rmsHandler = new RmsHandler(_exportimportservice, _recipeHandler, _mcService);
            _rmsHandler.Initialize();
            //
            IsVisibleSyncBtn = configIni.GetBool("SECSGEM", "RecipeSelectOptinal", "TRUE", true);

            InitializeUI();
            AssignEvents();

        }

        #endregion Constructors and Destructors

        #region Fields
        private bool IsSoftLotEnd = false;

        private RunId run = new RunId();
        private bool IsSecsgemDisable = true;

        /// <summary>
        /// RMS handler
        /// </summary>
        IRmsHandler _rmsHandler;

        /// <summary>
        /// Config Ini Helper
        /// </summary>
        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);

        /// <summary>
        /// Export and import package data
        /// </summary>
        private readonly IExportImportService exportimportservice;

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private readonly IEventAggregator eventAggregator;

        /// <summary>
        /// 
        /// </summary>
        private readonly IMachineService machineService;

        /// <summary>
        /// Handle recipe related
        /// </summary>
        private readonly IRecipeHandler recipeHandler;

        private List<SubSecurityLevelDto> SubSecurityList = new List<SubSecurityLevelDto>();
        //
        private string _userRMSRecipeName;

        #endregion Fields


        #region Active Page Properties

        /// <summary>
        /// 
        /// </summary>
        public event EventHandler IsActiveChanged;

        /// <summary>
        /// m_active
        /// </summary>
        private bool m_active;

        /// <summary>
        /// IsActive
        /// </summary>
        public bool IsActive
        {
            get { return m_active; }
            set
            {
                m_active = value;
            }
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///     Gets the header info.
        /// </summary>
        public string HeaderInfo
        {
            get
            {
                return Resources.TabHeaderRecipeMgmt;
            }
        }

        /// <summary>
        /// User Access Right
        /// </summary>
        public bool IsAccessRight
        {
            get { return GetValue(() => IsAccessRight); }
            set { SetValue(() => IsAccessRight, value); }
        }

        /// <summary>
        /// Gets or sets the loaded recipe page command.
        /// </summary>
        public ICommand cmdLoadPage { get; set; }

        /// <summary>
        /// Gets or sets the Synchronization recipe  command.
        /// </summary>
        public ICommand cmdSync { get; set; }

        /// <summary>
        /// Gets or sets the add recipe  command.
        /// </summary>
        public ICommand cmdAdd { get; set; }

        /// <summary>
        /// Gets or sets the Edit recipe  command.
        /// </summary>
        public ICommand cmdEdit { get; set; }

        /// <summary>
        /// Gets or sets the Copy recipe  command.
        /// </summary>
        public ICommand cmdCopy { get; set; }

        /// <summary>
        /// Gets or sets the Delete recipe  command.
        /// </summary>
        public ICommand cmdDelete { get; set; }

        /// <summary>
        /// List for recipe table
        /// </summary>
        public ObservableCollection<RecipeData> RecipeList
        {
            get { return GetValue(() => RecipeList); }
            set { SetValue(() => RecipeList, value); }
        }

        /// <summary>
        /// Recipe table current selected recipe name
        /// </summary>
        public string SelectedRecipeName
        {
            get { return GetValue(() => SelectedRecipeName); }
            set
            {
                if (String.IsNullOrEmpty(value)) // to filter RecipeList collection update trigger
                    return;
                //
                if (SetValue(() => SelectedRecipeName, value))
                    UpdateSelectedRecipeIndicator(value);
            }
        }

        /// <summary>
        /// SecsGem recipe Sync Button Visible
        /// </summary>
        public bool IsVisibleSyncBtn
        {
            get
            {
                return this.GetValue(() => this.IsVisibleSyncBtn);
            }

            set
            {
                this.SetValue(() => this.IsVisibleSyncBtn, value);
            }
        }

        #endregion Public Properties



        #region Private Methods

        private void OnLoad()
        {
            if (IsActive)
            {
                UpdateRecipeList();
            }
        }

        //Command
        /// <summary>
        /// click Sync recipe command
        /// </summary>
        private void OnSyncRecipeCommand()
        {
            ConfirmMessageBoxView confirmMsgBox = new ConfirmMessageBoxView("Do you want to add all recipes to secsgem recipe list?");
            confirmMsgBox.ShowDialog();
            if (confirmMsgBox.DialogResult == false)
            {
                return;
            }

            if (IsSecsgemDisable)
            {
                string msg = String.Format("Secsgem is disable!!\nFail to add recipe to secsgem recipe list!");
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            if (!UpdateSecsgemRecipeZipFile())
            {
                return;
            }
            MessageBoxView messagebox1 = new MessageBoxView("All Recipes are successful added to secsgem recipe list!");
            messagebox1.ShowDialog();
        }

        /// <summary>
        /// click add recipe command
        /// </summary>
        private void OnAddRecipeCommand()
        {
            this.eventAggregator.GetEvent<RecipeAddEvent>().Publish("New Recipe");
        }

        /// <summary>
        /// click edit recipe command
        /// </summary>
        private void OnEditRecipeCommand()
        {
            //if (SelectRecipe == null) //Jannex
            if (String.IsNullOrEmpty(SelectedRecipeName))
            {
                MessageBoxView messagebox = new MessageBoxView("Please Select the recipe  from Data List to Edit!");
                messagebox.ShowDialog();
                return;
            }

            if (IsSoftLotEnd)
            {
                if (SelectedRecipeName == recipeHandler.GetRecipeDataProperty<string>("RecipeName"))
                {
                    string msg = String.Format("Can not Edit the loaded recipe [{0}]because it is Soft Lot End!\nPlease Select the other recipe from Data List to Edit!", SelectedRecipeName);
                    MessageBoxView messagebox = new MessageBoxView(msg);
                    messagebox.ShowDialog();
                    return;
                }
            }
            if (IsLotOpened())
            {
                //if (RecipeLoadedName == SelectRecipe.RecipeName)//Jannex
                if (SelectedRecipeName == recipeHandler.GetRecipeDataProperty<string>("RecipeName"))
                {
                    //string msg = string.Format("Can not Edit the loaded recipe[{0}] when lot is open!Please Select the other recipe from Data List to Edit!", SelectRecipe.RecipeName); //Jannex
                    string msg = String.Format("Can not Edit the loaded recipe [{0}] when lot is open!\nPlease Select the other recipe from Data List to Edit!", SelectedRecipeName);
                    MessageBoxView messagebox = new MessageBoxView(msg);
                    messagebox.ShowDialog();
                    return;
                }
            }

            var selectedRecipe = RecipeList.FirstOrDefault(x => x.RecipeName == SelectedRecipeName);

            this.eventAggregator.GetEvent<RecipeEditEvent>().Publish(selectedRecipe); //Jannex
        }

        /// <summary>
        /// click copy recipe command
        /// </summary>
        private void OnCopyRecipeCommand()
        {
            this.eventAggregator.GetEvent<RecipeCopyEvent>().Publish(true);
        }

        /// <summary>
        /// click delete recipe command
        /// </summary>
        private void OnDeleteRecipeCommand()
        {
            if (String.IsNullOrEmpty(SelectedRecipeName))
            {
                MessageBoxView messagebox = new MessageBoxView("Please Select the recipe from Data List to delete!");
                messagebox.ShowDialog();
                return;
            }

            if (SelectedRecipeName == recipeHandler.GetRecipeDataProperty<string>("RecipeName"))
            {
                string message = String.Format("Can not delete loaded recipe [{0}]!\nPlease select the other recipe data to delete!", SelectedRecipeName);
                MessageBoxView messagebox = new MessageBoxView(message);
                messagebox.ShowDialog();
                return;
            }

            string msg;
            string recipecolumnname = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(RecipeData).GetProperty("RecipeName"), typeof(ColumnAttribute))).Name;
            var rcp = (RecipeData)recipeHandler.GetRecipe(recipecolumnname, SelectedRecipeName);
            if (rcp == null)
            {
                msg = String.Format("{0} has not existed. Please kindly select recipe!", SelectedRecipeName);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            msg = String.Format("Confirm to delete recipe [{0}] from MitPkg Database?", SelectedRecipeName);
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(msg);
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }

            if (recipeHandler.RemoveRecipe(SelectedRecipeName))
            {
                eventAggregator.GetEvent<RecipeDatabaseDeletedEvent>().Publish(SelectedRecipeName);
            }

            //this.eventAggregator.GetEvent<RecipeDeleteEvent>().Publish(SelectRecipeName);//Jannex
        }

        //Events
        /// <summary>
        /// Recipe loaded event
        /// </summary>
        /// <param name="rcp"></param>
        private void OnRecipeLoaded(Tuple<string, string> rcp)
        {
            //RecipeLoadedName = rcp.Item1; //Not Used
            UpdateLoadedRecipeDisplay(rcp.Item1);
            
            SelectedRecipeName = rcp.Item1;
        }

        /// <summary>
        /// Recipe database added event
        /// </summary>
        /// <param name="addedRecipeObj"></param>
        private void OnRecipeDatabaseAdded(object addedRecipeObj)
        {
            var addedRecipe = addedRecipeObj as RecipeData;
            RecipeList.Add(addedRecipe);

            // move to RecipePageUpdated()
            //SecsgemRecipeDataUpdate(addedRecipe.RecipeName, RecipeStatus.Add);
        }

        /// <summary>
        /// Recipe database updated event
        /// </summary>
        /// <param name="updatedRecipeObj"></param>
        private void OnRecipeDatabaseUpdated(object updatedRecipeObj)
        {
            var updatedrecipe = updatedRecipeObj as RecipeData;
            var index = RecipeList.IndexOf(RecipeList.First(x => x.RecipeName == updatedrecipe.RecipeName));

            RecipeList[index] = updatedrecipe.DeepCopy();

            // move to RecipePageUpdated()
            //SecsgemRecipeDataUpdate(RecipeList[index].RecipeName, RecipeStatus.Edit);
        }

        /// <summary>
        /// Recipe database deleted event
        /// </summary>
        /// <param name="recipeName"></param>
        private void OnRecipeDatabaseDeleted(string recipeName)
        {
            RecipeList.Remove(RecipeList.Single(x => x.RecipeName == recipeName));
        }

        /// <summary>
        /// SecsGem recipe deleted event
        /// </summary>
        /// <param name="replymessage">
        /// The replymessage.
        /// </param>
        private void OnSecsGemRecipeDeleted(string replymessage)
        {
            bool bDeleteRecipe = configIni.GetBool("SECSGEM", "RecipeDeleteFromHost", "FALSE");
            if (bDeleteRecipe)
            {
                if (replymessage != "FAILED")
                {
                    this.eventAggregator.GetEvent<RecipeDeleteEvent>().Publish(replymessage);
                }
            }
            Thread.Sleep(500);
        }

        /// <summary>
        /// SecsGem comm status changed event
        /// </summary>
        /// <param name="isconnect"></param>
        private void OnSecsGemCommStatusChanged(Tuple<bool, bool> secsgedata)
        {
            IsSecsgemDisable = secsgedata.Item2;
        }

        /// <summary>
        /// User login event
        /// </summary>
        /// <param name="Datalist"></param>
        private void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            SubSecurityList = Datalist.Item2;
            User user = Datalist.Item1;
            IsAccessRight = ((int)user.m_nAccountType < (int)MITUserAccounts.User.USER_TYPE.USER_ENGINEER) ? false : true;
        }

        #region RMS design
        /// <summary>
        /// OnAddUserRecipeToSecsgemRecipeList
        /// </summary>
        /// <param name="recipename"></param>
        private void OnAddUserRecipeToSecsgemRecipeList(string recipename)
        {
            Mouse.OverrideCursor = Cursors.Wait;

            if (_rmsHandler.WithVisionOption())// load zip for with GP zip file, need to comm with GP for GP zip file
            {
                _userRMSRecipeName = recipename;
                // RMS
                _rmsHandler.ExportVision(_userRMSRecipeName);
                // need to send to handler for export zip
                this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_XYTHETA_VISION), (int)MessageEnum.GUI_REQUEST_GP_EXPORT_RECIPE);

                return;
            }
            else
            {
                // no vision rms, just zip handler and add to list
                if (GenerateRecipeZip(recipename))
                {
                    AddRecipeToSecsgemRecipeList(recipename, RecipeStatus.Add);
                }
            }
            //
            Mouse.OverrideCursor = Cursors.Arrow;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="recipeName"></param>
        /// <returns></returns>
        private bool GenerateRecipeZip(string recipeName)
        {
            bool bFormattedRecipe = configIni.GetBool("SECSGEM", "FormattedRecipe", "FALSE", true);
            if (bFormattedRecipe)
            {
                if (!_rmsHandler.ExportFormattedRcp(recipeName))
                {
                    return false;
                }
                return true;
            }

            if (!_rmsHandler.ExportMdb(recipeName)
                || !_rmsHandler.ZipRecipe(recipeName))
            {
                return false;
            }

            return true;
        }
        /// <summary>
        /// OnExportedGPZipFile, make recipe zip file with GP file for host
        /// </summary>
        /// <param name="lp"></param>
        private void OnExportedGPZipFile(int lp)
        {
            if (lp == 0)
            {
                // RMS
                if (!GenerateRecipeZip(_userRMSRecipeName))
                {
                    Mouse.OverrideCursor = Cursors.Arrow;
                    // for handshake with QUERY_RECIPE remote command process
                    this.eventAggregator.GetEvent<SecsGemRecipeRequestEvent>().Publish(new Tuple<string, RecipeStatus>(_userRMSRecipeName, RecipeStatus.Fail));
                    return;
                }
            }
            else
            {
                //string msg = string.Format("Handler Reply GP Zip file is not ready in PPDIR! Please check in PPDIR Folder or GP Application!");
                //MessageBoxView messagebox = new MessageBoxView(msg);
                //messagebox.ShowDialog();
                Mouse.OverrideCursor = Cursors.Arrow;
                return;
            }

            Mouse.OverrideCursor = Cursors.Arrow;
            this.eventAggregator.GetEvent<SecsGemRecipeRequestEvent>().Publish(new Tuple<string, RecipeStatus>(_userRMSRecipeName, RecipeStatus.Add));
        }

        #endregion RMS design

        //Others
        /// <summary>
        /// Initialize UI
        /// </summary>
        private void InitializeUI()
        {
            this.cmdLoadPage = new DelegateCommand(this.OnLoad);
            this.cmdSync = new DelegateCommand(this.OnSyncRecipeCommand);
            this.cmdAdd = new DelegateCommand(this.OnAddRecipeCommand);
            this.cmdEdit = new DelegateCommand(this.OnEditRecipeCommand);
            this.cmdCopy = new DelegateCommand(this.OnCopyRecipeCommand);
            this.cmdDelete = new DelegateCommand(this.OnDeleteRecipeCommand);

            UpdateRecipeList();
        }

        /// <summary>
        /// Assign events
        /// </summary>
        private void AssignEvents()
        {
            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<RecipeDatabaseAddedEvent>().Subscribe(OnRecipeDatabaseAdded, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<RecipeDatabaseUpdatedEvent>().Subscribe(OnRecipeDatabaseUpdated, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<RecipeDatabaseDeletedEvent>().Subscribe(OnRecipeDatabaseDeleted, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<RecipeLoadedEvent>().Subscribe(OnRecipeLoaded, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<RecipePageUpdateEvent>().Subscribe(RecipePageUpdated, ThreadOption.UIThread); 

            this.eventAggregator.GetEvent<SecsGemEnableCommStatusEvent>().Subscribe(OnSecsGemCommStatusChanged, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SecsGemRecipeDeletedEvent>().Subscribe(OnSecsGemRecipeDeleted, ThreadOption.UIThread);
            /// RMS
            this.eventAggregator.GetEvent<SecsGemAddUserRecipeEvent>().Subscribe(this.OnAddUserRecipeToSecsgemRecipeList, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<RecipeExportedGPZipFileEvent>().Subscribe(OnExportedGPZipFile, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineControlMessageReceivedEvent>().Subscribe(this.OnMachineControlMessageReceived, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<EndLotCompletedEvent>().Subscribe(OnEndLotCompleted, ThreadOption.UIThread);
        }

        /// <summary>
        /// Add Recipe To Secsgem Recipe List
        /// </summary>
        /// <param name="recipe"></param>
        private bool AddRecipeToSecsgemRecipeList(string recipename, RecipeStatus status)
        {
            this.eventAggregator.GetEvent<SecsGemRecipeRequestEvent>().Publish(new Tuple<string, RecipeStatus>(recipename, status));
            return true;
        }

        /// <summary>
        /// Update Secsgem Recipe Zip File
        /// </summary>
        private bool UpdateSecsgemRecipeZipFile()
        {
            if (IsSecsgemDisable)
            {
                return false;
            }

            if (!Directory.Exists(FolderConstData.PPDIR_FOLDER))
            {
                Directory.CreateDirectory(FolderConstData.PPDIR_FOLDER);
            }
            ProgressBarView progressBar = new ProgressBarView("Create individual recipe zip file. Adding all recipes to secsgem recipe lists.\nPlease Wait.....");
            progressBar.Show();
            Mouse.OverrideCursor = Cursors.Wait;

            foreach (RecipeData recipe in RecipeList)
            {
                bool bRecipeZipOk = true;
                if (!_rmsHandler.WithVisionOption())
                {
                    bRecipeZipOk = GenerateRecipeZip(recipe.RecipeName);
                }

                if (!bRecipeZipOk
                    || !AddRecipeToSecsgemRecipeList(recipe.RecipeName, RecipeStatus.Add))
                {
                    string msg = String.Format("Fail to add recipe [{0}] to secsgem recipe list!", recipe.RecipeName);
                    MessageBoxView messagebox = new MessageBoxView(msg);
                    messagebox.ShowDialog();
                    Mouse.OverrideCursor = Cursors.Arrow;
                    progressBar.Close();
                    return false;
                }
            }
            Mouse.OverrideCursor = Cursors.Arrow;
            progressBar.Close();
            return true;
        }

        /// <summary>
        /// Update recipe data for secsgem feature
        /// </summary>
        /// <param name="status"></param>
        private void SecsgemRecipeDataUpdate(string recipeName, RecipeStatus status)
        {
            if (!IsVisibleSyncBtn
                || IsSecsgemDisable)
            {
                return;
            }

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

            switch (status)
            {
                case RecipeStatus.Add:
                case RecipeStatus.Copy:
                    {
                        bool bRecipeZipOk = true;
                        if (!_rmsHandler.WithVisionOption())
                        {
                            // no vision, can direct re-create the zip file
                            bRecipeZipOk = GenerateRecipeZip(recipeName);
                        }

                        if (!bRecipeZipOk
                            || !AddRecipeToSecsgemRecipeList(recipeName, RecipeStatus.Add))
                        {
                            string msg = String.Format("Fail to add recipe [{0}] to secsgem recipe list!", recipeName);
                            MessageBoxView messagebox = new MessageBoxView(msg);
                            messagebox.ShowDialog();
                        }
                        break;
                    }
                case RecipeStatus.Import:
                    {
                        break;// no need to do anything
                    }

                case RecipeStatus.Delete:
                    {
                        string zipfilename = recipeName + ".zip";
                        string pathstringzip = System.IO.Path.Combine(FolderConstData.PPDIR_FOLDER, zipfilename);
                        if (File.Exists(pathstringzip))
                        {
                            File.Delete(pathstringzip);
                            this.eventAggregator.GetEvent<SecsGemRecipeRequestEvent>().Publish(new Tuple<string, RecipeStatus>(recipeName, RecipeStatus.Delete));
                        }
                        break;
                    }
                case RecipeStatus.Edit:
                    {
                        bool bRecipeZipOk = true;
                        if (!_rmsHandler.WithVisionOption())
                        {
                            // no vision, can direct re-create the zip file
                            bRecipeZipOk = GenerateRecipeZip(recipeName);
                        }

                        if (!bRecipeZipOk
                            || !AddRecipeToSecsgemRecipeList(recipeName, RecipeStatus.Edit))
                        {
                            string msg = String.Format("Fail to add recipe [{0}] to secsgem recipe list for recipe edit!", recipeName);
                            MessageBoxView messagebox = new MessageBoxView(msg);
                            messagebox.ShowDialog();
                        }
                        break;
                    }
            }
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
        }

        /// <summary>
        /// Check if lot opened for loaded recipe
        /// </summary>
        /// <returns></returns>
        private bool IsLotOpened()
        {
            return RunTimeData.IsLotOpened();
        }

        /// <summary>
        /// Update loaded recipe indicator image
        /// </summary>
        /// <param name="recipename"></param>
        private void UpdateLoadedRecipeDisplay(string recipename)
        {
            //Reset Current LoadedRecipe

            //Sorting by LoadedRecipeName and follow the rest by ascending order
            this.RecipeList = new ObservableCollection<RecipeData>(RecipeList.OrderBy((x => ((RecipeData)x).RecipeName == recipename ? 0 : 1))
                                                                             .ThenBy(x => ((RecipeData)x).RecipeName));

            foreach (var recipedata in RecipeList)
            {
                if (recipedata.SelectionStatus == SelectionStatus.Loaded)
                    recipedata.SelectionStatus = SelectionStatus.UnSelected;
            }

            var selectedRecipeData = RecipeList.FirstOrDefault(x => x.RecipeName == recipename);
            selectedRecipeData.SelectionStatus = SelectionStatus.Loaded;
        }

        /// <summary>
        /// Update selected recipe indicator image
        /// </summary>
        /// <param name="recipeName"></param>
        private void UpdateSelectedRecipeIndicator(string recipeName)
        {
            var currSelectRecipe = RecipeList.FirstOrDefault(x => x.SelectionStatus == SelectionStatus.UserSelected);
            if (currSelectRecipe != null)
                currSelectRecipe.SelectionStatus = SelectionStatus.UnSelected;

            var recipe = RecipeList.FirstOrDefault(x => x.RecipeName == recipeName);
            recipe.SelectionStatus = recipe.SelectionStatus == SelectionStatus.Loaded ? SelectionStatus.Loaded : SelectionStatus.UserSelected;
        }

        /// <summary>
        /// update current recipe data base via Recipe Page
        /// </summary>
        public void RecipePageUpdated(Tuple<string, RecipeStatus> recipedata)
        {
            //UpdateRecipe();
            SecsgemRecipeDataUpdate(recipedata.Item1, recipedata.Item2);
        }

        /// <summary>
        /// OnMachineControlMessageReceived
        /// </summOnMachineControlMessageReceivedary>
        /// <param name="lp"></param>
        private void OnMachineControlMessageReceived(int wp)
        {
            if (wp == (int)MessageConstantData.CONTROL_MSG_ENUM.CTRL_ALL_RUNS_RDY)
            {
                // init run.Id
                run.Init();
            }
        }

        /// <summary>
        /// End Lot Completed event
        /// </summary>
        /// <param name="str"></param>
        private void OnEndLotCompleted(bool bSoftLotEnd)
        {
            IsSoftLotEnd = bSoftLotEnd;
        }

        /// <summary>
        /// UpdateRecipeList
        /// </summary>
        private void UpdateRecipeList()
        {
            RecipeList = new ObservableCollection<RecipeData>();
            var recipes = recipeHandler.GetAllRecipe().OrderBy(x => ((RecipeData)x).RecipeName);
            foreach (var recipe in recipes)
            {
                RecipeList.Add((RecipeData)recipe);
            }
        }

        #endregion Private Methods
    }
}
