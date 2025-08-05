// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Server.cs" company="MIT">
//
// </copyright>
// <summary>
//   The Server.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Utility.TCPIP
{
    using System;
    using System.Net.Sockets;

    public class Server : Network
    {
        private const char DELIMETER1 = '\r';
        private const char DELIMETER2 = '\n';
        private char[] m_byteBuffer = new char[BufferSize];
        private int m_nBufferPointer = 0;

        // create a call back method
        public delegate void ProcessMessage(string strMessage);

        public ProcessMessage m_pfnProcessMessageCallBack = null;

        public System.Net.EndPoint m_currentReceivedEndPoint;

        public override void OnDataReceived(IAsyncResult asyn)
        {
            try
            {
                SocketPacket socketData = (SocketPacket)asyn.AsyncState;

                int iRx = 0;
                // Complete the BeginReceive() asynchronous call by EndReceive() method
                // which will return the number of characters written to the stream
                // by the client
                iRx = socketData.m_currentSocket.EndReceive(asyn);
                m_currentReceivedEndPoint = socketData.m_currentSocket.RemoteEndPoint;

                if (iRx > 0)
                {
                    char[] chars = new char[iRx + 1];
                    System.Text.Decoder d = System.Text.Encoding.UTF8.GetDecoder();
                    int charLen = d.GetChars(socketData.dataBuffer, 0, iRx, m_byteBuffer, m_nBufferPointer);
                    m_nBufferPointer += iRx;

                    // decode and display the received string
                    charLen = d.GetChars(socketData.dataBuffer, 0, iRx, chars, 0);
                    System.String szData = new System.String(chars);
                    DisplayMessage("Receive: " + szData.ToString());

                    DisplayMessage("Full Message: " + string.Format("{0}", new System.String(m_byteBuffer)));

                    // find if there's any complete message
                    int nIndex = Array.FindIndex(m_byteBuffer, FindDelimeter);
                    while (nIndex != -1)
                    {
                        DecodeMessage(nIndex);

                        if (!CheckAnyMoreAvailableData(nIndex))
                        {
                            ResetBuffer();
                            break;
                        }
                        else
                        {
                            CompactBuffer(nIndex);
                            nIndex = Array.FindIndex(m_byteBuffer, FindDelimeter);
                        }
                    }

                    // Continue the waiting for data on the Socket
                    WaitForData(socketData.m_currentSocket);
                }
                else
                {
                    m_bConnected = false;

                    if (m_bServer)
                    {
                        // assumes client is disconnected
                        // Since the client is disconnected, let's wait for other client
                        m_mainSocket.BeginAccept(new AsyncCallback(OnClientConnect), null);
                    }
                }
            }
            catch (ObjectDisposedException)
            {
                System.Diagnostics.Debugger.Log(0, "1", "\nOnDataReceived: Socket has been closed\n");
            }
            catch (SocketException se)
            {
                m_bConnected = false;

                if (!m_bServer)
                    if (m_clientSocket != null)
                        m_clientSocket.Close();

                DisplayMessage(se.Message);

                if (m_bServer)
                {
                    // assumes client is disconnected
                    // Since the client is disconnected, let's wait for other client
                    m_mainSocket.BeginAccept(new AsyncCallback(OnClientConnect), null);
                }
            }
        }

        private bool FindDelimeter(char cDelimeter)
        {
            if (cDelimeter == DELIMETER2)
                return true;
            else
                return false;
        }

        private void ResetBuffer()
        {
            Array.Clear(m_byteBuffer, 0, BufferSize);
            m_nBufferPointer = 0;
        }

        private bool CheckAnyMoreAvailableData(int nStartIndex)
        {
            int nSize = Array.IndexOf(m_byteBuffer, '\0');
            if (nSize - 1 > nStartIndex)
                return true;
            else
                return false;
        }

        private void CompactBuffer(int nStartIndex)
        {
            int nSize = Array.IndexOf(m_byteBuffer, '\0');

            // backup buffer
            char[] Backup = (char[])m_byteBuffer.Clone();
            // clear original buffer
            Array.Clear(m_byteBuffer, 0, m_byteBuffer.Length);

            // update the buffer point
            m_nBufferPointer = nSize - 1 - nStartIndex;
            Array.Copy(Backup, nStartIndex + 1, m_byteBuffer, 0, nSize - 1 - nStartIndex);
        }

        private void DecodeMessage(int nEndIndex)
        {
            string strMessage = new string(m_byteBuffer, 0, nEndIndex - 1);

            // send message for decoding
            m_pfnProcessMessageCallBack(strMessage);
        }
    }
}