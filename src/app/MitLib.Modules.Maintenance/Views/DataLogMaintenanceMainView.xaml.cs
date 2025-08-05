// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataLogMaintenanceMainView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for DataLogMaintenanceMainView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

#define CODE_ANALYSIS

namespace MitLib.Modules.Maintenance.Views
{
    using MitLib.Modules.Maintenance.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Windows.Controls;

    /// <summary>
    /// Interaction logic for DataLogMaintenanceMainView.xaml
    /// </summary>
    //[Export("DataLogModuleMainView")]
    //[ViewExport(RegionName = ModuleRegionNames.DataLogModuleMainRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class DataLogMaintenanceMainView : UserControl
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DataLogMaintenanceMainView" /> class.
        /// </summary>
        public DataLogMaintenanceMainView()
        {
            InitializeComponent();
        }

        #endregion Constructors and Destructors

        #region Properties

        /// <summary>
        ///     Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        private MaintenanceMainViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Properties
    }
}