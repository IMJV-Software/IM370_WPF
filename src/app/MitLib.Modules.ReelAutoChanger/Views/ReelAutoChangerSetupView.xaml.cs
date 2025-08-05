// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ReelAutoChangerSetupView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for ReelAutoChangerSetupView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.ReelAutoChanger.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.ReelAutoChanger.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Text.RegularExpressions;
    using System.Windows.Controls;
    using System.Windows.Input;

    /// <summary>
    /// Interaction logic for ReelAutoChangerSetupView.xaml
    /// </summary>
    [Export]
    //[ViewExport(RegionName = RegionNames.ModuleSetupRegion)]
    [ViewSortHint("04")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public partial class ReelAutoChangerSetupView : UserControl
    {
        public ReelAutoChangerSetupView()
        {
            InitializeComponent();
        }

        /// <summary>
        ///     Sets the view model.
        /// </summary>
        [Import]
        private ReelAutoChangerSetupViewModel ViewModel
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
    }
}