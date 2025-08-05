namespace MitLib.Modules.Wafer.Views
{
    using MitLib.Modules.Wafer.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    ///
    /// </summary>
    [Export("MapViewerButtonView")]
    //[ViewExport(RegionName = RegionNames.MapViewerRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class MapViewerButtonView
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DataLogNavigationItemView" /> class.
        /// </summary>
        public MapViewerButtonView()
        {
            InitializeComponent();
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        public MapViewerButtonViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}