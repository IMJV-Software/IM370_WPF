using MitLib.Infrastructure.Data;
using MitLib.Infrastructure.IniFile;

namespace MitLib.Infrastructure.PackageDatas
{
    public class PackageData : ViewModelBase
    {
        private SelectionStatus selectionStatus = SelectionStatus.UnSelected; // To set initial value
        private int MaxShowBinCode = 50;

        public PackageData()
        {
            PackageInfo = new PackageInfo();
            PackageInfo.PropertyChanged += PackageInfo_PropertyChanged;
            MotorPosition = new MotorPosition();
            MotorSpeed = new MotorSpeed();

            MitLib.Utility.IniFiles.IniFile guiWPFIni = new MitLib.Utility.IniFiles.IniFile(IniConstData.GUIWPF_INI);
            BinCodeShowCount = guiWPFIni.GetInteger("PackageData", "BinShowCount", 35, true);
            if (BinCodeShowCount > MaxShowBinCode)
            {
                BinCodeShowCount = MaxShowBinCode;
            }
        }

        public string Name { get; private set; }

        public SelectionStatus SelectionStatus
        {
            get { return selectionStatus; }
            set
            {
                selectionStatus = value;
                SetValue(() => SelectionStatus, value);
            }
        }

        public int BinCodeShowCount { get; set; }

        public PackageInfo PackageInfo { get; set; }
        public MotorPosition MotorPosition { get; set; }
        public MotorSpeed MotorSpeed { get; set; }
        public ClusterWaferDto Clusterdata { get; set; }

        private void PackageInfo_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "PackageName")
                this.Name = PackageInfo.PackageName;
        }

        public PackageData DeepCopy()
        {
            PackageData targetObj = new PackageData()
            {
                Name = this.Name,
                SelectionStatus = this.selectionStatus,
                PackageInfo = this.PackageInfo.DeepCopy(),
            };

            return targetObj;
        }
    }
}