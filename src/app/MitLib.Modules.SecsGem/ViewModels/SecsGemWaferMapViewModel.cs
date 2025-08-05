// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemWaferMapViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The secs gem wafer map view model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.SecsGem.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Win32;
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
    ///     The secs gem wafer map view model.
    /// </summary>
    [Export]
    public class SecsGemWaferMapViewModel : ViewModelBase
    {
        #region Constants

        /// <summary>
        ///     The mapdat a_ folder.
        /// </summary>
        private const string MAPDATA_FOLDER = "D:\\MapData";

        #endregion Constants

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
        /// Initializes a new instance of the <see cref="SecsGemWaferMapViewModel"/> class.
        /// </summary>
        /// <param name="eventAggregator">
        /// The event aggregator.
        /// </param>
        /// <param name="machineService">
        /// The machine service.
        /// </param>
        [ImportingConstructor]
        public SecsGemWaferMapViewModel(IEventAggregator _eventAggregator, ISecsGemService machineService)
        {
            this.m_SecsgemService = machineService;
            this.eventAggregator = _eventAggregator;
            this.WaferMapDownloadCommand = new DelegateCommand(this.SecsGemWaferMapDownload);
            this.WaferMapUploadCommand = new DelegateCommand(this.SecsGemWaferMapUpload);
            this.eventAggregator.GetEvent<SecsGemWaferMapDownloadedEvent>().Subscribe(this.OnWaferMapDownloaded, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SecsGemWaferMapUploadedEvent>().Subscribe(this.OnWaferMapUploaded, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SecsGemConnectedEvent>().Subscribe(this.OnHandlerLinkState, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SecsGemLinkStateEvent>().Subscribe(this.OnLinkStateChange, ThreadOption.UIThread);

            this.FNLocation = "0";
            this.FFLocation = "0";
            this.OriginLocation = "0";
            this.BinCode = "1";
            this.NullBinCode = ".";
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        ///     Gets or sets the bin code.
        /// </summary>
        public string BinCode { get; set; }

        /// <summary>
        ///     Gets or sets the ff location.
        /// </summary>
        public string FFLocation { get; set; }

        /// <summary>
        ///     Gets or sets the fn location.
        /// </summary>
        public string FNLocation { get; set; }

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
        ///     Gets or sets the null bin code.
        /// </summary>
        public string NullBinCode { get; set; }

        /// <summary>
        ///     Gets or sets the origin location.
        /// </summary>
        public string OriginLocation { get; set; }

        /// <summary>
        ///     Gets or sets the wafer map download command.
        /// </summary>
        public ICommand WaferMapDownloadCommand { get; set; }

        /// <summary>
        ///     Gets or sets the wafer map id.
        /// </summary>
        public string WaferMapID { get; set; }

        /// <summary>
        ///     Gets or sets the wafer map upload command.
        /// </summary>
        public ICommand WaferMapUploadCommand { get; set; }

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
                this.IsConnected = IsEnableCommunicating?true:false;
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
        /// The on wafer map downloaded.
        /// </summary>
        /// <param name="replymessage">
        /// The replymessage.
        /// </param>
        public void OnWaferMapDownloaded(SecsGemReplyMessage replymessage)
        {
            if (replymessage.message == SecsGemReplyMessage.TIMEOUT)
            {
                MessageBox.Show("Fail to download wafer map!", "Time Out Error!", MessageBoxButton.OK, MessageBoxImage.Error);

                return;
            }

            if (replymessage.message == SecsGemReplyMessage.FAILED)
            {
                MessageBox.Show("Fail to download wafer map!", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);

                return;
            }

            string msg = "Wafer Map [" + replymessage.message + "] is downloaded successful!";
            MessageBox.Show(msg, "Information!", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// The on wafer map uploaded.
        /// </summary>
        /// <param name="replymessage">
        /// The replymessage.
        /// </param>
        public void OnWaferMapUploaded(SecsGemReplyMessage replymessage)
        {
            if (replymessage.message == SecsGemReplyMessage.FAILED)
            {
                MessageBox.Show("Fail to upload wafer map!", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);

                return;
            }

            string msg = "Wafer Map [" + replymessage.message + "] is uploaded successful!";
            MessageBox.Show(msg, "Information!", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        ///     The secs gem wafer map download.
        /// </summary>
        public void SecsGemWaferMapDownload()
        {
            var wafermap = new SecsGemWaferMap();
            wafermap.sWaferMapID = this.WaferMapID;
            wafermap.strFNLoc = this.FNLocation;
            wafermap.strRotAngle = this.FFLocation;
            wafermap.strOrgLoc = this.OriginLocation;
            wafermap.strBinCodeEq = this.BinCode;
            wafermap.strNullBinCodeEq = this.NullBinCode;

            if (string.IsNullOrEmpty(wafermap.sWaferMapID))
            {
                MessageBox.Show(
                    "Please key in wafer map ID to download! Wafer Map ID is empty!",
                    "Error!",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            string msg = "Do you want to download wafer map [" + wafermap.sWaferMapID + "] from host?";
            if (MessageBoxResult.Yes != MessageBox.Show(msg, "Confimation!", MessageBoxButton.YesNo))
            {
                return;
            }

            this.m_SecsgemService.SendDownloadWaferMap(wafermap);
            this.eventAggregator.GetEvent<SecsgemSendMapManualRequest>().Publish(true);
        }

        /// <summary>
        ///     The secs gem wafer map upload.
        /// </summary>
        public void SecsGemWaferMapUpload()
        {
            var myDialog = new OpenFileDialog();
            myDialog.Filter = "Map Files(*.map)|*.map";
            myDialog.CheckFileExists = true;
            myDialog.Multiselect = false;
            myDialog.InitialDirectory = MAPDATA_FOLDER;
            if (myDialog.ShowDialog() != true)
            {
                MessageBox.Show(
                    "Please select the wafermap file from dialog box to upload!",
                    "Error!",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            if (!myDialog.FileName.ToLower().Contains(".map"))
            {
                MessageBox.Show(
                    "Select Wrong Extension! Please select the wafer map file with [.map] extension!",
                    "Error!",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            this.m_SecsgemService.SendUploadWaferMap(myDialog.FileName);
            this.eventAggregator.GetEvent<SecsgemSendMapManualRequest>().Publish(true);
        }

        #endregion Public Methods and Operators
    }
}