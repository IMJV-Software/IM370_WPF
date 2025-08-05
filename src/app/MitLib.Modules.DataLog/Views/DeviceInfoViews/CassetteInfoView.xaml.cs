using Microsoft.Practices.Prism.Regions;
using System.ComponentModel.Composition;
using System.Windows.Controls;
using MitLib.Modules.PackagePage.ViewModels;

namespace MitLib.Modules.DataLog.Views.DeviceInfoViews
{
    /// <summary>
    /// Interaction logic for CassetteInfoView.xaml
    /// </summary>
    //[ViewExport(RegionName = RegionNames.DataLogDeviceInfoRegion)]
    [ViewSortHint("03")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class CassetteInfoView : UserControl
    {
        public CassetteInfoView()
        {
            InitializeComponent();
        }

        [Import]
        public CassetteInfoViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }
    }
}