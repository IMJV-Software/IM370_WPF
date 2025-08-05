// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SetupLights.xaml.cs" company="">
// </copyright>
// <summary>
//   Interaction logic for SetupLights.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------
#define CODE_ANALYSIS

namespace MitLib.Modules.Recipes.Views
{
    using System.ComponentModel.Composition;

    /// <summary>
    /// Interaction logic for RecipesView.xaml
    /// </summary>
    //[Export("RecipesView")]
    //[ViewExport(RegionName=RegionNames.WorkspaceRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class RecipesView
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of <see cref="RecipesView"/> class.
        /// </summary>
        public RecipesView()
        {
            this.InitializeComponent();
        }

        #endregion Constructors and Destructors
    }
}