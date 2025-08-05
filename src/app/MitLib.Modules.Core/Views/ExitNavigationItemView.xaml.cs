using Microsoft.Practices.Prism.Regions;
using MitLib.Modules.Core.ViewModels;
using System.ComponentModel.Composition;
using System.Windows.Controls;

namespace MitLib.Modules.Core.Views
{
    /// <summary>
    /// Interaction logic for ExitNavigationItemView.xaml
    /// </summary>
    //[Export("ExitNavigationItemView")]
    //[ViewExport(RegionName = RegionNames.NavigatorRegion)]
    [ViewSortHint("99")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class ExitNavigationItemView : UserControl
    {
        public ExitNavigationItemView()
        {
            InitializeComponent();
        }

        [Import]
        public ExitNavigationItemViewModel viewModel
        {
            set { this.DataContext = value; }
        }
    }
}