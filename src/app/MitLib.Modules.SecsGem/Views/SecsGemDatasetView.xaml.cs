// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemDatasetView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for SecsGemDatasetView.xaml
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
    ///     Interaction logic for SecsGemDatasetView.xaml
    /// </summary>
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class SecsGemDatasetView : UserControl
    {
        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="SecsGemDatasetView" /> class.
        /// </summary>
        public SecsGemDatasetView()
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
        private SecsGemDatasetViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Properties
    }
}