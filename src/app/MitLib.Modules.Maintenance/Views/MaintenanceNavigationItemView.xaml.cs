// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MaintenanceNavigationItemView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for MaintenanceNavigationItemView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Maintenance.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.Maintenance.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for MaintenanceNavigationItemView.xaml
    /// </summary>
    //[Export("MaintenanceNavigationItemView")]
    //[ViewExport(RegionName = RegionNames.NavigatorRegion)]
    [ViewSortHint("02")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class MaintenanceNavigationItemView
    {
        #region Constructors and Destructors

        public MaintenanceNavigationItemView()
        {
            this.InitializeComponent();
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        public MaintenanceNavigationItemViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}