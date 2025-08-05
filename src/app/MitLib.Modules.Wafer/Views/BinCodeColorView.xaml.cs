// --------------------------------------------------------------------------------------------------------------------
// <copyright file="BinCodeColorView.cs" company="MIT">
//
// </copyright>
// <summary>
//   The BinCodeColorView.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Wafer.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.Wafer.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Windows.Controls;

    /// <summary>
    /// Interaction logic for VirtualHomeView.xaml
    /// </summary>
    //[Export("BinCodeColorView")]
    //[ViewExport(RegionName = RegionNames.SetupMainRegion)]
    [ViewSortHint("08")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class BinCodeColorView : UserControl
    {
        [ImportingConstructor]
        public BinCodeColorView()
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
        private BinCodeColorViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }

            get { return (BinCodeColorViewModel)DataContext; }
        }

        #endregion Properties
    }
}