namespace MitLib.Modules.PackagePage.ViewModels
{
    using Infrastructure.Models;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.PackageDatas;
    using MitLib.Infrastructure.PackageHandlers;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.Events;
    using Properties;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Linq;
    using System.Threading;
    using System.Windows.Input;
    using MitLib.Infrastructure.Logging;
    using System.Reflection;
    using nsPnPStnConfig;
    using MitLib.Infrastructure.PnPStnConfig;

    [Export]
    public class CassetteInfoViewModel : ViewModelBase, IHeaderInfoProvider<string>
    {
        private readonly IPackageHandler packageHandler;
        private readonly IMachineDataService<CassetteInfoDto> cassetteService;
        private readonly IEventAggregator eventAggregator;
        private readonly IRegionManager regionManager;

        private PackageData selectedPackage;
        private PackageData pkgB4Update = new PackageData();
        private IList<CassetteInfoDto> cassetteinfoList = new List<CassetteInfoDto>();
        private GUILogData guilog = new GUILogData("Saving Device Parameters", "Package Name");
        private PnPStnConfiguration pnpconfig = new PnPStnConfiguration();

        public ICommand cmdUndo { get; set; }
        public ICommand cmdSave { get; set; }
        public ICommand cmdExit { get; set; }
        public ICommand CmdOnPageLoad { get; set; }

        public ObservableCollection<string> CassetteNameList
        {
            get { return this.GetValue(() => this.CassetteNameList); }
            set { this.SetValue(() => this.CassetteNameList, value); }
        }

        public string SelectedCassetteName
        {
            get
            {
                return this.GetValue(() => this.SelectedCassetteName);
            }

            set
            {
                this.SetValue(() => this.SelectedCassetteName, value);
                UpdateCassetteNameChange(value);
            }
        }

        public int NoOfLoaderSlots
        {
            get { return this.GetValue(() => this.NoOfLoaderSlots); }
            set
            {
                this.SetValue(() => this.NoOfLoaderSlots, value);
                this.eventAggregator.GetEvent<LoaderSlotsChangedEvent>().Publish(value);
            }
        }

        public int NoOfUnloaderSlots
        {
            get { return this.GetValue(() => this.NoOfUnloaderSlots); }
            set
            {
                this.SetValue(() => this.NoOfUnloaderSlots, value);
                this.eventAggregator.GetEvent<UnloaderSlotsChangedEvent>().Publish(value);
            }
        }

        public bool IsEnableData
        {
            get { return this.GetValue(() => this.IsEnableData); }
            set { this.SetValue(() => this.IsEnableData, value); }
        }

        public double LoaderSlotPitch
        {
            get { return this.GetValue(() => this.LoaderSlotPitch); }
            set { this.SetValue(() => this.LoaderSlotPitch, value); }
        }

        public double UnloaderSlotPitch
        {
            get { return this.GetValue(() => this.UnloaderSlotPitch); }
            set { this.SetValue(() => this.UnloaderSlotPitch, value); }
        }

        public List<string> LoaderStartFromTopList
        {
            get { return this.GetValue(() => this.LoaderStartFromTopList); }
            set { this.SetValue(() => this.LoaderStartFromTopList, value); }
        }

        public List<string> UnloaderStartFromTopList
        {
            get { return this.GetValue(() => this.UnloaderStartFromTopList); }
            set { this.SetValue(() => this.UnloaderStartFromTopList, value); }
        }

        public string SelectedLoaderOrientation
        {
            get { return this.GetValue(() => this.SelectedLoaderOrientation); }
            set { this.SetValue(() => this.SelectedLoaderOrientation, value); }
        }

        public string SelectedUnloaderOrientation
        {
            get { return this.GetValue(() => this.SelectedUnloaderOrientation); }
            set { this.SetValue(() => this.SelectedUnloaderOrientation, value); }
        }

        public int LoaderOrientationListIndex
        {
            get { return this.GetValue(() => this.LoaderOrientationListIndex); }
            set { this.SetValue(() => this.LoaderOrientationListIndex, value); }
        }

        public int UnloaderOrientationListIndex
        {
            get { return this.GetValue(() => this.UnloaderOrientationListIndex); }
            set { this.SetValue(() => this.UnloaderOrientationListIndex, value); }
        }

        public string GroupHeader
        {
            get { return this.GetValue(() => this.GroupHeader); }
            set { this.SetValue(() => this.GroupHeader, value); }
        }

        public bool IsLoaderUnloaderVisible
        {
            get { return this.GetValue(() => this.IsLoaderUnloaderVisible); }
            set { this.SetValue(() => this.IsLoaderUnloaderVisible, value); }
        }

        public string HeaderInfo
        {
            get
            {
                return Resources.TabHeaderCassette;
            }
        }

        public bool IsDataValid
        {
            get { return GetValue(() => IsDataValid); }
            set { SetValue(() => IsDataValid, value); }
        }

        [ImportingConstructor]
        public CassetteInfoViewModel(IRegionManager _regionManager, IEventAggregator _eventAggregator,
             IMachineDataService<CassetteInfoDto> _cassetteservice
            , IPackageHandler _packageHandler)
        {
            packageHandler = _packageHandler;
            this.cassetteService = _cassetteservice;
            this.eventAggregator = _eventAggregator;
            this.regionManager = _regionManager;

            eventAggregator.GetEvent<DataLogLoadedPackageDisplayEvent>().Subscribe(OnDataLogLoadedPackageDisplay, ThreadOption.UIThread);
            eventAggregator.GetEvent<SelectedPackageEditRequestEvent>().Subscribe(OnSelectedPackageEditRequest, ThreadOption.UIThread);

            cmdUndo = new DelegateCommand(this.OnUndoCommand);
            cmdSave = new DelegateCommand(this.OnSaveCommand);
            cmdExit = new DelegateCommand(this.OnExitCommand);
            CmdOnPageLoad = new DelegateCommand(OnPageLoad);
            UpdateComboBoxList();

            IsEnableData = false;
            IsDataValid = true;

            if (!pnpconfig.isEnable(nsPnPStnConfig.ePnPStn.e3D))
                IsLoaderUnloaderVisible = false;
            else
                IsLoaderUnloaderVisible = true;
        }

        private void UpdateComboBoxList()
        {
            LoaderOrientationListIndex = 0;
            LoaderStartFromTopList = new List<string>() { "No", "Yes" };

            UnloaderOrientationListIndex = 0;
            UnloaderStartFromTopList = new List<string>() { "No", "Yes" };
        }

        private void OnDataLogLoadedPackageDisplay(object dataPackageObj)
        {
            OnSelectedPackageEditRequest(dataPackageObj);
        }

        private void OnSelectedPackageEditRequest(object selectedPackageObj)
        {
            var selectedpackage = selectedPackageObj as PackageData;
            
            selectedPackage = selectedpackage;
            pkgB4Update = selectedPackage.DeepCopy();
          
            UpdateCassetteNameList();
            UpdateCassetteInfo(selectedPackage.PackageInfo);
      
            GroupHeader = HeaderInfo + "[ " + selectedpackage.Name + "]";
        }

        private void UpdateCassetteNameList()
        {
            cassetteinfoList = cassetteService.FindAll().ToList();
            CassetteNameList = new ObservableCollection<string>(cassetteinfoList.Select(info => info.CassetteName).ToList());
        }

        private void UpdateCassetteInfo(PackageInfo pkgdata)
        {
            SelectedCassetteName = pkgdata.CassetteName;
            NoOfLoaderSlots = pkgdata.NumLoaderSlot;
            LoaderSlotPitch = pkgdata.LoaderSlotPitch;
            SelectedLoaderOrientation = pkgdata.LoaderStartFromTop;

            NoOfUnloaderSlots = pkgdata.NumUnloaderSlot;
            UnloaderSlotPitch = pkgdata.UnloaderSlotPitch;
            SelectedUnloaderOrientation = pkgdata.UnloaderStartFromTop;
        }

        private void UpdateCassetteNameChange(string cassettename)
        {
            foreach (CassetteInfoDto data in cassetteinfoList)
            {
                if (cassettename == data.CassetteName)
                {
                    NoOfLoaderSlots = data.NumLoaderSlot;
                    NoOfUnloaderSlots = data.NumUnloaderSlot;
                    LoaderSlotPitch = data.LoaderSlotPitch;
                    UnloaderSlotPitch = data.UnloaderSlotPitch;
                    SelectedLoaderOrientation = data.LoaderStartFromTop;
                    SelectedUnloaderOrientation = data.UnloaderStartFromTop;
                }
            }
        }

        private void OnUndoCommand()
        {
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView("Confirm to undo changes?");
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }
            OnUndoPackage();
        }

        private void OnUndoPackage()
        {
            UpdateCassetteInfo(selectedPackage.PackageInfo);
        }

        private void OnSaveCommand()
        {
            if (RunTimeData.IsLotOpened())
            {
                if (selectedPackage.Name == ((PackageData)packageHandler.GetPackageData()).Name)
                {
                    MessageBoxView msgBox = new MessageBoxView("Can not modify current loaded package.");
                    msgBox.ShowDialog();
                    return;
                }
            }



            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView("Confirm to save changes?");
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
            {
                OnSavePackage();

                // update to db
                packageHandler.UpdatePackage(selectedPackage);

                this.Log().InfoFormat("Successful to Save Package Data [{0}] at Cassette Info Page.", selectedPackage.PackageInfo.PackageName);

                // publish to runtime.Ini if current running package
                bool writeRuntimeIni = (selectedPackage.Name == ((PackageData)packageHandler.GetPackageData()).Name);

                if (writeRuntimeIni)
                {
                    // write to ini
                    this.eventAggregator.GetEvent<WritePackageInfoEvent>().Publish(selectedPackage.Name);
                    this.eventAggregator.GetEvent<SaveCalculatedMotorPositionEvent>().Publish(new Tuple<string, int>(selectedPackage.Name, (int)ModdulesDotH.Modules.MODULE_LOADER));
                    // trigger CRun::InitParameters()
                    this.eventAggregator.GetEvent<InitParametersEvent>().Publish(0);
                }
            }
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
        }

        private void OnSavePackage()
        {
            selectedPackage.PackageInfo.CassetteName = SelectedCassetteName;
            selectedPackage.PackageInfo.NumLoaderSlot = NoOfLoaderSlots;
            selectedPackage.PackageInfo.LoaderSlotPitch = LoaderSlotPitch;
            selectedPackage.PackageInfo.LoaderStartFromTop = SelectedLoaderOrientation;

            selectedPackage.PackageInfo.NumUnloaderSlot = NoOfUnloaderSlots;
            selectedPackage.PackageInfo.UnloaderSlotPitch = UnloaderSlotPitch;
            selectedPackage.PackageInfo.UnloaderStartFromTop = SelectedUnloaderOrientation;

            CassetteInfoDto cassettedata = new CassetteInfoDto();

            cassettedata.CassetteName = SelectedCassetteName;
            cassettedata.NumLoaderSlot = NoOfLoaderSlots;
            cassettedata.LoaderSlotPitch = LoaderSlotPitch;
            cassettedata.LoaderStartFromTop = SelectedLoaderOrientation;

            cassettedata.NumUnloaderSlot = NoOfUnloaderSlots;
            cassettedata.UnloaderSlotPitch = UnloaderSlotPitch;
            cassettedata.UnloaderStartFromTop = SelectedUnloaderOrientation;

            if (!packageHandler.UpdatePackage(selectedPackage))
            {
                string msg = String.Format("Fail to save package data {0}!", selectedPackage.Name);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
            }

            guilog.LogDifferences(pkgB4Update.PackageInfo, selectedPackage.PackageInfo);
        }

        private void OnExitCommand()
        {
            OnUndoPackage();
            this.regionManager.RequestNavigate(RegionNames.PackageMainViewRegion, new Uri("PackageMgmtView", UriKind.Relative));
        }

        private void OnPageLoad()
        {
            UpdateCassetteNameList();

            UpdateCassetteInfo(selectedPackage.PackageInfo);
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
    }
}
