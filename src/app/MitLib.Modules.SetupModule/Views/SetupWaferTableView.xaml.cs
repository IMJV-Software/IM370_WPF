// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SetupWaferTableView.xaml.cs" company="MIT">
//   
// </copyright>
// <summary>
//   Interaction logic for SetupWaferTableView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.SetupModule.Views
{
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Windows.Controls;

    using MitLib.Infrastructure.Behavior;
    using MitLib.Modules.SetupModule.ViewModels;
    using Infrastructure;
    using System.Windows.Input;
    using System.Text.RegularExpressions;

    ///  /// <summary>
    /// Interaction logic for ModuleMainView.xaml
    /// </summary>
    //[Export("SetupWaferTableView")]
    //[ViewExport(RegionName = RegionNames.SetupWaferTableRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class SetupWaferTableView : UserControl
    {
        public SetupWaferTableView()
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
        private SetupWaferTableViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }
        #endregion
    }
}
