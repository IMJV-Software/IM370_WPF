// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PackageInfoMainView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for PackageInfoMainView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Recipes.Views
{
    using MitLib.Modules.Recipes.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for PackageInfoMainPage.xaml
    /// </summary>
    //[Export("PackageInfoMainView")]
    //[ViewExport(RegionName = RegionNames.WorkspaceRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class PackageInfoMainView
    {
        public PackageInfoMainView()
        {
            InitializeComponent();
        }

        #region Public Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public PackageInfoMainViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}