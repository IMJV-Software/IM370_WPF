namespace MitLib.Modules.Wafer.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.Wafer.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Windows.Controls;

    [ViewSortHint("05")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class DataLogWaferMapView : UserControl
    {
        [ImportingConstructor]
        public DataLogWaferMapView()
        {
            InitializeComponent();
        }

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public DataLogWaferMapViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }

            get { return (DataLogWaferMapViewModel)DataContext; }
        }
    }
}