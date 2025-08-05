using Microsoft.Practices.Prism.Regions;
using MitLib.Modules.DataLog.ViewModels;
using System.ComponentModel.Composition;
using System.Windows.Controls;

namespace MitLib.Modules.DataLog.Views
{
    /// <summary>
    /// Interaction logic for DeviceInfoView.xaml
    /// </summary>
    //[Export("DeviceInfoView")]
    //[ViewExport(RegionName = RegionNames.DatalogMainRegion)]
    [ViewSortHint("02")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class DeviceInfoView : UserControl
    {
        public DeviceInfoView()
        {
            InitializeComponent();
        }

        [Import]
        public DeviceInfoViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }
    }
}