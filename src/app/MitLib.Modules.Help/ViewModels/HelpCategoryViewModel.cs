
namespace MitLib.Modules.Help.ViewModels
{
    using Infrastructure.Data;
    using MitLib.Modules.Help.Events;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;

    using System;
    using System.ComponentModel.Composition;
    using System.Windows.Input;

    [Export]
    public class HelpCategoryViewModel:ViewModelBase
    {
        #region Private Fields
        private ICommand showPowerUpCommand;
        private ICommand showChangeKitTnRCommand;
        private ICommand showSampleSwf2;
        private ICommand showPDFsample1;
        private ICommand showPDFsample2;

        private IEventAggregator eventAggregator;
        #endregion

        #region Constructor and Destructor
        [ImportingConstructor]
        public HelpCategoryViewModel(IEventAggregator eventAggregator)
        {
            this.eventAggregator = eventAggregator;

            showPowerUpCommand = new DelegateCommand(this.ShowHTM1);
            showChangeKitTnRCommand = new DelegateCommand(this.showHTM2);
            showSampleSwf2 = new DelegateCommand(showSWF2);
            showPDFsample1 = new DelegateCommand(showPDF1);
            showPDFsample2 = new DelegateCommand(showPDF2);
        }
        #endregion

        #region Public Properties
        public ICommand ShowPowerUpCommand
        {
            get { return this.showPowerUpCommand; }
        }

        public ICommand ShowChangeKitTnRCommand
        {
            get { return this.showChangeKitTnRCommand; }
        }
		public ICommand ShowSampleSwf2
        {
            get { return this.showSampleSwf2; }
        }
        public ICommand ShowPDFsample1
        {
            get { return this.showPDFsample1; }
        }
        public ICommand ShowPDFsample2
        {
            get { return this.showPDFsample2; }
        }
        #endregion

        #region Private Methods
        private void ShowHTM1()
        {
            eventAggregator.GetEvent<UpdateManualContentEvent>().Publish(new Uri("pack://siteoforigin:,,,/HelpResourceHTM/swfSample.htm"));
        }

        private void showHTM2()
        {
            eventAggregator.GetEvent<UpdateManualContentEvent>().Publish(new Uri("pack://siteoforigin:,,,/HelpResourceHTM/test.htm"));
        }

        private void showSWF2()
        {
            eventAggregator.GetEvent<UpdateManualContentEvent>().Publish(new Uri("pack://siteoforigin:,,,/HelpResourceHTM/test2.htm"));
        }
        private void showPDF1()
        {
            eventAggregator.GetEvent<UpdateManualContentEvent>().Publish(new Uri(@"file://D:\Machine\Manual\PDF\OM\C320-OM3_Set-Up_5S_rev1.pdf#page=6"));
        }
        private void showPDF2()
        {
            eventAggregator.GetEvent<UpdateManualContentEvent>().Publish(new Uri(@"file://D:\Machine\Manual\PDF\OM\C320-OM1_Safety_rev1.pdf#page=2"));
        }
        #endregion
    }
}
