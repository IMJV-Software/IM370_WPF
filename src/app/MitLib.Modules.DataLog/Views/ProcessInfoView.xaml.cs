using Microsoft.Practices.Prism.Regions;
using MitLib.Modules.DataLog.ViewModels;
using System.ComponentModel.Composition;
using System.Windows.Controls;

namespace MitLib.Modules.DataLog.Views
{
    /// <summary>
    /// Interaction logic for ProcessInfoView.xaml
    /// </summary>
    //[Export("DataLogProcessInfoView")]
    //[ViewExport(RegionName = RegionNames.DatalogMainRegion)]
    [ViewSortHint("03")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class ProcessInfoView : UserControl
    {
        public ProcessInfoView()
        {
            InitializeComponent();
        }

        [Import]
        public ProcessInfoViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }
    }
}