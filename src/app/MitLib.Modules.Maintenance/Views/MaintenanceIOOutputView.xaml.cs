// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MaintenanceIOOutputView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for MaintenanceIOOutputView.xaml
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
    /// Interaction logic for MaintenanceIOOutputView.xaml
    /// </summary>
    //[Export("ModuleIOOutputView")]
    //[ViewExport(RegionName = ModuleRegionNames.ModuleIOOutputRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class MaintenanceIOOutputView : UserControl
    {
        /// <summary>
        /// The Out put IO Module
        /// </summary>
        public MaintenanceIOOutputView()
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
            get { return (MaintenanceIOOutputViewModel)this.DataContext; }
        }

        #endregion Private Properties
    }
}