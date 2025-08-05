using Microsoft.Practices.Prism.Regions;
using System.ComponentModel.Composition;
using System.Windows.Controls;
using MitLib.Modules.PackagePage.ViewModels;

namespace MitLib.Modules.DataLog.Views.ProcessInfoViews
{
    /// <summary>
    /// Interaction logic for WaferTableModuleView.xaml
    /// </summary>
    //[ViewExport(RegionName = RegionNames.DataLogProcessInfoRegion)]
    [ViewSortHint("05")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class WaferTableModuleView : UserControl
    {
        public WaferTableModuleView()
        {
            InitializeComponent();
        }

        [Import]
        public WaferTableModuleViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }
    }
}