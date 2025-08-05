using Microsoft.Practices.Prism.Regions;
using System.ComponentModel.Composition;
using System.Windows.Controls;
using MitLib.Modules.PackagePage.ViewModels;

namespace MitLib.Modules.DataLog.Views.DeviceInfoViews
{
    /// <summary>
    /// Interaction logic for WaferInfoView.xaml
    /// </summary>
    //[ViewExport(RegionName = RegionNames.DataLogDeviceInfoRegion)]
    [ViewSortHint("02")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class WaferInfoView : UserControl
    {
        public WaferInfoView()
        {
            InitializeComponent();
        }

        [Import]
        public WaferInfoViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }
    }
}