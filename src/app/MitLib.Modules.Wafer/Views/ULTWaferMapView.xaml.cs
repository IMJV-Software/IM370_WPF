// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ULTWaferMapView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for ULTWaferMapView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Wafer.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.Wafer.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Windows;
    using System.Windows.Controls;

    /// <summary>
    /// Interaction logic for WaferMapView.xaml
    /// </summary>
    //[Export("ULTWaferMapView")]
    ////[ViewExport(RegionName = RegionNames.DatalogMainRegion)]
    [ViewSortHint("12")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class ULTWaferMapView : UserControl
    {
        [ImportingConstructor]
        public ULTWaferMapView()
        {
            InitializeComponent();
        }

        #region Public Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public ULTWaferMapViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
                //ViewModel.FinalInitializeModel();
            }
            get { return (ULTWaferMapViewModel)DataContext; }
        }

        #endregion Public Properties

        private void Button_Click(object sender, RoutedEventArgs e)
        {
        }
    }
}