using MitLib.Infrastructure.Data;
using System.ComponentModel;

namespace MitLib.Infrastructure.PackageDatas
{
    public class PackageInfo : INotifyPropertyChanged
    {
        private string packageName;

        public PackageInfo()
        {
            GenerateDefaultValue();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        [Column(Name = "Package Name", IsPrimaryKey = true)]
        public string PackageName
        {
            get { return packageName; }
            set
            {
                packageName = value;
                OnPropertyChanged("PackageName");
            }
        }

        [Column(Name = "Package ID")]
        public int PackageID { get; set; }

        [Column(Name = "Wafer Size")]
        public double WaferSize { get; set; }

        [Column(Name = "Wafer Edge Clearance")]
        public double WaferEdgeClearance { get; set; }

        [Column(Name = "Strip Size X")]
        public double StripSizeX { get; set; }

        [Column(Name = "Strip Size Y")]
        public double StripSizeY { get; set; }

        [Column(Name = "Num of Wafer Row")]
        public int NumofWaferRow { get; set; }

        [Column(Name = "Num of Wafer Col")]
        public int NumofWaferCol { get; set; }

        [Column(Name = "Die Size X")]
        public double DieSizeX { get; set; }

        [Column(Name = "Die Size Y")]
        public double DieSizeY { get; set; }

        [Column(Name = "Die Gap X")]
        public double DieGapX { get; set; }

        [Column(Name = "Die Gap Y")]
        public double DieGapY { get; set; }

        [Column(Name = "Number Of Island")]
        public int NumOfIsland { get; set; }

        [Column(Name = "Pick Bin")]
        public string PickBin { get; set; }

        [Column(Name = "Bin Conversion")]
        public string BinConversion { get; set; }

        [Column(Name = "Conveyor Clamper Dwell")]
        public int ConveyorClamperDwell { get; set; }

        [Column(Name = "Conveyor After Stopper Up Dwell")]
        public int ConveyorAfterStopperUpDwell { get; set; }

        [Column(Name = "Conveyor After Stopper Down Dwell")]
        public int ConveyorAfterStopperDownDwell { get; set; }

        [Column(Name = "Conveyor Standby Pos Offset")]
        public double ConveyorStandbyPosOffset { get; set; }

        [Column(Name = "Gantry Table Center X Pos Offset")]
        public double GantryTableCenterXPosOffset { get; set; }

        [Column(Name = "Gantry Table Center Y Pos Offset")]
        public double GantryTableCenterYPosOffset { get; set; }

        [Column(Name = "Gantry Table Inspect Z Pos Offset")]
        public double GantryTableInspectZPosOffset { get; set; }

        [Column(Name = "Conveyor Before Off Dwell")]
        public int ConveyorBeforeOffDwell { get; set; }

        [Column(Name = "Gantry Table After Move Dwell")]
        public int GantryTableAfterMoveDwell { get; set; }

        [Column(Name = "Conveyor Unloading Before Off Dwell")]
        public int ConveyorUnloadingBeforeOffDwell { get; set; }

        [Column(Name = "Bypass SMEMA")]
        public string BypassSMEMA { get; set; }

        [Column(Name = "Bypass Clamper Up")]
        public string BypassClamperUp { get; set; }

        [Column(Name = "Without Clamper")]
        public string WithoutClamper { get; set; }

        [Column(Name = "Without Stopper")]
        public string WithoutStopper { get; set; }

        [Column(Name = "With Reverse Seqeunce")]
        public string WithReverseSeqeunce { get; set; }

        [Column(Name = "Transfer Conveyor Stepper Motor Forward SPD")]
        public double TransferConveyorStepperMotorForwardSPD { get; set; }

        [Column(Name = "Transfer Conveyor Stepper Motor Forward ACC")]
        public double TransferConveyorStepperMotorForwardACC { get; set; }

        [Column(Name = "Transfer Conveyor Stepper Motor Forward DCC")]
        public double TransferConveyorStepperMotorForwardDCC { get; set; }

        [Column(Name = "Transfer Conveyor Stepper Motor Backward SPD")]
        public double TransferConveyorStepperMotorBackwardSPD { get; set; }

        [Column(Name = "Transfer Conveyor Stepper Motor Backward ACC")]
        public double TransferConveyorStepperMotorBackwardACC { get; set; }

        [Column(Name = "Transfer Conveyor Stepper Motor Backward DCC")]
        public double TransferConveyorStepperMotorBackwardDCC { get; set; }

        [Column(Name = "Transfer Conveyor Stepper Motor Slow SPD")]
        public double TransferConveyorStepperMotorSlowSPD { get; set; }

        [Column(Name = "Transfer Conveyor Stepper Motor Slow ACC")]
        public double TransferConveyorStepperMotorSlowACC { get; set; }

        [Column(Name = "Transfer Conveyor Stepper Motor Slow DCC")]
        public double TransferConveyorStepperMotorSlowDCC { get; set; }

        [Column(Name = "Loader Slot Pitch")]
        public double LoaderSlotPitch { get; set; }

        [Column(Name = "Num of Loader Slot")]
        public int NumLoaderSlot { get; set; }

        [Column(Name = "Loader Pinch Wheel Motor Off Dwell")]
        public int LoaderPinchWheelMotorOffDwell { get; set; }

        [Column(Name = "Loader X Front Dwell")]
        public int LoaderXFrontDwell { get; set; }

        [Column(Name = "Loader X Back Dwell")]
        public int LoaderXBackDwell { get; set; }

        [Column(Name = "Loader Gripper Close Dwell")]
        public int LoaderGripperCloseDwell { get; set; }

        [Column(Name = "Loader Gripper Open Dwell")]
        public int LoaderGripperOpenDwell { get; set; }

        [Column(Name = "Loader Kicker Retract Dwell")]
        public int LoaderKickerRetractDwell { get; set; }

        [Column(Name = "Loader Kicker Extend Dwell")]
        public int LoaderKickerExtendDwell { get; set; }

        [Column(Name = "Loader Top Conveyor On Dwell")]
        public int LoaderTopConveyorOnDwell { get; set; }

        [Column(Name = "Loader Bottom Conveyor On Dwell")]
        public int LoaderBottomConveyorOnDwell { get; set; }

        [Column(Name = "Loader Start From Top")]
        public string LoaderStartFromTop { get; set; }

        [Column(Name = "Loader Loading 1 Pos Offset")]
        public double LoaderLoading1Offset { get; set; }

        [Column(Name = "Loader Loading 2 Pos Offset")]
        public double LoaderLoading2Offset { get; set; }

        [Column(Name = "Loader Unloading Pos Offset")]
        public double LoaderUnloadingOffset { get; set; }

        [Column(Name = "Unloader Slot Pitch")]
        public double UnloaderSlotPitch { get; set; }

        [Column(Name = "Num of Unloader Slot")]
        public int NumUnloaderSlot { get; set; }

        [Column(Name = "Unloader Pinch Wheel Motor Off Dwell")]
        public int UnloaderPinchWheelMotorOffDwell { get; set; }

        [Column(Name = "Unloader X Front Dwell")]
        public int UnloaderXFrontDwell { get; set; }

        [Column(Name = "Unloader X Back Dwell")]
        public int UnloaderXBackDwell { get; set; }

        [Column(Name = "Unloader Gripper Close Dwell")]
        public int UnloaderGripperCloseDwell { get; set; }

        [Column(Name = "Unloader Gripper Open Dwell")]
        public int UnloaderGripperOpenDwell { get; set; }

        [Column(Name = "Unloader Kicker Retract Dwell")]
        public int UnloaderKickerRetractDwell { get; set; }

        [Column(Name = "Unloader Kicker Extend Dwell")]
        public int UnloaderKickerExtendDwell { get; set; }

        [Column(Name = "Unloader Top Conveyor On Dwell")]
        public int UnloaderTopConveyorOnDwell { get; set; }

        [Column(Name = "Unloader Bottom Conveyor On Dwell")]
        public int UnloaderBottomConveyorOnDwell { get; set; }

        [Column(Name = "Unloader Start From Top")]
        public string UnloaderStartFromTop { get; set; }

        [Column(Name = "Unloader Loading 1 Pos Offset")]
        public double UnloaderLoading1Offset { get; set; }

        [Column(Name = "Unloader Loading 2 Pos Offset")]
        public double UnloaderLoading2Offset { get; set; }

        [Column(Name = "Unloader Unloading Pos Offset")]
        public double UnloaderUnloadingOffset { get; set; }

        [Column(Name = "Cassette Name")]
        public string CassetteName { get; set; }

        [Column(Name = "Vision OTF Start Point")]
        public int OTFStartPoint { get; set; }

        [Column(Name = "Vision OTF End Point")]
        public int OTFEndPoint { get; set; }

        [Column(Name = "Vision OTF Pulse Interval")]
        public int OTFPulseInterval { get; set; }

        [Column(Name = "Vision OTF Pulse Width")]
        public int OTFPulseWidth { get; set; }

        public PackageInfo DeepCopy()
        {
            PackageInfo TargetObj = new PackageInfo();
            foreach (var prop in typeof(PackageInfo).GetProperties())
            {
                var strValue = prop.GetValue(this, null);
                prop.SetValue(TargetObj, strValue, null);
            }

            return TargetObj;
        }

        private void GenerateDefaultValue()
        {
            var props = this.GetType().GetProperties();

            foreach (var prop in props)
            {
                if (prop.GetType() == typeof(string))
                {
                    prop.SetValue(this, "", null);
                }
            }
        }

        protected void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}