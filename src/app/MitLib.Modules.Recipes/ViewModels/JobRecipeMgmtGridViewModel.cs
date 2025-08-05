// --------------------------------------------------------------------------------------------------------------------
// <copyright file="JobRecipesMgmtGridViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The Job Recipe Management Grid view model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Recipes.ViewModels
{
    using Infrastructure;
    using Infrastructure.Models;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.RecipeDatas;
    using MitLib.Infrastructure.RecipeHandlers;
    using MitLib.Infrastructure.Views;
    using MitLib.Utility.IniFiles;
    using MitLib.Infrastructure.Interfaces;
    using System;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Linq;

    [Export]
    public class JobRecipeMgmtGridViewModel : ViewModelBase
    {
        #region Fields
        private bool IsSoftLotEnd = false;
        /// <summary>
        /// Load config ini
        /// </summary>
        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);

        /// <summary>
        /// Recipe handler
        /// </summary>
        private readonly IRecipeHandler recipeHandler;

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private readonly IEventAggregator eventAggregator;

        /// <summary>
        /// SecsGem Connected boolean
        /// </summary>
        private bool IsSecsgemConnected = false;

        /// <summary>
        /// SecsGem Recipe select optional boolean
        /// </summary>
        private bool IsRecipeSelectOptional = false;

        private readonly IRegionManager regionManager;

        /// <summary>
        /// the service
        /// </summary>
        private readonly ILanguageSevice languageservice;

        #endregion Fields

        #region Constructors and Destructors

        [ImportingConstructor]
        public JobRecipeMgmtGridViewModel(IEventAggregator _eventAggregator,
            IRecipeHandler _recipeHandler, IRegionManager _regionManager, ILanguageSevice _languageservice)
        {
            //this.service = _service; //Jannex
            this.eventAggregator = _eventAggregator;
            recipeHandler = _recipeHandler;
            //UpdateRecipe(); Jannex
            regionManager = _regionManager;
            this.languageservice = _languageservice;

            this.eventAggregator.GetEvent<InitializationDoneEvent>().Subscribe(OnInitializationDone, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<RecipeLoadedEvent>().Subscribe(OnLoadedRecipe, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<JobLotChangeRecipeEvent>().Subscribe(LoadSelectedRecipe, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<RecipeDatabaseAddedEvent>().Subscribe(OnRecipeDatabaseAdded, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<RecipeDatabaseUpdatedEvent>().Subscribe(OnRecipeDatabaseUpdatedRecipe, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<RecipeDatabaseDeletedEvent>().Subscribe(OnRecipeDatabaseDeleted, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SecsgemConnectStatusEvent>().Subscribe(OnSecsGemConnectStatusChanged, ThreadOption.UIThread);
            /// RMS
            this.eventAggregator.GetEvent<RecipeImportedGPZipFileEvent>().Subscribe(OnImportedGPZipFile, ThreadOption.UIThread);
            //
            this.eventAggregator.GetEvent<EndLotCompletedEvent>().Subscribe(OnEndLotCompleted, ThreadOption.UIThread);

            IsRecipeSelectOptional = configIni.GetBool("SECSGEM", "RecipeSelectOptinal", "TRUE", true);
            InitializeUI();

            UpdateLanguageMenu();
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Recipe table list
        /// </summary>
        public ObservableCollection<RecipeData> RecipeList
        {
            get { return this.GetValue(() => this.RecipeList); }
            set { this.SetValue(() => this.RecipeList, value); }
        }

        /// <summary>
        /// Recipe table selected item name
        /// </summary>
        public string SelectedRecipeName
        {
            get { return this.GetValue(() => SelectedRecipeName); }
            set
            {
                if (String.IsNullOrEmpty(value))  // to filter collection refresh OnRecipeDatabaseUpdatedRecipe() during initial switch from JobRecipePage to RecipeManagementPage
                    return;

                if (this.SetValue(() => SelectedRecipeName, value))
                {
                    //LoadSelectedRecipe(value);
                }
            }
        }

        #endregion Public Properties

        #region Private Methods

        //Events
        /// <summary>
        /// Initialization done event
        /// </summary>
        /// <param name="input"></param>
        private void OnInitializationDone(bool input)
        {
            regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("JobsView", UriKind.Relative));
        }

        /// <summary>
        /// Recipe database added event
        /// </summary>
        /// <param name="addedRecipeObj"></param>
        private void OnRecipeDatabaseAdded(object addedRecipeObj)
        {
            var addedRecipe = addedRecipeObj as RecipeData;
            RecipeList.Add(addedRecipe);
        }

        /// <summary>
        /// Recipe database updated event
        /// </summary>
        /// <param name="updatedRecipeObj"></param>
        private void OnRecipeDatabaseUpdatedRecipe(object updatedRecipeObj)
        {
            var updatedrecipe = updatedRecipeObj as RecipeData;
            var index = RecipeList.IndexOf(RecipeList.First(x => x.RecipeName == updatedrecipe.RecipeName));

            RecipeList[index] = updatedrecipe;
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
        /// Recipe loaded event
        /// </summary>
        /// <param name="rcp"></param>
        private void OnLoadedRecipe(Tuple<string, string> rcp)
        {
            //m_currentLoadedRecipe.RecipeName = rcp.Item1; //Jannex
            UpdateLoadedRecipeDisplay(rcp.Item1);
        }

        /// <summary>
        /// SecsGem connect status changed event
        /// </summary>
        /// <param name="isconnect"></param>
        private void OnSecsGemConnectStatusChanged(bool isconnect)
        {
            IsSecsgemConnected = isconnect;
        }

        /// <summary>
        /// OnImportedGPZipFile
        /// </summary>
        /// <param name="lp"></param>
        public void OnImportedGPZipFile(int lp)
        {
            if (lp > 0)
            {
                //m_currentLoadedRecipe = null;
            }
        }

        //Others
        private void InitializeUI()
        {
            RecipeList = new ObservableCollection<RecipeData>();
            var recipes = recipeHandler.GetAllRecipe().OrderBy(x => ((RecipeData)x).RecipeName);
            foreach (var recipe in recipes)
            {
                RecipeList.Add((RecipeData)recipe);
            }
        }

        /// <summary>
        /// Update loaded recipe indicator image
        /// </summary>
        /// <param name="recipename"></param>
        private void UpdateLoadedRecipeDisplay(string recipename)
        {
            //Sorting by LoadedRecipeName and follow the rest by ascending order
            this.RecipeList = new ObservableCollection<RecipeData>(RecipeList.OrderBy((x => ((RecipeData)x).RecipeName == recipename ? 0 : 1))
                                                                             .ThenBy(x => ((RecipeData)x).RecipeName));

            foreach (var recipedata in RecipeList)
            {
                if (recipedata.SelectionStatus == SelectionStatus.Loaded)
                    recipedata.SelectionStatus = SelectionStatus.UnSelected;
            }

            var selectedRecipeData = RecipeList.FirstOrDefault(x => x.RecipeName == recipename);

            if (selectedRecipeData != null)
                selectedRecipeData.SelectionStatus = SelectionStatus.Loaded;
            else
            {
                eventAggregator.GetEvent<RecipeLoadFailEvent>().Publish("");

                string msg = "Recipe Not found! Can not load new recipe.";
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }
        }

        /// <summary>
        /// Load table selected recipe
        /// </summary>
        /// <param name="recipeName"></param>
        private void LoadSelectedRecipe(string recipeName)
        {
            if (recipeHandler.GetRecipeDataProperty<string>("RecipeName") == recipeName)
                return;

            string msg;
            if (IsSecsgemConnected && IsRecipeSelectOptional)
            {
                msg = "Can not load new recipe. Secs gem is Enable and will load from host!";
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }
            if (IsSoftLotEnd)
            {
                msg = "Can not load new recipe because It is Soft Lot End!";
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }
            if (RunTimeData.IsLotOpened())
            {
                msg = "Can not load new recipe. Lot had already opened!";
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            msg = "Do you want to load different recipe [" + recipeName + "]?";
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(msg);
            confirmMessageBox.ShowDialog();
            if (confirmMessageBox.DialogResult == false)
                return;

            recipeHandler.LoadRecipe(recipeName);
            eventAggregator.GetEvent<RecipeLoadRequestEvent>().Publish(recipeHandler.GetRecipeData());
            UpdateLoadedRecipeDisplay(recipeName);
        }

        /// <summary>
        /// OnMouseDoubleClick
        /// </summary>
        public void OnMouseDoubleClick()
        {
            //LoadSelectedRecipe(SelectedRecipeName);
        }

        /// <summary>
        /// End Lot Completed event
        /// </summary>
        /// <param name="str"></param>
        private void OnEndLotCompleted(bool bSoftLotEnd)
        {
            IsSoftLotEnd = bSoftLotEnd;
        }
        #endregion Private Methods

        #region public LanguageProperties and  Methods

        /// <summary>
        /// LGRecipes
        /// </summary>
        public string LGRecipes
        {
            get { return GetValue(() => LGRecipes); }
            set { SetValue(() => LGRecipes, value); }
        }

        /// <summary>
        /// UpdateLanguageMenu
        /// </summary>
        public void UpdateLanguageMenu()
        {
            LGRecipes = languageservice.GetMainViewLanguageName("Recipes");
        }
        #endregion
    }
}
