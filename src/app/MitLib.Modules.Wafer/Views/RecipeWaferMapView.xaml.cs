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
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.Wafer.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for WaferMapView.xaml
    /// </summary>
    //[Export("RecipeWaferMapView")]
    //[ViewExport(RegionName = RegionNames.PackageInfoMainRegion)]
    [ViewSortHint("03")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class RecipeWaferMapView
    {
        [ImportingConstructor]
        public RecipeWaferMapView()
        {
            InitializeComponent();
        }

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public RecipeWaferMapViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
            get { return (RecipeWaferMapViewModel)DataContext; }
        }
    }
}