using System.Windows;
using System.Windows.Input;

// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MaintenanceMotorView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for MaintenanceMotorView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Maintenance.Views
{
    using MitLib.Modules.Maintenance.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Windows.Controls;

    /// <summary>
    /// Interaction logic for MaintenanceMotorView.xaml
    /// </summary>
    //[Export("ModuleMotorView")]
    //[ViewExport(RegionName = ModuleRegionNames.ModuleMotorRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class MaintenanceMotorView : UserControl
    {
        /// <summary>
        ///  The Module Motor View
        /// </summary>
        public MaintenanceMotorView()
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
        private MaintenanceMotorViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
            get { return (MaintenanceMotorViewModel)this.DataContext; }
        }

        #endregion Properties

        private void RadioButton_Click(object sender, RoutedEventArgs e)
        {
        }

        private void TreeViewItem_PreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //this will suppress the event that is causing the nodes to expand/contract
            //e.Handled = true;
            ViewModel.OnMouseDoubleClick();
        }
    }
}