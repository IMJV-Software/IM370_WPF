// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MachineMessageDecoderTest.cs" company="">
//
// </copyright>
// <summary>
//   The machine message decoder test.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.Test.Models
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using MitLib.Infrastructure.Models;
    using System;
    using System.Collections.Generic;
    using System.IO;

    /// <summary>
    /// The machine message decoder test.
    /// </summary>
    [TestClass]
    public class MachineMessageDecoderTest
    {
        #region Fields

        /// <summary>
        /// The decoded messages.
        /// </summary>
        private IList<MachineMessage> decodedMessages;

        /// <summary>
        /// The decoder.
        /// </summary>
        private MachineMessageDecoder decoder;

        #endregion Fields

        #region Public Methods and Operators

        /// <summary>
        /// The on data decoded.
        /// </summary>
        /// <param name="message">
        /// The message.
        /// </param>
        public void OnDataDecoded(MachineMessage message)
        {
            this.decodedMessages.Add(message);
        }

        /// <summary>
        /// The setup.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            this.decodedMessages = new List<MachineMessage>();
            this.decoder = new MachineMessageDecoder();
            this.decoder.OnDataDecoded = this.OnDataDecoded;
        }

        /// <summary>
        /// The test decode message.
        /// </summary>
        [TestMethod]
        public void TestDecodeMessage()
        {
            var message = new StringMachineMessage("Text");
            var stream = new MemoryStream();
            message.WriteToStream(stream);
            var buffer = stream.ToArray();
            this.decoder.OnDataReceived(buffer);
            Assert.AreEqual(1, this.decodedMessages.Count);
            var decodedMessage = this.decodedMessages[0];
            Assert.IsInstanceOfType(decodedMessage, typeof(StringMachineMessage));
            var stringMessage = decodedMessage as StringMachineMessage;
            Assert.IsNotNull(stringMessage);
            Assert.AreEqual("Text", stringMessage.Text);
        }

        /// <summary>
        /// The test decode split message.
        /// </summary>
        [TestMethod]
        public void TestDecodeSplitMessage()
        {
            var message = new StringMachineMessage("Text");
            var stream = new MemoryStream();
            message.WriteToStream(stream);
            var buffer = stream.ToArray();
            var half = buffer.Length / 2;
            var buffer1 = new byte[half];
            var buffer2 = new byte[buffer.Length - buffer1.Length];
            Array.Copy(buffer, buffer1, buffer1.Length);
            Array.Copy(buffer, half, buffer2, 0, buffer2.Length);
            this.decoder.OnDataReceived(buffer1);
            Assert.AreEqual(0, this.decodedMessages.Count);
            this.decoder.OnDataReceived(buffer2);
            Assert.AreEqual(1, this.decodedMessages.Count);
            var decodedMessage = this.decodedMessages[0];
            Assert.IsInstanceOfType(decodedMessage, typeof(StringMachineMessage));
        }

        /// <summary>
        /// The test decode two message.
        /// </summary>
        [TestMethod]
        public void TestDecodeTwoMessage()
        {
            var stringMessage = new StringMachineMessage("Text");
            var commandMessage = new CommandMachineMessage("Command");
            var stream = new MemoryStream();
            stringMessage.WriteToStream(stream);
            commandMessage.WriteToStream(stream);
            var buffer = stream.ToArray();
            this.decoder.OnDataReceived(buffer);
            Assert.AreEqual(2, this.decodedMessages.Count);
            var decodedMessage = this.decodedMessages[0];
            Assert.IsInstanceOfType(decodedMessage, typeof(StringMachineMessage));
            decodedMessage = this.decodedMessages[1];
            Assert.IsInstanceOfType(decodedMessage, typeof(CommandMachineMessage));
        }

        #endregion Public Methods and Operators
    }
}