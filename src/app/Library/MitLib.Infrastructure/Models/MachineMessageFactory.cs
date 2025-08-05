// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MachineMessageFactory.cs" company="">
//
// </copyright>
// <summary>
//   The machine message factory.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
//#define LOG_MACHINE_MSG_TRACE
namespace MitLib.Infrastructure.Models
{
    using System.IO;

    /// <summary>
    /// The machine message factory.
    /// </summary>
    public class MachineMessageFactory
    {
        #region Public Methods and Operators

        /// <summary>
        /// The create message from stream.
        /// </summary>
        /// <param name="stream">
        /// The stream.
        /// </param>
        /// <returns>
        /// The <see cref="MachineMessage"/>.
        /// </returns>
        ///

        public static MachineMessage CreateMessageFromStream(Stream stream)
        {
            var dataStreamReader = new BinaryReader(stream);

            var messageType = (MachineMessage.MachineMessageType)dataStreamReader.ReadInt32();
            var count = dataStreamReader.ReadInt32();

            return CreateMessage(messageType, dataStreamReader.ReadBytes(count));
        }

        public static MachineMessage CreateMessage(MachineMessage.MachineMessageType messageType, byte[] buffer)
        {
            var memoryStream = new MemoryStream(buffer);

            MachineMessage message;
            switch (messageType)
            {
                case MachineMessage.MachineMessageType.StringMessage:
                    message = new StringMachineMessage();
                    break;

                case MachineMessage.MachineMessageType.CommandMessage:
                    message = new CommandMachineMessage();
                    break;

                case MachineMessage.MachineMessageType.JamMessage:
                case MachineMessage.MachineMessageType.WarningMessage:
                    message = new AlarmMachineMessage(messageType);
                    break;

                default:

                    // Unknown message
                    return null;
            }
            message.ReadFromStream(memoryStream);
#if (LOG_MACHINE_MSG_TRACE)
            logMyMessageCount(messageType);
#endif
            return message;
        }

#if (LOG_MACHINE_MSG_TRACE)
        public static int count_msg = 0;
        public static int count_str = 0;
        public static int count_cmd = 0;
        public static int count_wrn = 0;
        public static int count_jam = 0;

        public static MachineMessage.MachineMessageType logMyMessageCount(MachineMessage.MachineMessageType messageType)
        {
            count_msg++;
            if (messageType == MachineMessage.MachineMessageType.StringMessage) count_str++;
            else if (messageType == MachineMessage.MachineMessageType.CommandMessage) count_cmd++;
            else if (messageType == MachineMessage.MachineMessageType.JamMessage) count_jam++;
            else if (messageType == MachineMessage.MachineMessageType.WarningMessage) count_wrn++;

            System.Console.WriteLine("MachineMessage::CreateMessage msg {0}, str {1}, cmd {2}, wrn {3}, jam {4}",
                                                         count_msg, count_str, count_cmd, count_wrn, count_jam);

            return messageType;
        }
#endif

        #endregion Public Methods and Operators
    }
}