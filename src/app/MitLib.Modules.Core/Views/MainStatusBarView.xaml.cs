using MitLib.Modules.Core.ViewModels;
using System.ComponentModel.Composition;
using System.Windows.Controls;

namespace MitLib.Modules.Core.Views
{
    [Export]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public partial class MainStatusBarView : UserControl
    {
        public MainStatusBarView()
        {
            InitializeComponent();
        }

        [Import]
        private MainStatusBarViewModel viewModel
        {
            set { this.DataContext = value; }
        }
    }
}