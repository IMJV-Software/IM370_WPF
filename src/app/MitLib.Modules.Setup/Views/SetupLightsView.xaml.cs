// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SetupLights.xaml.cs" company="">
// </copyright>
// <summary>
//   Interaction logic for SetupLights.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------
#define CODE_ANALYSIS

namespace MitLib.Modules.Setup.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.Setup.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Text.RegularExpressions;
    using System.Windows.Input;

    /// <summary>
    ///     Interaction logic for SetupLights.xaml
    /// </summary>
    //[Export("SetupLights")]
    ////[ViewExport(RegionName = RegionNames.SetupMainRegion)]
    [ViewSortHint("02")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class SetupLightsView
    {
        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="SetupLightsView" /> class.
        /// </summary>
        public SetupLightsView()
        {
            this.InitializeComponent();
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        ///     Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        public SetupLightsViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        #endregion Public Properties
    }
}