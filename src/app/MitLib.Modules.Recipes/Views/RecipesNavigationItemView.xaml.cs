// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RecipesNavigationItemView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for RecipesNavigationItemView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------
#define CODE_ANALYSIS

namespace MitLib.Modules.Recipes.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.Recipes.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for RecipesNavigationItemView.xaml
    /// </summary>
    //[Export("RecipesNavigationItemView")]
    ////[ViewExport(RegionName = RegionNames.NavigatorRegion)]
    [ViewSortHint("03")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class RecipesNavigationItemView
    {
        public RecipesNavigationItemView()
        {
            InitializeComponent();
        }

        #region Public Properties

        /// <summary>
        /// Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        public RecipesNavigationItemViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}