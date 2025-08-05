// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemStripMapView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for SecsGemStripMapView.xaml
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
    ///     Interaction logic for SecsGemStripMapView.xaml
    /// </summary>
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class SecsGemStripMapView : UserControl
    {
        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="SecsGemStripMapView" /> class.
        /// </summary>
        public SecsGemStripMapView()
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
        private SecsGemStripMapViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Properties
    }
}