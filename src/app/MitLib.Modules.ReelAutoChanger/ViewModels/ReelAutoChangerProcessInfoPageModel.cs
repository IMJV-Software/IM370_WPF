// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ReelAutoChangerProcessInfoPageModel.cs" company="MIT">
//
// </copyright>
// <summary>
//   The ReelAutoChangerProcessInfoPageModel.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.ReelAutoChanger.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.PackageDatas;
    using MitLib.Infrastructure.RaCPackageDatas;
    using MitLib.Infrastructure.RaCPackageHandlers;
    using MitLib.Infrastructure.Views;
    using MitLib.Infrastructure.Services;
    using MitLib.Modules.ReelAutoChanger.Data;
    using MitLib.Utility.IniFiles;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Linq;
    using System.Windows.Input;
    using Infrastructure.Models;
    using MitLib.Infrastructure.Enums;
    using MitLib.InfrastructureModules.Data;
    using MitLib.InfrastructureModules.Events;

    [Export]
    [PartCreationPolicy(CreationPolicy.NonShared)]
    public class ReelAutoChangerProcessInfoPageModel : ViewModelBase, IHeaderInfoProvider<string>
    {
        #region Private Field

        /// <summary>
        /// write data to runtime inifile
        /// </summary>
        private readonly IRegionManager regionManager;

        /// <summary>
        /// RaCPackage Handler
        /// </summary>
        private readonly IRaCPackageHandler racpackageHandler;

        private IniFile configinifile = new IniFile(IniConstData.CONFIG_INI);
        private IniFile runtimeinifile = new IniFile(IniConstData.RUNTIME_INI);

        private IEventAggregator eventAggregator { get; set; }
        private string m_strPkgName;

        private RunModeEnum m_runMode;

        #endregion Private Field

        #region Constructors and Destructors

        /// <summary>
        /// the ReelAutoChangerProcessInfoPageModel
        /// </summary>
        /// <param name="_regionManager"></param>
        /// <param name="_eventAggregator"></param>
        /// <param name="_packageservice"></param>
        /// <param name="_cassetteservice"></param>
        [ImportingConstructor]
        public ReelAutoChangerProcessInfoPageModel(IRegionManager _regionManager, IEventAggregator _eventAggregator, IRaCPackageHandler _racpackageHandler)
        {
            this.racpackageHandler = _racpackageHandler;
            this.eventAggregator = _eventAggregator;
            this.regionManager = _regionManager;

            //eventAggregator.GetEvent<RecipeSelectedPackageDisplayEvent>().Subscribe(OnSelectPackageToEdit, ThreadOption.UIThread);
            eventAggregator.GetEvent<DataLogLoadedPackageDisplayEvent>().Subscribe(OnDataLogLoadedPackageDisplay, ThreadOption.UIThread);
            eventAggregator.GetEvent<RecipeLoadedEvent>().Subscribe(OnRecipeSelect, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            eventAggregator.GetEvent<SelectedPackageEditRequestEvent>().Subscribe(OnSelectedPackageEditRequest, ThreadOption.UIThread);

            this.cmdUndo = new DelegateCommand(this.OnUndo);
            this.cmdSave = new DelegateCommand(this.OnSave);
            this.cmdExit = new DelegateCommand(this.OnExit);
            this.cmdLoadPage = new DelegateCommand(this.OnLoadPage);
            this.cmdUnLoadPage = new DelegateCommand(this.OnUnloadPage);

            IsDataValid = true;

            InitializeCheckBox();

          
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        ///     Gets or sets the Group box header.
        /// </summary>
        public string GroupHeader
        {
            get { return this.GetValue(() => this.GroupHeader); }

            set
            {
                this.SetValue(() => this.GroupHeader, value);
            }
        }

        public string HeaderInfo
        {
            get
            {
                return "Reel Auto Changer Process Info";
            }
        }

        /// <summary>
        /// Gets or sets the Undo command.
        /// </summary>
        public ICommand cmdUndo { get; set; }

        /// <summary>
        /// Gets or sets the Save command.
        /// </summary>
        public ICommand cmdSave { get; set; }

        /// <summary>
        /// Gets or sets the Exit command.
        /// </summary>
        public ICommand cmdExit { get; set; }

        public ICommand cmdLoadPage { get; set; }
        public ICommand cmdUnLoadPage { get; set; }

        private void OnLoadPage()
        {
            UpdateReelAutoChangerProcessInfo(m_strPkgName);
        }

        private void OnUnloadPage()
        {
        }

        public int ErrorCounter
        {
            get { return GetValue(() => ErrorCounter); }
            set
            {
                SetValue(() => ErrorCounter, value);
                IsDataValid = ErrorCounter == 0;
            }
        }

        public bool IsDataValid
        {
            get { return GetValue(() => IsDataValid); }
            set { SetValue(() => IsDataValid, value); }
        }

        public bool IsRaC1Installed
        {
            get { return GetValue(() => IsRaC1Installed); }
            set { SetValue(() => IsRaC1Installed, value); }
        }

        public bool IsRaC2Installed
        {
            get { return GetValue(() => IsRaC2Installed); }
            set { SetValue(() => IsRaC2Installed, value); }
        }

        public bool IsRaC1Check
        {
            get { return GetValue(() => IsRaC1Check); }
            set { SetValue(() => IsRaC1Check, value); }
        }

        public bool IsRaCEnable
        {
            get { return GetValue(() => IsRaCEnable); }
            set { SetValue(() => IsRaCEnable, value); }
        }

        public bool IsRaCStickerEndEnable
        {
            get { return GetValue(() => IsRaCStickerEndEnable); }
            set { SetValue(() => IsRaCStickerEndEnable, value); }
        }

        public bool IsRaCBarcodeScannerEnable
        {
            get { return GetValue(() => IsRaCBarcodeScannerEnable); }
            set { SetValue(() => IsRaCBarcodeScannerEnable, value); }
        }

        public bool IsRaCSearchSlotEnable
        {
            get { return GetValue(() => IsRaCSearchSlotEnable); }
            set { SetValue(() => IsRaCSearchSlotEnable, value); }
        }

        public bool IsRaCSearchSlotEnableUI
        {
            get { return GetValue(() => IsRaCSearchSlotEnableUI); }
            set { SetValue(() => IsRaCSearchSlotEnableUI, value); }
        }

        /// <summary>
        /// Initialize Check Box
        /// </summary>
        private void InitializeCheckBox()
        {

        }

        #endregion Public Properties

        #region Private methods and function

        /// <summary>
        /// TNR Ini Section
        /// </summary>
        protected readonly Dictionary<RunClasses, String> m_dictTnRIniSection = new Dictionary<RunClasses, string>()
        {
            { RunClasses.RUN_CLASS_TAPE_AND_REEL_1, IniConstData.TNR1_SECTION_NAME },
            { RunClasses.RUN_CLASS_TAPE_AND_REEL_2, IniConstData.TNR2_SECTION_NAME }
        };

        /// <summary>
        /// RaC Ini Section
        /// </summary>
        protected readonly Dictionary<RunClasses, String> m_dictRaCIniSection = new Dictionary<RunClasses, string>()
        {
            { RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_1, IniConstData.RAC1_SECTION_NAME },
            { RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_2, IniConstData.RAC2_SECTION_NAME }
        };

        #region Callback Functions

        private void OnSelectedPackageEditRequest(object selectedPackageObj)
        {
            var selectedPackage = selectedPackageObj as PackageData;

            m_strPkgName = selectedPackage.Name;
            UpdateReelAutoChangerProcessInfo(m_strPkgName);
            GroupHeader = HeaderInfo + "[ " + m_strPkgName + "]";
        }

        private void OnDataLogLoadedPackageDisplay(object loadedPackageObj)
        {
            var loadedPackage = loadedPackageObj as PackageData;

            m_strPkgName = loadedPackage.Name;
            UpdateReelAutoChangerProcessInfo(m_strPkgName);
            GroupHeader = HeaderInfo + "[ " + m_strPkgName + "]";
        }

        /// <summary>
        /// Receive package select event
        /// </summary>
        /// <param name="recipe"></param>
        private void OnSelectPackageToEdit(PackageInfo pkg)
        {
            if (pkg != null)
            {
                m_strPkgName = pkg.PackageName;
                UpdateReelAutoChangerProcessInfo(m_strPkgName);
            }
            GroupHeader = HeaderInfo + "[ " + m_strPkgName + "]";
        }

        /// <summary>
        /// Data Log Page select event
        /// </summary>
        /// <param name="recipe"></param>
        private void OnSelectDataLogPage(PackageInfo pkg)
        {
            OnSelectPackageToEdit(pkg);
        }

        private void OnRecipeSelect(Tuple<string, string> recipe)
        {
            m_strPkgName = recipe.Item2;
        }

        private void OnRunModeStatus(RunModeEnum runmode)
        {
            m_runMode = runmode;
        }

        #endregion Callback Functions

        /// <summary>
        /// Update Reel Auto Changer Process Info
        /// </summary>
        /// <param name="packagename"></param>
        private void UpdateReelAutoChangerProcessInfo(string pkgName)
        {
            if (string.IsNullOrEmpty(pkgName))
            {
                return;
            }

            var package = (RaCPackageData)racpackageHandler.GetPackageWithPackageInfo("Package Name", pkgName);
            if (package == null)
            {
                ClearDataDisplay();
                return;
            }

            if (IsRaC1Check)
            {
                IsRaCEnable               = package.RaCPackageInfo.RaC1Enable;
                IsRaCStickerEndEnable     = package.RaCPackageInfo.RaC1StickerEnd;
                IsRaCBarcodeScannerEnable = package.RaCPackageInfo.RaC1BarcodeScanner;
                IsRaCSearchSlotEnable     = package.RaCPackageInfo.RaC1SearchSlot || package.RaCPackageInfo.RaC1HubType.ToUpper().Equals("FLAT");
                IsRaCSearchSlotEnableUI   = !package.RaCPackageInfo.RaC1HubType.ToUpper().Equals("FLAT");
            }
            else 
            {
                IsRaCEnable               = package.RaCPackageInfo.RaC2Enable;
                IsRaCStickerEndEnable     = package.RaCPackageInfo.RaC2StickerEnd;
                IsRaCBarcodeScannerEnable = package.RaCPackageInfo.RaC2BarcodeScanner;
                IsRaCSearchSlotEnable     = package.RaCPackageInfo.RaC2SearchSlot || package.RaCPackageInfo.RaC2HubType.ToUpper().Equals("FLAT");
                IsRaCSearchSlotEnableUI   = !package.RaCPackageInfo.RaC2HubType.ToUpper().Equals("FLAT");
            }
        }

        private void ClearDataDisplay()
        {
            IsRaCEnable               = false;
            IsRaCStickerEndEnable     = true;
            IsRaCBarcodeScannerEnable = false;
            IsRaCSearchSlotEnable     = true;
            IsRaCSearchSlotEnableUI   = false;
        }

        /// <summary>
        /// update save data
        /// </summary>
        private void OnSavePackage()
        {
            if (!UpdateDataForSave())
                return;
        }

        private bool UpdateDataForSave()
        {
            try
            {
                Mouse.OverrideCursor = Cursors.Wait;

                var package = (RaCPackageData)racpackageHandler.GetPackageWithPackageInfo("Package Name", m_strPkgName);
                if (package == null)
                {
                    package = new RaCPackageData();
                    package.RaCPackageInfo.PackageName = m_strPkgName;

                    if (IsRaC1Check)
                    {
                        package.RaCPackageInfo.RaC1Enable         = IsRaCEnable;
                        package.RaCPackageInfo.RaC2Enable         = false;
                        package.RaCPackageInfo.RaC1StickerEnd     = IsRaCStickerEndEnable;
                        package.RaCPackageInfo.RaC2StickerEnd     = true;
                        package.RaCPackageInfo.RaC1BarcodeScanner = IsRaCBarcodeScannerEnable;
                        package.RaCPackageInfo.RaC2BarcodeScanner = false;
                        package.RaCPackageInfo.RaC1SearchSlot     = IsRaCSearchSlotEnable;
                        package.RaCPackageInfo.RaC2SearchSlot     = true;
                    }
                    else
                    {
                        package.RaCPackageInfo.RaC1Enable         = false;
                        package.RaCPackageInfo.RaC2Enable         = IsRaCEnable;
                        package.RaCPackageInfo.RaC1StickerEnd     = true;
                        package.RaCPackageInfo.RaC2StickerEnd     = IsRaCStickerEndEnable;
                        package.RaCPackageInfo.RaC1BarcodeScanner = false;
                        package.RaCPackageInfo.RaC2BarcodeScanner = IsRaCBarcodeScannerEnable;
                        package.RaCPackageInfo.RaC1SearchSlot     = true;
                        package.RaCPackageInfo.RaC2SearchSlot     = IsRaCSearchSlotEnable;
                    }

                    if (!racpackageHandler.AddPackage(package))
                    {
                        string msg = String.Format("Fail to save package data {0}!", m_strPkgName);
                        MessageBoxView messagebox = new MessageBoxView(msg);
                        messagebox.ShowDialog();
                        return false;
                    }
                }
                else
                {
                    if (IsRaC1Check)
                    {
                        if (isRaCEnableValid((int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_1, package.RaCPackageInfo.RaC1Enable))
                        {
                            package.RaCPackageInfo.RaC1Enable = IsRaCEnable;
                            package.RaCPackageInfo.RaC1StickerEnd = IsRaCStickerEndEnable;
                            package.RaCPackageInfo.RaC1BarcodeScanner = IsRaCBarcodeScannerEnable;
                            package.RaCPackageInfo.RaC1SearchSlot = IsRaCSearchSlotEnable;
                        }
                        else
                        {
                            UpdateReelAutoChangerProcessInfo(m_strPkgName);
                        }
                    }
                    else
                    {
                        if (isRaCEnableValid((int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_2, package.RaCPackageInfo.RaC2Enable))
                        {
                            package.RaCPackageInfo.RaC2Enable = IsRaCEnable;
                            package.RaCPackageInfo.RaC2StickerEnd = IsRaCStickerEndEnable;
                            package.RaCPackageInfo.RaC2BarcodeScanner = IsRaCBarcodeScannerEnable;
                            package.RaCPackageInfo.RaC2SearchSlot = IsRaCSearchSlotEnable;
                        }
                        else
                        {
                            UpdateReelAutoChangerProcessInfo(m_strPkgName);
                        }
                    }

                    if (!racpackageHandler.UpdatePackage(package))
                    {
                        string msg = String.Format("Fail to save package data {0}!", m_strPkgName);
                        MessageBoxView messagebox = new MessageBoxView(msg);
                        messagebox.ShowDialog();
                        return false;
                    }
                }

                Mouse.OverrideCursor = Cursors.Arrow;

                if (m_strPkgName == ((RaCPackageData)racpackageHandler.GetPackageData()).Name)
                {
                    this.eventAggregator.GetEvent<WritePackageInfoEvent>().Publish(m_strPkgName);

                    // No need to call save calculated motor position for process parameters
                    //this.eventAggregator.GetEvent<SaveCalculatedMotorPositionEvent>().Publish(new Tuple<string, int>(m_strPkgName, (int)ModdulesDotH.Modules.MODULE_REEL_AUTO_CHANGER_1));
                    //this.eventAggregator.GetEvent<SaveCalculatedMotorPositionEvent>().Publish(new Tuple<string, int>(m_strPkgName, (int)ModdulesDotH.Modules.MODULE_REEL_AUTO_CHANGER_2));
                    //

                    // trigger CRun::InitParameters()
                    this.eventAggregator.GetEvent<InitParametersEvent>().Publish(0);
                }
            }
            catch (Exception e)
            {
                Mouse.OverrideCursor = Cursors.Arrow;
                string msg = string.Format(" Fail to save Reel Auto Changer data {0}!", m_strPkgName);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return false;
            }
            return true;
        }

        /// <summary>
        /// click Undo command
        /// </summary>
        private void OnUndo()
        {
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView("Confirm to undo changes?");
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }
            UpdateReelAutoChangerProcessInfo(m_strPkgName);
        }

        /// <summary>
        /// click Save command
        /// </summary>
        private void OnSave()
        {
            //if (m_runningPkgName == m_selectedPackageName)
            //{
            //    MessageBoxView msgBox = new MessageBoxView("Can not modify current loaded package.");
            //    msgBox.ShowDialog();
            //    return;
            //}

            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView("Confirm to save changes?");
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
                return;

            Mouse.OverrideCursor = Cursors.Wait;
            OnSavePackage();

            Mouse.OverrideCursor = Cursors.Arrow;
        }

        /// <summary>
        /// click Exit command
        /// </summary>
        private void OnExit()
        {
            //this.regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("RecipesView", UriKind.Relative));
            this.regionManager.RequestNavigate(RegionNames.PackageMainViewRegion, new Uri("PackageMgmtView", UriKind.Relative));
        }

        private bool isRaCEnableValid(int iModule, bool bEnableStatus)
        {
            // Only check if previous setting is changed
            if (IsRaCEnable != bEnableStatus)
            {
                // Must check both TnR and RaC states before enabling RaC
                // Otherwise, not allow to save the RaC setting
                TnRStateEnums enTnRState = (TnRStateEnums)runtimeinifile.GetInteger(m_dictTnRIniSection[
                                            (iModule == (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_1) ? RunClasses.RUN_CLASS_TAPE_AND_REEL_1 : RunClasses.RUN_CLASS_TAPE_AND_REEL_2], "TNR State", 0);
                int nRaCState = runtimeinifile.GetInteger(m_dictRaCIniSection[(RunClasses)iModule], "RaC State", 0);

                if ((enTnRState != TnRStateEnums.NOT_READY) || (nRaCState != 0))
                {
                    string msg = string.Format("Fail to Enable/Disable RaC {0}! Both TnR and RaC must be in idle state!", (iModule == (int)RunClasses.RUN_CLASS_REEL_AUTO_CHANGER_1) ? 1 : 2);
                    MessageBoxView messagebox = new MessageBoxView(msg);
                    messagebox.ShowDialog();
                    return false;
                }
            }
            //
            return true;
        }
        #endregion Private methods and function
    }
}