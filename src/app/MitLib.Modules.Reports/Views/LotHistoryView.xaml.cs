namespace MitLib.Modules.Reports.Views
{
    using Microsoft.Practices.Prism.Regions;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Windows.Controls;
    using System.Linq;
    using MitLib.Modules.Reports.ViewModels;

    [ViewSortHint("01")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class LotHistoryView
    {
        public LotHistoryView()
        {
            InitializeComponent();
        }

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public LotHistoryViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
            get { return (LotHistoryViewModel)DataContext; }
        }
    }
}