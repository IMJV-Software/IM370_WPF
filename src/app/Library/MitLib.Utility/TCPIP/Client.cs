// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Client.cs" company="">
//
// </copyright>
// <summary>
//   The client.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Utility.TCPIP
{
    using System;
    using System.Diagnostics;
    using System.Net.Sockets;
    using System.Text;

    /// <summary>
    ///     The client.
    /// </summary>
    public class Client : Network
    {
        #region Constants

        /// <summary>
        ///     The delimete r 1.
        /// </summary>
        private const char DELIMETER1 = '\r';

        /// <summary>
        ///     The delimete r 2.
        /// </summary>
        private const char DELIMETER2 = '\n';

        #endregion Constants

        #region Fields

        /// <summary>
        ///     The m_pfn process message call back.
        /// </summary>
        public ProcessMessage m_pfnProcessMessageCallBack = null;
        public ProcessMessage m_pfnReturnMessageCallBack = null;

        /// <summary>
        ///     The m_byte buffer.
        /// </summary>
        private readonly char[] m_byteBuffer = new char[BufferSize];

        /// <summary>
        ///     The m_n buffer pointer.
        /// </summary>
        private int m_nBufferPointer;

        #endregion Fields

        // create a call back method

        #region Delegates

        /// <summary>
        ///     The process message.
        /// </summary>
        /// <param name="strMessage">
        ///     The str message.
        /// </param>
        public delegate void ProcessMessage(string strMessage);

        #endregion Delegates

        #region Public Methods and Operators

        /// <summary>
        /// The on data received.
        /// </summary>
        /// <param name="asyn">
        /// The asyn.
        /// </param>
        public override void OnDataReceived(IAsyncResult asyn)
        {
            int m_lFullLength;
            string strRMSUploadRecipeName;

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
                    int charLen = d.GetChars(socketData.dataBuffer, 0, iRx, this.m_byteBuffer, this.m_nBufferPointer);
                    this.m_nBufferPointer += iRx;

                    // decode and display the received string
                    charLen = d.GetChars(socketData.dataBuffer, 0, iRx, chars, 0);
                    var szData = new string(chars);
                    this.DisplayMessage("Receive: " + szData);

                    switch (szData.Substring(0, 1))
                    {
                        case "S":
                            {
                                m_lFullLength = szData.Length;

                                string strProtocolType = szData.Substring(2, 4);

                                if (strProtocolType == "RCPU")
                                {
                                    strRMSUploadRecipeName = szData.Substring(11, m_lFullLength - 13);
                                    this.m_pfnReturnMessageCallBack("RCPU" + strRMSUploadRecipeName);
                                }

                                else if (strProtocolType == "RCPD")
                                {
                                    string strFeeback = szData.Substring(6, m_lFullLength - 8);
                                    string[] vecKey = strFeeback.Split('&');

                                    string strRMSDownloadRecipePath = vecKey[0];
                                    string strRMSDownloadRecipeName = vecKey[1];
                                    this.m_pfnReturnMessageCallBack("RCPD" + strRMSDownloadRecipePath + "," + strRMSDownloadRecipeName);
                                }

                                else if(strProtocolType == "RCPN")
                                {
                                    string strRecipe = "";

                                    string strFeeback = szData.Substring(9, m_lFullLength - 11);
                                    string[] vecKey = strFeeback.Split('&');

                                    if (vecKey.Length > 1)
                                    {
                                        strRecipe = vecKey[1];
                                        this.m_pfnReturnMessageCallBack("RCPM" + strRecipe);

                                        break;
                                    }

                                    strRecipe = vecKey[0];
                                    this.m_pfnReturnMessageCallBack("RCPN" + strRecipe);
                                }

                                else if (strProtocolType == "STOP")
                                {
                                    string strFeeback = szData.Substring(6, m_lFullLength - 8);

                                    this.m_pfnReturnMessageCallBack("STOP" + strFeeback);
                                }

                                break;
                            }

                        default:
                            break;
                    }

                    // find if there's any complete message
                    int nIndex = Array.FindIndex(this.m_byteBuffer, this.FindDelimeter);
                    while (nIndex != -1)
                    {
                        this.DecodeMessage(nIndex);

                        if (!this.CheckAnyMoreAvailableData(nIndex))
                        {
                            this.ResetBuffer();
                            break;
                        }

                        this.CompactBuffer(nIndex);
                        nIndex = Array.FindIndex(this.m_byteBuffer, this.FindDelimeter);
                    }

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
                        this.m_mainSocket.BeginAccept(this.OnClientConnect, null);
                    }
                }
            }
            catch (ObjectDisposedException)
            {
                Debugger.Log(0, "1", "\nOnDataReceived: Socket has been closed\n");
                //this.Log().Error("OnDataReceived: Socket has been closed");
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
                    this.m_mainSocket.BeginAccept(this.OnClientConnect, null);
                }
            }
        }

        #endregion Public Methods and Operators

        #region Methods

        /// <summary>
        /// The check any more available data.
        /// </summary>
        /// <param name="nStartIndex">
        /// The n start index.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        private bool CheckAnyMoreAvailableData(int nStartIndex)
        {
            int nSize = Array.IndexOf(this.m_byteBuffer, '\0');
            if (nSize - 1 > nStartIndex)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// The compact buffer.
        /// </summary>
        /// <param name="nStartIndex">
        /// The n start index.
        /// </param>
        private void CompactBuffer(int nStartIndex)
        {
            int nSize = Array.IndexOf(this.m_byteBuffer, '\0');

            // backup buffer
            var Backup = (char[])this.m_byteBuffer.Clone();

            // clear original buffer
            Array.Clear(this.m_byteBuffer, 0, this.m_byteBuffer.Length);

            // update the buffer point
            this.m_nBufferPointer = nSize - 1 - nStartIndex;
            Array.Copy(Backup, nStartIndex + 1, this.m_byteBuffer, 0, nSize - 1 - nStartIndex);
        }

        /// <summary>
        /// The decode message.
        /// </summary>
        /// <param name="nEndIndex">
        /// The n end index.
        /// </param>
        private void DecodeMessage(int nEndIndex)
        {
            // string strMessage = new string(m_byteBuffer, 0, nEndIndex - 1);
            var strMessage = new string(this.m_byteBuffer, 0, nEndIndex);

            // send message for decoding
            this.m_pfnProcessMessageCallBack(strMessage);
        }

        /// <summary>
        /// The find delimeter.
        /// </summary>
        /// <param name="cDelimeter">
        /// The c delimeter.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        private bool FindDelimeter(char cDelimeter)
        {
            if (cDelimeter == DELIMETER2)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        ///     The reset buffer.
        /// </summary>
        private void ResetBuffer()
        {
            Array.Clear(this.m_byteBuffer, 0, BufferSize);
            this.m_nBufferPointer = 0;
        }

        #endregion Methods
    }
}