// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AlarmMachineMessage.cs" company="">
//
// </copyright>
// <summary>
//   The alarm machine message.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Models
{
    using System.Globalization;
    using System.IO;
    using System;

    /// <summary>
    /// The alarm machine message.
    /// </summary>
    public class AlarmMachineMessage : MachineMessage
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="AlarmMachineMessage"/> class.
        /// </summary>
        /// <param name="id">
        /// The id.
        /// </param>
        /// <param name="state">
        /// The state.
        /// </param>
        /// <param name="messageType">
        /// The message type.
        /// </param>
        public AlarmMachineMessage(int id, int state, MachineMessageType messageType)
            : base(messageType)
        {
            this.Id = id;
            this.State = state;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AlarmMachineMessage"/> class.
        /// </summary>
        /// <param name="messageType">
        /// The message type.
        /// </param>
        internal AlarmMachineMessage(MachineMessageType messageType)
            : base(messageType)
        {
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Gets the id.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets the state.
        /// </summary>
        public int State { get; private set; }

        #endregion Public Properties

        #region Public Methods and Operators

        /// <summary>
        /// The to string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public override string ToString()
        {
            return String.Format(CultureInfo.InvariantCulture, "AlarmMessage type: {0} Id: {1} State: {2}", this.MessageType, this.Id, this.State);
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
            this.Id = reader.ReadInt32();
            this.State = reader.ReadInt32();
        }

        /// <summary>
        /// The write data to stream.
        /// </summary>
        /// <param name="writer">
        /// The writer.
        /// </param>
        protected override void WriteDataToStream(BinaryWriter writer)
        {
            writer.Write(this.Id);
            writer.Write(this.State);
        }

        #endregion Methods
    }
}