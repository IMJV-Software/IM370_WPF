// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PackageMgmtViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The Package Management view model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Recipes.ViewModels
{
    using Infrastructure.Models;
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.PackageDatas;
    using MitLib.Infrastructure.PackageHandlers;
    using MitLib.Infrastructure.RaCPackageDatas;
    using MitLib.Infrastructure.RaCPackageHandlers;
    using MitLib.Infrastructure.RecipeDatas;
    using MitLib.Infrastructure.RecipeHandlers;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.Interfaces;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.IO;
    using System.Linq;
    using System.Windows.Input;
    using MitLib.Utility.IniFiles;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Utility.ZipUnZipFile;

    /// <summary>
    /// Defines the <see cref="PackageMgmtViewModel" />
    /// </summary>
    [Export]
    public class PackageMgmtViewModel : ViewModelBase, IActiveAware
    {

        #region Fields & Constant

        #region Private Fields
        private List<ModuleDto> ModuleDtoList = new List<ModuleDto>();

        private readonly IRegionManager regionManager;

        /// <summary>
        /// Export and import package data
        /// </summary>
        private readonly IExportImportService exportinportservice;

        /// <summary>
        /// Pkg Position service
        /// </summary>
        private readonly IMachineDataService<MotorPositionDto> pkgMotorPosService;

        /// <summary>
        /// Pkg motor speed service
        /// </summary>
        private readonly IMachineDataService<MotorSpeedDto> pkgmotorspeedservice;

        /// <summary>
        /// Position service
        /// </summary>
        private readonly IMachineDataService<MotorDto> motorposservice;

        /// <summary>
        /// clusterwaferervice
        /// </summary>
        private readonly IMachineDataService<ClusterWaferDto> clusterwaferervice;
        /// <summary>
        ///     The _service.
        /// </summary>
        private readonly IMachineDataService<ModuleDto> moduleService;

        /// <summary>
        /// Report service
        /// </summary>
        private readonly IDataReportService datareportservice;

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private readonly IEventAggregator eventAggregator;

        /// <summary>
        /// Package Handler
        /// </summary>
        private readonly IPackageHandler packageHandler;

        /// <summary>
        /// Rac Package Handler
        /// </summary>
        private readonly IRaCPackageHandler racpackageHandler;

        /// <summary>
        /// Recipe Handler
        /// </summary>
        private readonly IRecipeHandler recipeHandler;

        /// <summary>
        ///     Gets the load package name.
        /// </summary>
        private string m_sLoadedPkgName;

        /// <summary>
        /// Navigated To Package page bool
        /// </summary>
        private bool m_isNavigatedToPkgPage;

        IniFile configIni = new IniFile(IniConstData.CONFIG_INI);

        /// <summary>
        /// IsActive
        /// </summary>
        private bool m_active;

        private Tuple<string, bool> selectedPkgAndEditMode; //Can be improve by adding bool to package list

        #endregion Private Fields

        #region Constant

        private const string RECIPEMANAGEMENT = "RecipeManagement";

        private const string PACKAGEINFO = "PackageInfo";

        private const string MOTORPOSITION = "MotorPosition";

        private const string MOTORSPEED = "MotorSpeed";

        #endregion Constant

        #endregion Fields & Constant

        #region Constructor & Destructor

        [ImportingConstructor]
        private PackageMgmtViewModel(IRegionManager regionManager, IEventAggregator _eventAggregator,
            IExportImportService _exportinportservice, IDataReportService _datareportservice,
            IMachineDataService<MotorPositionDto> _pkgmotorposservice,
            IMachineDataService<MotorSpeedDto> _pkgmotorspeedservice, IMachineDataService<MotorDto> _motorposservice,
            IMachineService _machineService,
            IMachineDataService<ClusterWaferDto> _clusterwaferervice,
            IPackageHandler _packageHandler, IRecipeHandler _recipeHandler, IRaCPackageHandler _racpackageHandler)
        {
            this.exportinportservice = _exportinportservice;
            this.regionManager = regionManager;
            this.datareportservice = _datareportservice;
            this.pkgMotorPosService = _pkgmotorposservice;
            this.pkgmotorspeedservice = _pkgmotorspeedservice;
            this.motorposservice = _motorposservice;
            packageHandler = _packageHandler;
            racpackageHandler = _racpackageHandler;
            recipeHandler = _recipeHandler;
            this.clusterwaferervice = _clusterwaferervice;

            this.eventAggregator = _eventAggregator;

            eventAggregator.GetEvent<PackageLoadedEvent>().Subscribe(OnPackageLoaded, ThreadOption.UIThread);
            eventAggregator.GetEvent<PackageDatabaseAddedEvent>().Subscribe(OnPackageDatabaseAdded, ThreadOption.UIThread);
            eventAggregator.GetEvent<PackageDatabaseUpdatedEvent>().Subscribe(OnPackageDatabaseUpdated, ThreadOption.UIThread);
            eventAggregator.GetEvent<PackageDatabaseDeletedEvent>().Subscribe(OnPackageDatabaseDeleted, ThreadOption.UIThread);

            ModuleDtoList = _machineService.GetModuleList(true);

            IsPageExpended = true;

            OnRefreshPageLoad();

            InititializeUI();

            UpdateLanguageMenu();

            IsCopyModuleBtnVisible = true;
            IsCopyModulePageExpended = true;
            IsAllModulesSelected = true;
        }

        #endregion Constructor & Destructor

        #region Public Properties

        public bool IsActive
        {
            get { return m_active; }
            set
            {
                m_active = value;
                OnActive(value);
                if (value)
                    selectedPkgAndEditMode = new Tuple<string, bool>(null, false);
            }
        }

        /// <summary>
        /// Gets or sets the export package command.
        /// </summary>
        public ICommand cmdExportImportPackage { get; set; }

        /// <summary>
        /// Gets or sets the copy package command.
        /// </summary>
        public ICommand cmdCopyModulePackage { get; set; }

        /// <summary>
        /// Gets or sets the add package command.
        /// </summary>
        public ICommand cmdAddPackage { get; set; }

        /// <summary>
        /// Gets or sets the edit package command.
        /// </summary>
        public ICommand cmdEditPackage { get; set; }

        /// <summary>
        /// Gets or sets the copy package command.
        /// </summary>
        public ICommand cmdCopyPackageData { get; set; }

        /// <summary>
        /// Gets or sets the delete package command.
        /// </summary>
        public ICommand cmdDeletePackage { get; set; }

        /// <summary>
        /// Gets or sets the Copy Package  command.
        /// </summary>
        public ICommand cmdCopyPackage { get; set; }

        /// <summary>
        /// Gets or sets the Copy Module  command.
        /// </summary>
        public ICommand cmdCopyModule { get; set; }

        /// <summary>
        /// Gets or sets the print to file  command.
        /// </summary>
        public ICommand cmdPrintToFile { get; set; }

        /// <summary>
        /// Gets or sets the Add package Name  command.
        /// </summary>
        public ICommand cmdAdd { get; set; }

        /// <summary>
        /// Gets or sets the Add all Package anme  command.
        /// </summary>
        public ICommand cmdAddAll { get; set; }

        /// <summary>
        /// Gets or sets the Remove package Name  command.
        /// </summary>
        public ICommand cmdRemove { get; set; }

        /// <summary>
        /// Gets or sets the Remove all Package anme  command.
        /// </summary>
        public ICommand cmdRemoveAll { get; set; }

        /// <summary>
        /// Gets or sets the Export Package Data  command.
        /// </summary>
        public ICommand cmdExport { get; set; }

        /// <summary>
        /// Gets or sets the Import all Package anme  command.
        /// </summary>
        public ICommand cmdImport { get; set; }

        /// <summary>
        /// cmdLoadPage
        /// </summary>
        public ICommand cmdLoadPage { get; set; }

        /// <summary>
        ///     Gets or sets the source package name list.
        /// </summary>
        public ObservableCollection<string> SourceNameList
        {
            get { return this.GetValue(() => this.SourceNameList); }
            set { this.SetValue(() => this.SourceNameList, value); }
        }

        /// <summary>
        ///     Gets or sets the destination package name list.
        /// </summary>
        public ObservableCollection<string> DestinationNameList
        {
            get { return this.GetValue(() => this.DestinationNameList); }
            set { this.SetValue(() => this.DestinationNameList, value); }
        }

        /// <summary>
        ///     Gets or sets the SelectedSourceName.
        /// </summary>
        public string SelectedSourceName
        {
            get { return this.GetValue(() => this.SelectedSourceName); }
            set { this.SetValue(() => this.SelectedSourceName, value); }
        }

        /// <summary>
        ///     Gets or sets the SelectedDestinationName.
        /// </summary>
        public string SelectedDestinationName
        {
            get { return this.GetValue(() => this.SelectedDestinationName); }
            set { this.SetValue(() => this.SelectedDestinationName, value); }
        }

        /// <summary>
        ///     Gets or sets the IsAllReport.
        /// </summary>
        public bool IsAllReport
        {
            get { return this.GetValue(() => this.IsAllReport); }
            set { this.SetValue(() => this.IsAllReport, value); }
        }

        /// <summary>
        ///     Gets or sets the IsDeviceInfoReport.
        /// </summary>
        public bool IsDeviceInfoReport
        {
            get { return this.GetValue(() => this.IsDeviceInfoReport); }
            set { this.SetValue(() => this.IsDeviceInfoReport, value); }
        }

        /// <summary>
        ///     Gets or sets the IsMotorPositionReport.
        /// </summary>
        public bool IsMotorPositionReport
        {
            get { return this.GetValue(() => this.IsMotorPositionReport); }
            set { this.SetValue(() => this.IsMotorPositionReport, value); }
        }

        /// <summary>
        ///     Gets or sets the IsDeviceInfo.
        /// </summary>
        public bool IsDeviceInfo
        {
            get { return this.GetValue(() => this.IsDeviceInfo); }
            set { this.SetValue(() => this.IsDeviceInfo, value); }
        }

        /// <summary>
        ///     Gets or sets the IsMotorPosition.
        /// </summary>
        public bool IsMotorPosition
        {
            get { return this.GetValue(() => this.IsMotorPosition); }
            set { this.SetValue(() => this.IsMotorPosition, value); }
        }

        /// <summary>
        ///     Gets or sets the IsMotorSpeed.
        /// </summary>
        public bool IsMotorSpeed
        {
            get { return this.GetValue(() => this.IsMotorSpeed); }
            set { this.SetValue(() => this.IsMotorSpeed, value); }
        }

        /// <summary>
        ///     Gets or sets the IsPageExpended.
        /// </summary>
        public bool IsPageExpanded
        {
            get { return this.GetValue(() => this.IsPageExpanded);}
            set { this.SetValue(() => this.IsPageExpanded, value);}
        }

        /// <summary>
        ///     Gets or sets the IsCopyModulePageExpended.
        /// </summary>
        public bool IsCopyModulePageExpended
            {
            get { return this.GetValue(() => this.IsCopyModulePageExpended); }
            set
            {
                this.SetValue(() => this.IsCopyModulePageExpended, value);
                IsCopyModuleBtnVisible = !value;
                IsPageExpended = !value;
            }
        }

        /// <summary>
        /// IsCopyModuleBtnVisible
        /// </summary>
        public bool IsCopyModuleBtnVisible
        {
            get { return this.GetValue(() => this.IsCopyModuleBtnVisible); }
            set { this.SetValue(() => this.IsCopyModuleBtnVisible, value); }
        }

        /// <summary>
        /// IsPageExpended
        /// </summary>
        public bool IsPageExpended
        {
            get { return this.GetValue(() => this.IsPageExpended); }
            set
            {
                this.SetValue(() => this.IsPageExpended, value);
                IsExportImportBtnVisible = !value;
            }
        }

        /// <summary>
        /// IsAllModulesSelected
        /// </summary>
        public bool IsAllModulesSelected
        {
            get { return this.GetValue(() => this.IsAllModulesSelected); }
            set
            {
                this.SetValue(() => this.IsAllModulesSelected, value);
                UpdateModuleList(value);
            }
        }

        /// <summary>
        /// IsExportImportBtnVisible
        /// </summary>
        public bool IsExportImportBtnVisible
        {
            get { return this.GetValue(() => this.IsExportImportBtnVisible); }
            set { this.SetValue(() => this.IsExportImportBtnVisible, value); }
        }

        /// <summary>
        /// List for package table
        /// </summary>
        public ObservableCollection<PackageData> PackageList
        {
            get { return GetValue(() => PackageList); }
            set { SetValue(() => PackageList, value); }
        }

        /// <summary>
        /// Recipe table current selected pacakge name
        /// </summary>
        public string SelectedPackageName
        {
            get { return GetValue(() => SelectedPackageName); }
            set
            {
                if (SetValue(() => SelectedPackageName, value))
                    UpdateSelectedPackageIndicator(value);
            }
        }

        /// <summary>
        ///     Gets or sets the Input list.
        /// </summary>
        public ObservableCollection<ModuleData> ModuleList
        {
            get { return this.GetValue(() => this.ModuleList); }
            set { this.SetValue(() => this.ModuleList, value); }
        }

        /// <summary>
        /// SelectSourcePackage
        /// </summary>
        public string SelectSourcePackage
        {
            get { return GetValue(() => SelectSourcePackage); }
            set { SetValue(() => SelectSourcePackage, value); }
        }

        /// <summary>
        ///     Gets or sets the current select destination Package item.
        /// </summary>
        public string SelectDestinationPackage
        {
            get { return GetValue(() => SelectDestinationPackage); }
            set { SetValue(() => SelectDestinationPackage, value); }
        }

        /// <summary>
        ///     Gets or sets the source package list.
        /// </summary>
        public ObservableCollection<string> SourcePackageList
        {
            get { return this.GetValue(() => this.SourcePackageList); }

            set
            {
                this.SetValue(() => this.SourcePackageList, value);

                if (value.Count > 0)
                {
                    SelectSourcePackage = value[0];
                }
            }
        }

        /// <summary>
        ///     Gets or sets the Destination pckage list.
        /// </summary>
        public ObservableCollection<string> DestinationPackageList
        {
            get { return this.GetValue(() => this.DestinationPackageList); }

            set
            {
                this.SetValue(() => this.DestinationPackageList, value);
                if (value.Count > 0)
                {
                    SelectDestinationPackage = value[0];
                }
            }
        }

        /// <summary>
        ///     Gets or sets the report list.
        /// </summary>
        public List<string> ReportList
        {
            get { return GetValue(() => ReportList); }
            set { SetValue(() => ReportList, value); }
        }

        #endregion Public Properties

        #region public LanguageProperties and Methods

        public string LGPackageOperation
        {
            get { return GetValue(() => LGPackageOperation); }
            set { SetValue(() => LGPackageOperation, value); }
        }

        public string LGExportImport
        {
            get { return GetValue(() => LGExportImport); }
            set { SetValue(() => LGExportImport, value); }
        }

        public string LGPrintOption
        {
            get { return GetValue(() => LGPrintOption); }
            set { SetValue(() => LGPrintOption, value); }
        }

        public string LGSelectReportType
        {
            get { return GetValue(() => LGSelectReportType); }
            set { SetValue(() => LGSelectReportType, value); }
        }

        public string LGPrinttoFile
        {
            get { return GetValue(() => LGPrinttoFile); }
            set { SetValue(() => LGPrinttoFile, value); }
        }

        public string LGExportImportPackageData
        {
            get { return GetValue(() => LGExportImportPackageData); }
            set { SetValue(() => LGExportImportPackageData, value); }
        }

        public string LGSource
        {
            get { return GetValue(() => LGSource); }
            set { SetValue(() => LGSource, value); }
        }

        public string LGDestination
        {
            get { return GetValue(() => LGDestination); }
            set { SetValue(() => LGDestination, value); }
        }

        public string LGExportImportOption
        {
            get { return GetValue(() => LGExportImportOption); }
            set { SetValue(() => LGExportImportOption, value); }
        }

        public string LGPackage
        {
            get { return GetValue(() => LGPackage); }
            set { SetValue(() => LGPackage, value); }
        }

        public string LGExport
        {
            get { return GetValue(() => LGExport); }
            set { SetValue(() => LGExport, value); }
        }

        public string LGCustomCopy
        {
            get { return GetValue(() => LGCustomCopy); }
            set { SetValue(() => LGCustomCopy, value); }
        }

        public string LGAllPackages
        {
            get { return GetValue(() => LGAllPackages); }
            set { SetValue(() => LGAllPackages, value); }
        }

        public string LGModule
        {
            get { return GetValue(() => LGModule); }
            set { SetValue(() => LGModule, value); }
        }

        public string LGCopyModules
        {
            get { return GetValue(() => LGCopyModules); }
            set { SetValue(() => LGCopyModules, value); }
        }

        public string LGCopyPackage
        {
            get { return GetValue(() => LGCopyPackage); }
            set { SetValue(() => LGCopyPackage, value); }
        }

        public string LGCopyModule
        {
            get { return GetValue(() => LGCopyModule); }
            set { SetValue(() => LGCopyModule, value); }
        }

        public string LGAllModules
        {
            get { return GetValue(() => LGAllModules); }
            set { SetValue(() => LGAllModules, value); }
        }

        /// <summary>
        /// UpdateLanguageMenu
        /// </summary>
        public void UpdateLanguageMenu()
        {
            LGPackageOperation = "Package Selection";
            LGExportImport = "Export/Import";
            LGPrintOption = "Select Report Type for Print Option";
            LGSelectReportType = "Select Report Type";
            LGPrinttoFile = "Print to File";
            LGExportImportPackageData = "Export/Import Package";
            LGSource = "Source Package";
            LGDestination = "Destination Package";
            LGExportImportOption = "Export/Import Selection";
            LGPackage = "All Packages";
            LGExport = "Export Package";
            LGCustomCopy = "Copy Selection";
            LGAllPackages = "All Packages";
            LGModule = "Select for Copy Position";
            LGCopyModules = "Copy Position";
            LGCopyPackage = "Copy Package";
            LGCopyModule = "Copy Module Position";
            LGAllModules = "All Modules";
        }
        #endregion

        #region Public Method

        /// <summary>
        /// OnMouseDoubleClick
        /// </summary>
        public void OnMouseDoubleClick()
        {
            OnEditPackageCommand();
        }

        /// <summary>
        /// OnMouseDoubleClick_AddExportPackageModule
        /// </summary>
        public void OnMouseDoubleClick_AddExportPackageModule()
        {
            OnAddCommand();
        }

        /// <summary>
        /// OnMouseDoubleClick_RemoveExportPackageModule
        /// </summary>
        public void OnMouseDoubleClick_RemoveExportPackageModule()
        {
            OnRemoveCommand();
        }
        #endregion Public Method

        #region Private Methods

        //Commands
        /// <summary>
        /// Print to file comand
        /// </summary>
        private void OnPrintToFileCommand()
        {
            if (String.IsNullOrEmpty(SelectedPackageName))
            {
                MessageBoxView messagebox = new MessageBoxView("Please select the package to Print report!");
                messagebox.ShowDialog();
                return;
            }

            string filename = "";
            string filePathName = "";
            var motorPosList = this.pkgMotorPosService.FindSome("Package Name", SelectedPackageName);

            var packageColumnName = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(PackageInfo).GetProperty("PackageName"), typeof(ColumnAttribute))).Name;

            var package = (PackageData)packageHandler.GetPackageWithPackageInfo(packageColumnName, SelectedPackageName);
            if (package == null)
            {
                MessageBoxView messagebox1 = new MessageBoxView("No Package data in Package database!");
                messagebox1.ShowDialog();
                return;
            }

            string msg = String.Format("Do you want to Print {0} to File?", SelectedPackageName);

            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(msg);
            confirmMessageBox.ShowDialog();
            if (confirmMessageBox.DialogResult == false)
            {
                return;
            }

            string reportName = "";
            string rptFormat = configIni.GetString("Data Report", "Report Format", "xml"); // csv , xml

            if (IsAllReport)
            {
                reportName = "RecipeAllReport";
                filename = this.datareportservice.GetFileName(SelectedPackageName, reportName);
                filePathName = this.datareportservice.PrintRecipeAllInfoToFile(filename, package, motorPosList, rptFormat);
            }
            else if (IsDeviceInfoReport)
            {
                reportName = "DeviceInfoReport";
                filename = this.datareportservice.GetFileName(SelectedPackageName, reportName);
                filePathName = this.datareportservice.PrintDeviceInfoToFile(filename, package, rptFormat);
            }
            else
            {
                reportName = "MotorPositionReport";
                filename = this.datareportservice.GetFileName(SelectedPackageName, reportName);
                filePathName = this.datareportservice.PrintMotorPositionToFile(filename, motorPosList, rptFormat);
            }

            msg = String.Format("Print {0} is successful!\nReport file is saved at\n[{1}]", reportName, filePathName);
            MessageBoxView messagebox2 = new MessageBoxView(msg);
            messagebox2.ShowDialog();
        }

        /// <summary>
        /// The OnLoadPage
        /// </summary>
        private void OnLoadPageCommand()
        {
            m_isNavigatedToPkgPage = false;
            UpdateModuleList(true);
            OnRefreshPageLoad();
        }

        /// <summary>
        /// OnRefreshPageLoad
        /// </summary>
        private void OnRefreshPageLoad()
        {
            IsDeviceInfo = true;
            IsMotorPosition = true;
            IsMotorSpeed = true;
            IsAllReport = true;
        }

        /// <summary>
        /// UpdateModuleList
        /// </summary>
        /// <param name="bvalue"></param>
        private void UpdateModuleList(bool bvalue)
        {
            List<ModuleData> moduleList = new List<ModuleData>();

            foreach (ModuleDto module in ModuleDtoList)
            {
                // not under exclusion, add to display
                ModuleData md = new ModuleData();
                md.Module = module.ModuleName;
                md.IsSelected = bvalue;
                moduleList.Add(md);
            }
            ModuleList = new ObservableCollection<ModuleData>(moduleList);
        }

        /// <summary>
        /// copy package page command
        /// </summary>
        private void OnCopyPackageCommand()
        {
            if (!IsDataValidToCopy())
            {
                return;
            }

            string csMsg = String.Format("Do You want to copy data from Package [{0}] to Package [{1}].", SelectSourcePackage, SelectDestinationPackage);
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(csMsg);
            confirmMessageBox.ShowDialog();
            if (confirmMessageBox.DialogResult == false)
            {
                return;
            }

            if (String.IsNullOrEmpty(SelectSourcePackage))
            {
                return;
            }

            if (String.IsNullOrEmpty(SelectDestinationPackage))
            {
                return;
            }
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

            var packagecolumnname = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(PackageInfo).GetProperty("PackageName"), typeof(ColumnAttribute))).Name;

            // Package Info Deep Copy
            {
                var sourcePackage = (PackageData)packageHandler.GetPackageWithPackageInfo(packagecolumnname, SelectSourcePackage);
                var destPackage = (PackageData)packageHandler.GetPackageWithPackageInfo(packagecolumnname, SelectDestinationPackage);

                if (destPackage != null && sourcePackage != null)
                {
                    destPackage = sourcePackage.DeepCopy();
                    destPackage.PackageInfo.PackageName = SelectDestinationPackage;

                    if (!packageHandler.UpdatePackage(destPackage))
                    {
                        Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;

                        MessageBoxView messagebox1 = new MessageBoxView("Copy Package is unsuccessful!");
                        messagebox1.ShowDialog();
                        return;
                    }
                }
            }
            //

            // RaC Package Info Deep Copy
            {
                var racsourcePackage = (RaCPackageData)racpackageHandler.GetPackageWithPackageInfo(packagecolumnname, SelectSourcePackage);
                var racdestPackage = (RaCPackageData)racpackageHandler.GetPackageWithPackageInfo(packagecolumnname, SelectDestinationPackage);

                if (racdestPackage != null && racsourcePackage != null)
                {
                    racdestPackage = racsourcePackage.DeepCopy();
                    racdestPackage.RaCPackageInfo.PackageName = SelectDestinationPackage;

                    if (!racpackageHandler.UpdatePackage(racdestPackage))
                    {
                        Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;

                        MessageBoxView messagebox2 = new MessageBoxView("Copy Package is unsuccessful!");
                        messagebox2.ShowDialog();
                        return;
                    }
                }
            }
            //

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;

            MessageBoxView messagebox3 = new MessageBoxView("Copy Package is successful!!!");
            messagebox3.ShowDialog();
            return;

            ////MQ DEC19 to update running pkg if copyDestPkg is running pkg.
            //eventAggregator.GetEvent<PackageParameterUpdateEvent>().Publish(despackagedata[0]);
        }

        /// <summary>
        /// copy module page command
        /// </summary>
        private void OnCopyModuleCommand()
        {
            if (!IsDataValidToCopy())
            {
                return;
            }

            string csMsg = String.Format("Do You want to copy data from Package [{0}] to Package [{1}] for selected module [Motor Position and Speed].", SelectSourcePackage, SelectDestinationPackage);
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(csMsg);
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }

            List<string> selectedModuleList = GetSelectedModule();
            if (selectedModuleList.Count == 0)
            {
                MessageBoxView messagebox = new MessageBoxView("Module is not selected!Please Selecte Module to Copy Motor position and Speed!");
                messagebox.ShowDialog();
                return;
            }

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
            {
                foreach (string module in selectedModuleList)
                {
                    var moduleDataList = GetModuleData(module);
                    CopyMotorPos(moduleDataList);
                    CopyMotorSpeed(moduleDataList);
                }
            }
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;

            MessageBoxView messagebox1 = new MessageBoxView("Copy Module data is successful!!!");
            messagebox1.ShowDialog();
        }

        /// <summary>
        /// click export package command
        /// </summary>
        private void OnExportImportPackageCommand()
        {
            if (!IsPageExpanded)
            {
                IsPageExpanded = true;
            }
            else
            {
                IsPageExpanded = false;
            }
            IsCopyModulePageExpended = false;
        }

        /// <summary>
        /// OnCopyModulePackage
        /// </summary>
        public void OnCopyModulePackage()
            {
            IsCopyModulePageExpended = true;
            IsPageExpended = false;
            }


        /// <summary>
        /// click add package command
        /// </summary>
        private void OnAddPackageCommand()
        {
            IsPageExpanded = false;
            this.eventAggregator.GetEvent<PackageAddEvent>().Publish("New Package");
        }

        /// <summary>
        /// click edit package command
        /// </summary>
        private void OnEditPackageCommand()
        {
            IsPageExpanded = false;
            var packageColumnName = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(PackageInfo).GetProperty("PackageName"), typeof(ColumnAttribute))).Name;

            var selectedPackage = packageHandler.GetPackageWithPackageInfo(packageColumnName, SelectedPackageName);

            if (selectedPackage == null)
            {
                MessageBoxView mb = new MessageBoxView("Please Select One Package From List to Edit!");
                mb.ShowDialog();
                return;
            }

            selectedPkgAndEditMode = new Tuple<string, bool>(SelectedPackageName, true);

            //set SelectionStatus for loaded package
            string loadedPackageName = PackageList.First(x => x.SelectionStatus == SelectionStatus.Loaded).Name;
            PackageData selectedPackageData = selectedPackage as PackageData;
            selectedPackageData.SelectionStatus = (selectedPackageData.Name == loadedPackageName) ? SelectionStatus.Loaded : selectedPackageData.SelectionStatus;
            // add in cluster data
            if (RunTimeData.IsClusterWaferEnable())
            {
                var clusterlist = this.clusterwaferervice.FindSome("Package Name", SelectedPackageName);
                selectedPackageData.Clusterdata = null;
                if ((clusterlist.Count > 0) && (clusterlist[0].NumOfGroup > 0) && RunTimeData.IsClusterWaferEnable())
                {
                    selectedPackageData.Clusterdata = clusterlist[0];
                }
            }

            selectedPackage = (object)selectedPackageData;
            eventAggregator.GetEvent<SelectedPackageEditRequestEvent>().Publish(selectedPackage);
            this.regionManager.RequestNavigate(RecipesRegionNames.PackageMainViewRegion, new Uri("PackageInfoMainView", UriKind.Relative));
            m_isNavigatedToPkgPage = true;
        }

        /// <summary>
        /// click copy package command
        /// </summary>
        private void OnCopyPackageDataCommand()
        {
            IsPageExpanded = false;
            this.eventAggregator.GetEvent<PackageCopyEvent>().Publish("Copy Package");
        }

        /// <summary>
        /// click delete package command
        /// </summary>
        private void OnDeletePackageCommand()
        {
            IsPageExpanded = false;
            string msg;
            if ((SelectedPackageName == null))
            {
                MessageBoxView messageBox = new MessageBoxView("Please select the package data to delete!");
                messageBox.ShowDialog();
                return;
            }

            if (SelectedPackageName == "Default")
            {
                msg = String.Format("Can not delete [Default] package name ! Please select the other package data to delete!");
                MessageBoxView messageBox = new MessageBoxView(msg);
                messageBox.ShowDialog();
                return;
            }

            if (SelectedPackageName == ((PackageData)packageHandler.GetPackageData()).Name)
            {
                msg = String.Format("Can not delete loaded package [{0}]! Please select the other package data to delete!", SelectedPackageName);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            var recipes = recipeHandler.GetAllRecipe().ToList();
            var recipe = (RecipeData)recipes.FirstOrDefault(x => ((RecipeData)x).PackageName == SelectedPackageName);
            if (recipe != null)
            {
                msg = String.Format("Can not delete package [{0}] because recipe {1} is using! Please select the other package data to delete!", SelectedPackageName, recipe.RecipeName);

                MessageBoxView messageBox = new MessageBoxView(msg);
                messageBox.ShowDialog();
                return;
            }
            msg = String.Format("Confirm to delete package [{0}] from MitPkg Database?", SelectedPackageName);
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(msg);
            confirmMessageBox.ShowDialog();
            if (confirmMessageBox.DialogResult == false)
            {
                return;
            }

            // remove rac package
            racpackageHandler.RemovePackage(SelectedPackageName);
            //

            if (packageHandler.RemovePackage(SelectedPackageName))
            {
                eventAggregator.GetEvent<PackageDatabaseDeletedEvent>().Publish(SelectedPackageName);
            }

            pkgMotorPosService.Delete("Package Name", SelectedPackageName);
            pkgmotorspeedservice.Delete("Package Name", SelectedPackageName);
            clusterwaferervice.Delete("Package Name", SelectedPackageName);


            selectdeslist.Remove(SelectedPackageName);
            UpdateDestinationNameList(selectdeslist);
        }

        /// <summary>
        /// update selected package to destination 
        /// </summary>
        /// <param name="namelist"></param>
        private void UpdateDestinationNameList(List<string> namelist)
        {
            if (selectdeslist == null)
            {
                return;
            }
            var list = new ObservableCollection<string>();
            namelist.ToList().ForEach(list.Add);
            DestinationNameList = list;

        }

        /// <summary>
        /// OnAddCommand
        /// </summary>
        private void OnAddCommand()
        {
            if (String.IsNullOrEmpty(SelectedSourceName))
            {
                MessageBoxView messagebox = new MessageBoxView("Please select the package name from Source to add package name!");
                messagebox.ShowDialog();
                return;
            }

            var packagecolumnname = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(PackageInfo).GetProperty("PackageName"), typeof(ColumnAttribute))).Name;
            if (selectdeslist.Exists(x => x == SelectedSourceName))
            {
                return;
            }

            var newpackage = new PackageData();
            selectdeslist.Add(SelectedSourceName);
            UpdateDestinationNameList(selectdeslist);
        }

        /// <summary>
        /// Add all package name command
        /// </summary>
        private void OnAddAllCommand()
        {
            selectdeslist.Clear();
            selectdeslist.TrimExcess();

            selectdeslist.AddRange(PackageList.Select(x => x.Name));
            UpdateDestinationNameList(selectdeslist);
            }

        /// <summary>
        /// Remove package name command
        /// </summary>
        private void OnRemoveCommand()
        {
            if (String.IsNullOrEmpty(SelectedDestinationName))
            {
                MessageBoxView messagebox = new MessageBoxView("Please select the package name from destination to remove!");
                messagebox.ShowDialog();
                return;
            }

            selectdeslist.Remove(SelectedDestinationName);
            UpdateDestinationNameList(selectdeslist);
            }

        /// <summary>
        /// Remove all package name command
        /// </summary>
        private void OnRemoveAllCommand()
        {
            selectdeslist.Clear();
            selectdeslist.TrimExcess();
            UpdateDestinationNameList(selectdeslist);
            }

        /// <summary>
        /// Export package data command
        /// </summary>
        private void OnExportCommand()
        {
            var packagelist = GetDestinationNameList();
            if (packagelist.Count == 0)
            {
                MessageBoxView messagebox = new MessageBoxView("Destination Package name is empty! Please add destination package name!");
                messagebox.ShowDialog();
                return;
            }

            List<string> tablelist = new List<string>();
            if (IsDeviceInfo)
            {
                tablelist.Add(PACKAGEINFO);
                tablelist.Add(RECIPEMANAGEMENT);
            }

            if (IsMotorPosition)
            {
                tablelist.Add(MOTORPOSITION);
            }

            if (IsMotorSpeed)
            {
                tablelist.Add(MOTORSPEED);
            }

            if (tablelist.Count <= 0)
            {
                MessageBoxView messagebox = new MessageBoxView("Please Select the Export/Inport Option (Device Info, Motor Position , Motor Speed)!");
                messagebox.ShowDialog();
                return;
            }

            string filename = GetExportFileName();
            if (filename == "")
            {
                MessageBoxView messagebox = new MessageBoxView("Please key in export file name without extension!");
                messagebox.ShowDialog();
                return;
            }

            if (File.Exists(filename))
            {
                string Msg = String.Format("File is already: {0}.\nPlease key in another file name.", filename);
                MessageBoxView msgbox = new MessageBoxView(Msg);
                msgbox.ShowDialog();
                return;
            }

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

            bool bret = this.exportinportservice.ExportData(Path.ChangeExtension(filename, ".mdb"), tablelist, packagelist);

            string mdbFileDirectory = Path.ChangeExtension(filename, ".mdb");

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
            string msg = "";
            if (bret)
            {
                ZipUnZipFile zipUnZipFile = new ZipUnZipFile();
                string[] fileList = System.IO.Directory.GetFiles(Path.GetDirectoryName(filename), "*" + Path.GetFileNameWithoutExtension(filename) + ".mdb");
                zipUnZipFile.CreateZipFile(fileList, filename);
                File.Delete(mdbFileDirectory);

                msg = String.Format("Export File is Successfully Created at [{0}].", filename);
            }
            else
            {
                msg = String.Format("Fail to create Export File[{0}].", filename);
            }

            MessageBoxView msgbox1 = new MessageBoxView(msg);
            msgbox1.ShowDialog();
        }

        /// <summary>
        /// Inport package data command
        /// </summary>
        private void OnImportCommand()
        {
            List<string> tablelist = new List<string>();
            if (IsDeviceInfo)
            {
                tablelist.Add(PACKAGEINFO);
                tablelist.Add(RECIPEMANAGEMENT);
            }

            if (IsMotorPosition)
            {
                tablelist.Add(MOTORPOSITION);
            }

            if (IsMotorSpeed)
            {
                tablelist.Add(MOTORSPEED);
            }

            if (tablelist.Count <= 0)
            {
                MessageBoxView messagebox = new MessageBoxView("Please Select the Export/Inport Option (Device Info, Motor Position , Motor Speed to Import data from database)!");
                messagebox.ShowDialog();
                return;
            }

            string filename = GetImportFileName();
            if (filename == "")
            {
                MessageBoxView messagebox = new MessageBoxView("Please key in file name with zip extension!");
                messagebox.ShowDialog();
                return;
            }

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

            ZipUnZipFile zipUnZipFile = new ZipUnZipFile();
            zipUnZipFile.ExtractZipFile(filename, Path.GetDirectoryName(filename));
            bool bret = this.exportinportservice.ImportData(Path.ChangeExtension(filename, ".mdb"), tablelist, false);
            File.Delete(Path.ChangeExtension(filename, ".mdb"));

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
            string msg = "";

            if (bret)
            {
                msg = String.Format("Data is successfully imported from [{0}].", filename);
            }
            else
            {
                msg = String.Format("Fail to import from [{0}].", filename);
            }

            MessageBoxView msgbox1 = new MessageBoxView(msg);
            msgbox1.ShowDialog();
        }

        //Events
        /// <summary>
        /// Package loaded event
        /// </summary>
        /// <param name="rcp"></param>
        private void OnPackageLoaded(object package)
        {
            UpdateLoadedPackageDisplay(((PackageData)package).Name);
            SelectedPackageName = ((PackageData)package).Name;
        }

        /// <summary>
        /// Package database updated event
        /// </summary>
        /// <param name="updatedPackageObj"></param>
        private void OnPackageDatabaseUpdated(object updatedPackageObj)
        {
            var updatedPackage = updatedPackageObj as PackageData;
            var package = (PackageData)PackageList.FirstOrDefault(x => x.Name == updatedPackage.Name);

            if (package != null)
            {
                package = updatedPackage.DeepCopy();
            }

            if (package.Name == selectedPkgAndEditMode.Item1)
            {
                // add in cluster data
                if (RunTimeData.IsClusterWaferEnable())
                {
                    var clusterlist = this.clusterwaferervice.FindSome("Package Name", SelectedPackageName);
                    package.Clusterdata = null;
                    if ((clusterlist.Count > 0) && (clusterlist[0].NumOfGroup > 0) && RunTimeData.IsClusterWaferEnable())
                    {
                        package.Clusterdata = clusterlist[0];
                    }
                }

                var selectedPackage = (object)package;
                eventAggregator.GetEvent<SelectedPackageEditRequestEvent>().Publish(selectedPackage);
            }
        }

        /// <summary>
        /// Package Database added event
        /// </summary>
        /// <param name="addedPackageObj"></param>
        private void OnPackageDatabaseAdded(object addedPackageObj)
        {
            var addedPackage = addedPackageObj as PackageData;
            PackageList.Add(addedPackage);
            SourcePackageList.Add(addedPackage.PackageInfo.PackageName);
            DestinationPackageList = this.SourcePackageList;
            SourceNameList = this.SourcePackageList;
        }

        /// <summary>
        /// Package database deleted event
        /// </summary>
        /// <param name="packageName"></param>
        private void OnPackageDatabaseDeleted(string packageName)
        {
            PackageList.Remove(PackageList.FirstOrDefault(x => x.Name == packageName));
            SourcePackageList.Remove(SourcePackageList.FirstOrDefault(x => x == packageName));
            DestinationNameList.Remove(DestinationNameList.FirstOrDefault(x => x == packageName));
            DestinationPackageList = this.SourcePackageList;
            SourceNameList = this.SourcePackageList;
        }

        //Others
        /// <summary>
        /// The OnActive
        /// </summary>
        /// <param name="active">The active<see cref="bool"/></param>
        private void OnActive(bool active)
        {
            if (active)
            {
                UpdateModuleList();
            }
        }

        /// <summary>
        /// Update <see cref="PackageDataList"/>, <see cref="SourcePackageList"/>, <see cref="DestinationPackageList"/> data, and package selected status of<see cref="PackageDataList"/>
        /// </summary>
        /// <param name="resetSelectedPkg">The resetSelectedPkg<see cref="bool"/></param>
        private void InititializeUI(bool resetSelectedPkg = false)
        {
            PackageList = new ObservableCollection<PackageData>();
            SourceNameList = new ObservableCollection<string>();
            DestinationNameList = new ObservableCollection<string>();
            SourcePackageList = new ObservableCollection<string>();
            DestinationPackageList = new ObservableCollection<string>();
            var packages = packageHandler.GetAllPackage().OrderBy(x => ((PackageData)x).PackageInfo.PackageName);
            foreach (PackageData package in packages)
            {
                PackageList.Add(package); //For package list
                SourcePackageList.Add(package.Name);
                SourceNameList.Add(package.Name);
                DestinationPackageList.Add(package.Name);
            }
            if (SourcePackageList.Count > 0)
            {
                SelectSourcePackage = SourcePackageList[0];
            }
            if (DestinationPackageList.Count > 0)
            {
                SelectDestinationPackage = DestinationPackageList[0];
            }
            this.cmdCopyPackage = new DelegateCommand(this.OnCopyPackageCommand);
            this.cmdCopyModule = new DelegateCommand(this.OnCopyModuleCommand);
            this.cmdPrintToFile = new DelegateCommand(this.OnPrintToFileCommand);

            this.cmdExportImportPackage = new DelegateCommand(this.OnExportImportPackageCommand);
            this.cmdCopyModulePackage = new DelegateCommand(this.OnCopyModulePackage);

            this.cmdAddPackage = new DelegateCommand(this.OnAddPackageCommand);
            this.cmdEditPackage = new DelegateCommand(this.OnEditPackageCommand);
            this.cmdCopyPackageData = new DelegateCommand(this.OnCopyPackageDataCommand);
            this.cmdDeletePackage = new DelegateCommand(this.OnDeletePackageCommand);

            this.cmdAdd = new DelegateCommand(this.OnAddCommand);
            this.cmdAddAll = new DelegateCommand(this.OnAddAllCommand);
            this.cmdRemove = new DelegateCommand(this.OnRemoveCommand);
            this.cmdRemoveAll = new DelegateCommand(this.OnRemoveAllCommand);

            this.cmdExport = new DelegateCommand(this.OnExportCommand);
            this.cmdImport = new DelegateCommand(this.OnImportCommand);

            cmdLoadPage = new DelegateCommand(OnLoadPageCommand);
        }

        /// <summary>
        /// Get File Name
        /// </summary>
        /// <returns></returns>
        private string GetExportFileName()
        {
            string filename = "";
            System.Windows.Forms.SaveFileDialog dialog = new System.Windows.Forms.SaveFileDialog();
            dialog.Title = "Save Export File";
            dialog.Filter = "zip files (*.zip)|*.*";
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                filename = dialog.FileName;
                String fileExt = "";
                fileExt = Path.GetExtension(filename);
                if (fileExt == "")
                {
                    filename = dialog.FileName + ".zip";
                }
                else
                {
                    string strname = fileExt.ToLower();
                    if (fileExt != ".zip")
                    {
                        return "";
                    }
                }
            }

            return filename;
        }

        /// <summary>
        /// Get Import File Name
        /// </summary>
        /// <returns></returns>
        private string GetImportFileName()
        {
            string filename = "";
            System.Windows.Forms.OpenFileDialog dialog = new System.Windows.Forms.OpenFileDialog();
            dialog.Title = "Open Import File";
            dialog.Filter = "zip files (*.zip)|*.*";
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                filename = dialog.FileName;
                String fileExt = "";
                fileExt = Path.GetExtension(filename);
                if (fileExt != ".zip")
                {
                    return "";
                }
            }

            return filename;
        }

        /// <summary>
        /// The IsDataValidToCopy
        /// </summary>
        /// <returns>The <see cref="bool"/></returns>
        private bool IsDataValidToCopy()
        {
            if (SelectSourcePackage == "")
            {
                MessageBoxView messagebox = new MessageBoxView("Source Package Name is empty! Please select Source Package Name!");
                messagebox.ShowDialog();
                return false;
            }

            if (SelectDestinationPackage == "")
            {
                MessageBoxView messagebox = new MessageBoxView("Destination Package Name is empty! Please select Destination Package Name!");
                messagebox.ShowDialog();
                return false;
            }

            if (SelectSourcePackage == SelectDestinationPackage)
            {
                MessageBoxView messagebox = new MessageBoxView("Source and Destination Package Name is the same! Please select different Source and Destination Package Name!");
                messagebox.ShowDialog();
                return false;
            }

            //MQ DEC19 prevent to overwrite the running package
            if (SelectDestinationPackage == m_sLoadedPkgName && RunTimeData.IsLotOpened())
            {
                MessageBoxView messagebox = new MessageBoxView("Cannot overwrite the running package! Please select another Destination Package to copy!");
                messagebox.ShowDialog();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Copy Motor speed
        /// </summary>
        /// <param name="Motorlist"></param>
        private void CopyMotorSpeed(IList<MotorDto> Motorlist)
        {
            List<string> MotorNameList = new List<string>();
            foreach (MotorDto mtr in Motorlist)
            {
                if (!MotorNameList.Exists(x => x == mtr.MotorName))
                {
                    MotorNameList.Add(mtr.MotorName);
                }
            }

            if (String.IsNullOrEmpty(SelectSourcePackage))
            {
                return;
            }

            if (String.IsNullOrEmpty(SelectDestinationPackage))
            {
                return;
            }

            MotorSpeedDto mtrspeed = new MotorSpeedDto();
            var sourceMotorSpeedList = pkgmotorspeedservice.FindSome("Package Name", SelectSourcePackage);
            var destMotorSpeedList = pkgmotorspeedservice.FindSome("Package Name", SelectDestinationPackage);
            foreach (MotorSpeedDto source in sourceMotorSpeedList)
            {
                foreach (MotorSpeedDto dest in destMotorSpeedList)
                {
                    if (dest.MotorName == source.MotorName)
                    {
                        foreach (string name in MotorNameList)
                        {
                            if (dest.MotorName == name)
                            {
                                mtrspeed = source;
                                mtrspeed.PackageName = dest.PackageName;
                                pkgmotorspeedservice.UpdateItem(mtrspeed, "Motor Name", "MotorName");
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Copy Motor Position
        /// </summary>
        /// <param name="Poslist"></param>
        private void CopyMotorPos(IList<MotorDto> Poslist)
        {
            if (String.IsNullOrEmpty(SelectSourcePackage))
            {
                return;
            }

            if (String.IsNullOrEmpty(SelectDestinationPackage))
            {
                return;
            }

            MotorPositionDto saveMotorPosDto = new MotorPositionDto();
            var sourcePkgMotorPosList = pkgMotorPosService.FindSome("Package Name", SelectSourcePackage);
            var destPkgMotorPosList = pkgMotorPosService.FindSome("Package Name", SelectDestinationPackage);
            foreach (MotorPositionDto source in sourcePkgMotorPosList)
            {
                foreach (MotorPositionDto dest in destPkgMotorPosList)
                {
                    if (dest.PositionName == source.PositionName)
                    {
                        foreach (MotorDto pos in Poslist)
                        {
                            if (dest.PositionName == pos.PositionName)
                            {
                                saveMotorPosDto = source;
                                saveMotorPosDto.PackageName = dest.PackageName;
                                pkgMotorPosService.UpdateItem(saveMotorPosDto, "Position Name", "PositionName");
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// The selectdeslist
        /// </summary>
        public List<string> selectdeslist = new List<string>();

        /// <summary>
        /// The GetModuleData
        /// </summary>
        /// <param name="moduleName"></param>
        /// <returns></returns>
        private IList<MotorDto> GetModuleData(string moduleName)
        {
            if (String.IsNullOrEmpty(moduleName))
            {
                return null;
            }

            return this.motorposservice.FindSome("Module Name", moduleName);
        }

        /// <summary>
        /// get selected module
        /// </summary>
        /// <returns></returns>
        private List<string> GetSelectedModule()
        {
            List<string> datalist = new List<string>();
            foreach (ModuleData data in ModuleList)
            {
                if (data.IsSelected)
                {
                    datalist.Add(data.Module);
                }
            }
            return datalist;
        }

        /// <summary>
        /// get module list and database
        /// </summary>
        private void UpdateModuleList()
        {
            List<ModuleData> moduleList = new List<ModuleData>();
            foreach (ModuleDto module in ModuleDtoList)
            {
                // not under exclusion, add to display
                moduleList.Add(new ModuleData(module.ModuleName));
            }
            ModuleList = new ObservableCollection<ModuleData>(moduleList);
        }

        /// <summary>
        /// Reset <see cref="PackageDataList"/> with updated <see cref="PackageInfoDto.PackageStatus"/> display
        /// </summary>
        private void UpdateSelectedPackageIndicator(string packageName)
        {
            if (packageName == null)
                return;

            var currSelectedPackage = PackageList.FirstOrDefault(x => x.SelectionStatus == SelectionStatus.UserSelected);
            if (currSelectedPackage != null)
                currSelectedPackage.SelectionStatus = SelectionStatus.UnSelected;

            var package = PackageList.FirstOrDefault(x => x.Name == packageName);
            package.SelectionStatus = package.SelectionStatus == SelectionStatus.Loaded ? SelectionStatus.Loaded : SelectionStatus.UserSelected;
        }

        /// <summary>
        /// Update Loaded Package Inidicator
        /// </summary>
        /// <param name="packageName"></param>
        private void UpdateLoadedPackageDisplay(string packageName)
        {
            //Sorting by LoadedRecipeName and follow the rest by ascending order
            this.PackageList = new ObservableCollection<PackageData>(PackageList.OrderBy((x => ((PackageData)x).PackageInfo.PackageName == packageName ? 0 : 1))
                                                                                .ThenBy(x => ((PackageData)x).PackageInfo.PackageName));

            //Reset Current LoadedRecipe
            foreach (var package in PackageList)
            {
                if (package.SelectionStatus == SelectionStatus.Loaded)
                    package.SelectionStatus = SelectionStatus.UnSelected;
            }

            var selectedRecipeData = PackageList.FirstOrDefault(x => x.Name == packageName);
            selectedRecipeData.SelectionStatus = SelectionStatus.Loaded;
        }

        /// <summary>
        /// update selected package to destination
        /// </summary>
        /// <returns>The <see cref="List{string}"/></returns>
        private List<string> GetDestinationNameList()
        {
            return new List<string>(DestinationNameList);
        }

        #endregion Private Methods

        #region Events & Delegates

        public event EventHandler IsActiveChanged;

        #endregion Events & Delegates
    }

    /// <summary>
    /// module data for list view
    /// </summary>
    public class ModuleData
    {
        #region Constructor & Destructor

        public ModuleData(string name = "")
        {
            Module = name;
            IsSelected = false;
        }

        #endregion Constructor & Destructor

        #region Public Properties

        public string Module { get; set; }

        public bool IsSelected { get; set; }

        #endregion Public Properties
    }
}
