// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MachineMessageTest.cs" company="">
//
// </copyright>
// <summary>
//   The machine message test.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.Test.Models
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using MitLib.Infrastructure.Models;
    using System.IO;

    /// <summary>
    ///     The machine message test.
    /// </summary>
    [TestClass]
    public class MachineMessageTest
    {
        #region Public Methods and Operators

        /// <summary>
        ///     The test alarm machine message from stream.
        /// </summary>
        [TestMethod]
        public void TestAlarmMachineMessageFromStream()
        {
            const int Id = 100;
            const int State = 1;

            var stream = new MemoryStream();
            var msg = new AlarmMachineMessage(Id, State, MachineMessage.MachineMessageType.JamMessage);
            msg.WriteToStream(stream);
            stream.Seek(0, SeekOrigin.Begin);

            MachineMessage message = MachineMessageFactory.CreateMessageFromStream(stream);
            Assert.IsInstanceOfType(message, typeof(MachineMessage));
            Assert.IsInstanceOfType(message, typeof(AlarmMachineMessage));
            var newMessage = (AlarmMachineMessage)message;
            Assert.AreEqual(msg.Id, newMessage.Id);
            Assert.AreEqual(msg.State, newMessage.State);
        }

        /// <summary>
        ///     The test string and command machine message from stream.
        /// </summary>
        [TestMethod]
        public void TestStringAndCommandMachineMessageFromStream()
        {
            var stream = new MemoryStream();

            // Create messages
            var stringMessage = new StringMachineMessage("Text");
            var commandMessage = new CommandMachineMessage("Command");

            // Write to stream
            stringMessage.WriteToStream(stream);
            commandMessage.WriteToStream(stream);

            // Rewind the stream
            stream.Seek(0, SeekOrigin.Begin);

            // Read back the first message
            MachineMessage message = MachineMessageFactory.CreateMessageFromStream(stream);
            Assert.IsNotNull(message);
            Assert.IsInstanceOfType(message, typeof(MachineMessage));
            Assert.IsInstanceOfType(message, typeof(StringMachineMessage));
            var newStringMessage = (StringMachineMessage)message;
            Assert.AreEqual(stringMessage.Text, newStringMessage.Text);

            // Read back the second message
            message = MachineMessageFactory.CreateMessageFromStream(stream);
            Assert.IsNotNull(message);
            Assert.IsInstanceOfType(message, typeof(MachineMessage));
            Assert.IsInstanceOfType(message, typeof(CommandMachineMessage));
            var newCommandMessage = (CommandMachineMessage)message;
            Assert.AreEqual(commandMessage.Text, newCommandMessage.Text);
        }

        /// <summary>
        ///     The test string machine message from stream.
        /// </summary>
        [TestMethod]
        public void TestStringMachineMessageFromStream()
        {
            var stream = new MemoryStream();
            var stringMessage = new StringMachineMessage("Text");
            stringMessage.WriteToStream(stream);
            stream.Seek(0, SeekOrigin.Begin);

            MachineMessage message = MachineMessageFactory.CreateMessageFromStream(stream);
            Assert.IsInstanceOfType(message, typeof(MachineMessage));
            Assert.IsInstanceOfType(message, typeof(StringMachineMessage));
            var newStringMessage = (StringMachineMessage)message;
            Assert.AreEqual(stringMessage.Text, newStringMessage.Text);
        }

        /// <summary>
        ///     The test string machine message to stream.
        /// </summary>
        [TestMethod]
        public void TestStringMachineMessageToStream()
        {
            var stream = new MemoryStream();
            var stringMessage = new StringMachineMessage("Text");

            stringMessage.WriteToStream(stream);
            byte[] bytes = stream.ToArray();
            Assert.AreEqual(4 + 4 + 4, bytes.Length);
        }

        #endregion Public Methods and Operators
    }
}