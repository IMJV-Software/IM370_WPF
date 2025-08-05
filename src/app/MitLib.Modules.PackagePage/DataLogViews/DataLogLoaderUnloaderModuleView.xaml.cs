namespace MitLib.Modules.PackagePage.DataLogViews
{
    using Microsoft.Practices.Prism.Regions;
    using System.ComponentModel.Composition;

    [ViewSortHint("05")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class DataLogLoaderUnloaderModuleView
    {
        public DataLogLoaderUnloaderModuleView()
        {
            InitializeComponent();
        }
    }
}