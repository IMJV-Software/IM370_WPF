namespace MitLib.Modules.Help.Views
{
    using MitLib.Modules.Help.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for HelpCategoryView.xaml
    /// </summary>
    //[Export("HelpCatalogView")]
    //[ViewExport(RegionName = HelpRegionNames.HelpCategoryRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class HelpCatalogView
    {
        public HelpCatalogView()
        {
            InitializeComponent();
        }

        #region Properties

        /// <summary>
        ///     Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        public HelpCatalogViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Properties
    }
}