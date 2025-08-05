// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MaintenanceView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for MaintenanceView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Maintenance.Views
{
    using MitLib.Modules.Maintenance.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for MaintenanceView.xaml
    /// </summary>
    //[Export("MaintenanceView")]
    //[ViewExport(RegionName = RegionNames.WorkspaceRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class MaintenanceView
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MaintenanceView" /> class.
        /// </summary>
        public MaintenanceView()
        {
            InitializeComponent();
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        ///     Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        public MaintenanceViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}