using Microsoft.Practices.Prism.Regions;
using System.ComponentModel.Composition;
using System.Windows.Controls;
using MitLib.Modules.PackagePage.ViewModels;

namespace MitLib.Modules.DataLog.Views.ProcessInfoViews
{
    [ViewSortHint("05")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class LoaderUnloaderModuleView : UserControl
    {
        public LoaderUnloaderModuleView()
        {
            InitializeComponent();
        }

        [Import]
        public LoaderUnloaderModuleViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }
    }
}