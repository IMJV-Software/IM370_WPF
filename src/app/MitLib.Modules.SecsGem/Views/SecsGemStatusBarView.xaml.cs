using MitLib.Modules.SecsGem.ViewModels;
using System.ComponentModel.Composition;
using System.Windows.Controls;

namespace MitLib.Modules.SecsGem.Views
{
    /// <summary>
    /// Interaction logic for SecsGemStatusBarView.xaml
    /// </summary>
    ///

    //[Export("SecsGemStatusBarView")]
    //[ViewExport(RegionName = RegionNames.StatusBarSecsGemRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class SecsGemStatusBarView : UserControl
    {
        public SecsGemStatusBarView()
        {
            InitializeComponent();
        }

        [Import]
        private SecsGemStatusBarViewModel ViewModel
        {
            set { this.DataContext = value; }
        }
    }
}