namespace MitLib.Modules.SetupSystem.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.SetupSystem.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Text.RegularExpressions;
    using System.Windows.Controls;
    using System.Windows.Input;

    [ViewSortHint("01")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class TraceTimeDataView : UserControl
    {
        public TraceTimeDataView()
        {
            InitializeComponent();
        }

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        private TraceTimeDataViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }
    }
}