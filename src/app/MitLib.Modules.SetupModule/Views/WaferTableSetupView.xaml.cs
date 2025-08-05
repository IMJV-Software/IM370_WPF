namespace MitLib.Modules.SetupModule.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.SetupModule.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    [ViewSortHint("02")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class WaferTableSetupView
    {
        public WaferTableSetupView()
        {
            InitializeComponent();
        }

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public WaferTableSetupViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }
    }
}