// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemStripMapViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The secs gem strip map view model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.SecsGem.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Modules.SecsGem.Data;
    using MitLib.Modules.SecsGem.Events;
    using MitLib.Modules.SecsGem.Interfaces;
    using MitLib.Modules.SecsGem.Models;
    using MitLib.Modules.SecsGem.Services;
    using System.ComponentModel.Composition;
    using System.Windows;
    using System.Windows.Input;

    /// <summary>
    ///     The secs gem strip map view model.
    /// </summary>
    [Export]
    public class SecsGemStripMapViewModel : ViewModelBase
    {
        #region Fields
        private bool IsEnableCommunicating = false;

        private readonly IEventAggregator eventAggregator;

        /// <summary>
        ///     The m_ secsgem service.
        /// </summary>
        private readonly ISecsGemService m_SecsgemService;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SecsGemStripMapViewModel"/> class.
        /// </summary>
        /// <param name="eventAggregator">
        /// The event aggregator.
        /// </param>
        /// <param name="machineService">
        /// The machine service.
        /// </param>
        [ImportingConstructor]
        public SecsGemStripMapViewModel(IEventAggregator _eventAggregator, ISecsGemService machineService)
        {
            this.m_SecsgemService = machineService;
            this.eventAggregator = _eventAggregator;
            this.StripMapDownloadCommand = new DelegateCommand(this.SecsGemStripMapDownLoad);
            this.eventAggregator.GetEvent<SecsGemStripMapDownloadedEvent>().Subscribe(this.OnStripMapDownloaded, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SecsGemConnectedEvent>().Subscribe(this.OnHandlerLinkState, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SecsGemLinkStateEvent>().Subscribe(this.OnLinkStateChange, ThreadOption.UIThread);
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        ///     Gets or sets a value indicating whether is connected.
        /// </summary>
        public bool IsConnected
        {
            get
            {
                return this.GetValue(() => this.IsConnected);
            }

            set
            {
                this.SetValue(() => this.IsConnected, value);
            }
        }

        /// <summary>
        ///     Gets or sets the strip map download command.
        /// </summary>
        public ICommand StripMapDownloadCommand { get; set; }

        /// <summary>
        ///     Gets or sets the strip map id.
        /// </summary>
        public string StripMapID { get; set; }

        #endregion Public Properties

        #region Public Methods and Operators

        /// <summary>
        /// Link state change
        /// </summary>
        /// <param name="enumHandlerLink">
        /// The enum Handler Link.
        /// </param>
        public void OnHandlerLinkState(SGHandlerLinkStateEnum enumHandlerLink)
        {
            if (enumHandlerLink == SGHandlerLinkStateEnum.SG_Connected)
            {
                this.IsConnected = IsEnableCommunicating ? true : false;
            }
            else
            {
                this.IsConnected = false;
            }
        }
        /// <summary>
        /// Link state change
        /// </summary>
        /// <param name="enumLink">
        /// </param>
        public void OnLinkStateChange(SGLinkStateEnum enumLink)
        {
            if (enumLink == SGLinkStateEnum.SG_Communicating)
            {
                IsEnableCommunicating = true;
            }
            else
            {
                IsEnableCommunicating = false;
            }
            this.IsConnected = IsEnableCommunicating ? true : false;
        }
        /// <summary>
        /// The on strip map downloaded.
        /// </summary>
        /// <param name="replymessage">
        /// The replymessage.
        /// </param>
        public void OnStripMapDownloaded(SecsGemReplyMessage replymessage)
        {
            if (replymessage.message == SecsGemReplyMessage.FAILED)
            {
                MessageBox.Show("Fail to download strip map!", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);

                return;
            }

            string msg = "Strip Map [" + replymessage.message + "] is downloaded successful!";
            MessageBox.Show(msg, "Information!", MessageBoxButton.OK, MessageBoxImage.Information);
            this.m_SecsgemService.SendUpdateRecipeList();
        }

        /// <summary>
        ///     The secs gem strip map down load.
        /// </summary>
        public void SecsGemStripMapDownLoad()
        {
            if (string.IsNullOrEmpty(this.StripMapID))
            {
                MessageBox.Show(
                    "Please key in strip map ID to download! Strip Map ID is empty!",
                    "Error!",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            string msg = "Do you want to download strip map [" + this.StripMapID + "] from host?";
            if (MessageBoxResult.Yes != MessageBox.Show(msg, "Confimation!", MessageBoxButton.YesNo))
            {
                return;
            }

            this.m_SecsgemService.SendDownloadStripMap(this.StripMapID);
            this.eventAggregator.GetEvent<SecsgemSendMapManualRequest>().Publish(true);
        }

        #endregion Public Methods and Operators
    }
}