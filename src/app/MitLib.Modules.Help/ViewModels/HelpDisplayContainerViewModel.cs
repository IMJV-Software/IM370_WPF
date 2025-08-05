namespace MitLib.Modules.Help.ViewModels
{
    using Events;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using System;
    using System.ComponentModel.Composition;

    [Export]
    public class HelpDisplayContainerViewModel : ViewModelBase
    {
        #region Private Fields

        private IEventAggregator eventAggregator;

        #endregion Private Fields

        #region Constrcutors and Distructors

        [ImportingConstructor]
        public HelpDisplayContainerViewModel(IEventAggregator eventAggregator)
        {
            this.eventAggregator = eventAggregator;

            this.eventAggregator.GetEvent<UpdateManualContentEvent>().Subscribe(UpdateManualContent, ThreadOption.UIThread);
        }

        #endregion Constrcutors and Distructors

        #region Public Properties

        public Uri HtmToDisplay
        {
            get { return GetValue(() => HtmToDisplay); }
            set { SetValue(() => HtmToDisplay, value); }
        }

        #endregion Public Properties

        #region Private Methods

        private void UpdateManualContent(Uri newUri)
        {
            //TODO verify the passed in uri is different with current one

            HtmToDisplay = newUri;
        }

        #endregion Private Methods
    }
}