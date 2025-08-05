// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PackageMgmtView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for PackageMgmtView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Recipes.Views
{
    using MitLib.Modules.Recipes.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for PackageMgmtView.xaml
    /// </summary>
    //[Export("PackageMgmtView")]
    //[ViewExport(RegionName = RegionNames.RecipesMainRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class PackageMgmtView
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initialize an instance of <see cref="PackageMgmtView"/> class.
        /// </summary>
        public PackageMgmtView()
        {
            InitializeComponent();
        }

        #endregion Constructors and Destructors

        #region Public Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public PackageMgmtViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
            get { return (PackageMgmtViewModel)this.DataContext; }
        }
        private void DataGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ViewModel.OnMouseDoubleClick();
        }
        private void ListView_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ViewModel.OnMouseDoubleClick_AddExportPackageModule();
        }
        private void ListView_MouseDoubleClick_1(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ViewModel.OnMouseDoubleClick_RemoveExportPackageModule();
        }
        #endregion Public Properties
    }
}