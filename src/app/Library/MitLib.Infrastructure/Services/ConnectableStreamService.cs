// -----------------------------------------------------------------------
// <copyright file="ConnectableStreamService.cs" company="MIT Pte Ltd">
// </copyright>
// -----------------------------------------------------------------------

//#define TCP_NO_OVERLAPPED_FRAME
//#define TCP_CONNECTED_STREAM_TRACE

namespace MitLib.Infrastructure.Services
{
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.Models;
    using System;
    using System.ComponentModel.Composition;
    using System.IO;
    using System.Net;
    using System.Net.Sockets;

    /// <summary>
    ///     This class provides a service that connects to a client over TCP/IP and
    ///     will decoded the message received using a decoder class.
    /// </summary>
    [Export(typeof(IConnectableStreamProvider))]
    [PartCreationPolicy(CreationPolicy.NonShared)]
    public class ConnectableStreamService : IConnectableStreamProvider
    {
        #region Fields

        private byte[] buffer;

        private Socket clientSocket;

        private IMessageDecoder messageDecoder;

        private NetworkStream networkStream;

        #endregion Fields

        #region Constructors and Destructors

        public ConnectableStreamService()
        {
            this.IsConnected = false;
        }

        #endregion Constructors and Destructors

        #region Public Properties

        public bool IsConnected { get; private set; }

        #endregion Public Properties

        #region Public Methods and Operators

        public void Close()
        {
            if (this.networkStream != null)
            {
                this.networkStream.Close();
            }

            if (this.clientSocket != null)
            {
                this.clientSocket.Close();
            }

            this.IsConnected = false;
        }

        public void Connect(string remoteAddress, int port)
        {
            // Port should be a setting in the future
            var remoteEp = new IPEndPoint(IPAddress.Parse(remoteAddress), port);

            this.clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            //this.clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

            // Throw exception if connection failed.
            this.Log().Info(@"Connecting");
            this.clientSocket.NoDelay = true;  // bypass nagle
            this.clientSocket.DontFragment = true;
            this.clientSocket.Connect(remoteEp);
            this.IsConnected = true;
            this.Log().Info(@"Connected");
            this.networkStream = new NetworkStream(this.clientSocket);
        }

        public Stream GetStream()
        {
            return this.networkStream;
        }

        public void StartReceiver(IMessageDecoder decoder)
        {
            this.messageDecoder = decoder;
#if (TCP_NO_OVERLAPPED_FRAME)
            this.buffer = new byte[128];
#else
            this.buffer = new byte[1000];
#endif
            this.clientSocket.BeginReceive(
                this.buffer,
                0,
                this.buffer.Length,
                SocketFlags.None,
                this.OnDataReceived,
                null);
        }

        #endregion Public Methods and Operators

        #region Methods

        private void OnDataReceived(IAsyncResult ar)
        {
            try
            {
                int count = this.clientSocket.EndReceive(ar);
                var tempBuffer = new byte[count];
                Array.Copy(this.buffer, 0, tempBuffer, 0, count);

                this.messageDecoder.OnDataReceived(tempBuffer);

                this.clientSocket.BeginReceive(
                    this.buffer,
                    0,
                    this.buffer.Length,
                    SocketFlags.None,
                    this.OnDataReceived,
                    null);
#if (TCP_CONNECTED_STREAM_TRACE)
                traceConnectedStream(tempBuffer, count);
#endif
            }
            catch (SocketException e)
            {
                this.Log().Error("OnDataReceived Exception. Socket Closed?", e);
                this.Close();
            }
        }

#if (TCP_CONNECTED_STREAM_TRACE)
        public static readonly char[] ByteIndex_A_to_Z = { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z' };
        public static readonly char[] ByteIndex_a_to_z = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };

        public static readonly char[] ByteIndex_punctuation = { ' ', '!', '"', '#', '$', '%', '&', '\'', '(', ')', '*', '+', ',', '-', '.', '/' };
        public static readonly char[] ByteIndex_0_to_9 = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
        //  public static readonly char[] ByteIndex_symbols = { '[', '\\', ']', '^', '_', '`' };

        public void traceConnectedStream(byte[] tempBuffer, int count)
        {
#if (TCP_NO_OVERLAPPED_FRAME)
				int limit_c = count;

                if (count >= 8)
                    limit_c = tempBuffer[4] + 8;
#endif

#if (TCP_NO_OVERLAPPED_FRAME)
                Console.WriteLine("\nConnectedStreamSevice::OnDataReceived received {0} bytes limit_c ={1}\n", count, limit_c);
                for (int i = 0; i < limit_c; i++)
#else
                Console.WriteLine("\nConnectedStreamSevice::OnDataReceived received {0} bytes\n", count);
               for (int i = 0; i < count; i++)
#endif
                    if ((tempBuffer[i] >= 97) && (tempBuffer[i] <= 122)) // 'a' to 'z' -- ascii
                    {
                        int index = tempBuffer[i] - 97;
                        Console.Write("{0}", ByteIndex_a_to_z[index]);
                    }
                    else if ((tempBuffer[i] >= 65) && (tempBuffer[i] <= 90)) // 'A' to 'Z' -- ascii
                    {
                        int index = tempBuffer[i] - 65;
                        Console.Write("{0}", ByteIndex_A_to_Z[index]);
                    }
                    else if ((tempBuffer[i] >= 48) && (tempBuffer[i] <= 57)) // '0' to '9' -- ascii
                    {
                        int index = tempBuffer[i] - 48;
                        Console.Write("{0}", ByteIndex_0_to_9[index]);
                    }
                    else if ((tempBuffer[i] >= 32) && (tempBuffer[i] <= 47)) // puntuations
                    {
                        int index = tempBuffer[i] - 32;
                        Console.Write("{0}", ByteIndex_punctuation[index]);
                    }
                    else
                    {
                       Console.Write(":hex({0:X2})",tempBuffer[i]);
                    }
                Console.WriteLine("\n");
    }

#endif

        #endregion Methods
    }
}