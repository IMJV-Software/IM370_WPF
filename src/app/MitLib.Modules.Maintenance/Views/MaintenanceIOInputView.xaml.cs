// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MaintenanceIOInputView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for MaintenanceIOInputView.xaml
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
    /// Interaction logic for MaintenanceIOInputView.xaml
    /// </summary>
    //[Export("ModuleIOInputView")]
    //[ViewExport(RegionName = ModuleRegionNames.ModuleIOInputRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class MaintenanceIOInputView : UserControl
    {
        /// <summary>
        ///  the Input IO Module
        /// </summary>
        public MaintenanceIOInputView()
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