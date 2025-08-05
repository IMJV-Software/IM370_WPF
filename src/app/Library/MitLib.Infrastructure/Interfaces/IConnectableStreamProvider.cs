// -----------------------------------------------------------------------
// <copyright file="IConnectableSocket.cs" company="Microsoft">
// </copyright>
// -----------------------------------------------------------------------
namespace MitLib.Infrastructure.Interfaces
{
    using MitLib.Infrastructure.Models;
    using System.IO;

    /// <summary>
    ///     Interface that will allow service to connect to a server socket.
    /// </summary>
    public interface IConnectableStreamProvider
    {
        #region Public Properties

        bool IsConnected { get; }

        #endregion Public Properties

        #region Public Methods and Operators

        void Close();

        /// <summary>
        ///     Connect to a remote socket.
        /// </summary>
        /// <param name="remoteAddress"></param>
        /// <param name="port"></param>
        void Connect(string remoteAddress, int port);

        Stream GetStream();

        void StartReceiver(IMessageDecoder decoder);

        #endregion Public Methods and Operators
    }
}