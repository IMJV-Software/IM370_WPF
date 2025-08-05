// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SetupCommSocketViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The Setup Comm Socket View Model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.SetupComm.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Views;
    using MitLib.Utility.TCPIP;
    using System.ComponentModel.Composition;
    using System.Windows.Input;

    /// <summary>
    ///
    /// </summary>
    [Export]
    public class SetupCommSocketViewModel : ViewModelBase
    {
        #region Fields

        /// <summary>
        ///     The message end.
        /// </summary>
        private const string MessageEnd = "\n";

        /// <summary>
        ///     The client.
        /// </summary>
        private readonly Client client = new Client();

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SetupCommSocketViewModel"/> class.
        /// </summary>

        [ImportingConstructor]
        public SetupCommSocketViewModel()
        {
            this.CmdDisconnect = new DelegateCommand(this.OnDisconnect);
            this.CmdConnect = new DelegateCommand(this.OnConnect);
            this.CmdSend = new DelegateCommand(this.OnSend);
            // callback function
            this.client.m_pfnProcessMessageCallBack = this.ProcessMessageClient1;
            this.client.m_pfnUpdateMessageCallBack = this.UpdateMessageNetwork;
            PortNumber = 700;
            IPAddress = "127.0.0.1";
            SendMessage = "Test Message";
            MessageString = "No Message Received!";
            SocketStatus = "Not Connected";
            IsConnected = false;
        }

        ~SetupCommSocketViewModel()
        {
            this.Disconnect();
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Gets or sets the CmdDisconnect command.
        /// </summary>
        public ICommand CmdDisconnect { get; set; }

        /// <summary>
        /// Gets or sets the CmdConnect command.
        /// </summary>
        public ICommand CmdConnect { get; set; }

        /// <summary>
        /// Gets or sets the CmdSend command.
        /// </summary>
        public ICommand CmdSend { get; set; }

        /// <summary>
        ///     Gets or sets the IPAddress.
        /// </summary>
        public string IPAddress
        {
            get { return this.GetValue(() => this.IPAddress); }

            set
            {
                this.SetValue(() => this.IPAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets the PortNumber.
        /// </summary>
        public int PortNumber
        {
            get { return this.GetValue(() => this.PortNumber); }

            set
            {
                this.SetValue(() => this.PortNumber, value);
            }
        }

        // <summary>
        ///     Gets or sets the SendMessage.
        /// </summary>
        public string SendMessage
        {
            get { return this.GetValue(() => this.SendMessage); }

            set
            {
                this.SetValue(() => this.SendMessage, value);
            }
        }

        // <summary>
        ///     Gets or sets the IsConnected.
        /// </summary>
        public bool IsConnected
        {
            get { return this.GetValue(() => this.IsConnected); }

            set
            {
                this.SetValue(() => this.IsConnected, value);
                Isenabled = !value;
            }
        }

        // <summary>
        ///     Gets or sets the IsConnected.
        /// </summary>
        public bool Isenabled
        {
            get { return this.GetValue(() => this.Isenabled); }

            set
            {
                this.SetValue(() => this.Isenabled, value);
            }
        }

        // <summary>
        ///     Gets or sets the MessageString.
        /// </summary>
        public string MessageString
        {
            get { return this.GetValue(() => this.MessageString); }

            set
            {
                this.SetValue(() => this.MessageString, value);
            }
        }

        // <summary>
        ///     Gets or sets the SocketStatus.
        /// </summary>
        public string SocketStatus
        {
            get { return this.GetValue(() => this.SocketStatus); }

            set
            {
                this.SetValue(() => this.SocketStatus, value);
            }
        }

        #endregion Public Properties

        #region Public Method

        /// <summary>
        /// socket disconnect
        /// </summary>
        public void OnDisconnect()
        {
            bool isdisconnect = this.Disconnect();
            if (isdisconnect)
            {
                this.SocketStatus = "Not Connected";
            }
        }

        /// <summary>
        /// socket connect
        /// </summary>
        public void OnConnect()
        {
            if (this.IPAddress == "")
            {
                MessageBoxView messagebox = new MessageBoxView("Please key in IP address!");
                messagebox.ShowDialog();
                return;
            }
            if (this.PortNumber == 0)
            {
                MessageBoxView messagebox = new MessageBoxView("Please key in Port number!");
                messagebox.ShowDialog();
                return;
            }
            IsConnected = this.Connect();
            if (IsConnected)
            {
                this.SocketStatus = "Connected";
            }
            else
            {
                this.SocketStatus = "Not Connected";
            }
        }

        /// <summary>
        /// socket send
        /// </summary>
        public void OnSend()
        {
            if (this.SendMessage == "")
            {
                MessageBoxView messagebox = new MessageBoxView("Please key Text to send!");
                messagebox.ShowDialog();
                return;
            }
            if (!this.client.IsConnected())
            {
                MessageBoxView messagebox = new MessageBoxView("Socket is not connected!");
                messagebox.ShowDialog();
                return;
            }
            SendData(this.SendMessage);
        }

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
                return this.client.InitSocket(false, this.IPAddress, this.PortNumber);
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
            if (this.client.IsConnected())
            {
                this.client.m_clientSocket.Disconnect(true);
                IsConnected = false;
            }

            return true;
        }

        /// <summary>
        /// SendData
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool SendData(string data)
        {
            return this.client.Send(data + MessageEnd);
        }

        /// <summary>
        /// Received message from socket
        /// </summary>
        /// <param name="strMessage">
        /// </param>
        private void ProcessMessageClient1(string strMessage)
        {
            this.MessageString = strMessage;
        }

        /// <summary>
        /// Call back function for network connect error
        /// </summary>
        /// <param name="strMessage">
        /// </param>
        private void UpdateMessageNetwork(string strMessage)
        {
            // write to log file.
            this.MessageString = strMessage;
        }

        #endregion Public Method
    }
}