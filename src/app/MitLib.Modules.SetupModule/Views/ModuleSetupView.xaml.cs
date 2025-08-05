// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ModuleSetupView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for ModuleSetupView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.SetupModule.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.SetupModule.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Windows.Controls;

    /// <summary>
    /// Interaction logic for SetupModuleView.xaml
    /// </summary>
    /// /// <summary>
    ///     Interaction logic for SecsGemView.xaml
    /// </summary>
    //[Export("ModuleSetupView")]
    //[ViewExport(RegionName = RegionNames.SetupMainRegion)]
    [ViewSortHint("01")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class ModuleSetupView : UserControl
    {
        public ModuleSetupView()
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
        private ModuleSetupViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Properties

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //  Thread.Sleep(200);
        }
    }
}