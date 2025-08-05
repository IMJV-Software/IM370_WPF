// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ULTMapBatchConversionView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for ULTMapBatchConversionView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Wafer.Views
{
    using MitLib.Modules.Wafer.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for ULTMapBatchConversionView.xaml
    /// </summary>
    //[Export("ULTMapBatchConversionView")]
    //[ViewExport(RegionName = RegionNames.WorkspaceRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class ULTMapBatchConversionView
    {
        public ULTMapBatchConversionView()
        {
            InitializeComponent();
        }

        #region Public Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public ULTMapBatchConversionViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
            get { return (ULTMapBatchConversionViewModel)this.DataContext; }
        }

        #endregion Public Properties
    }
}