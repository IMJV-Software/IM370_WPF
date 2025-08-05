#define CODE_ANALYSIS

namespace MitLib.Modules.Jobs.Views
{
    using MitLib.Modules.Jobs.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Text.RegularExpressions;
    using System.Windows.Controls;
    using System.Windows.Input;

    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class JobsLotsControlView : UserControl
    {

        public JobsLotsControlView()
        {
            this.InitializeComponent();
        }

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public JobsLotsControlViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
            get { return (JobsLotsControlViewModel)this.DataContext; }
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void lotComboBox_DropDownOpened(object sender, System.EventArgs e)
        {
            ViewModel.AddLotNumberToComboBox();
        }

        private void lotComboBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex filterRegex = new Regex(@"([/*:??<>""|\\])");

            if (filterRegex.IsMatch(e.Text))
            {
                e.Handled = true;
                return;
            }
        }
    }
}