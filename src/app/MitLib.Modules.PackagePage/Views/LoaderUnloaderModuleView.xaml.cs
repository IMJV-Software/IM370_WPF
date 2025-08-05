namespace MitLib.Modules.PackagePage.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.PackagePage.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    [ViewSortHint("05")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class LoaderUnloaderModuleView
    {
        public LoaderUnloaderModuleView()
        {
            InitializeComponent();
        }

        #region Public Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]

        public LoaderUnloaderModuleViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}