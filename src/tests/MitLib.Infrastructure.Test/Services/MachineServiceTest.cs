// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MachineServiceTest.cs" company="">
//
// </copyright>
// <summary>
//   The machine service test.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.Test.Services
{
    using Microsoft.Practices.Prism.Events;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Models;
    using MitLib.Infrastructure.Services;
    using Moq;
    using System.IO;
    using System.Net.Sockets;
    using System.Threading;

    /// <summary>
    /// The machine service test.
    /// </summary>
    [TestClass]
    public class MachineServiceTest
    {
        #region Public Methods and Operators

        /// <summary>
        /// The test connect.
        /// </summary>
        [TestMethod]
        public void TestConnect()
        {
            var mockbackup = new Mock<IBackupSystemService>();
            var isConnected = false;
            var mockAggregator = new Mock<IEventAggregator>();
            var mockStreamProvider = new Mock<IConnectableStreamProvider>();
            mockStreamProvider.Setup(x => x.Connect(It.IsAny<string>(), It.IsAny<int>())).Callback(() => { isConnected = true; });
            mockStreamProvider.Setup(x => x.IsConnected).Returns(() => isConnected);
            var machineService = new MachineService(mockAggregator.Object, mockStreamProvider.Object, mockbackup.Object,null);
            machineService.Start();
            Thread.Sleep(1000);
            Assert.IsTrue(machineService.IsConnected);
            Assert.IsTrue(machineService.Stop());
            mockStreamProvider.VerifyAll();
        }

        /// <summary>
        /// The test machine message received event generated.
        /// </summary>
        [TestMethod]
        public void TestMachineMessageReceivedEventGenerated()
        {
            var mockbackup = new Mock<IBackupSystemService>();
            var mockAggregator = new Mock<IEventAggregator>();
            mockAggregator.Setup(x => x.GetEvent<MachineMessageReceivedEvent>().Publish(It.IsAny<CommandMachineMessage>()));
            var mockStreamProvider = new Mock<IConnectableStreamProvider>();

            var machineService = new MachineService(mockAggregator.Object, mockStreamProvider.Object, mockbackup.Object,null);
            var machineMessage = new CommandMachineMessage("Stop");
            machineService.OnMessageReceived(machineMessage);

            mockAggregator.VerifyAll();
            mockStreamProvider.VerifyAll();
        }

        /// <summary>
        /// The test re connect.
        /// </summary>
        /// <exception cref="SocketException">
        /// </exception>
        [TestMethod]
        public void TestReConnect()
        {
            var mockbackup = new Mock<IBackupSystemService>();
            var isConnected = false;
            var counter = 0;
            var mockAggregator = new Mock<IEventAggregator>();
            var mockStreamProvider = new Mock<IConnectableStreamProvider>();
            mockStreamProvider.Setup(x => x.Connect(It.IsAny<string>(), It.IsAny<int>())).Callback(
                () =>
                    {
                        counter++;
                        if (counter == 1)
                        {
                            Thread.Sleep(500);
                            throw new SocketException();
                        }

                        isConnected = true;
                    });
            mockStreamProvider.Setup(x => x.IsConnected).Returns(() => isConnected);
            var machineService = new MachineService(mockAggregator.Object, mockStreamProvider.Object, mockbackup.Object,null);
            machineService.Start();
            Thread.Sleep(1000);
            Assert.IsTrue(machineService.IsConnected);
            Assert.IsTrue(machineService.Stop());
            mockStreamProvider.VerifyAll();
        }

        /// <summary>
        /// The test send command.
        /// </summary>
        [TestMethod]
        public void TestSendCommand()
        {
            var mockbackup = new Mock<IBackupSystemService>();
            var buffer = new byte[1000];
            var memoryStream = new MemoryStream(buffer);
            var mockAggregator = new Mock<IEventAggregator>();
            var mockStreamProvider = new Mock<IConnectableStreamProvider>();
            mockStreamProvider.Setup(x => x.Connect(It.IsAny<string>(), It.IsAny<int>()));
            mockStreamProvider.Setup(x => x.GetStream()).Returns(memoryStream);
            mockStreamProvider.Setup(x => x.IsConnected).Returns(true);
            var machineService = new MachineService(mockAggregator.Object, mockStreamProvider.Object, mockbackup.Object,null);
            machineService.Start();
            Thread.Sleep(100);
            Assert.IsTrue(machineService.IsConnected);

            const string Command = @"Start";
            Assert.IsTrue(machineService.SendCommand(Command));
            Thread.Sleep(100);
            int expectedMessageLength = Command.Length + (sizeof(int) * 2);
            Assert.AreEqual(expectedMessageLength, memoryStream.Position);

            Assert.IsTrue(machineService.Stop());
        }

        /// <summary>
        /// The test send command when not connected.
        /// </summary>
        [TestMethod]
        public void TestSendCommandWhenNotConnected()
        {
            var mockbackup = new Mock<IBackupSystemService>();
            var mockAggregator = new Mock<IEventAggregator>();
            var mockStreamProvider = new Mock<IConnectableStreamProvider>();
            mockStreamProvider.Setup(x => x.IsConnected).Returns(false);
            var machineService = new MachineService(mockAggregator.Object, mockStreamProvider.Object, mockbackup.Object,null);
            Assert.IsFalse(machineService.IsConnected);

            const string Command = @"Start";
            Assert.IsFalse(machineService.SendCommand(Command));
            mockAggregator.VerifyAll();
            mockStreamProvider.VerifyAll();
        }

        /// <summary>
        /// The test start stop.
        /// </summary>
        [TestMethod]
        public void TestStartStop()
        {
            var mockbackup = new Mock<IBackupSystemService>();
            var memoryStream = new MemoryStream(1000);
            var mockAggregator = new Mock<IEventAggregator>();
            var mockStreamProvider = new Mock<IConnectableStreamProvider>();
            mockStreamProvider.Setup(x => x.Connect(It.IsAny<string>(), It.IsAny<int>()));
            mockStreamProvider.Setup(x => x.GetStream()).Returns(memoryStream);
            mockStreamProvider.Setup(x => x.Close()).Callback(memoryStream.Close);

            var machineService = new MachineService(mockAggregator.Object, mockStreamProvider.Object, mockbackup.Object,null);
            machineService.Start();
            Thread.Sleep(100);
            Assert.IsTrue(machineService.Stop());
            mockAggregator.VerifyAll();
            mockStreamProvider.VerifyAll();
        }

        #endregion Public Methods and Operators
    }
}