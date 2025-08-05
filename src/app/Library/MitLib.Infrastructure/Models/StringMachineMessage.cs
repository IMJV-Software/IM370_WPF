// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StringMachineMessage.cs" company="">
//
// </copyright>
// <summary>
//   The string machine message.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.Models
{
    using System.IO;
    using System.Linq;
    using System.Text;
    using System;

    /// <summary>
    ///     The string machine message.
    /// </summary>
    public class StringMachineMessage : MachineMessage
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="StringMachineMessage"/> class.
        /// </summary>
        /// <param name="text">
        /// The text.
        /// </param>
        public StringMachineMessage(string text)
            : base(MachineMessageType.StringMessage)
        {
            this.Text = text;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="StringMachineMessage" /> class.
        ///     This is used when the message is read from a stream.
        /// </summary>
        internal StringMachineMessage()
            : base(MachineMessageType.StringMessage)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StringMachineMessage"/> class.
        ///     Only to be used by classes that inherit from StringMachineMessage
        /// </summary>
        /// <param name="messageType">
        /// The message type.
        /// </param>
        protected StringMachineMessage(MachineMessageType messageType)
            : base(messageType)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StringMachineMessage"/> class.
        /// </summary>
        /// <param name="messageType">
        /// The message type.
        /// </param>
        /// <param name="text">
        /// The text.
        /// </param>
        protected StringMachineMessage(MachineMessageType messageType, string text)
            : base(messageType)
        {
            this.Text = text;
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        ///     The text.
        /// </summary>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public string Text { get; set; }

        #endregion Public Properties

        #region Public Methods and Operators

        /// <summary>
        ///     The to string.
        /// </summary>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public override string ToString()
        {
            return String.Format("StringMessage: {0}", this.Text);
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
        protected override void ReadDataFromStream(long count, BinaryReader reader)
        {
            byte[] bytes = reader.ReadBytes((int)count);
            this.Text = Encoding.UTF8.GetString(bytes);
        }

        /// <summary>
        /// The write data to stream.
        /// </summary>
        /// <param name="writer">
        /// The writer.
        /// </param>
        protected override void WriteDataToStream(BinaryWriter writer)
        {
            writer.Write(this.Text.ToArray());
        }

        #endregion Methods
    }
}