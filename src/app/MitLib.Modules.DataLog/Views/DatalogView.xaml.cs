namespace MitLib.Modules.DataLog.Views
{
    using Microsoft.Practices.Prism.Regions;
    using Microsoft.Practices.ServiceLocation;
    using MitLib.Modules.DataLog.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Windows.Controls;

    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class DatalogView : UserControl
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        public RegionManager rm { get; set; }

        [ImportingConstructor]
        public DatalogView(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            InitializeComponent();
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public DatalogViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }
    }
}