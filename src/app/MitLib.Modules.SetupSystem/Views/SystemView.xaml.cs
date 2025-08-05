// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SystemView.cs" company="MIT">
//
// </copyright>
// <summary>
//   The SystemView.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.SetupSystem.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.SetupSystem.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Text.RegularExpressions;
    using System.Windows.Controls;
    using System.Windows.Input;

    /// <summary>
    /// Interaction logic for SystemView.xaml
    /// </summary>
    //[Export("SystemView")]
    //[ViewExport(RegionName = RegionNames.SetupMainRegion)]
    [ViewSortHint("00")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class SystemView : UserControl
    {
        public SystemView()
        {
            InitializeComponent();
        }

        #region Properties

        /// <summary>
        ///     Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        private SystemViewModel ViewModel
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

        #endregion Properties
    }
}