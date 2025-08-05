// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LotMessageView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for LotMessageView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Reports.Views
{
    using Microsoft.Practices.Prism.Regions;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using MitLib.Modules.Reports.ViewModels;

    /// <summary>
    /// Interaction logic for ProcessInfoView.xaml
    /// </summary>
    //[Export("LotMessageView")]
    //[ViewExport(RegionName = ReportRegionNames.LotReportMainRegion)]
    [ViewSortHint("02")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class LotMessageView
    {
        public LotMessageView()
        {
            InitializeComponent();
        }

        #region Public Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public LotMessageViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}