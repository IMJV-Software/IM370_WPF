using MitLib.Modules.Core.ViewModels;
using System.ComponentModel.Composition;
using System.Windows.Controls;

namespace MitLib.Modules.Core.Views
{
    /// <summary>
    ///     Interaction logic for HeaderView.xaml
    /// </summary>
    //[Export("HeaderView")]
    //[ViewExport(RegionName = RegionNames.HeaderRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class HeaderView : UserControl
    {
        public HeaderView()
        {
            InitializeComponent();
        }

        [Import]
        private HeaderViewModel ViewModel
        {
            set { DataContext = value; }
        }
    }
}