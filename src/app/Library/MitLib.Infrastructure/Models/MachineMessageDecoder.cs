// -----------------------------------------------------------------------
// <copyright file="MachineMessageDecoder.cs" company="Microsoft">
// </copyright>
// -----------------------------------------------------------------------
namespace MitLib.Infrastructure.Models
{
    using System.IO;

    /// <summary>
    ///     The Machine Message Decoder class decodes Machine message from incoming bytes.
    ///     It will combine the bytes and when there is enough data to form a machine message
    ///     it will be be dispatched on the <see cref="OnDataDecodedDelegate" />.
    /// </summary>
    public class MachineMessageDecoder : IMessageDecoder
    {
        #region Fields

        private byte[] buffer;

        #endregion Fields

        #region Constructors and Destructors

        public MachineMessageDecoder()
        {
            this.buffer = new byte[0];
        }

        #endregion Constructors and Destructors

        #region Delegates

        public delegate void OnDataDecodedDelegate(MachineMessage message);

        #endregion Delegates

        #region Public Properties

        public OnDataDecodedDelegate OnDataDecoded { get; set; }

        #endregion Public Properties

        #region Public Methods and Operators

        public void OnDataReceived(byte[] bytes)
        {
            this.AppendBytes(bytes);
            while (true)
            {
                var message = this.TryDecode();
                if (message == null)
                {
                    return;
                    // continue;
                }

                this.OnDataDecoded(message);
            }
        }

        #endregion Public Methods and Operators

        #region Methods

        private void AppendBytes(byte[] bytes)
        {
            var tempBuffer = new byte[this.buffer.Length + bytes.Length];
            this.buffer.CopyTo(tempBuffer, 0);
            bytes.CopyTo(tempBuffer, this.buffer.Length);
            this.buffer = tempBuffer;
        }

        /// <summary>
        /// Msg format: 4 bytes of MsgType + 4 bytes of MsgByteLengt + n bytes of MsgContents
        /// </summary>
        /// <returns></returns>
        private MachineMessage TryDecode()
        {
            const int FixHeader = sizeof(int) * 2;

            if (this.buffer.Length < FixHeader)
            {
                return null;
            }

            var memoryStream = new MemoryStream(this.buffer);
            var reader = new BinaryReader(memoryStream);
            var messageType = (MachineMessage.MachineMessageType)reader.ReadInt32();
            var count = reader.ReadInt32();
            var expectedMessageSize = count + FixHeader;
            if (this.buffer.Length < expectedMessageSize)
            {
                return null;
            }

            var tempBuffer = reader.ReadBytes(count);
            this.buffer = reader.ReadBytes(this.buffer.Length - tempBuffer.Length);
            return MachineMessageFactory.CreateMessage(messageType, tempBuffer);
        }

        #endregion Methods
    }
}