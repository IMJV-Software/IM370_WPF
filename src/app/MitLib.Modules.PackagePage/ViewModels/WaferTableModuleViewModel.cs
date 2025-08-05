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
    using System.Reflection;
    using MitLib.Modules.SecsGem.Events;

    [Export]
    public class WaferTableModuleViewModel : ViewModelBase, IHeaderInfoProvider<string>
    {
        private readonly IPackageHandler packageHandler;
        private readonly IEventAggregator eventAggregator;
        private readonly IRegionManager regionManager;

        private PackageData selectedPackage;
        private PackageData pkgB4Update = new PackageData();
        private GUILogData guilog = new GUILogData("Saving Process Parameters", "Package Name");

        private IniFile m_configIniFile = new IniFile(IniConstData.CONFIG_INI);

        public ICommand cmdUndo { get; set; }
        public ICommand cmdSave { get; set; }
        public ICommand cmdExit { get; set; }

        public string GroupHeader
        {
            get { return this.GetValue(() => this.GroupHeader); }
            set { this.SetValue(() => this.GroupHeader, value); }
        }

        public string HeaderInfo
        {
            get
            {
                return "Conveyor and Gantry Table Module";
            }
        }

        public int ConveyorClamperDwell
        {
            get { return GetValue(() => ConveyorClamperDwell); }
            set { SetValue(() => ConveyorClamperDwell, value, false); }
        }

        public int ConveyorAfterStopperUpDwell
        {
            get { return GetValue(() => ConveyorAfterStopperUpDwell); }
            set { SetValue(() => ConveyorAfterStopperUpDwell, value, false); }
        }

        public int ConveyorAfterStopperDownDwell
        {
            get { return GetValue(() => ConveyorAfterStopperDownDwell); }
            set { SetValue(() => ConveyorAfterStopperDownDwell, value, false); }
        }

        public double ConveyorStandbyPosOffset
        {
            get { return this.GetValue(() => ConveyorStandbyPosOffset); }
            set { this.SetValue(() => ConveyorStandbyPosOffset, value, false); }
        }

        public double GantryTableCenterXPosOffset
        {
            get { return this.GetValue(() => GantryTableCenterXPosOffset); }
            set { this.SetValue(() => GantryTableCenterXPosOffset, value, false); }
        }

        public double GantryTableCenterYPosOffset
        {
            get { return this.GetValue(() => GantryTableCenterYPosOffset); }
            set { this.SetValue(() => GantryTableCenterYPosOffset, value, false); }
        }

        public double GantryTableInspectZPosOffset
        {
            get { return this.GetValue(() => GantryTableInspectZPosOffset); }
            set { this.SetValue(() => GantryTableInspectZPosOffset, value, false); }
        }

        public int ConveyorBeforeOffDwell
        {
            get { return GetValue(() => ConveyorBeforeOffDwell); }
            set { SetValue(() => ConveyorBeforeOffDwell, value, false); }
        }

        public int ConveyorUnloadingBeforeOffDwell
        {
            get { return GetValue(() => ConveyorUnloadingBeforeOffDwell); }
            set { SetValue(() => ConveyorUnloadingBeforeOffDwell, value, false); }
        }

        public int GantryTableAfterMoveDwell
        {
            get { return GetValue(() => GantryTableAfterMoveDwell); }
            set { SetValue(() => GantryTableAfterMoveDwell, value, false); }
        }

        public bool IsBypassClamperUp
        {
            get { return GetValue(() => IsBypassClamperUp); }
            set { SetValue(() => IsBypassClamperUp, value); }
        }

        public bool IsWithoutClamper
        {
            get { return GetValue(() => IsWithoutClamper); }
            set { SetValue(() => IsWithoutClamper, value); }
        }

        public bool IsWithoutStopper
        {
            get { return GetValue(() => IsWithoutStopper); }
            set { SetValue(() => IsWithoutStopper, value); }
        }

        public bool IsBypassSMEMA
        {
            get { return GetValue(() => IsBypassSMEMA); }
            set { SetValue(() => IsBypassSMEMA, value); }
        }

        public bool IsWithReverseSeqeunce
        {
            get { return GetValue(() => IsWithReverseSeqeunce); }
            set { SetValue(() => IsWithReverseSeqeunce, value); }
        }

        public double TransferConveyorStepperMotorForwardSPD
        {
            get { return this.GetValue(() => TransferConveyorStepperMotorForwardSPD); }
            set { this.SetValue(() => TransferConveyorStepperMotorForwardSPD, value, false); }
        }

        public double TransferConveyorStepperMotorForwardACC
        {
            get { return this.GetValue(() => TransferConveyorStepperMotorForwardACC); }
            set { this.SetValue(() => TransferConveyorStepperMotorForwardACC, value, false); }
        }

        public double TransferConveyorStepperMotorForwardDCC
        {
            get { return this.GetValue(() => TransferConveyorStepperMotorForwardDCC); }
            set { this.SetValue(() => TransferConveyorStepperMotorForwardDCC, value, false); }
        }

        public double TransferConveyorStepperMotorBackwardSPD
        {
            get { return this.GetValue(() => TransferConveyorStepperMotorBackwardSPD); }
            set { this.SetValue(() => TransferConveyorStepperMotorBackwardSPD, value, false); }
        }

        public double TransferConveyorStepperMotorBackwardACC
        {
            get { return this.GetValue(() => TransferConveyorStepperMotorBackwardACC); }
            set { this.SetValue(() => TransferConveyorStepperMotorBackwardACC, value, false); }
        }

        public double TransferConveyorStepperMotorBackwardDCC
        {
            get { return this.GetValue(() => TransferConveyorStepperMotorBackwardDCC); }
            set { this.SetValue(() => TransferConveyorStepperMotorBackwardDCC, value, false); }
        }

        public double TransferConveyorStepperMotorSlowSPD 
        {
            get { return this.GetValue(() => TransferConveyorStepperMotorSlowSPD); }
            set { this.SetValue(() => TransferConveyorStepperMotorSlowSPD, value, false); }
        }

        public double TransferConveyorStepperMotorSlowACC
        {
            get { return this.GetValue(() => TransferConveyorStepperMotorSlowACC); }
            set { this.SetValue(() => TransferConveyorStepperMotorSlowACC, value, false); }
        }

        public double TransferConveyorStepperMotorSlowDCC
        {
            get { return this.GetValue(() => TransferConveyorStepperMotorSlowDCC); }
            set { this.SetValue(() => TransferConveyorStepperMotorSlowDCC, value, false); }
        }

        public bool IsConveyorStepperMotor
        {
            get { return GetValue(() => IsConveyorStepperMotor); }
            set { SetValue(() => IsConveyorStepperMotor, value); }
        }

        public int OTFStartPoint
        {
            get { return this.GetValue(() => OTFStartPoint); }
            set { this.SetValue(() => OTFStartPoint, value, false); }
        }

        public int OTFEndPoint
        {
            get { return this.GetValue(() => OTFEndPoint); }
            set { this.SetValue(() => OTFEndPoint, value, false); }
        }

        public int OTFPulseInterval
        {
            get { return this.GetValue(() => OTFPulseInterval); }
            set { this.SetValue(() => OTFPulseInterval, value, false); }
        }

        public int OTFPulseWidth
        {
            get { return this.GetValue(() => OTFPulseWidth); }
            set { this.SetValue(() => OTFPulseWidth, value, false); }
        }

        [ImportingConstructor]
        public WaferTableModuleViewModel(IRegionManager _regionManager, IEventAggregator _eventAggregator,
            IPackageHandler _packageHandler)
        {
            packageHandler = _packageHandler;
            this.eventAggregator = _eventAggregator;
            this.regionManager = _regionManager;

            eventAggregator.GetEvent<SelectedPackageEditRequestEvent>().Subscribe(OnSelectedPackageEditRequest, ThreadOption.UIThread);
            eventAggregator.GetEvent<DataLogLoadedPackageDisplayEvent>().Subscribe(OnDataLogLoadedPackageDisplay, ThreadOption.UIThread);

            this.cmdUndo = new DelegateCommand(this.OnUndoCommand);
            this.cmdSave = new DelegateCommand(this.OnSaveCommand);
            this.cmdExit = new DelegateCommand(this.OnExitCommand);

            IsConveyorStepperMotor = m_configIniFile.GetString(IniConstData.CONVEYOR_AWA_SECTION_NAME, "Transfer Conveyor Motor", "AC", false) == "Stepper" ? true : false;
            if (!IsConveyorStepperMotor)
            {
                TransferConveyorStepperMotorForwardSPD = 0.025;
                TransferConveyorStepperMotorBackwardSPD = 0.025;
            }
        }

        private void OnSelectedPackageEditRequest(object selectedPackageObj)
        {
            var selectedpackage = selectedPackageObj as PackageData;
            selectedPackage = selectedpackage;
            pkgB4Update = selectedPackage.DeepCopy();

            UpdateConveyorAndGantryTableInfo(selectedpackage.PackageInfo);

            GroupHeader = HeaderInfo + "[ " + selectedpackage.Name + "]";
        }

        private void UpdateConveyorAndGantryTableInfo(PackageInfo pkgdata)
        {
            ConveyorClamperDwell                = pkgdata.ConveyorClamperDwell;
            ConveyorAfterStopperUpDwell         = pkgdata.ConveyorAfterStopperUpDwell;
            ConveyorAfterStopperDownDwell       = pkgdata.ConveyorAfterStopperDownDwell;
            ConveyorBeforeOffDwell              = pkgdata.ConveyorBeforeOffDwell;
            ConveyorStandbyPosOffset            = pkgdata.ConveyorStandbyPosOffset;
            ConveyorUnloadingBeforeOffDwell     = pkgdata.ConveyorUnloadingBeforeOffDwell;

            TransferConveyorStepperMotorForwardSPD = pkgdata.TransferConveyorStepperMotorForwardSPD;
            TransferConveyorStepperMotorForwardACC = pkgdata.TransferConveyorStepperMotorForwardACC;
            TransferConveyorStepperMotorForwardDCC = pkgdata.TransferConveyorStepperMotorForwardDCC;
            IsWithReverseSeqeunce = (pkgdata.WithReverseSeqeunce == "Yes");
            TransferConveyorStepperMotorBackwardSPD = pkgdata.TransferConveyorStepperMotorBackwardSPD;
            TransferConveyorStepperMotorBackwardACC = pkgdata.TransferConveyorStepperMotorBackwardACC;
            TransferConveyorStepperMotorBackwardDCC = pkgdata.TransferConveyorStepperMotorBackwardDCC;
            TransferConveyorStepperMotorSlowSPD = pkgdata.TransferConveyorStepperMotorSlowSPD;

            GantryTableAfterMoveDwell           = pkgdata.GantryTableAfterMoveDwell;
            GantryTableCenterXPosOffset         = pkgdata.GantryTableCenterXPosOffset;
            GantryTableCenterYPosOffset         = pkgdata.GantryTableCenterYPosOffset;
            GantryTableInspectZPosOffset        = pkgdata.GantryTableInspectZPosOffset;

            OTFStartPoint                       = pkgdata.OTFStartPoint;
            OTFEndPoint                         = pkgdata.OTFEndPoint;
            OTFPulseInterval                    = pkgdata.OTFPulseInterval;
            OTFPulseWidth                       = pkgdata.OTFPulseWidth;

            IsBypassClamperUp                   = (pkgdata.BypassClamperUp == "Yes");
            IsWithoutClamper                    = (pkgdata.WithoutClamper == "Yes");
            IsWithoutStopper                    = (pkgdata.WithoutStopper == "Yes");
            IsBypassSMEMA                       = (pkgdata.BypassSMEMA == "Yes");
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
            if (!IfSettingsValid())
                return;

            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView("Confirm to save changes?");
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
            OnSavePackage();

            this.eventAggregator.GetEvent<SaveCalculatedMotorPositionEvent>().Publish(new Tuple<string, int>(selectedPackage.Name, (int)ModdulesDotH.Modules.MODULE_CONVEYOR));
            this.eventAggregator.GetEvent<SaveCalculatedMotorPositionEvent>().Publish(new Tuple<string, int>(selectedPackage.Name, (int)ModdulesDotH.Modules.MODULE_GANTRY_TABLE));

            if (selectedPackage.Name == ((PackageData)packageHandler.GetPackageData()).Name)
            {
                this.eventAggregator.GetEvent<WritePackageInfoEvent>().Publish(selectedPackage.Name);
                // trigger CRun::InitParameters()
                this.eventAggregator.GetEvent<InitParametersEvent>().Publish(0);
            }

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
        }

        private bool IfSettingsValid()
        {
            bool isValid = true;

            if ((TransferConveyorStepperMotorForwardSPD < 0.025 || TransferConveyorStepperMotorForwardSPD > 100) ||
               (TransferConveyorStepperMotorBackwardSPD < 0.025 || TransferConveyorStepperMotorBackwardSPD > 100))
            {
                isValid = false;
            }

            if (!isValid)
            {
                MessageBoxView msgBox = new MessageBoxView(String.Format("Transfer Conveyor Max Speed is 100, Min Speed is 0.025. The value set is exceeded.\nPlease verify before save."));
                msgBox.ShowDialog();

                return isValid;
            }

            return isValid;
        }

        private void OnSavePackage()
        {
            SaveMachineInfo();

            if (!packageHandler.UpdatePackage(selectedPackage))
            {
                string msg = String.Format("Fail to save package data {0}!", selectedPackage.Name);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            // log changes
            guilog.LogDifferences(pkgB4Update.PackageInfo, selectedPackage.PackageInfo);

            ParameterLogDifferences(pkgB4Update.PackageInfo, selectedPackage.PackageInfo);

            this.Log().InfoFormat("Successful to Save Package Data [{0}] at Wafer Table Info Page!", selectedPackage.Name);
        }

        public void ParameterLogDifferences(object DataB4, object DataAfter)
        {
            if ((DataB4 == null) || (DataAfter == null))
            {
                return;
            }
            string subtilevalue = "";

            Type t = DataB4.GetType();
            Type t1 = DataAfter.GetType();

            if (!t.Equals(t1))
            {
                return;
            }

            if (t.Equals(typeof(PackageInfo)))
            {
                var pkg = DataB4 as PackageInfo;
                subtilevalue = pkg.PackageName;
            }
            else
            {
                return;
            }

            foreach (PropertyInfo property in DataB4.GetType().GetProperties())
            {
                object value1 = property.GetValue(DataB4, null);
                object value2 = property.GetValue(DataAfter, null);
                if (!value1.Equals(value2))
                {
                    //pkganame, parametername, oldvalue, newvalue
                    this.eventAggregator.GetEvent<SecsgemParameterChangeEvent>().Publish(new Tuple<string, string, object, object>(subtilevalue, property.Name, value1, value2));
                }
            }
        }

        private void SaveMachineInfo()
        {
            selectedPackage.PackageInfo.ConveyorClamperDwell                    = ConveyorClamperDwell;
            selectedPackage.PackageInfo.ConveyorAfterStopperUpDwell             = ConveyorAfterStopperUpDwell;
            selectedPackage.PackageInfo.ConveyorAfterStopperDownDwell           = ConveyorAfterStopperDownDwell;
            selectedPackage.PackageInfo.ConveyorBeforeOffDwell                  = ConveyorBeforeOffDwell;
            selectedPackage.PackageInfo.ConveyorStandbyPosOffset                = ConveyorStandbyPosOffset;
            selectedPackage.PackageInfo.ConveyorUnloadingBeforeOffDwell         = ConveyorUnloadingBeforeOffDwell;

            selectedPackage.PackageInfo.TransferConveyorStepperMotorForwardSPD = TransferConveyorStepperMotorForwardSPD;
            selectedPackage.PackageInfo.TransferConveyorStepperMotorForwardACC = TransferConveyorStepperMotorForwardACC;
            selectedPackage.PackageInfo.TransferConveyorStepperMotorForwardDCC = TransferConveyorStepperMotorForwardDCC;
            selectedPackage.PackageInfo.WithReverseSeqeunce                     = IsWithReverseSeqeunce ? "Yes" : "No";
            selectedPackage.PackageInfo.TransferConveyorStepperMotorBackwardSPD = TransferConveyorStepperMotorBackwardSPD;
            selectedPackage.PackageInfo.TransferConveyorStepperMotorBackwardACC = TransferConveyorStepperMotorBackwardACC;
            selectedPackage.PackageInfo.TransferConveyorStepperMotorBackwardDCC = TransferConveyorStepperMotorBackwardDCC;
            selectedPackage.PackageInfo.TransferConveyorStepperMotorSlowSPD     = TransferConveyorStepperMotorSlowSPD;
            selectedPackage.PackageInfo.TransferConveyorStepperMotorSlowACC     = TransferConveyorStepperMotorSlowACC;
            selectedPackage.PackageInfo.TransferConveyorStepperMotorSlowSPD     = TransferConveyorStepperMotorSlowSPD;

            selectedPackage.PackageInfo.GantryTableAfterMoveDwell               = GantryTableAfterMoveDwell;
            selectedPackage.PackageInfo.GantryTableCenterXPosOffset             = GantryTableCenterXPosOffset;
            selectedPackage.PackageInfo.GantryTableCenterYPosOffset             = GantryTableCenterYPosOffset;
            selectedPackage.PackageInfo.GantryTableInspectZPosOffset            = GantryTableInspectZPosOffset;

            selectedPackage.PackageInfo.OTFStartPoint                           = OTFStartPoint;
            selectedPackage.PackageInfo.OTFEndPoint                             = OTFEndPoint;
            selectedPackage.PackageInfo.OTFPulseInterval                        = OTFPulseInterval;
            selectedPackage.PackageInfo.OTFPulseWidth                           = OTFPulseWidth;

            selectedPackage.PackageInfo.BypassClamperUp                         = IsBypassClamperUp ? "Yes" : "No";
            selectedPackage.PackageInfo.WithoutClamper                          = IsWithoutClamper ? "Yes" : "No";
            selectedPackage.PackageInfo.WithoutStopper                          = IsWithoutStopper ? "Yes" : "No";
            selectedPackage.PackageInfo.BypassSMEMA                             = IsBypassSMEMA ? "Yes" : "No";
        }

        private void OnExitCommand()
        {
            OnUndoPackage();
            this.regionManager.RequestNavigate(RegionNames.PackageMainViewRegion, new Uri("PackageMgmtView", UriKind.Relative));
        }
    }
}