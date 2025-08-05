// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemDatasetViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The secs gem SecsGemDatasetViewModel.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.SecsGem.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Win32;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Modules.SecsGem.Data;
    using MitLib.Modules.SecsGem.Events;
    using MitLib.Modules.SecsGem.Interfaces;
    using MitLib.Modules.SecsGem.Models;
    using MitLib.Modules.SecsGem.Services;
    using MitLib.Utility.IniFiles;
    using System.ComponentModel.Composition;
    using System.IO;
    using System.Windows;
    using System.Windows.Input;

    /// <summary>
    ///     The secs gem SecsGemDatasetViewModel.
    /// </summary>
    [Export]
    public class SecsGemDatasetViewModel : ViewModelBase
    {
        #region Fields
        private bool IsEnableCommunicating = false;
        /// <summary>
        ///     The mapdat a_ folder.
        /// </summary>
        private const string DATASET_FOLDER = "D:\\DataSet";

        private readonly IEventAggregator eventAggregator;
        public IniFile ticongigfile = new IniFile(IniConstData.TICONFIG_INI);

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
        public SecsGemDatasetViewModel(IEventAggregator _eventAggregator, ISecsGemService machineService)
        {
            this.m_SecsgemService = machineService;
            this.eventAggregator = _eventAggregator;
            this.DatasettDownloadCommand = new DelegateCommand(this.SecsGemDatasetDownLoad);
            this.DatasetUploadCommand = new DelegateCommand(this.SecsGemDatasetUpLoad);

            this.eventAggregator.GetEvent<SecsGemDataSetDownloadedEvent>().Subscribe(this.OnDatasetDownloaded, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SecsGemDataSetUploadedEvent>().Subscribe(this.OnDatasetUploaded, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SecsGemConnectedEvent>().Subscribe(this.OnHandlerLinkState, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SecsGemLinkStateEvent>().Subscribe(this.OnLinkStateChange, ThreadOption.UIThread);

            IsConnected = false;
            isdatasetvisible = ticongigfile.GetBool("GENERAL SETTINGS", "DataSetEnable", "0");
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
        /// Get and set visible for dataset view
        /// </summary>
        public bool isdatasetvisible
        {
            get
            {
                return this.GetValue(() => this.isdatasetvisible);
            }

            set
            {
                this.SetValue(() => this.isdatasetvisible, value);
            }
        }

        /// <summary>
        ///     Gets or sets the dataset download command.
        /// </summary>
        public ICommand DatasettDownloadCommand { get; set; }

        /// <summary>
        ///     Gets or sets the dataset download command.
        /// </summary>
        public ICommand DatasetUploadCommand { get; set; }

        /// <summary>
        ///     Gets or sets the strip map id.
        /// </summary>
        public string DatasetFileName { get; set; }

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
        /// The on Dataset downloaded.
        /// </summary>
        /// <param name="replymessage">
        /// The replymessage.
        /// </param>
        public void OnDatasetDownloaded(SecsGemReplyMessage replymessage)
        {
            if (replymessage.message == SecsGemReplyMessage.FAILED)
            {
                MessageBox.Show("Fail to download Dataset!", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);

                return;
            }

            string msg = "Dataset [" + replymessage.message + "] is downloaded successful!";
            MessageBox.Show(msg, "Information!", MessageBoxButton.OK, MessageBoxImage.Information);
            this.m_SecsgemService.SendUpdateRecipeList();
        }

        /// <summary>
        /// The on Dataset uploaded.
        /// </summary>
        /// <param name="replymessage">
        /// The replymessage.
        /// </param>
        public void OnDatasetUploaded(SecsGemReplyMessage replymessage)
        {
            if (replymessage.message == SecsGemReplyMessage.FAILED)
            {
                MessageBox.Show("Fail to upload Dataset!", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);

                return;
            }

            string msg = "Dataset [" + replymessage.message + "] is uploaded successful!";
            MessageBox.Show(msg, "Information!", MessageBoxButton.OK, MessageBoxImage.Information);
            this.m_SecsgemService.SendUpdateRecipeList();
        }

        /// <summary>
        ///     The secs gem dataset down load.
        /// </summary>
        public void SecsGemDatasetDownLoad()
        {
            if (string.IsNullOrEmpty(this.DatasetFileName))
            {
                MessageBox.Show(
                    "Please key in Dataset File Name to download! Dataset File Name is empty!",
                    "Error!",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            string msg = "Do you want to download Dataset File [" + this.DatasetFileName + "] from host?";
            if (MessageBoxResult.Yes != MessageBox.Show(msg, "Confimation!", MessageBoxButton.YesNo))
            {
                return;
            }

            this.m_SecsgemService.SendDownloadData(this.DatasetFileName);
            this.eventAggregator.GetEvent<SecsgemSendMapManualRequest>().Publish(true);
        }

        /// <summary>
        /// The secs gem dataset up load.
        /// </summary>
        public void SecsGemDatasetUpLoad()
        {
            var myDialog = new OpenFileDialog();
            myDialog.Filter = "Map Files(*.*)|*.*";
            myDialog.CheckFileExists = true;
            myDialog.Multiselect = false;
            myDialog.InitialDirectory = DATASET_FOLDER;
            if (myDialog.ShowDialog() != true)
            {
                MessageBox.Show(
                    "Please select the Dataset file from dialog box to upload!",
                    "Error!",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }
            string strname = Path.GetFileName(myDialog.FileName);
            if (strname == "")
            {
                MessageBox.Show(
                    "Dataset File Name ia empty! Please select the dataset file to upload!",
                    "Error!",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }
            this.m_SecsgemService.SendUploadData(strname);
            this.eventAggregator.GetEvent<SecsgemSendMapManualRequest>().Publish(true);
        }

        #endregion Public Methods and Operators
    }
}