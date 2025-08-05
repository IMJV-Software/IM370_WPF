namespace MitLib.Modules.RecipePage
{
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Modularity;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Initialization;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.PackageDatas;
    using MitLib.Infrastructure.PackageHandlers;
    using MitLib.Infrastructure.RecipeDatas;
    using MitLib.Infrastructure.RecipeHandlers;
    using MitLib.Infrastructure.Views;
    using MitLib.Modules.RecipePage.Views;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using MitLib.Infrastructure.Models;
    using MitLib.Infrastructure.Logging;
    using nsPnPStnConfig;
    using MitLib.Infrastructure.PnPStnConfig;
    using MITUserAccounts;

    [CustomModuleExport(typeof(RecipePageModule), ModuleNameEnum.InfraModuleNames)]
    public class RecipePageModule : IModule
    {
        private readonly IPackageHandler packageHandler;
        private readonly IRecipeHandler recipeHandler;
        private IEventAggregator eventAggregator { get; set; }

        private GUILogData guilog = new GUILogData("Saving Recipe Parameters", "Recipe Name");
        private RecipeData recipeB4Update = new RecipeData();
        private RecipeData newrecipe = new RecipeData();
        private RecipeWizardStep recipewizard;
        private User m_user = new User();

        private bool backwizard;
        private bool bRecipeEdit;

        private enum RecipeWizardStep
        {
            RECIPE_WIZARD1,
            RECIPE_WIZARD2,
            RECIPE_WIZARD3,
        };

        [ImportingConstructor]
        public RecipePageModule(IEventAggregator _eventAggregator, IRecipeHandler _recipeHandler, IPackageHandler _packageHandler)
        {
            this.eventAggregator    = _eventAggregator;
            this.packageHandler     = _packageHandler;
            this.recipeHandler      = _recipeHandler;
            
            this.eventAggregator.GetEvent<RecipeAddEvent>().Subscribe(this.OnRecipeAdd, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<RecipeEditEvent>().Subscribe(this.OnRecipeEdit, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<RecipeCopyEvent>().Subscribe(this.OnRecipeCopy, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<RecipeDeleteEvent>().Subscribe(this.OnDeleteRecipe, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);

            recipewizard = RecipeWizardStep.RECIPE_WIZARD1;
            backwizard = false;
            bRecipeEdit = false;
        }

        public void Initialize()
        {
        }

        private void OnRecipeAdd(string recipe)
        {
            RecipeWizard("");
        }

        private void RecipeWizard(string recipe)
        {
            if (!bRecipeEdit)
            {
                newrecipe = null;
            }
            if (newrecipe == null)
            {
                newrecipe = GetDefaultRecipeData();
            }
            recipewizard = RecipeWizardStep.RECIPE_WIZARD1;

        START:
            switch (recipewizard)
            {
                case RecipeWizardStep.RECIPE_WIZARD1:
                    {
                        if (!AddRecipeView1())
                        {
                            return;
                        }
                        recipewizard = RecipeWizardStep.RECIPE_WIZARD2;
                        goto START;
                    }
                case RecipeWizardStep.RECIPE_WIZARD2:
                    {
                        if (!AddRecipeView2())
                        {
                            if (backwizard)
                            {
                                backwizard = false;
                                recipewizard = RecipeWizardStep.RECIPE_WIZARD1;
                                goto START;
                            }
                            return;
                        }
                        recipewizard = RecipeWizardStep.RECIPE_WIZARD3;
                        goto START;
                    }
                case RecipeWizardStep.RECIPE_WIZARD3:
                    {
                        if (!AddRecipeView3())
                        {
                            if (backwizard)
                            {
                                backwizard = false;
                                recipewizard = RecipeWizardStep.RECIPE_WIZARD2;
                                goto START;
                            }
                            return;
                        }
                        break;
                    }
            };

            newrecipe.ID = 0;// if no id in database, force to put 0.
            if (!bRecipeEdit)
            {
                newrecipe.RecipeName        = newrecipe.RecipeName + (newrecipe.InspectionType == "Top" ? "T" : "B");
                newrecipe.RecipeVersion     = "0.0.0";
                newrecipe.RecipeEditor      = m_user.m_strUserName;

                recipeHandler.AddRecipe(newrecipe);
            }
            else
            {
                newrecipe.RecipeVersion     = AutoRecipeVersionCalculation(recipeB4Update.RecipeVersion);
                newrecipe.RecipeEditor      = m_user.m_strUserName;

                if (recipeB4Update.RecipeName.EndsWith("T") || recipeB4Update.RecipeName.EndsWith("B"))
                {
                    if (newrecipe.InspectionType == recipeB4Update.InspectionType)
                        recipeHandler.UpdateRecipe(newrecipe);
                    else
                    {
                        string strName = recipeB4Update.RecipeName.Substring(0, recipeB4Update.RecipeName.Length - 1);
                        newrecipe.RecipeName = strName + (newrecipe.InspectionType == "Top" ? "T" : "B");

                        recipeHandler.AddRecipe(newrecipe);
                        //delete the original
                        OnDeleteRecipe(recipeB4Update.RecipeName);
                    }
                }
                else
                {
                    newrecipe.RecipeName = newrecipe.RecipeName + (newrecipe.InspectionType == "Top" ? "T" : "B");

                    recipeHandler.AddRecipe(newrecipe);
                    //delete the original
                    OnDeleteRecipe(recipeB4Update.RecipeName);
                }

                // log changes
                /*guilog.LogDifferences(recipeB4Update, newrecipe);
                this.Log().InfoFormat("Successful to save precipe data [{0}]!", recipeB4Update.RecipeName);*/
            }

            this.eventAggregator.GetEvent<RecipePageUpdateEvent>().Publish(new Tuple<string, RecipeStatus>(newrecipe.RecipeName, bRecipeEdit ? RecipeStatus.Edit : RecipeStatus.Add));
        }

        private string AutoRecipeVersionCalculation(string dVersion)
        {
            bool bsecondstage   = false;
            bool bfirststage    = false;

            string[] splitversion       = dVersion.Split('.');
            int l1stversion             = Convert.ToInt32(splitversion[0]);
            int lsecondversion          = Convert.ToInt32(splitversion[1]);
            int lthirdversion           = Convert.ToInt32(splitversion[2]);

            if (lthirdversion >= 1000)
            {
                lthirdversion = 0;
                bsecondstage = true;
            }
            else
                lthirdversion++;

            if (bsecondstage)
            {
                if (lsecondversion >= 1000)
                {
                    lsecondversion = 0;
                    bfirststage = true;
                }
                else
                    lsecondversion++;
            }

            if (bfirststage)
            {
                if (l1stversion >= 1000)
                {
                    lthirdversion = 0;
                    lsecondversion = 0;
                    l1stversion = 0;

                    string msg = String.Format("Recipe Version Full!\nRecipe Version will be reset to 0.0.0.");
                    MessageBoxView messagebox = new MessageBoxView(msg);
                    messagebox.ShowDialog();
                }
                else
                    l1stversion++;
            }

            dVersion = Convert.ToString(l1stversion) + "." + Convert.ToString(lsecondversion) + "." + Convert.ToString(lthirdversion);

            return Convert.ToString(dVersion);
        }

        private RecipeData GetDefaultRecipeData()
        {
            RecipeData defaultrecipe = new RecipeData();

            defaultrecipe.SelectionStatus = SelectionStatus.UnSelected;

            defaultrecipe.ID = 0;
            defaultrecipe.RecipeName = "";
            defaultrecipe.PackageName = "";
            defaultrecipe.OperationMode = "Production";
            defaultrecipe.WaferLoading = "Auto";
            defaultrecipe.ReportHandler = "By Handler";
            defaultrecipe.RecipeVersion = "0.0.0";
            defaultrecipe.RecipeEditor = m_user.m_strUserName;
            defaultrecipe.InspectionType = "Top";

            return defaultrecipe;
        }

        private bool AddRecipeView1()
        {
            RecipePageView1 recipepage1 = new RecipePageView1();
            recipepage1.RecipeName = newrecipe.RecipeName;
            recipepage1.LabelName = "Package Name:";
            recipepage1.ComboBoxItems = GetPackageList();
            recipepage1.ComboBoxIndex = 0;
            recipepage1.IsRecipeNameEnable = !bRecipeEdit;

            if (recipepage1.ComboBoxItems.Count <= 0)
            {
                return false;
            }

            int nIndex = 0;
            if ((newrecipe.PackageName == null) || (newrecipe.PackageName == String.Empty))
            {
                nIndex = 0;
            }
            else
            {
                nIndex = recipepage1.ComboBoxItems.IndexOf(newrecipe.PackageName);
                if (nIndex == -1)
                {
                    // default to index 0 selection
                    nIndex = 0;
                }
            }

            recipepage1.ComboBoxSelectedItem = recipepage1.ComboBoxItems[nIndex];
            recipepage1.ComboBoxIndex = nIndex;

            if (recipepage1.ShowDialog() == false)
            {
                return false;
            }

            if (!bRecipeEdit)
            {
                string msg;
                string RecipeName = recipepage1.RecipeName;
                string PackageName = recipepage1.ComboBoxSelectedItem;
                if (RecipeName == String.Empty)
                {
                    // show error
                    msg = String.Format("Empty Recipe Name. Please kindly key in new recipe!");
                    MessageBoxView messagebox = new MessageBoxView(msg);
                    messagebox.ShowDialog();
                    return false;
                }
                if (PackageName == String.Empty)
                {
                    // show error
                    msg = String.Format("Empty Package Name. Please kindly select package name!");
                    MessageBoxView messagebox = new MessageBoxView(msg);
                    messagebox.ShowDialog();
                    return false;
                }

                string recipecolumnname = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(RecipeData).GetProperty("RecipeName"), typeof(ColumnAttribute))).Name;
                var recipe = recipeHandler.GetRecipe(recipecolumnname, RecipeName);

                if (recipe != null)
                {
                    msg = String.Format("{0} has already existed. Please kindly key in new recipe!", RecipeName);
                    MessageBoxView messagebox = new MessageBoxView(msg);
                    messagebox.ShowDialog();
                    return false;
                }
            }
            newrecipe.RecipeName = recipepage1.RecipeName;
            newrecipe.PackageName = recipepage1.ComboBoxSelectedItem;

            return true;
        }

        private List<string> GetPackageList()
        {
            List<string> pkglist = new List<string>();

            var packages = packageHandler.GetAllPackage();
            foreach (PackageData package in packages)
                pkglist.Add(package.Name);

            return pkglist;
        }

        private bool AddRecipeView2()
        {
            backwizard = false;

            List<string> operationList = new List<string> { "Production", "Dry Run" };
            List<string> inspectionList = new List<string> { "Top", "Bottom" };
            RecipePageView2 recipepage2 = new RecipePageView2();

            //Operation Mode
            recipepage2.OperationModeList = operationList;
            recipepage2.InspectionTypeList = inspectionList;
            recipepage2.OperationModeIndex = 0;
            recipepage2.InspectionTypeIndex = 0;

            if (recipepage2.OperationModeList.Count <= 0)
            {
                return false;
            }

            int nIndex = 0;
            if ((newrecipe.OperationMode == null) || (newrecipe.OperationMode == String.Empty))
            {
                nIndex = 0;
            }
            else
            {
                nIndex = operationList.IndexOf(newrecipe.OperationMode);
                if (nIndex == -1)
                {
                    // default to index 0 selection
                    nIndex = 0;
                }
            }

            recipepage2.OperationMode = operationList[nIndex];
            recipepage2.OperationModeIndex = nIndex;

            if (recipepage2.InspectionTypeList.Count <= 0)
            {
                return false;
            }

            nIndex = 0;
            if ((newrecipe.InspectionType == null) || (newrecipe.InspectionType == String.Empty))
            {
                nIndex = 0;
            }
            else
            {
                nIndex = inspectionList.IndexOf(newrecipe.InspectionType);
                if (nIndex == -1)
                {
                    // default to index 0 selection
                    nIndex = 0;
                }
            }

            recipepage2.InspectionType = inspectionList[nIndex];
            recipepage2.InspectionTypeIndex = nIndex;

            if (recipepage2.ShowDialog() == false)
            {
                backwizard = true;
                newrecipe.OperationMode = recipepage2.OperationMode;
                newrecipe.InspectionType = recipepage2.InspectionType;

                return false;
            }

            string msg;
            if (recipepage2.OperationMode == String.Empty)
            {
                // show error
                msg = String.Format("Empty Operation Mode Data. Please kindly select operation mode!");
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return false;
            }

            newrecipe.OperationMode = recipepage2.OperationMode;

            if (recipepage2.InspectionType == String.Empty)
            {
                // show error
                msg = String.Format("Empty Inspection Type Data. Please kindly select Inspection Type!");
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return false;
            }

            newrecipe.InspectionType = recipepage2.InspectionType;

            return true;
        }

        private bool AddRecipeView3()
        {
            int nIndex = 0;
            bool result = true;
            backwizard = false;
            List<string> InputMaterialHandlingList = new List<string> { "SMEMA ", "Loader-Unloader", "Manual" };
            List<string> ReportHandlingList = new List<string> { "By Handler", "By Vision" };

            RecipePageView3 recipepage3 = new RecipePageView3();

            // Wafer Loading
            recipepage3.InputMaterialHandlingList = InputMaterialHandlingList;
            recipepage3.InputMaterialHandlingListIndex = 0;
            if (recipepage3.InputMaterialHandlingList.Count <= 0)
            {
                return false;
            }

            if ((newrecipe.WaferLoading == null) || (newrecipe.WaferLoading == String.Empty))
            {
                nIndex = 0;
            }
            else
            {
                nIndex = recipepage3.InputMaterialHandlingList.IndexOf(newrecipe.WaferLoading);
                if (nIndex == -1)
                {
                    // default to index 0 selection
                    nIndex = 0;
                }
            }

            recipepage3.InputMaterialHandling = recipepage3.InputMaterialHandlingList[nIndex];
            recipepage3.InputMaterialHandlingListIndex = nIndex;

            // Report Handler
            recipepage3.ReportHandlingList = ReportHandlingList;
            recipepage3.ReportHandlingListIndex = 0;
            if (recipepage3.ReportHandlingList.Count <= 0)
            {
                return false;
            }

            if ((newrecipe.ReportHandler == null) || (newrecipe.ReportHandler == String.Empty))
            {
                nIndex = 0;
            }
            else
            {
                nIndex = recipepage3.ReportHandlingList.IndexOf(newrecipe.ReportHandler);
                if (nIndex == -1)
                {
                    // default to index 0 selection
                    nIndex = 0;
                }
            }

            recipepage3.ReportHandling = recipepage3.ReportHandlingList[nIndex];
            recipepage3.ReportHandlingListIndex = nIndex;

            if (recipepage3.ShowDialog() == false)
            {
                if (!recipepage3.IsCancel)
                {
                    backwizard = true;
                    newrecipe.WaferLoading = recipepage3.InputMaterialHandling;
                    newrecipe.ReportHandler = recipepage3.ReportHandling;
                }

                result = false;
            }

            string msg;
            if (recipepage3.InputMaterialHandling == String.Empty)
            {
                // show error
                msg = string.Format("Empty Data. Please kindly select Input material handling!");
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return false;
            }

            if (recipepage3.ReportHandling == String.Empty)
            {
                // show error
                msg = string.Format("Empty Data. Please kindly select Report handling!");
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return false;
            }

            newrecipe.WaferLoading = recipepage3.InputMaterialHandling;
            newrecipe.ReportHandler = recipepage3.ReportHandling;

            return result;
        }

        private void OnRecipeEdit(RecipeData recipe)
        {
            if (recipe == null)
                return;

            string msg;
            if (((RecipeData)recipeHandler.GetRecipeData()).RecipeName == recipe.RecipeName)
            {
                msg = String.Format("Can not edit loaded recipe [{0}]! Please select the other recipe data to edit!", recipe.RecipeName);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            recipeB4Update = recipe.DeepCopy();
            newrecipe = recipe.DeepCopy();
            bRecipeEdit = true;
            RecipeWizard(newrecipe.RecipeName);
            bRecipeEdit = false;
        }

        private void OnRecipeCopy(bool input)
        {
            string msg = "";
            string recipecolumnname = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(RecipeData).GetProperty("RecipeName"), typeof(ColumnAttribute))).Name;

            RecipePageView1 recipepage1 = new RecipePageView1();
            recipepage1.LabelName = "Copy Recipe Name:";
            recipepage1.OKButtonName = "OK";
            recipepage1.ComboBoxItems = (List<string>)(recipeHandler.GetRecipesData<string>(recipecolumnname));
            if (recipepage1.ComboBoxItems.Count <= 0)
            {
                return;
            }

            recipepage1.ComboBoxSelectedItem = recipepage1.ComboBoxItems[0];
            recipepage1.IsRecipeNameEnable = true;
            if (recipepage1.ShowDialog() == false)
            {
                return;
            }

            string SourceRecipeName = recipepage1.ComboBoxSelectedItem;
            string TargetRecipeName = recipepage1.RecipeName;

            if (TargetRecipeName == String.Empty)
            {
                // show error
                msg = String.Format("Empty copy recipe name. Please kindly key in new recipe name to copy!");
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            var rcp = (RecipeData)recipeHandler.GetRecipe(recipecolumnname, TargetRecipeName);
            if (rcp != null)
            {
                msg = String.Format("{0} has already existed. Please kindly key in new recipe!", TargetRecipeName);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            //update recipe
            var newrecipe = ((RecipeData)recipeHandler.GetRecipe(recipecolumnname, SourceRecipeName)).DeepCopy();

            newrecipe.RecipeName = TargetRecipeName + (newrecipe.InspectionType == "Top" ? "T" : "B");
            if (!recipeHandler.AddRecipe(newrecipe))
            {
                msg = String.Format(" Fail to copy new recipe {0}!", newrecipe.RecipeName);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            newrecipe.RecipeVersion = "0.0.0";
            newrecipe.RecipeEditor = m_user.m_strUserName;

            this.eventAggregator.GetEvent<RecipePageUpdateEvent>().Publish(new Tuple<string, RecipeStatus>(newrecipe.RecipeName, RecipeStatus.Copy));
        }

        private void OnDeleteRecipe(string recipename)
        {
            string msg;
            if (((RecipeData)recipeHandler.GetRecipeData()).RecipeName == recipename)
            {
                msg = String.Format("Can not delete loaded recipe [{0}]! Please select the other recipe data to delete!", recipename);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            if (recipeHandler.RemoveRecipe(recipename))
            {
                eventAggregator.GetEvent<RecipeDatabaseDeletedEvent>().Publish(recipename);
            }

            eventAggregator.GetEvent<RecipePageUpdateEvent>().Publish(new Tuple<string, RecipeStatus>(recipename, RecipeStatus.Delete));
        }

        private void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;
            m_user.m_strUserName = user.m_strUserName;
        }
    }
}
