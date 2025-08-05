// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemHandlerService.cs" company="">
//
// </copyright>
// <summary>
//   The secs gem service.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.SecsGem.Services
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using MitLib.Modules.SecsGem.Data;
    using MitLib.Modules.SecsGem.Events;
    using MitLib.Modules.SecsGem.Interfaces;
    using MitLib.Modules.SecsGem.Models;
    using MitLib.Utility.IniFiles;
    using MitLib.Utility.TCPIP;
    using System;
    using System.ComponentModel.Composition;
    using System.Threading;

    /// <summary>
    ///     The secs gem service.
    /// </summary>
    [Export(typeof(ISecsGemHandlerService))]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public class SecsGemHandlerService : ISecsGemHandlerService
    {
        #region Constants

        /// <summary>
        ///     The message end.
        /// </summary>
        private const string MessageEnd = "\n";

        #endregion Constants

        #region Fields

        /// <summary>
        ///     The client.
        /// </summary>
        private readonly Client client = new Client();

        /// <summary>
        ///     The log.
        /// </summary>
        private readonly ILogger log = LogManager.GetLogger<SecsGemHandlerService>();

        /// <summary>
        ///     The m_ secsgem service.
        /// </summary>
        private ISecsGemService m_SecsgemService;

        /// <summary>
        ///     The server addrress.
        /// </summary>
        private string serverAddrress = "127.0.0.1";

        /// <summary>
        ///     The server port.
        /// </summary>
        private string serverPort = "3333";

        private IMachineService machineService;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SecsGemHandlerService"/> class.
        /// </summary>
        /// <param name="eventAggregator">
        /// The event aggregator.
        /// </param>
        [ImportingConstructor]
        public SecsGemHandlerService(IEventAggregator eventAggregator, IMachineService _machineService, ISecsGemService secsgemService)
        {
            this.EventAggregator = eventAggregator;
            this.machineService = _machineService;
            this.m_SecsgemService = secsgemService;
            // callback function
            this.client.m_pfnProcessMessageCallBack = this.ProcessMessageClient1;
            this.client.m_pfnUpdateMessageCallBack = this.UpdateMessageNetwork;
            this.EventAggregator.GetEvent<SecsGemConnectedEvent>().Subscribe(this.OnHandlerSecsgemConnected, ThreadOption.UIThread);
        }

        /// <summary>
        ///     Finalizes an instance of the <see cref="SecsGemService" /> class.
        ///     Class Destructor: closed secsgem application
        /// </summary>
        ~SecsGemHandlerService()
        {
        }

        #endregion Constructors and Destructors

        #region Delegates

        /// <summary>
        ///     The setter.
        /// </summary>
        /// <param name="msg">
        ///     The msg.
        /// </param>
        public delegate void OnCommandDelegate(SecsGemServerMessage msg);

        #endregion Delegates

        #region Public Properties

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator EventAggregator { get; set; }

        #endregion Public Properties

        #region Public Methods and Operators

        /// <summary>
        ///     Connect to Secsgem
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public bool Connect()
        {
            if (this.client.IsConnected())
            {
                return true;
            }

            // Init Socket with this PC IP address
            try
            {
                return this.client.InitSocket(true, this.serverAddrress, Convert.ToInt32(this.serverPort));
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        ///     The disconnect.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public bool Disconnect()
        {
            if (this.client != null)
            {
                Thread.Sleep(500);
                if (this.client.IsConnected())
                {
                    if (this.client != null)
                    {
                        this.client.m_clientSocket.Disconnect(true);
                    }
                }
            }

            return true;
        }

        /// <summary>
        ///     Check connection
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public bool IsConnected()
        {
            return this.client.IsConnected();
        }

        /// <summary>
        ///     Start Secsgem
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public bool Start()
        {
            IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
            bool bSecsGemCapable = configIni.GetBool("SECSGEM", "SecsGemCapable", "0", true);

            if (!bSecsGemCapable)
            {
                return false;
            }
            try
            {
                Connect();
                return true;
            }
            catch (Exception ex)
            {
                this.log.Error("TiSecsGem Application Start Error:", ex);
            }

            return false;
        }

        #endregion Public Methods and Operators

        #region Methods

        /// <summary>
        /// Received message from Secsgem
        /// </summary>
        /// <param name="strMessage">
        /// </param>
        private void ProcessMessageClient1(string strMessage)
        {
            if (strMessage != "")
            {
                this.m_SecsgemService.SendMessage(strMessage);
            }
        }

        /// <summary>
        /// Call back function for network connect error
        /// </summary>
        /// <param name="strMessage">
        /// </param>
        private void UpdateMessageNetwork(string strMessage)
        {
            // write to log file.
            this.log.Debug(strMessage);
        }

        /// <summary>
        /// Secsgem and handler connection status
        /// </summary>
        /// <param name="handlerconnect"></param>
        public void OnHandlerSecsgemConnected(SGHandlerLinkStateEnum handlerconnect)
        {
            if (handlerconnect == SGHandlerLinkStateEnum.SG_Connected)
            {
                this.Connect();
                this.machineService.SendPostWinMsgToHandler(MessageConstantData.WM_ON_GUI_TO_HANDLER, MessageConstantData.GUI_TO_HANDLER_CONNECT_SEC_GEM, 0);
            }
        }

        #endregion Methods
    }
}