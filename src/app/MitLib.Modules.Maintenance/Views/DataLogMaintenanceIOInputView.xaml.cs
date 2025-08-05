// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataLogMaintenanceIOInputView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for DataLogMaintenanceIOInputView.xaml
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
    /// Interaction logic for DataLogMaintenanceIOInputView.xaml
    /// </summary>
    //[Export("DataLogModuleIOInputView")]
    //[ViewExport(RegionName = ModuleRegionNames.DataLogModuleIOInputRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class DataLogMaintenanceIOInputView : UserControl
    {
        /// <summary>
        ///  the Input IO Module
        /// </summary>
        public DataLogMaintenanceIOInputView()
        {
            InitializeComponent();
        }

        #region Private Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        private MaintenanceIOInputViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Private Properties
    }
}