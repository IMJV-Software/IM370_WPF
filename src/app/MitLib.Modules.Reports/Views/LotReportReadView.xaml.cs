using MitLib.Modules.Reports.ViewModels;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;

namespace MitLib.Modules.Reports.Views
{
    /// <summary>
    /// Interaction logic for LotReportReadView.xaml
    /// </summary>
    [Export]
    public partial class LotReportReadView : UserControl
    {
        [ImportingConstructor]
        public LotReportReadView()
        {
            InitializeComponent();
        }

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public LotReportReadViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }
    }
}