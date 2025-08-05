namespace MitLib.Modules.PackagePage.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.PackageDatas;
    using MitLib.Infrastructure.PackageHandlers;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.Events;
    using MITUserAccounts;
    using Properties;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Linq;
    using System.Threading;
    using System.Windows.Input;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Models;
    using MitLib.Infrastructure.Logging;
    using nsPnPStnConfig;
    using MitLib.Infrastructure.PnPStnConfig;

    [Export]
    public class CassetteInfoMgmtViewModel : ViewModelBase, IHeaderInfoProvider<string>
    {
        private readonly IRegionManager regionManager;
        private readonly IEventAggregator eventAggregator;
        private readonly IMachineDataService<CassetteInfoDto> cassetteservice;
        private readonly IPackageHandler packageHandler;

        public IList<CassetteInfoDto> PList { get; private set; }
        private CassetteInfoDto _cassetteSelect = new CassetteInfoDto();
        private GUILogData guilog = new GUILogData("Saving Cassette Info Parameters", "Cassette Name");
        private PnPStnConfiguration pnpconfig = new PnPStnConfiguration();

        public ICommand cmdSave { get; set; }
        public ICommand cmdCancel { get; set; }
        public ICommand cmdAdd { get; set; }
        public ICommand cmdEdit { get; set; }
        public ICommand cmdCopy { get; set; }
        public ICommand cmdDelete { get; set; }

        private bool bEdit = false;
        private bool IsSoftLotEnd = false;

        public string HeaderInfo
        {
            get
            {
                return Resources.TabHeaderCassette;
            }
        }

        public string CassetteName
        {
            get { return this.GetValue(() => this.CassetteName); }
            set { this.SetValue(() => this.CassetteName, value); }
        }

        public bool IsCopyData
        {
            get { return this.GetValue(() => this.IsCopyData); }
            set { this.SetValue(() => this.IsCopyData, value); }
        }

        public int NoOfLoaderSlots
        {
            get { return this.GetValue(() => this.NoOfLoaderSlots); }
            set { this.SetValue(() => this.NoOfLoaderSlots, value); }
        }

        public int NoOfUnloaderSlots
        {
            get { return this.GetValue(() => this.NoOfUnloaderSlots); }
            set { this.SetValue(() => this.NoOfUnloaderSlots, value); }
        }

        public bool IsEnableData
        {
            get { return this.GetValue(() => this.IsEnableData); }
            set { this.SetValue(() => this.IsEnableData, value); }
        }

        public double LoaderSlotPitch
        {
            get { return this.GetValue(() => this.LoaderSlotPitch); }
            set
            {
                this.SetValue(() => this.LoaderSlotPitch, value);
                this.eventAggregator.GetEvent<LoaderSlotPitchChangedEvent>().Publish(value);
            }
        }

        public double UnloaderSlotPitch
        {
            get { return this.GetValue(() => this.UnloaderSlotPitch); }
            set
            {
                this.SetValue(() => this.UnloaderSlotPitch, value);
                this.eventAggregator.GetEvent<UnloaderSlotPitchChangedEvent>().Publish(value);
            }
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

        public bool IsEnableBtn
        {
            get { return this.GetValue(() => this.IsEnableBtn); }
            set { this.SetValue(() => this.IsEnableBtn, value); }
        }

        public bool IsSaveBtn
        {
            get { return this.GetValue(() => this.IsSaveBtn); }
            set { this.SetValue(() => this.IsSaveBtn, value); }
        }

        public bool IsLoaderUnloaderVisible
        {
            get { return this.GetValue(() => this.IsLoaderUnloaderVisible); }
            set { this.SetValue(() => this.IsLoaderUnloaderVisible, value); }
        }

        public ObservableCollection<CassetteInfoDto> CassetteList
        {
            get { return this.GetValue(() => this.CassetteList); }
            set { this.SetValue(() => this.CassetteList, value); }
        }

        public string GroupHeader
        {
            get { return this.GetValue(() => this.GroupHeader); }
            set { this.SetValue(() => this.GroupHeader, value); }
        }

        [ImportingConstructor]
        public CassetteInfoMgmtViewModel(IRegionManager _regionManager, IEventAggregator _eventAggregator,
            IMachineDataService<CassetteInfoDto> _cassetteservice,
            IPackageHandler _packageHandler)
        {
            this.cassetteservice = _cassetteservice;
            this.eventAggregator = _eventAggregator;
            this.regionManager = _regionManager;
            packageHandler = _packageHandler;

            this.eventAggregator.GetEvent<EndLotCompletedEvent>().Subscribe(OnEndLotCompleted, ThreadOption.UIThread);
            this.cmdSave = new DelegateCommand(this.OnSaveCommand);
            this.cmdCancel = new DelegateCommand(this.OnCancelCommand);
            this.cmdAdd = new DelegateCommand(this.OnAddCommand);
            this.cmdEdit = new DelegateCommand(this.OnEditCommand);
            this.cmdCopy = new DelegateCommand(this.OnCopyCommand);
            this.cmdDelete = new DelegateCommand(this.OnDeleteCommand);

            UpdateComboBoxList();
            UpdateCassetteList();

            IsEnableData = false;
            IsCopyData = false;
            IsEnableBtn = true;
            IsSaveBtn = false;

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

        private void UpdateCassetteList()
        {
            string cassettename = "";
            PList = this.cassetteservice.FindAll();
            if (_cassetteSelect != null)
            {
                cassettename = _cassetteSelect.CassetteName;
            }
            UpdateCassetteDisplay(cassettename);
        }

        private void UpdateCassetteDisplay(string strname)
        {
            foreach (CassetteInfoDto cassette in PList)
            {
                cassette.CassetteStatus = cassette.CassetteName == strname ? IOStatus.On : IOStatus.Off;
            }

            this.CassetteList = new ObservableCollection<CassetteInfoDto>(PList);
        }

        public CassetteInfoDto CassetteSelected
        {
            get
            {
                return this.GetValue(() => this.CassetteSelected);
            }

            set
            {
                this.SetValue(() => this.CassetteSelected, value);
                if (value != null)
                {
                    _cassetteSelect = value;
                    UpdateCassetteData(value);
                    UpdateCassetteList();
                }
            }
        }

        private void UpdateCassetteData(CassetteInfoDto data)
        {
            if (data != null)
            {
                UpdateCassetteInfo(data);
                GroupHeader = data.CassetteName;
            }
        }

        private void UpdateCassetteInfo(CassetteInfoDto data)
        {
            if (data == null)
            {
                return;
            }

            CassetteName = data.CassetteName;

            NoOfLoaderSlots = data.NumLoaderSlot;
            NoOfUnloaderSlots = data.NumUnloaderSlot;
            LoaderSlotPitch = data.LoaderSlotPitch;
            UnloaderSlotPitch = data.UnloaderSlotPitch;
            eventAggregator.GetEvent<LoaderSlotPitchChangedEvent>().Publish(LoaderSlotPitch);
            UpdateLoaderOrientationListIndex(data.LoaderStartFromTop);
            UpdateUnloaderOrientationListIndex(data.UnloaderStartFromTop);
        }

        private void UpdateLoaderOrientationListIndex(string size)
        {
            LoaderOrientationListIndex = 0;
            if (LoaderStartFromTopList.Count != 0)
            {
                for (int i = 0; i < LoaderStartFromTopList.Count; i++)
                {
                    if (size == LoaderStartFromTopList[i])
                    {
                        break;
                    }
                    LoaderOrientationListIndex++;
                }
                if (LoaderOrientationListIndex == LoaderStartFromTopList.Count)
                {
                    LoaderOrientationListIndex = 0;
                }
            }
        }

        private void UpdateUnloaderOrientationListIndex(string size)
        {
            UnloaderOrientationListIndex = 0;
            if (UnloaderStartFromTopList.Count != 0)
            {
                for (int i = 0; i < UnloaderStartFromTopList.Count; i++)
                {
                    if (size == UnloaderStartFromTopList[i])
                    {
                        break;
                    }
                    UnloaderOrientationListIndex++;
                }
                if (UnloaderOrientationListIndex == UnloaderStartFromTopList.Count)
                {
                    UnloaderOrientationListIndex = 0;
                }
            }
        }

        private void OnEndLotCompleted(bool bSoftLotEnd)
        {
            IsSoftLotEnd = bSoftLotEnd;
        }

        public void OnSaveCommand()
        {
            if (NoOfLoaderSlots > 20 || NoOfLoaderSlots < 0 || NoOfUnloaderSlots > 20 || NoOfUnloaderSlots < 0)
            {
                MessageBoxView msgBox = new MessageBoxView("Loader Unloader Slot Must be between 0 - 20.");
                msgBox.ShowDialog();
                return;
            }

            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView("Confirm to save New Cassette Data?");
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }
            OnSaveCassette();
            UpdateCassetteList();
            ButtonEnable(true);
        }

        private void OnSaveCassette()
        {
            string msg = "";

            if (!bEdit)
            {
                if (CassetteName == "")
                {
                    MessageBoxView msgbox = new MessageBoxView("Cassette name is empty!, Please key in New cassette name.");
                    msgbox.ShowDialog();
                    return;
                }

                foreach (CassetteInfoDto cassette in PList)
                {
                    if (cassette.CassetteName == CassetteName)
                    {
                        MessageBoxView msgbox = new MessageBoxView("Cassette name has already exist!, Please key in New cassette name.");
                        msgbox.ShowDialog();
                        return;
                    }
                }
            }
            CassetteInfoDto SaveCassette = new CassetteInfoDto();

            SaveCassette.CassetteName = CassetteName;
            SaveCassette.NumLoaderSlot = NoOfLoaderSlots;
            SaveCassette.LoaderSlotPitch = LoaderSlotPitch;
            SaveCassette.LoaderStartFromTop = SelectedLoaderOrientation;

            SaveCassette.NumUnloaderSlot = NoOfUnloaderSlots;
            SaveCassette.UnloaderSlotPitch = UnloaderSlotPitch;
            SaveCassette.UnloaderStartFromTop = SelectedUnloaderOrientation;
           
            int ret = 0;
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
            {
                if (!bEdit)
                {
                    ret = this.cassetteservice.AddItem(SaveCassette);
                }
                else
                {
                    ret = this.cassetteservice.Update(SaveCassette);

                    guilog.LogDifferences(_cassetteSelect, SaveCassette);
                    this.Log().InfoFormat("Successful to Save Cassette Data [{0}] at Cassette Info Page!", _cassetteSelect.CassetteName);
                }
            }

            // apply to all packages using the same cassette name type
            UpdateToPkgInfoDb();

            PackageData loadedPkg = (PackageData)packageHandler.GetPackageData();
            if (CassetteName == loadedPkg.PackageInfo.CassetteName)
            {
                // refresh current running package
                this.eventAggregator.GetEvent<WritePackageInfoEvent>().Publish(loadedPkg.Name);
                this.eventAggregator.GetEvent<SaveCalculatedMotorPositionEvent>().Publish(new Tuple<string, int>(loadedPkg.Name, (int)ModdulesDotH.Modules.MODULE_LOADER));
                this.eventAggregator.GetEvent<SaveCalculatedMotorPositionEvent>().Publish(new Tuple<string, int>(loadedPkg.Name, (int)ModdulesDotH.Modules.MODULE_UNLOADER));
                this.eventAggregator.GetEvent<LoaderSlotsChangedEvent>().Publish(NoOfLoaderSlots);
                this.eventAggregator.GetEvent<UnloaderSlotsChangedEvent>().Publish(NoOfUnloaderSlots);

                // trigger CRun::InitParameters()
                this.eventAggregator.GetEvent<InitParametersEvent>().Publish(0);
            }

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;

            string tempdata = bEdit ? "Save" : "Add";
            bEdit = false;
            if (ret == 0)
            {
                msg = String.Format(" Fail to {0} cassette data {1}!", tempdata, SaveCassette.CassetteName);
            }
            else
            {
                msg = String.Format(" Successful to {0} cassette data {1}!", tempdata, SaveCassette.CassetteName);
            }
            MessageBoxView messagebox1 = new MessageBoxView(msg);
            messagebox1.ShowDialog();
        }

        private void UpdateToPkgInfoDb()
        {
            var cassNameColumnName = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(PackageInfo)
                                            .GetProperty("CassetteName"), typeof(ColumnAttribute))).Name;

            var somePackages = packageHandler.GetSomePackage(cassNameColumnName, CassetteName);

            foreach (var item in somePackages)
            {
                PackageData pkg = (PackageData)item;

                // apply changes to related package
                pkg.PackageInfo.NumLoaderSlot = NoOfLoaderSlots;
                pkg.PackageInfo.LoaderSlotPitch = LoaderSlotPitch;
                pkg.PackageInfo.LoaderStartFromTop = SelectedLoaderOrientation;

                pkg.PackageInfo.NumUnloaderSlot = NoOfUnloaderSlots;
                pkg.PackageInfo.UnloaderSlotPitch = UnloaderSlotPitch;
                pkg.PackageInfo.UnloaderStartFromTop = SelectedUnloaderOrientation;
               
                // write to db
                packageHandler.UpdatePackage(pkg);
            }
        }

        public void OnCancelCommand()
        {
            UpdateCassetteInfo(_cassetteSelect);
            ButtonEnable(true);
        }

        public void OnAddCommand()
        {
            bEdit = false;
            ButtonEnable(false);
        }

        public void OnEditCommand()
        {
            if ((_cassetteSelect == null) || (_cassetteSelect.CassetteName == null) || (CassetteName == "") || (CassetteName == null))
            {
                MessageBoxView messagebox = new MessageBoxView("Please Select Cassette name from list to edit!");
                messagebox.ShowDialog();
                return;
            }
            PackageData loadedPkg = (PackageData)packageHandler.GetPackageData();
            if (_cassetteSelect.CassetteName == loadedPkg.PackageInfo.CassetteName)
            {
                if (IsSoftLotEnd || RunTimeData.IsLotOpened())
                {
                    MessageBoxView messagebox = new MessageBoxView(" Can not edit the Loaded Package Cassette Data.\n Please Select Other Cassette name from list to edit!");
                    messagebox.ShowDialog();
                    return;
                }
            }
            bEdit = true;
            ButtonEnable(false);
            IsCopyData = false;
            IsEnableData = true;
        }

        public void OnCopyCommand()
        {
            ButtonEnable(false);
            CassetteName = "";
            IsCopyData = true;
            IsEnableData = false;
        }

        private void ButtonEnable(bool bEnable)
        {
            IsEnableBtn = bEnable;
            IsSaveBtn = !bEnable;
            IsCopyData = !bEnable;
            IsEnableData = !bEnable;
        }

        public void OnDeleteCommand()
        {
            if (_cassetteSelect == null)
            {
                MessageBoxView messagebox = new MessageBoxView("Please Select Cassette name from list to delete!");
                messagebox.ShowDialog();
                return;
            }
            PackageData loadedPkg = (PackageData)packageHandler.GetPackageData();

            if (_cassetteSelect.CassetteName == "Default")
            {
                MessageBoxView messagebox = new MessageBoxView(" Can not delete the 'Default' Cassette Data.\n Please Select Other Cassette name from list to delete!");
                messagebox.ShowDialog();
                return;
            }

            if (_cassetteSelect.CassetteName == loadedPkg.PackageInfo.CassetteName)
            {
                MessageBoxView messagebox = new MessageBoxView(" Can not delete the Loaded Package Cassette Data.\n Please Select Other Cassette name from list to delete!");
                messagebox.ShowDialog();
                return;
            }
            string msg = String.Format("Confirm to delete [{0}]?", _cassetteSelect.CassetteName);
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(msg);
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }
            if (_cassetteSelect.CassetteName == "")
            {
                MessageBoxView msgbox = new MessageBoxView("Cassette name is empty!, Please cassette name to delete.");
                msgbox.ShowDialog();
                return;
            }
            int ret = 0;

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
            {
                ret = this.cassetteservice.Delete("Cassette Name", _cassetteSelect.CassetteName);
            }
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;

            if (ret == 0)
            {
                msg = String.Format(" Fail to delete cassette data {0}!", _cassetteSelect.CassetteName);
            }
            else
            {
                msg = String.Format(" Successful to delete cassette data {0}!", _cassetteSelect.CassetteName);
            }
            MessageBoxView messagebox1 = new MessageBoxView(msg);
            messagebox1.ShowDialog();
            UpdateCassetteList();
            ResetCassetteInfo();
            _cassetteSelect = null;
        }

        private void ResetCassetteInfo()
        {
            CassetteName = "";
            NoOfLoaderSlots = 0;
            NoOfUnloaderSlots = 0;

            LoaderSlotPitch = 0;
            UnloaderSlotPitch = 0;

            UpdateLoaderOrientationListIndex("Yes");
            UpdateUnloaderOrientationListIndex("Yes");
        }
    }
}