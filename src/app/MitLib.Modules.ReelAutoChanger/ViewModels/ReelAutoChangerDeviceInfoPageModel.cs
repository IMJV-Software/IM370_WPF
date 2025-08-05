// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ReelAutoChangerDeviceInfoPageModel.cs" company="MIT">
//
// </copyright>
// <summary>
//   The ReelAutoChangerDeviceInfoPageModel.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.ReelAutoChanger.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure;
    using MitLib.InfrastructureModules.Events;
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
    using System.Windows.Data;
    using System.Globalization;
    using Infrastructure.Models;

    [Export]
    [PartCreationPolicy(CreationPolicy.NonShared)]
    public class ReelAutoChangerDeviceInfoPageModel : ViewModelBase, IHeaderInfoProvider<string>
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
        /// the ReelAutoChangerDeviceInfoPageModel
        /// </summary>
        /// <param name="_regionManager"></param>
        /// <param name="_eventAggregator"></param>
        /// <param name="_packageservice"></param>
        /// <param name="_cassetteservice"></param>
        [ImportingConstructor]
        public ReelAutoChangerDeviceInfoPageModel(IRegionManager _regionManager, IEventAggregator _eventAggregator, IRaCPackageHandler _racpackageHandler)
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

            InitializeReelSizeList();
            InitializeHubSizeList();
            InitializeHubTypeList();

          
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
                return "Reel Auto Changer Device Info";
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

        public int InsertLength
        {
            get { return GetValue(() => InsertLength); }
            set { SetValue(() => InsertLength, value); }
        }

        public double WinderInitialTorque
        {
            get { return GetValue(() => WinderInitialTorque); }
            set { SetValue(() => WinderInitialTorque, value); }
        }

        public double Winder1stTorque
        {
            get { return GetValue(() => Winder1stTorque); }
            set { SetValue(() => Winder1stTorque, value); }
        }

        public double Winder2ndTorque
        {
            get { return GetValue(() => Winder2ndTorque); }
            set { SetValue(() => Winder2ndTorque, value); }
        }

        public double Winder1stTorqueSwitchPos
        {
            get { return GetValue(() => Winder1stTorqueSwitchPos); }
            set { SetValue(() => Winder1stTorqueSwitchPos, value); }
        }

        public double Winder2ndTorqueSwitchPos
        {
            get { return GetValue(() => Winder2ndTorqueSwitchPos); }
            set { SetValue(() => Winder2ndTorqueSwitchPos, value); }
        }

        public List<int> ReelSizeList
        {
            get { return GetValue(() => ReelSizeList); }
            set { SetValue(() => ReelSizeList, value); }
        }

        public List<int> HubSizeList
        {
            get { return GetValue(() => HubSizeList); }
            set { SetValue(() => HubSizeList, value); }
        }

        public List<string> HubTypeList
        {
            get { return GetValue(() => HubTypeList); }
            set { SetValue(() => HubTypeList, value); }
        }

        /// <summary>
        /// Initialize Reel Size List
        /// </summary>
        private void InitializeReelSizeList()
        {
            List<int> Tlist = new List<int>();
            Tlist.Add(7);
            Tlist.Add(13);
            ReelSizeList = Tlist;
        }

        /// <summary>
        ///     Gets or sets the SelectedReelSize
        /// </summary>
        public int SelectedReelSize
        {
            get { return GetValue(() => SelectedReelSize); }
            set { SetValue(() => SelectedReelSize, value); }
        }

        /// <summary>
        /// Initialize Hub Size List
        /// </summary>
        private void InitializeHubSizeList()
        {
            List<int> Tlist = new List<int>();
            Tlist.Add(54);
            Tlist.Add(60);
            Tlist.Add(80);
            Tlist.Add(97);
            Tlist.Add(100);
            Tlist.Add(178);
            HubSizeList = Tlist;
        }

        /// <summary>
        ///     Gets or sets the SelectedHubSize
        /// </summary>
        public int SelectedHubSize
        {
            get { return GetValue(() => SelectedHubSize); }
            set { SetValue(() => SelectedHubSize, value); }
        }

        /// <summary>
        /// Initialize Hub Type List
        /// </summary>
        private void InitializeHubTypeList()
        {
            List<string> Tlist = new List<string>();
            Tlist.Add("Flat");
            Tlist.Add("Diamond");
            HubTypeList = Tlist;
        }

        /// <summary>
        ///     Gets or sets the SelectedHubType
        /// </summary>
        public string SelectedHubType
        {
            get { return GetValue(() => SelectedHubType); }
            set { SetValue(() => SelectedHubType, value); }
        }

        #endregion Public Properties

        #region Private methods and function


        #region Callback Functions

        private void OnSelectedPackageEditRequest(object selectedPackageObj)
        {
            var selectedPackage = selectedPackageObj as PackageData;

            m_strPkgName = selectedPackage.Name;
            UpdateReelAutoChangerDeviceInfo(m_strPkgName);
            GroupHeader = HeaderInfo + "[ " + m_strPkgName + "]";
        }

        private void OnDataLogLoadedPackageDisplay(object loadedPackageObj)
        {
            var loadedPackage = loadedPackageObj as PackageData;

            m_strPkgName = loadedPackage.Name;
            UpdateReelAutoChangerDeviceInfo(m_strPkgName);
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
                UpdateReelAutoChangerDeviceInfo(m_strPkgName);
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
        /// Update Reel Auto Changer Device Info
        /// </summary>
        /// <param name="packagename"></param>
        private void UpdateReelAutoChangerDeviceInfo(string pkgName)
        {
            if (string.IsNullOrEmpty(pkgName))
            {
                return;
            }

            var package = (RaCPackageData)racpackageHandler.GetPackageWithPackageInfo("Package Name", pkgName);
            if (package == null)
            {
                // use default package
                package = (RaCPackageData)racpackageHandler.GetPackageWithPackageInfo("Package Name", "Default");

                if (package == null)
                {
                    // still no default.. reset display
                    ClearDataDisplay();
                    return;
                }

                // auto create package from default
                package.RaCPackageInfo.PackageName = pkgName;
                if (!racpackageHandler.AddPackage(package))
                {
                    string msg = String.Format("Fail to add package data {0}!", m_strPkgName);
                    MessageBoxView messagebox = new MessageBoxView(msg);
                    messagebox.ShowDialog();
                    //
                    ClearDataDisplay();
                    return;
                }
            }

            if (IsRaC1Check)
            {
                SelectedReelSize         = (int)package.RaCPackageInfo.RaC1ReelSize;
                SelectedHubSize          = (int)package.RaCPackageInfo.RaC1HubSize;
                SelectedHubType          = package.RaCPackageInfo.RaC1HubType;
                InsertLength             = (int)package.RaCPackageInfo.RaC1InsertLength;
                WinderInitialTorque      = package.RaCPackageInfo.RaC1InitialTorque;
                Winder1stTorque          = package.RaCPackageInfo.RaC11stTorque;
                Winder2ndTorque          = package.RaCPackageInfo.RaC12ndTorque;
                Winder1stTorqueSwitchPos = package.RaCPackageInfo.RaC11stTorqueSwitchPos;
                Winder2ndTorqueSwitchPos = package.RaCPackageInfo.RaC12ndTorqueSwitchPos;
            }
            else
            {
                SelectedReelSize         = (int)package.RaCPackageInfo.RaC2ReelSize;
                SelectedHubSize          = (int)package.RaCPackageInfo.RaC2HubSize;
                SelectedHubType          = package.RaCPackageInfo.RaC2HubType;
                InsertLength             = (int)package.RaCPackageInfo.RaC2InsertLength;
                WinderInitialTorque      = package.RaCPackageInfo.RaC2InitialTorque;
                Winder1stTorque          = package.RaCPackageInfo.RaC21stTorque;
                Winder2ndTorque          = package.RaCPackageInfo.RaC22ndTorque;
                Winder1stTorqueSwitchPos = package.RaCPackageInfo.RaC21stTorqueSwitchPos;
                Winder2ndTorqueSwitchPos = package.RaCPackageInfo.RaC22ndTorqueSwitchPos;
            }
        }

        private void ClearDataDisplay()
        {
            SelectedReelSize         = (int)ReelSizeList[0];
            SelectedHubSize          = (int)HubSizeList[0];
            SelectedHubType          = HubTypeList[0];
            InsertLength             = 0;
            WinderInitialTorque      = 0.0;
            Winder1stTorque          = 0.0;
            Winder2ndTorque          = 0.0;
            Winder1stTorqueSwitchPos = 0.0;
            Winder2ndTorqueSwitchPos = 0.0;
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
                    // try to load from default package
                    package = (RaCPackageData)racpackageHandler.GetPackageWithPackageInfo("Package Name", "Default");

                    if (package != null)
                    {
                        package.RaCPackageInfo.PackageName = m_strPkgName;

                        if (!racpackageHandler.AddPackage(package))
                        {
                            string msg = String.Format("Fail to add package data {0}!", m_strPkgName);
                            MessageBoxView messagebox = new MessageBoxView(msg);
                            messagebox.ShowDialog();
                            return false;
                        }
                    }
                }

                //
                if (package == null)
                {
                    // no default package
                    package = new RaCPackageData();
                    package.RaCPackageInfo.PackageName = m_strPkgName;

                    // setup hardcode default
                    if (IsRaC1Check)
                    {
                        // RaC#1
                        package.RaCPackageInfo.RaC1ReelSize = (long)SelectedReelSize;
                        package.RaCPackageInfo.RaC2ReelSize = (long)ReelSizeList[0];
                        //
                        package.RaCPackageInfo.RaC1HubSize = (long)SelectedHubSize;
                        package.RaCPackageInfo.RaC2HubSize = (long)HubSizeList[0];
                        //
                        package.RaCPackageInfo.RaC1HubType = SelectedHubType;
                        package.RaCPackageInfo.RaC2HubType = HubTypeList[0];
                    }
                    else
                    {
                        // RaC#2
                        package.RaCPackageInfo.RaC1ReelSize = (long)ReelSizeList[0];
                        package.RaCPackageInfo.RaC2ReelSize = (long)SelectedReelSize;
                        package.RaCPackageInfo.RaC1HubSize = (long)HubSizeList[0];
                        package.RaCPackageInfo.RaC2HubSize = (long)SelectedHubSize;
                        package.RaCPackageInfo.RaC1HubType = HubTypeList[0];
                        package.RaCPackageInfo.RaC2HubType = SelectedHubType;
                    }
                    // tentatively enable parameter not in use
                    package.RaCPackageInfo.RaC1Enable = false;
                    package.RaCPackageInfo.RaC2Enable = false;
                    //
                    package.RaCPackageInfo.RaC1InsertLength = (long)InsertLength;
                    package.RaCPackageInfo.RaC2InsertLength = (long)InsertLength;
                    //
                    package.RaCPackageInfo.RaC1InitialTorque = WinderInitialTorque;
                    package.RaCPackageInfo.RaC2InitialTorque = WinderInitialTorque;
                    //
                    package.RaCPackageInfo.RaC11stTorque = Winder1stTorque;
                    package.RaCPackageInfo.RaC21stTorque = Winder1stTorque;
                    //
                    package.RaCPackageInfo.RaC12ndTorque = Winder2ndTorque;
                    package.RaCPackageInfo.RaC22ndTorque = Winder2ndTorque;
                    //
                    package.RaCPackageInfo.RaC11stTorqueSwitchPos = Winder1stTorqueSwitchPos;
                    package.RaCPackageInfo.RaC21stTorqueSwitchPos = Winder1stTorqueSwitchPos;
                    //
                    package.RaCPackageInfo.RaC12ndTorqueSwitchPos = Winder2ndTorqueSwitchPos;
                    package.RaCPackageInfo.RaC22ndTorqueSwitchPos = Winder2ndTorqueSwitchPos;
                    //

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
                        // RaC#1
                        package.RaCPackageInfo.RaC1ReelSize = (long)SelectedReelSize;
                        package.RaCPackageInfo.RaC1HubSize = (long)SelectedHubSize;
                        package.RaCPackageInfo.RaC1HubType = SelectedHubType;
                        package.RaCPackageInfo.RaC1InsertLength = (long)InsertLength;
                        package.RaCPackageInfo.RaC1InitialTorque = WinderInitialTorque;
                        package.RaCPackageInfo.RaC11stTorque = Winder1stTorque;
                        package.RaCPackageInfo.RaC12ndTorque = Winder2ndTorque;
                        package.RaCPackageInfo.RaC11stTorqueSwitchPos = Winder1stTorqueSwitchPos;
                        package.RaCPackageInfo.RaC12ndTorqueSwitchPos = Winder2ndTorqueSwitchPos;
                    }
                    else
                    {
                        // RaC#2
                        package.RaCPackageInfo.RaC2ReelSize = (long)SelectedReelSize;
                        package.RaCPackageInfo.RaC2HubSize = (long)SelectedHubSize;
                        package.RaCPackageInfo.RaC2HubType = SelectedHubType;
                        package.RaCPackageInfo.RaC2InsertLength = (long)InsertLength;
                        package.RaCPackageInfo.RaC2InitialTorque = WinderInitialTorque;
                        package.RaCPackageInfo.RaC21stTorque = Winder1stTorque;
                        package.RaCPackageInfo.RaC22ndTorque = Winder2ndTorque;
                        package.RaCPackageInfo.RaC21stTorqueSwitchPos = Winder1stTorqueSwitchPos;
                        package.RaCPackageInfo.RaC22ndTorqueSwitchPos = Winder2ndTorqueSwitchPos;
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
            UpdateReelAutoChangerDeviceInfo(m_strPkgName);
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

        #endregion Private methods and function
    }

    [ValueConversion(typeof(bool?), typeof(bool))]
    public class InverseBooleanConverter : IValueConverter
    {
        #region IValueConverter Members

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (targetType != typeof(bool?))
            {
                throw new InvalidOperationException("The target must be a nullable boolean");
            }
            bool? b = (bool?)value;
            return b.HasValue && !b.Value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return !(value as bool?);
        }

        #endregion
    }
}