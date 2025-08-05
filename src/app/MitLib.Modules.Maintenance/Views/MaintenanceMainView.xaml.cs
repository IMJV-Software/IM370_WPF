// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ModuleMainView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for ModuleMainView.xaml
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
    /// Interaction logic for ModuleMainView.xaml
    /// </summary>
    //[Export("ModuleMainView")]
    //[ViewExport(RegionName = ModuleRegionNames.ModuleMainRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class MaintenanceMainView : UserControl
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MaintenanceMainView" /> class.
        /// </summary>
        public MaintenanceMainView()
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