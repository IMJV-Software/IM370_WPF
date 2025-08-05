// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MachineMessage.cs" company="">
//
// </copyright>
// <summary>
//   The machine message.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Models
{
    using System;
    using System.IO;
    using Logging;

    /// <summary>
    /// The machine message.
    /// </summary>
    public abstract class MachineMessage
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MachineMessage"/> class.
        /// </summary>
        /// <param name="messageType">
        /// The message type.
        /// </param>
        protected MachineMessage(MachineMessageType messageType)
        {
            this.MessageType = messageType;
        }

        #endregion Constructors and Destructors

        #region Enums

        /// <summary>
        /// The machine message type.
        /// </summary>
        public enum MachineMessageType
        {
            /// <summary>
            /// The string message. Both-way direction: GUI<->Handler
            /// </summary>
            StringMessage = 1,

            /// <summary>
            /// The command message. One-way direction: GUI->Handler
            /// </summary>
            CommandMessage = 2,

            /// <summary>
            /// The jam message. One-way direction: GUI->Handler
            /// </summary>
            JamMessage = 3,

            /// <summary>
            /// The warning message. One-way direction: GUI->Handler
            /// </summary>
            WarningMessage = 4,
        }

        #endregion Enums

        /// <summary>
        ///     The log.
        /// </summary>
        private readonly ILogger log = LogManager.GetLogger<MachineMessage>();

        #region Public Properties

        /// <summary>
        /// Gets the message type.
        /// </summary>
        public MachineMessageType MessageType { get; private set; }

        #endregion Public Properties

        #region Public Methods and Operators

        /// <summary>
        /// The read from stream.
        /// </summary>
        /// <param name="stream">
        /// The stream.
        /// </param>
        public void ReadFromStream(Stream stream)
        {
            var dataStreamReader = new BinaryReader(stream);
            this.ReadDataFromStream(stream.Length, dataStreamReader);
        }

        /// <summary>
        /// The write to stream.
        /// </summary>
        /// <param name="dataStream">
        /// The data stream.
        /// </param>
        public void WriteToStream(Stream dataStream)
        {
            var stream = new MemoryStream();
            using (var writer = new BinaryWriter(stream))
            {
                this.WriteDataToStream(writer);
            }

            try
            {
                var dataStreamWriter = new BinaryWriter(dataStream);

                byte[] bytes_fr_stream = stream.ToArray();
                byte[] bytes = new byte[2 * sizeof(int) + bytes_fr_stream.Length];

                (BitConverter.GetBytes((int)(this.MessageType))).CopyTo(bytes, 0);
                (BitConverter.GetBytes((int)(bytes_fr_stream.Length))).CopyTo(bytes, sizeof(int));

                bytes_fr_stream.CopyTo(bytes, 2 * sizeof(int));
                dataStreamWriter.Write(bytes, 0, bytes.Length); // this information was originally sent out in 2 packets of TCP/IP or NamedPipes Packet
                // now sent as 1
                dataStreamWriter.Flush();  // to purge the data stream
            }
            catch (Exception)
            {
                this.Log().Error("WriteToStream() Stream Write Error");
            }
        }

        #endregion Public Methods and Operators

        #region Methods

        /// <summary>
        /// The read data from stream.
        /// </summary>
        /// <param name="count">
        /// The count.
        /// </param>
        /// <param name="reader">
        /// The reader.
        /// </param>
        protected abstract void ReadDataFromStream(long count, BinaryReader reader);

        /// <summary>
        /// The write data to stream.
        /// </summary>
        /// <param name="writer">
        /// The write.
        /// </param>
        protected abstract void WriteDataToStream(BinaryWriter writer);

        #endregion Methods
    }
}