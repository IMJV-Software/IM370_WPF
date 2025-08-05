namespace MitLib.Modules.PackagePage.ViewModels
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
    using MitLib.Infrastructure.PackageHandlers;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.Events;
    using MitLib.Utility.IniFiles;
    using Properties;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Windows.Input;
    using MitLib.InfrastructureModules.DataConversion;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.Models;
    using nsPnPStnConfig;
    using MitLib.Infrastructure.PnPStnConfig;

    [Export]
    public class LoaderUnloaderModuleViewModel : ViewModelBase, IHeaderInfoProvider<string>
    {
        private readonly IPackageHandler packageHandler;
        private readonly IEventAggregator eventAggregator;
        private readonly IRegionManager regionManager;

        private IniFile m_configIniFile = new IniFile(IniConstData.CONFIG_INI);

        private PackageData selectedPackage;
        private PackageData pkgB4Update = new PackageData();
        private GUILogData guilog = new GUILogData("Saving Process Parameters", "Package Name");
        private PnPStnConfiguration pnpconfig = new PnPStnConfiguration();

        public ICommand FullLoaderSlot { get; set; }
        public ICommand FullUnloaderSlot { get; set; }
        public ICommand cmdUndo { get; set; }
        public ICommand cmdSave { get; set; }
        public ICommand cmdExit { get; set; }

        private void AssignLoaderEvents()
        {
            this.eventAggregator.GetEvent<LoaderSlotsChangedEvent>().Subscribe(OnLoaderSlotsChanged);
        }

        private void OnLoaderSlotsChanged(int noOfLoaderSlots)
        {
            NoOfLoaderSlots = noOfLoaderSlots;
            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, "Number of Loader Slot", NoOfLoaderSlots.ToString());
        }

        public int NoOfLoaderSlots
        {
            get { return this.GetValue(() => this.NoOfLoaderSlots); }
            set { this.SetValue(() => this.NoOfLoaderSlots, value); }
        }

        private void AssignUnloaderEvents()
        {
            this.eventAggregator.GetEvent<UnloaderSlotsChangedEvent>().Subscribe(OnUnloaderSlotsChanged);
        }

        private void OnUnloaderSlotsChanged(int noOfUnloaderSlots)
        {
            NoOfUnloaderSlots = noOfUnloaderSlots;
            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, "Number of Unloader Slot", NoOfUnloaderSlots.ToString());
        }

        public int NoOfUnloaderSlots
        {
            get { return this.GetValue(() => this.NoOfUnloaderSlots); }
            set { this.SetValue(() => this.NoOfUnloaderSlots, value); }
        }

        public string GroupHeader
        {
            get { return this.GetValue(() => this.GroupHeader); }
            set { this.SetValue(() => this.GroupHeader, value); }
        }

        public string HeaderInfo
        {
            get
            {
                return "Loader/Unloader";
            }
        }

        public int LoaderPinchWheelMotorOffDwell
        {
            get { return GetValue(() => LoaderPinchWheelMotorOffDwell); }
            set { SetValue(() => LoaderPinchWheelMotorOffDwell, value, false); }
        }

        public int LoaderXFrontDwell
        {
            get { return GetValue(() => LoaderXFrontDwell); }
            set { SetValue(() => LoaderXFrontDwell, value, false); }
        }

        public int LoaderXBackDwell
        {
            get { return GetValue(() => LoaderXBackDwell); }
            set { SetValue(() => LoaderXBackDwell, value, false); }
        }

        public int LoaderGripperCloseDwell
        {
            get { return GetValue(() => LoaderGripperCloseDwell); }
            set { SetValue(() => LoaderGripperCloseDwell, value, false); }
        }

        public int LoaderGripperOpenDwell
        {
            get { return GetValue(() => LoaderGripperOpenDwell); }
            set { SetValue(() => LoaderGripperOpenDwell, value, false); }
        }

        public int LoaderKickerRetractDwell
        {
            get { return GetValue(() => LoaderKickerRetractDwell); }
            set { SetValue(() => LoaderKickerRetractDwell, value, false); }
        }

        public int LoaderKickerExtendDwell
        {
            get { return GetValue(() => LoaderKickerExtendDwell); }
            set { SetValue(() => LoaderKickerExtendDwell, value, false); }
        }

        public int LoaderTopConveyorOnDwell
        {
            get { return GetValue(() => LoaderTopConveyorOnDwell); }
            set { SetValue(() => LoaderTopConveyorOnDwell, value, false); }
        }

        public int LoaderBottomConveyorOnDwell
        {
            get { return GetValue(() => LoaderBottomConveyorOnDwell); }
            set { SetValue(() => LoaderBottomConveyorOnDwell, value, false); }
        }

        public double LoaderLoading1Offset
        {
            get { return this.GetValue(() => LoaderLoading1Offset); }
            set { this.SetValue(() => LoaderLoading1Offset, value, false); }
        }

        public double LoaderLoading2Offset
        {
            get { return this.GetValue(() => LoaderLoading2Offset); }
            set { this.SetValue(() => LoaderLoading2Offset, value, false); }
        }

        public double LoaderUnloadingOffset
        {
            get { return this.GetValue(() => LoaderUnloadingOffset); }
            set { this.SetValue(() => LoaderUnloadingOffset, value, false); }
        }

        public int UnloaderPinchWheelMotorOffDwell
        {
            get { return GetValue(() => UnloaderPinchWheelMotorOffDwell); }
            set { SetValue(() => UnloaderPinchWheelMotorOffDwell, value, false); }
        }

        public int UnloaderXFrontDwell
        {
            get { return GetValue(() => UnloaderXFrontDwell); }
            set { SetValue(() => UnloaderXFrontDwell, value, false); }
        }

        public int UnloaderXBackDwell
        {
            get { return GetValue(() => UnloaderXBackDwell); }
            set { SetValue(() => UnloaderXBackDwell, value, false); }
        }

        public int UnloaderGripperCloseDwell
        {
            get { return GetValue(() => UnloaderGripperCloseDwell); }
            set { SetValue(() => UnloaderGripperCloseDwell, value, false); }
        }

        public int UnloaderGripperOpenDwell
        {
            get { return GetValue(() => UnloaderGripperOpenDwell); }
            set { SetValue(() => UnloaderGripperOpenDwell, value, false); }
        }

        public int UnloaderKickerRetractDwell
        {
            get { return GetValue(() => UnloaderKickerRetractDwell); }
            set { SetValue(() => UnloaderKickerRetractDwell, value, false); }
        }

        public int UnloaderKickerExtendDwell
        {
            get { return GetValue(() => UnloaderKickerExtendDwell); }
            set { SetValue(() => UnloaderKickerExtendDwell, value, false); }
        }

        public int UnloaderTopConveyorOnDwell
        {
            get { return GetValue(() => UnloaderTopConveyorOnDwell); }
            set { SetValue(() => UnloaderTopConveyorOnDwell, value, false); }
        }

        public int UnloaderBottomConveyorOnDwell
        {
            get { return GetValue(() => UnloaderBottomConveyorOnDwell); }
            set { SetValue(() => UnloaderBottomConveyorOnDwell, value, false); }
        }

        public double UnloaderLoading1Offset
        {
            get { return this.GetValue(() => UnloaderLoading1Offset); }
            set { this.SetValue(() => UnloaderLoading1Offset, value, false); }
        }

        public double UnloaderLoading2Offset
        {
            get { return this.GetValue(() => UnloaderLoading2Offset); }
            set { this.SetValue(() => UnloaderLoading2Offset, value, false); }
        }

        public double UnloaderUnloadingOffset
        {
            get { return this.GetValue(() => UnloaderUnloadingOffset); }
            set { this.SetValue(() => UnloaderUnloadingOffset, value, false); }
        }

        public bool LoaderSlot1
        {
            get { return this.GetValue(() => LoaderSlot1); }
            set { this.SetValue(() => LoaderSlot1, value, false); }
        }

        public bool LoaderSlot2
        {
            get { return this.GetValue(() => LoaderSlot2); }
            set { this.SetValue(() => LoaderSlot2, value, false); }
        }

        public bool LoaderSlot3
        {
            get { return this.GetValue(() => LoaderSlot3); }
            set { this.SetValue(() => LoaderSlot3, value, false); }
        }

        public bool LoaderSlot4
        {
            get { return this.GetValue(() => LoaderSlot4); }
            set { this.SetValue(() => LoaderSlot4, value, false); }
        }

        public bool LoaderSlot5
        {
            get { return this.GetValue(() => LoaderSlot5); }
            set { this.SetValue(() => LoaderSlot5, value, false); }
        }

        public bool LoaderSlot6
        {
            get { return this.GetValue(() => LoaderSlot6); }
            set { this.SetValue(() => LoaderSlot6, value, false); }
        }

        public bool LoaderSlot7
        {
            get { return this.GetValue(() => LoaderSlot7); }
            set { this.SetValue(() => LoaderSlot7, value, false); }
        }

        public bool LoaderSlot8
        {
            get { return this.GetValue(() => LoaderSlot8); }
            set { this.SetValue(() => LoaderSlot8, value, false); }
        }

        public bool LoaderSlot9
        {
            get { return this.GetValue(() => LoaderSlot9); }
            set { this.SetValue(() => LoaderSlot9, value, false); }
        }

        public bool LoaderSlot10
        {
            get { return this.GetValue(() => LoaderSlot10); }
            set { this.SetValue(() => LoaderSlot10, value, false); }
        }

        public bool LoaderSlot11
        {
            get { return this.GetValue(() => LoaderSlot11); }
            set { this.SetValue(() => LoaderSlot11, value, false); }
        }

        public bool LoaderSlot12
        {
            get { return this.GetValue(() => LoaderSlot12); }
            set { this.SetValue(() => LoaderSlot12, value, false); }
        }

        public bool LoaderSlot13
        {
            get { return this.GetValue(() => LoaderSlot13); }
            set { this.SetValue(() => LoaderSlot13, value, false); }
        }

        public bool LoaderSlot14
        {
            get { return this.GetValue(() => LoaderSlot14); }
            set { this.SetValue(() => LoaderSlot14, value, false); }
        }

        public bool LoaderSlot15
        {
            get { return this.GetValue(() => LoaderSlot15); }
            set { this.SetValue(() => LoaderSlot15, value, false); }
        }

        public bool LoaderSlot16
        {
            get { return this.GetValue(() => LoaderSlot16); }
            set { this.SetValue(() => LoaderSlot16, value, false); }
        }

        public bool LoaderSlot17
        {
            get { return this.GetValue(() => LoaderSlot17); }
            set { this.SetValue(() => LoaderSlot17, value, false); }
        }

        public bool LoaderSlot18
        {
            get { return this.GetValue(() => LoaderSlot18); }
            set { this.SetValue(() => LoaderSlot18, value, false); }
        }

        public bool LoaderSlot19
        {
            get { return this.GetValue(() => LoaderSlot19); }
            set { this.SetValue(() => LoaderSlot19, value, false); }
        }

        public bool LoaderSlot20
        {
            get { return this.GetValue(() => LoaderSlot20); }
            set { this.SetValue(() => LoaderSlot20, value, false); }
        }

        public bool UnloaderSlot1
        {
            get { return this.GetValue(() => UnloaderSlot1); }
            set { this.SetValue(() => UnloaderSlot1, value, false); }
        }

        public bool UnloaderSlot2
        {
            get { return this.GetValue(() => UnloaderSlot2); }
            set { this.SetValue(() => UnloaderSlot2, value, false); }
        }

        public bool UnloaderSlot3
        {
            get { return this.GetValue(() => UnloaderSlot3); }
            set { this.SetValue(() => UnloaderSlot3, value, false); }
        }

        public bool UnloaderSlot4
        {
            get { return this.GetValue(() => UnloaderSlot4); }
            set { this.SetValue(() => UnloaderSlot4, value, false); }
        }

        public bool UnloaderSlot5
        {
            get { return this.GetValue(() => UnloaderSlot5); }
            set { this.SetValue(() => UnloaderSlot5, value, false); }
        }

        public bool UnloaderSlot6
        {
            get { return this.GetValue(() => UnloaderSlot6); }
            set { this.SetValue(() => UnloaderSlot6, value, false); }
        }

        public bool UnloaderSlot7
        {
            get { return this.GetValue(() => UnloaderSlot7); }
            set { this.SetValue(() => UnloaderSlot7, value, false); }
        }

        public bool UnloaderSlot8
        {
            get { return this.GetValue(() => UnloaderSlot8); }
            set { this.SetValue(() => UnloaderSlot8, value, false); }
        }

        public bool UnloaderSlot9
        {
            get { return this.GetValue(() => UnloaderSlot9); }
            set { this.SetValue(() => UnloaderSlot9, value, false); }
        }

        public bool UnloaderSlot10
        {
            get { return this.GetValue(() => UnloaderSlot10); }
            set { this.SetValue(() => UnloaderSlot10, value, false); }
        }

        public bool UnloaderSlot11
        {
            get { return this.GetValue(() => UnloaderSlot11); }
            set { this.SetValue(() => UnloaderSlot11, value, false); }
        }

        public bool UnloaderSlot12
        {
            get { return this.GetValue(() => UnloaderSlot12); }
            set { this.SetValue(() => UnloaderSlot12, value, false); }
        }

        public bool UnloaderSlot13
        {
            get { return this.GetValue(() => UnloaderSlot13); }
            set { this.SetValue(() => UnloaderSlot13, value, false); }
        }

        public bool UnloaderSlot14
        {
            get { return this.GetValue(() => UnloaderSlot14); }
            set { this.SetValue(() => UnloaderSlot14, value, false); }
        }

        public bool UnloaderSlot15
        {
            get { return this.GetValue(() => UnloaderSlot15); }
            set { this.SetValue(() => UnloaderSlot15, value, false); }
        }

        public bool UnloaderSlot16
        {
            get { return this.GetValue(() => UnloaderSlot16); }
            set { this.SetValue(() => UnloaderSlot16, value, false); }
        }

        public bool UnloaderSlot17
        {
            get { return this.GetValue(() => UnloaderSlot17); }
            set { this.SetValue(() => UnloaderSlot17, value, false); }
        }

        public bool UnloaderSlot18
        {
            get { return this.GetValue(() => UnloaderSlot18); }
            set { this.SetValue(() => UnloaderSlot18, value, false); }
        }

        public bool UnloaderSlot19
        {
            get { return this.GetValue(() => UnloaderSlot19); }
            set { this.SetValue(() => UnloaderSlot19, value, false); }
        }

        public bool UnloaderSlot20
        {
            get { return this.GetValue(() => UnloaderSlot20); }
            set { this.SetValue(() => UnloaderSlot20, value, false); }
        }

        public bool IsLoaderUnloaderVisible
        {
            get { return this.GetValue(() => this.IsLoaderUnloaderVisible); }
            set { this.SetValue(() => this.IsLoaderUnloaderVisible, value); }
        }

        [ImportingConstructor]
        public LoaderUnloaderModuleViewModel(IRegionManager _regionManager, IEventAggregator _eventAggregator,
            IPackageHandler _packageHandler)
        {
            packageHandler = _packageHandler;
            this.eventAggregator = _eventAggregator;
            this.regionManager = _regionManager;

            eventAggregator.GetEvent<SelectedPackageEditRequestEvent>().Subscribe(OnSelectedPackageEditRequest, ThreadOption.UIThread);
            eventAggregator.GetEvent<DataLogLoadedPackageDisplayEvent>().Subscribe(OnDataLogLoadedPackageDisplay, ThreadOption.UIThread);

            this.FullLoaderSlot = new DelegateCommand(this.CheckFullLoaderSlot);
            this.FullUnloaderSlot = new DelegateCommand(this.CheckFullUnloaderSlot);
            this.cmdUndo = new DelegateCommand(this.OnUndoCommand);
            this.cmdSave = new DelegateCommand(this.OnSaveCommand);
            this.cmdExit = new DelegateCommand(this.OnExitCommand);

            if (!pnpconfig.isEnable(nsPnPStnConfig.ePnPStn.e3D))
                IsLoaderUnloaderVisible = false;
            else
                IsLoaderUnloaderVisible = true;
        }

        private void OnSelectedPackageEditRequest(object selectedPackageObj)
        {
            var selectedpackage = selectedPackageObj as PackageData;
            selectedPackage = selectedpackage;
            pkgB4Update = selectedPackage.DeepCopy();

            UpdateConveyorAndGantryTableInfo(selectedpackage.PackageInfo);
            GetLoadUnloadSlotSetting();

            GroupHeader = HeaderInfo + "[ " + selectedpackage.Name + "]";
        }

        private void UpdateConveyorAndGantryTableInfo(PackageInfo pkgdata)
        {
            LoaderPinchWheelMotorOffDwell = pkgdata.LoaderPinchWheelMotorOffDwell;
            LoaderXFrontDwell = pkgdata.LoaderXFrontDwell;
            LoaderXBackDwell = pkgdata.LoaderXBackDwell;
            LoaderGripperCloseDwell = pkgdata.LoaderGripperCloseDwell;
            LoaderGripperOpenDwell = pkgdata.LoaderGripperOpenDwell;
            LoaderKickerRetractDwell = pkgdata.LoaderKickerRetractDwell;
            LoaderKickerExtendDwell = pkgdata.LoaderKickerExtendDwell;
            LoaderTopConveyorOnDwell = pkgdata.LoaderTopConveyorOnDwell;
            LoaderBottomConveyorOnDwell = pkgdata.LoaderBottomConveyorOnDwell;
            LoaderLoading1Offset = pkgdata.LoaderLoading1Offset;
            LoaderLoading2Offset = pkgdata.LoaderLoading2Offset;
            LoaderUnloadingOffset = pkgdata.LoaderUnloadingOffset;

            m_configIniFile.GetBool("Loader", "Option Show Shutdown Splash Screen", "Yes");

            UnloaderPinchWheelMotorOffDwell = pkgdata.UnloaderPinchWheelMotorOffDwell;
            UnloaderXFrontDwell = pkgdata.UnloaderXFrontDwell;
            UnloaderXBackDwell = pkgdata.UnloaderXBackDwell;
            UnloaderGripperCloseDwell = pkgdata.UnloaderGripperCloseDwell;
            UnloaderGripperOpenDwell = pkgdata.UnloaderGripperOpenDwell;
            UnloaderKickerRetractDwell = pkgdata.UnloaderKickerRetractDwell;
            UnloaderKickerExtendDwell = pkgdata.UnloaderKickerExtendDwell;
            UnloaderTopConveyorOnDwell = pkgdata.UnloaderTopConveyorOnDwell;
            UnloaderBottomConveyorOnDwell = pkgdata.UnloaderBottomConveyorOnDwell;
            UnloaderLoading1Offset = pkgdata.UnloaderLoading1Offset;
            UnloaderLoading2Offset = pkgdata.UnloaderLoading2Offset;
            UnloaderUnloadingOffset = pkgdata.UnloaderUnloadingOffset;
        }

        private void OnDataLogLoadedPackageDisplay(object loadedPackageObj)
        {
            OnSelectedPackageEditRequest(loadedPackageObj);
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
            UpdateConveyorAndGantryTableInfo(selectedPackage.PackageInfo);
        }

        private void OnSaveCommand()
        {
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView("Confirm to save changes?");
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
            OnSavePackage();

            this.eventAggregator.GetEvent<SaveCalculatedMotorPositionEvent>().Publish(new Tuple<string, int>(selectedPackage.Name, (int)ModdulesDotH.Modules.MODULE_LOADER));
            this.eventAggregator.GetEvent<SaveCalculatedMotorPositionEvent>().Publish(new Tuple<string, int>(selectedPackage.Name, (int)ModdulesDotH.Modules.MODULE_UNLOADER));

            if (selectedPackage.Name == ((PackageData)packageHandler.GetPackageData()).Name)
            {
                this.eventAggregator.GetEvent<WritePackageInfoEvent>().Publish(selectedPackage.Name);
                // trigger CRun::InitParameters()
                this.eventAggregator.GetEvent<InitParametersEvent>().Publish(0);
            }

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
        }

        private void OnSavePackage()
        {
            SaveMachineInfo();
            SaveLoadUnloadSlotSetting();

            if (!packageHandler.UpdatePackage(selectedPackage))
            {
                string msg = String.Format("Fail to save package data {0}!", selectedPackage.Name);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            // log changes
            guilog.LogDifferences(pkgB4Update.PackageInfo, selectedPackage.PackageInfo);

            this.Log().InfoFormat("Successful to Save Package Data [{0}] at Wafer Table Info Page!", selectedPackage.Name);
        }

        private void SaveMachineInfo()
        {
            selectedPackage.PackageInfo.LoaderPinchWheelMotorOffDwell = LoaderPinchWheelMotorOffDwell;
            selectedPackage.PackageInfo.LoaderXFrontDwell = LoaderXFrontDwell;
            selectedPackage.PackageInfo.LoaderXBackDwell = LoaderXBackDwell;
            selectedPackage.PackageInfo.LoaderGripperCloseDwell = LoaderGripperCloseDwell;
            selectedPackage.PackageInfo.LoaderGripperOpenDwell = LoaderGripperOpenDwell;
            selectedPackage.PackageInfo.LoaderKickerRetractDwell = LoaderKickerRetractDwell;
            selectedPackage.PackageInfo.LoaderKickerExtendDwell = LoaderKickerExtendDwell;
            selectedPackage.PackageInfo.LoaderTopConveyorOnDwell = LoaderTopConveyorOnDwell;
            selectedPackage.PackageInfo.LoaderBottomConveyorOnDwell = LoaderBottomConveyorOnDwell;
            selectedPackage.PackageInfo.LoaderLoading1Offset = LoaderLoading1Offset;
            selectedPackage.PackageInfo.LoaderLoading2Offset = LoaderLoading2Offset;
            selectedPackage.PackageInfo.LoaderUnloadingOffset = LoaderUnloadingOffset;

            selectedPackage.PackageInfo.UnloaderPinchWheelMotorOffDwell = UnloaderPinchWheelMotorOffDwell;
            selectedPackage.PackageInfo.UnloaderXFrontDwell = UnloaderXFrontDwell;
            selectedPackage.PackageInfo.UnloaderXBackDwell = UnloaderXBackDwell;
            selectedPackage.PackageInfo.UnloaderGripperCloseDwell = UnloaderGripperCloseDwell;
            selectedPackage.PackageInfo.UnloaderGripperOpenDwell = UnloaderGripperOpenDwell;
            selectedPackage.PackageInfo.UnloaderKickerRetractDwell = UnloaderKickerRetractDwell;
            selectedPackage.PackageInfo.UnloaderKickerExtendDwell = UnloaderKickerExtendDwell;
            selectedPackage.PackageInfo.UnloaderTopConveyorOnDwell = UnloaderTopConveyorOnDwell;
            selectedPackage.PackageInfo.UnloaderBottomConveyorOnDwell = UnloaderBottomConveyorOnDwell;
            selectedPackage.PackageInfo.UnloaderLoading1Offset = UnloaderLoading1Offset;
            selectedPackage.PackageInfo.UnloaderLoading2Offset = UnloaderLoading2Offset;
            selectedPackage.PackageInfo.UnloaderUnloadingOffset = UnloaderUnloadingOffset;
        }

        private void GetLoadUnloadSlotSetting()
        {
            string SlotSetting = "SlotSetting";

            LoaderSlot1 = m_configIniFile.GetBool(IniConstData.LOADER_SECTION_NAME, SlotSetting + "1", "Yes");
            LoaderSlot2 = m_configIniFile.GetBool(IniConstData.LOADER_SECTION_NAME, SlotSetting + "2", "Yes");
            LoaderSlot3 = m_configIniFile.GetBool(IniConstData.LOADER_SECTION_NAME, SlotSetting + "3", "Yes");
            LoaderSlot4 = m_configIniFile.GetBool(IniConstData.LOADER_SECTION_NAME, SlotSetting + "4", "Yes");
            LoaderSlot5 = m_configIniFile.GetBool(IniConstData.LOADER_SECTION_NAME, SlotSetting + "5", "Yes");
            LoaderSlot6 = m_configIniFile.GetBool(IniConstData.LOADER_SECTION_NAME, SlotSetting + "6", "Yes");
            LoaderSlot7 = m_configIniFile.GetBool(IniConstData.LOADER_SECTION_NAME, SlotSetting + "7", "Yes");
            LoaderSlot8 = m_configIniFile.GetBool(IniConstData.LOADER_SECTION_NAME, SlotSetting + "8", "Yes");
            LoaderSlot9 = m_configIniFile.GetBool(IniConstData.LOADER_SECTION_NAME, SlotSetting + "9", "Yes");
            LoaderSlot10 = m_configIniFile.GetBool(IniConstData.LOADER_SECTION_NAME, SlotSetting + "10", "Yes");
            LoaderSlot11 = m_configIniFile.GetBool(IniConstData.LOADER_SECTION_NAME, SlotSetting + "11", "Yes");
            LoaderSlot12 = m_configIniFile.GetBool(IniConstData.LOADER_SECTION_NAME, SlotSetting + "12", "Yes");
            LoaderSlot13 = m_configIniFile.GetBool(IniConstData.LOADER_SECTION_NAME, SlotSetting + "13", "Yes");
            LoaderSlot14 = m_configIniFile.GetBool(IniConstData.LOADER_SECTION_NAME, SlotSetting + "14", "Yes");
            LoaderSlot15 = m_configIniFile.GetBool(IniConstData.LOADER_SECTION_NAME, SlotSetting + "15", "Yes");
            LoaderSlot16 = m_configIniFile.GetBool(IniConstData.LOADER_SECTION_NAME, SlotSetting + "16", "Yes");
            LoaderSlot17 = m_configIniFile.GetBool(IniConstData.LOADER_SECTION_NAME, SlotSetting + "17", "Yes");
            LoaderSlot18 = m_configIniFile.GetBool(IniConstData.LOADER_SECTION_NAME, SlotSetting + "18", "Yes");
            LoaderSlot19 = m_configIniFile.GetBool(IniConstData.LOADER_SECTION_NAME, SlotSetting + "19", "Yes");
            LoaderSlot20 = m_configIniFile.GetBool(IniConstData.LOADER_SECTION_NAME, SlotSetting + "20", "Yes");

            UnloaderSlot1 = m_configIniFile.GetBool(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "1", "Yes");
            UnloaderSlot2 = m_configIniFile.GetBool(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "2", "Yes");
            UnloaderSlot3 = m_configIniFile.GetBool(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "3", "Yes");
            UnloaderSlot4 = m_configIniFile.GetBool(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "4", "Yes");
            UnloaderSlot5 = m_configIniFile.GetBool(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "5", "Yes");
            UnloaderSlot6 = m_configIniFile.GetBool(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "6", "Yes");
            UnloaderSlot7 = m_configIniFile.GetBool(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "7", "Yes");
            UnloaderSlot8 = m_configIniFile.GetBool(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "8", "Yes");
            UnloaderSlot9 = m_configIniFile.GetBool(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "9", "Yes");
            UnloaderSlot10 = m_configIniFile.GetBool(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "10", "Yes");
            UnloaderSlot11 = m_configIniFile.GetBool(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "11", "Yes");
            UnloaderSlot12 = m_configIniFile.GetBool(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "12", "Yes");
            UnloaderSlot13 = m_configIniFile.GetBool(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "13", "Yes");
            UnloaderSlot14 = m_configIniFile.GetBool(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "14", "Yes");
            UnloaderSlot15 = m_configIniFile.GetBool(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "15", "Yes");
            UnloaderSlot16 = m_configIniFile.GetBool(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "16", "Yes");
            UnloaderSlot17 = m_configIniFile.GetBool(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "17", "Yes");
            UnloaderSlot18 = m_configIniFile.GetBool(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "18", "Yes");
            UnloaderSlot19 = m_configIniFile.GetBool(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "19", "Yes");
            UnloaderSlot20 = m_configIniFile.GetBool(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "20", "Yes");
        
        }


        private void SaveLoadUnloadSlotSetting()
        {
            string SlotSetting = "SlotSetting";

            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, SlotSetting + "1", LoaderSlot1 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, SlotSetting + "2", LoaderSlot2 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, SlotSetting + "3", LoaderSlot3 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, SlotSetting + "4", LoaderSlot4 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, SlotSetting + "5", LoaderSlot5 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, SlotSetting + "6", LoaderSlot6 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, SlotSetting + "7", LoaderSlot7 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, SlotSetting + "8", LoaderSlot8 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, SlotSetting + "9", LoaderSlot9 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, SlotSetting + "10", LoaderSlot10 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, SlotSetting + "11", LoaderSlot11 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, SlotSetting + "12", LoaderSlot12 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, SlotSetting + "13", LoaderSlot13 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, SlotSetting + "14", LoaderSlot14 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, SlotSetting + "15", LoaderSlot15 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, SlotSetting + "16", LoaderSlot16 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, SlotSetting + "17", LoaderSlot17 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, SlotSetting + "18", LoaderSlot18 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, SlotSetting + "19", LoaderSlot19 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.LOADER_SECTION_NAME, SlotSetting + "20", LoaderSlot20 == true ? "Yes" : "No");

            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "1", UnloaderSlot1 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "2", UnloaderSlot2 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "3", UnloaderSlot3 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "4", UnloaderSlot4 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "5", UnloaderSlot5 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "6", UnloaderSlot6 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "7", UnloaderSlot7 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "8", UnloaderSlot8 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "9", UnloaderSlot9 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "10", UnloaderSlot10 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "11", UnloaderSlot11 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "12", UnloaderSlot12 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "13", UnloaderSlot13 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "14", UnloaderSlot14 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "15", UnloaderSlot15 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "16", UnloaderSlot16 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "17", UnloaderSlot17 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "18", UnloaderSlot18 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "19", UnloaderSlot19 == true ? "Yes" : "No");
            m_configIniFile.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, SlotSetting + "20", UnloaderSlot20 == true ? "Yes" : "No");
        }

        private void CheckFullLoaderSlot()
        {
           LoaderSlot1 = true;
           LoaderSlot2 = true;
           LoaderSlot3 = true;
           LoaderSlot4 = true;
           LoaderSlot5 = true;
           LoaderSlot6 = true;
           LoaderSlot7 = true;
           LoaderSlot8 = true;
           LoaderSlot9 = true;
           LoaderSlot10 = true;
           LoaderSlot11 = true;
           LoaderSlot12 = true;
           LoaderSlot13 = true;
           LoaderSlot14 = true;
           LoaderSlot15 = true;
           LoaderSlot16 = true;
           LoaderSlot17 = true;
           LoaderSlot18 = true;
           LoaderSlot19 = true;
           LoaderSlot20 = true;
        }

        private void CheckFullUnloaderSlot()
        {
            UnloaderSlot1 = true;
            UnloaderSlot2 = true;
            UnloaderSlot3 = true;
            UnloaderSlot4 = true;
            UnloaderSlot5 = true;
            UnloaderSlot6 = true;
            UnloaderSlot7 = true;
            UnloaderSlot8 = true;
            UnloaderSlot9 = true;
            UnloaderSlot10 = true;
            UnloaderSlot11 = true;
            UnloaderSlot12 = true;
            UnloaderSlot13 = true;
            UnloaderSlot14 = true;
            UnloaderSlot15 = true;
            UnloaderSlot16 = true;
            UnloaderSlot17 = true;
            UnloaderSlot18 = true;
            UnloaderSlot19 = true;
            UnloaderSlot20 = true;
        }

        private void OnExitCommand()
        {
            OnUndoPackage();
            this.regionManager.RequestNavigate(RegionNames.PackageMainViewRegion, new Uri("PackageMgmtView", UriKind.Relative));
        }
    }
}