using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using System.Windows.Input;
using MitLib.Modules.Reports.ViewModels;

namespace MitLib.Modules.Reports.Views
{
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class LotAutoDeleteView : UserControl
    {
        public LotAutoDeleteView()
        {
            InitializeComponent();
        }

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        private LotAutoDeleteViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }
    }
}