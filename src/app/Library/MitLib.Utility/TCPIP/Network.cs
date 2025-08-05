// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Network.cs" company="">
//
// </copyright>
// <summary>
//   The network.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Utility.TCPIP
{
    using System;
    using System.Diagnostics;
    using System.Net;
    using System.Net.Sockets;
    using System.Text;

    /// <summary>
    ///     The network.
    /// </summary>
    public class Network
    {
        #region Constants

        /// <summary>
        ///     The buffe r_ size.
        /// </summary>
        public const int BufferSize = 4096;

        #endregion Constants

        #region Fields

        /// <summary>
        ///     The m_client socket.
        /// </summary>
        public Socket m_clientSocket;

        /// <summary>
        ///     The m_main socket.
        /// </summary>
        public Socket m_mainSocket;

        /// <summary>
        ///     The m_pfn update message call back.
        /// </summary>
        public UpdateMessage m_pfnUpdateMessageCallBack = null;

        /// <summary>
        ///     The m_un no of clients.
        /// </summary>
        public uint m_unNoOfClients = 0;

        /// <summary>
        ///     The m_worker socket.
        /// </summary>
        public Socket[] m_workerSocket = new Socket[10];

        /// <summary>
        ///     The pfn worker call back.
        /// </summary>
        public AsyncCallback pfnWorkerCallBack;

        /// <summary>
        ///     The m_b connected.
        /// </summary>
        protected bool m_bConnected = false;

        /// <summary>
        ///     The m_b server.
        /// </summary>
        protected bool m_bServer = false;

        /// <summary>
        ///     The m_b server started.
        /// </summary>
        protected bool m_bServerStarted = false;

        /// <summary>
        ///     The m_byte receive buffer.
        /// </summary>
        protected byte[] m_byteReceiveBuffer = new byte[BufferSize];

        #endregion Fields

        // create a call back method

        #region Delegates

        /// <summary>
        ///     The update message.
        /// </summary>
        /// <param name="strMessage">
        ///     The str message.
        /// </param>
        public delegate void UpdateMessage(string strMessage);

        #endregion Delegates

        #region Public Methods and Operators

        /// <summary>
        ///     The close sockets.
        /// </summary>
        public void CloseSockets()
        {
            if (this.m_mainSocket != null)
            {
                this.DisplayMessage(string.Format("Main Socket Closed: {0}", this.m_mainSocket.LocalEndPoint.ToString()));
                this.m_mainSocket.Close();
                this.m_mainSocket = null;
            }

            for (int i = 0; i < 10; i++)
            {
                if (this.m_workerSocket[i] != null)
                {
                    this.DisplayMessage(string.Format("Worker Socket Closed: {0}", this.m_workerSocket[i].LocalEndPoint.ToString()));
                    this.m_workerSocket[i].Close();
                    this.m_workerSocket[i] = null;
                }
            }

            if (this.m_clientSocket != null)
            {
                this.DisplayMessage(string.Format("Client Socket Closed: {0}", this.m_clientSocket.LocalEndPoint.ToString()));
                this.m_clientSocket.Close();
                this.m_clientSocket = null;
            }

            this.m_bConnected = false;
        }

        /// <summary>
        /// The display message.
        /// </summary>
        /// <param name="strMessage">
        /// The str message.
        /// </param>
        public void DisplayMessage(string strMessage)
        {
            if (this.m_pfnUpdateMessageCallBack != null)
            {
                this.m_pfnUpdateMessageCallBack(strMessage);
            }
        }

        /// <summary>
        /// The init socket.
        /// </summary>
        /// <param name="bServer">
        /// The b server.
        /// </param>
        /// <param name="strIP">
        /// The str ip.
        /// </param>
        /// <param name="nPort">
        /// The n port.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool InitSocket(bool bServer, string strIP, int nPort)
        {
            this.m_bServer = bServer;

            if (this.m_bServer)
            {
                // Create the listening socket...
                this.m_mainSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                var ipLocal = new IPEndPoint(IPAddress.Parse(strIP), nPort);

                // Bind to local IP Address...
                this.m_mainSocket.Bind(ipLocal);

                // Start listening...
                this.m_mainSocket.Listen(1);

                // Create the call back for any client connections...
                this.m_mainSocket.BeginAccept(new AsyncCallback(this.OnClientConnect), null);
                this.m_bServerStarted = true;

                this.DisplayMessage(string.Format("Server started: {0}", this.m_mainSocket.LocalEndPoint.ToString()));
                return true;
            }
            else
            {
                try
                {
                    // Create the listening socket...
                    this.m_clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                    var ipEnd = new IPEndPoint(IPAddress.Parse(strIP), nPort);

                    this.m_clientSocket.Connect(ipEnd);

                    if (this.m_clientSocket.Connected == true)
                    {
                        // Wait for data asynchronously
                        this.WaitForData(this.m_clientSocket);
                        this.m_bConnected = true;

                        this.DisplayMessage(string.Format("Connected to Server: {0}", this.m_clientSocket.LocalEndPoint.ToString()));
                        return true;
                    }
                }
                catch (SocketException se)
                {
                    string str;
                    str = "\nConnection failed, is the server running?\n" + se.Message;

                    this.DisplayMessage(str);

                    // MessageBox.Show(str);
                }

                return false;
            }
        }

        /// <summary>
        ///     The is connected.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public bool IsConnected()
        {
            return this.m_bConnected;
        }

        /// <summary>
        ///     The is server started.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public bool IsServerStarted()
        {
            return this.m_bServerStarted;
        }

        /// <summary>
        /// The on client connect.
        /// </summary>
        /// <param name="asyn">
        /// The asyn.
        /// </param>
        public void OnClientConnect(IAsyncResult asyn)
        {
            try
            {
                // Here we complete/end the BeginAccept() asynchronous call
                // by calling EndAccept() - which returns the reference to
                // a new Socket object
                if (this.m_mainSocket == null)
                {
                    return;
                }

                this.m_workerSocket[this.m_unNoOfClients] = this.m_mainSocket.EndAccept(asyn);

                // Let the worker Socket do the further processing for the
                // just connected client
                this.WaitForData(this.m_workerSocket[this.m_unNoOfClients]);

                if (this.m_workerSocket[this.m_unNoOfClients] != null)
                {
                    this.m_bConnected = true;

                    this.DisplayMessage(
                        string.Format("Client connected: {0}", this.m_workerSocket[this.m_unNoOfClients].RemoteEndPoint.ToString()));
                }

                this.m_unNoOfClients++;

                // Since the main Socket is now free, it can go back and wait for
                // other clients who are attempting to connect
                this.m_mainSocket.BeginAccept(new AsyncCallback(this.OnClientConnect), null);
            }
            catch (ObjectDisposedException)
            {
                Debugger.Log(0, "1", "\n OnClientConnection: Socket has been closed\n");
            }
            catch (SocketException se)
            {
                this.DisplayMessage(se.Message);

                // MessageBox.Show(se.Message);
            }
        }

        /// <summary>
        /// The on data received.
        /// </summary>
        /// <param name="asyn">
        /// The asyn.
        /// </param>
        public virtual void OnDataReceived(IAsyncResult asyn)
        {
            try
            {
                var socketData = (SocketPacket)asyn.AsyncState;

                int iRx = 0;

                // Complete the BeginReceive() asynchronous call by EndReceive() method
                // which will return the number of characters written to the stream
                // by the client
                iRx = socketData.m_currentSocket.EndReceive(asyn);

                if (iRx > 0)
                {
                    var chars = new char[iRx + 1];
                    Decoder d = Encoding.UTF8.GetDecoder();
                    int charLen = d.GetChars(socketData.dataBuffer, 0, iRx, chars, 0);
                    var szData = new string(chars);

                    this.DisplayMessage("Receive: " + szData.ToString());

                    // Continue the waiting for data on the Socket
                    this.WaitForData(socketData.m_currentSocket);
                }
                else
                {
                    this.m_bConnected = false;

                    if (this.m_bServer)
                    {
                        // assumes client is disconnected
                        // Since the client is disconnected, let's wait for other client
                        this.m_mainSocket.BeginAccept(new AsyncCallback(this.OnClientConnect), null);
                    }
                }
            }
            catch (ObjectDisposedException)
            {
                Debugger.Log(0, "1", "\nOnDataReceived: Socket has been closed\n");
            }
            catch (SocketException se)
            {
                this.m_bConnected = false;

                if (!this.m_bServer)
                {
                    if (this.m_clientSocket != null)
                    {
                        this.m_clientSocket.Close();
                    }
                }

                this.DisplayMessage(se.Message);

                if (this.m_bServer)
                {
                    // assumes client is disconnected
                    // Since the client is disconnected, let's wait for other client
                    this.m_mainSocket.BeginAccept(new AsyncCallback(this.OnClientConnect), null);
                }
            }
        }

        /// <summary>
        /// The send.
        /// </summary>
        /// <param name="strData">
        /// The str data.
        /// </param>
        /// <param name="unWhichClient">
        /// The un which client.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool Send(string strData, uint unWhichClient)
        {
            byte[] byData = Encoding.ASCII.GetBytes(strData);
            try
            {
                if (this.m_bServer)
                {
                    if (this.m_workerSocket != null)
                    {
                        this.m_workerSocket[unWhichClient].Send(byData);
                        this.DisplayMessage(
                            string.Format(
                                "Server Send to Client {0}: {1}",
                                this.m_workerSocket[unWhichClient].RemoteEndPoint.ToString(),
                                strData));
                        return true;
                    }
                }

                // else
                // {
                // if (m_bConnected)
                // {
                // m_clientSocket.Send(byData);
                // DisplayMessage(string.Format("Client {0} Send to Server: {1}", m_clientSocket.RemoteEndPoint.ToString(), strData));
                // return true;
                // }
                // }
            }
            catch (SocketException se)
            {
                this.DisplayMessage(se.Message);
            }

            return false;
        }

        /// <summary>
        /// The send.
        /// </summary>
        /// <param name="strData">
        /// The str data.
        /// </param>
        /// <param name="endPoint">
        /// The end point.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool Send(string strData, EndPoint endPoint)
        {
            byte[] byData = Encoding.ASCII.GetBytes(strData);
            try
            {
                if (this.m_bServer)
                {
                    if (this.m_workerSocket != null)
                    {
                        for (int i = 0; i < 10; i++)
                        {
                            if (this.m_workerSocket[i].RemoteEndPoint == endPoint)
                            {
                                this.m_workerSocket[i].Send(byData);
                                this.DisplayMessage(
                                    string.Format(
                                        "Server Send to Client {0}: {1}",
                                        this.m_workerSocket[i].RemoteEndPoint.ToString(),
                                        strData));
                                return true;
                            }
                        }
                    }
                }
            }
            catch (SocketException se)
            {
                this.DisplayMessage(se.Message);
            }

            return false;
        }

        /// <summary>
        /// The send.
        /// </summary>
        /// <param name="strData">
        /// The str data.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool Send(string strData)
        {
            byte[] byData = Encoding.ASCII.GetBytes(strData);
            try
            {
                if (this.m_bConnected)
                {
                    this.m_clientSocket.Send(byData);
                    this.DisplayMessage(string.Format("Client Send: {0}", strData.Replace("\n", string.Empty)));
                    return true;
                }
            }
            catch (SocketException se)
            {
                this.DisplayMessage(se.Message);
            }

            return false;
        }

        /// <summary>
        /// The wait for data.
        /// </summary>
        /// <param name="soc">
        /// The soc.
        /// </param>
        public void WaitForData(Socket soc)
        {
            try
            {
                if (this.pfnWorkerCallBack == null)
                {
                    // Specify the call back function which is to be
                    // invoked when there is any write activity by the
                    // connected client
                    this.pfnWorkerCallBack = new AsyncCallback(this.OnDataReceived);
                }

                var theSocPkt = new SocketPacket();
                theSocPkt.m_currentSocket = soc;

                // Start receiving any data written by the connected client
                // asynchronously
                soc.BeginReceive(
                    theSocPkt.dataBuffer,
                    0,
                    this.m_byteReceiveBuffer.Length,
                    SocketFlags.None,
                    this.pfnWorkerCallBack,
                    theSocPkt);
            }
            catch (SocketException se)
            {
                this.DisplayMessage(se.Message);

                // MessageBox.Show(se.Message);
            }
        }

        #endregion Public Methods and Operators

        /// <summary>
        ///     The socket packet.
        /// </summary>
        public class SocketPacket
        {
            #region Fields

            /// <summary>
            ///     The data buffer.
            /// </summary>
            public byte[] dataBuffer = new byte[BufferSize];

            /// <summary>
            ///     The m_current socket.
            /// </summary>
            public Socket m_currentSocket;

            #endregion Fields
        }
    }
}