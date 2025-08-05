// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SetupCommView.cs" company="MIT">
//
// </copyright>
// <summary>
//   The Setup Comm View.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.SetupComm.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.SetupComm.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Windows.Controls;

    /// <summary>
    /// Interaction logic for SetupCommView.xaml
    /// </summary>
    //[ViewExport(RegionName = RegionNames.SetupMainRegion)]
    [ViewSortHint("09")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class SetupCommView : UserControl
    {
        public SetupCommView()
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
        private SetupCommViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Properties
    }
}