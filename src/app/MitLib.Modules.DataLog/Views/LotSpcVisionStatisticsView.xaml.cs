namespace MitLib.Modules.DataLog.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.DataLog.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Windows;
    using System.Windows.Controls;

    [ViewSortHint("02")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class LotSpcVisionStatisticsView
    {
        public LotSpcVisionStatisticsView()
        {
            InitializeComponent();
        }

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public LotSpcVisionStatisticsViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }
    }
}