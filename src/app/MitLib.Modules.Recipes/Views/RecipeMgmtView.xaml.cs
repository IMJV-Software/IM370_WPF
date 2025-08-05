// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RecipeMgmtView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for RecipeMgmtView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Recipes.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.Recipes.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for RecipeMgmtView.xaml
    /// </summary>
    //[Export("RecipeMgmtView")]
    //[ViewExport(RegionName = RegionNames.RecipesMainRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [ViewSortHint("01")]
    [Export]
    public partial class RecipeMgmtView
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initialize an instance of <see cref="RecipeMgmtView"/> class.
        /// </summary>
        public RecipeMgmtView()
        {
            InitializeComponent();
        }

        //private void DG1_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        //{
        //    string headername = e.Column.Header.ToString();

        //    //Cancel the column you don't want to generate
        //    if (headername == "ID")
        //    {
        //        e.Cancel = true;
        //    }
        //    if (headername == "RecipeStatus")
        //    {
        //        e.Cancel = true;
        //    }
        //}

        #endregion Constructors and Destructors

        #region Public Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public RecipeMgmtViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}