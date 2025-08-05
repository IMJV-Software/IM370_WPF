// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CommandMachineMessage.cs" company="">
//
// </copyright>
// <summary>
//   The command machine message.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
namespace MitLib.Infrastructure.Models
{
    /// <summary>
    /// The command machine message.
    /// </summary>
    public class CommandMachineMessage : StringMachineMessage
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CommandMachineMessage"/> class.
        /// </summary>
        /// <param name="command">
        /// The command.
        /// </param>
        public CommandMachineMessage(string command)
            : base(MachineMessageType.CommandMessage, command)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CommandMachineMessage"/> class.
        /// </summary>
        public CommandMachineMessage()
            : base(MachineMessageType.CommandMessage)
        {
        }

        #endregion Constructors and Destructors

        #region Public Methods and Operators

        /// <summary>
        /// The to string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public override string ToString()
        {
            return String.Format("CommandMessage: {0}", this.Text);
        }

        #endregion Public Methods and Operators
    }
}