namespace MitLib.Modules.Reports.Views
{
    using Microsoft.Practices.Prism.Regions;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using MitLib.Modules.Reports.ViewModels;

    [ViewSortHint("04")]
    [Export]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public partial class LotReportView
    {
        public LotReportView()
        {
            InitializeComponent();
        }

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public LotReportViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }
    }
}