// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RealTimeULTBinCodeView.cs" company="MIT">
//
// </copyright>
// <summary>
//   The SystemView.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Wafer.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.Wafer.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Text.RegularExpressions;
    using System.Windows.Controls;
    using System.Windows.Data;
    using System.Windows.Input;

    /// <summary>
    /// Interaction logic for RealTimeULTBinCodeView.xaml
    /// </summary>
    //[Export("SystemView")]
    //[ViewExport(RegionName = RegionNames.SetupMainRegion)]
    [ViewSortHint("04")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class RealTimeULTBinCodeView : UserControl
    {
        public RealTimeULTBinCodeView()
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
        private RealTimeULTBinCodeViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
            get { return (RealTimeULTBinCodeViewModel)this.DataContext; }
        }

        #endregion

    }
}