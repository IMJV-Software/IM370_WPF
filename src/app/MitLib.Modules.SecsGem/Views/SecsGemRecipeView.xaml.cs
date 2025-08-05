// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemRecipeView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for SecsGemRecipeView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

#define CODE_ANALYSIS

namespace MitLib.Modules.SecsGem.Views
{
    using MitLib.Modules.SecsGem.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Windows.Controls;

    /// <summary>
    ///     Interaction logic for SecsGemRecipeView.xaml
    /// </summary>
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class SecsGemRecipeView : UserControl
    {
        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="SecsGemRecipeView" /> class.
        /// </summary>
        public SecsGemRecipeView()
        {
            this.InitializeComponent();
        }

        #endregion Constructors and Destructors

        #region Properties

        /// <summary>
        ///     Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        private SecsGemRecipeViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Properties
    }
}