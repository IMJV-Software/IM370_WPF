using MitLib.Infrastructure.Data;
using MitLib.Infrastructure.IniFile;

namespace MitLib.Infrastructure.RaCPackageDatas
{
    public class RaCPackageData : ViewModelBase
    {
        private SelectionStatus selectionStatus = SelectionStatus.UnSelected; // To set initial value

        public RaCPackageData()
        {
            RaCPackageInfo = new RaCPackageInfo();
            RaCPackageInfo.PropertyChanged += RaCPackageInfo_PropertyChanged;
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

        public RaCPackageInfo RaCPackageInfo { get; set; }

        private void RaCPackageInfo_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "PackageName")
                this.Name = RaCPackageInfo.PackageName;
        }

        public RaCPackageData DeepCopy()
        {
            RaCPackageData targetObj = new RaCPackageData()
            {
                Name = this.Name,
                SelectionStatus = this.selectionStatus,
                RaCPackageInfo = this.RaCPackageInfo.DeepCopy(),
            };

            return targetObj;
        }
    }
}