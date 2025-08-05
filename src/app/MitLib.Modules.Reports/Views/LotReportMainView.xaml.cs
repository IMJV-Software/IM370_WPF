namespace MitLib.Modules.Reports.Views
{
    using Microsoft.Practices.Prism.Regions;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using MitLib.Modules.Reports.ViewModels;

    /// <summary>
    /// Interaction logic for LotReportMainView.xaml
    /// </summary>
    //[Export("LotReportMainView")]
    //[ViewExport(RegionName = RegionNames.WorkspaceRegion)]
    [ViewSortHint("04")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class LotReportMainView
    {
        public LotReportMainView()
        {
            InitializeComponent();
        }

        #region Public Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public LotReportMainViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}