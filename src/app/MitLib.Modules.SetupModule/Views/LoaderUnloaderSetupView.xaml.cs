namespace MitLib.Modules.SetupModule.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.SetupModule.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    
    [ViewSortHint("02")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class LoaderUnloaderSetupView
    {
        public LoaderUnloaderSetupView()
        {
            InitializeComponent();
        }

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public LoaderUnloaderSetupViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
            get { return (LoaderUnloaderSetupViewModel)this.DataContext; }
        }

        private void Jog_DropDownClosed(object sender, System.EventArgs e)
        {
            ViewModel.JogDistance_DropDownClosed();
        }

        private void LoadType_DropDownClosed(object sender, System.EventArgs e)
        {
            ViewModel.LoadType_DropDownClosed();
        }

        private void PLCParameter_DropDownClosed(object sender, System.EventArgs e)
        {
            ViewModel.Parameter_DropDownClosed();
        }

        private void PLCAlarm_DropDownClosed(object sender, System.EventArgs e)
        {
            ViewModel.Alarm_DropDownClosed();
        }

        private void JogXButton_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ViewModel.OnJogXSet();
        }

        private void JogXButton_MouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ViewModel.OnJogXReset();
        }

        private void JogZButton_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ViewModel.OnJogZSet();
        }

        private void JogZButton_MouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ViewModel.OnJogZReset();
        }
    }
}