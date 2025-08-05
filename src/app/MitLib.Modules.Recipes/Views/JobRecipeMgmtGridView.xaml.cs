// --------------------------------------------------------------------------------------------------------------------
// <copyright file="JobRecipeMgmtGridView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for JobRecipeMgmtGridView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------
#define CODE_ANALYSIS

namespace MitLib.Modules.Recipes.Views
{
    using MitLib.Modules.Recipes.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Windows.Controls;

    /// <summary>
    /// Interaction logic for JobRecipeMgmtGridView.xaml
    /// </summary>
    //[Export("JobRecipeMgmtGridView")]
    //[ViewExport(RegionName = RegionNames.JobsRecipeRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class JobRecipeMgmtGridView : UserControl
    {
        #region Constructors and Destructors

        public JobRecipeMgmtGridView()
        {
            InitializeComponent();
        }

        #endregion Constructors and Destructors

        private void DG1_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            string headername = e.Column.Header.ToString();

            //Cancel the column you don't want to generate
            if (headername == "ID")
            {
                e.Cancel = true;
            }
            if (headername == "RecipeStatus")
            {
                e.Cancel = true;
            }
        }

        #region Public Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public JobRecipeMgmtGridViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
            get { return (JobRecipeMgmtGridViewModel)this.DataContext; }
        }

        #endregion Public Properties

        /// <summary>
        /// Event for Gridview MouseDoubleClick
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void jobgrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ViewModel.OnMouseDoubleClick();
        }
    }
}