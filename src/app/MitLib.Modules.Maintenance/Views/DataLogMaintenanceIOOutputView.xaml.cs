// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataLogMaintenanceIOOutputView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for DataLogMaintenanceIOOutputView.xaml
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
    /// Interaction logic for DataLogMaintenanceIOOutputView.xaml
    /// </summary>
    //[Export("DataLogModuleIOOutputView")]
    //[ViewExport(RegionName = ModuleRegionNames.DataLogModuleIOOutputRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class DataLogMaintenanceIOOutputView : UserControl
    {
        /// <summary>
        /// The Out put IO Module
        /// </summary>
        public DataLogMaintenanceIOOutputView()
        {
            InitializeComponent();
        }

        #region Private Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public MaintenanceIOOutputViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Private Properties
    }
}