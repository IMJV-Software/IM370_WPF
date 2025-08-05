// --------------------------------------------------------------------------------------------------------------------
// <copyright file="WaferMapView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for WaferMapView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Wafer.Views
{
    using MitLib.Modules.Wafer.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for WaferMapView.xaml
    /// </summary>
    //[Export("WaferMapView")]
    //[ViewExport(RegionName = RegionNames.WorkspaceRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class WaferMapView
    {
        public WaferMapView()
        {
            InitializeComponent();
        }

        #region Public Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public WaferMapViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
            get { return (WaferMapViewModel)this.DataContext; }
        }

        #endregion Public Properties
    }
}