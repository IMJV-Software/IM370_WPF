// --------------------------------------------------------------------------------------------------------------------
// <copyright file="VirtualHomeView.cs" company="MIT">
//
// </copyright>
// <summary>
//   The VirtualHomeView.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.SetupSystem.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.SetupSystem.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Windows.Controls;

    /// <summary>
    /// Interaction logic for VirtualHomeView.xaml
    /// </summary>
    //[Export("VirtualHomeView")]
    //[ViewExport(RegionName = RegionNames.SetupMainRegion)]
    [ViewSortHint("06")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class VirtualHomeView : UserControl
    {
        public VirtualHomeView()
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
        private VirtualHomeViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Properties
    }
}