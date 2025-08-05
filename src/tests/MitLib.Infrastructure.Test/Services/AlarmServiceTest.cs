// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AlarmServiceTest.cs" company="">
//
// </copyright>
// <summary>
//   Summary description for AlarmServiceTest
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.Test.Services
{
    using Microsoft.Practices.Prism.Events;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Models;
    using MitLib.Infrastructure.Services;
    using Moq;
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Summary description for AlarmServiceTest
    /// </summary>
    [TestClass]
    public class AlarmServiceTest
    {
        #region Constants

        /// <summary>
        /// The alarm state off.
        /// </summary>
        private const int AlarmStateOff = 0;

        /// <summary>
        /// The alarm state on.
        /// </summary>
        private const int AlarmStateOn = 1;

        #endregion Constants

        #region Fields

        /// <summary>
        /// The mock aggregator.
        /// </summary>
        private Mock<IEventAggregator> mockAggregator;

        /// <summary>
        /// The mock event.
        /// </summary>
        private Mock<MachineMessageReceivedEvent> mockEvent;

        /// <summary>
        /// The mock machine data service.
        /// </summary>
        private Mock<IMachineDataService<AlarmDto>> mockMachineDataService;

        #endregion Fields

        #region Public Methods and Operators

        /// <summary>
        /// The test duplicate alarm message published.
        /// Only one message should be published.
        /// </summary>
        [TestMethod]
        public void TestAlarmDuplicateMessageNotPublished()
        {
            const int AlarmId = 123;
            var alarmInfoList = new List<AlarmInfo>();

            this.mockAggregator.Setup(x => x.GetEvent<AlarmUpdateEvent>().Publish(It.IsAny<AlarmInfo>()))
                .Callback((AlarmInfo alarmInfo) => alarmInfoList.Add(alarmInfo));

            var alarmService = new AlarmService(this.mockAggregator.Object, this.mockMachineDataService.Object);
            Assert.IsNotNull(alarmService);
            var alarmMessage = new AlarmMachineMessage(AlarmId, AlarmStateOn, MachineMessage.MachineMessageType.JamMessage);
            alarmService.AlarmMachineMessageReceived(alarmMessage);

            Assert.AreEqual(1, alarmInfoList.Count);
            var info = alarmInfoList[0];
            Assert.IsNotNull(info);
            Assert.AreEqual(AlarmId, info.Id);
            Assert.AreEqual(AlarmStateOn, info.State);

            alarmService.AlarmMachineMessageReceived(alarmMessage);

            Assert.AreEqual(1, alarmInfoList.Count);
            Assert.AreSame(info, alarmInfoList[0]);

            this.mockAggregator.VerifyAll();
            this.mockEvent.VerifyAll();
        }

        /// <summary>
        /// The test alarm message published.
        /// </summary>
        [TestMethod]
        public void TestAlarmMessagePublished()
        {
            const int AlarmId = 123;
            var alarmInfoList = new List<AlarmInfo>();

            this.mockAggregator.Setup(x => x.GetEvent<AlarmUpdateEvent>().Publish(It.IsAny<AlarmInfo>()))
                .Callback((AlarmInfo alarmInfo) => alarmInfoList.Add(alarmInfo));

            var alarmService = new AlarmService(this.mockAggregator.Object, this.mockMachineDataService.Object);
            Assert.IsNotNull(alarmService);
            var alarmMessage = new AlarmMachineMessage(AlarmId, AlarmStateOn, MachineMessage.MachineMessageType.JamMessage);
            alarmService.AlarmMachineMessageReceived(alarmMessage);

            Assert.AreEqual(1, alarmInfoList.Count);
            var info = alarmInfoList[0];
            Assert.IsNotNull(info);
            Assert.AreEqual(AlarmId, info.Id);
            Assert.AreEqual(AlarmStateOn, info.State);

            this.mockAggregator.VerifyAll();
            this.mockEvent.VerifyAll();
        }

        /// <summary>
        /// The test a new alarm can be removed.
        /// </summary>
        [TestMethod]
        public void TestAlarmRaisedAndDropped()
        {
            const int AlarmId = 123;
            var alarmInfoList = new List<AlarmInfo>();

            this.mockAggregator.Setup(x => x.GetEvent<AlarmUpdateEvent>().Publish(It.IsAny<AlarmInfo>()))
                .Callback((AlarmInfo alarmInfo) => alarmInfoList.Add(alarmInfo));

            var alarmService = new AlarmService(this.mockAggregator.Object, this.mockMachineDataService.Object);
            Assert.IsNotNull(alarmService);
            var alarmOffMessage = new AlarmMachineMessage(AlarmId, AlarmStateOff, MachineMessage.MachineMessageType.JamMessage);
            var alarmOnMessage = new AlarmMachineMessage(AlarmId, AlarmStateOn, MachineMessage.MachineMessageType.JamMessage);
            alarmService.AlarmMachineMessageReceived(alarmOnMessage);
            alarmService.AlarmMachineMessageReceived(alarmOffMessage);

            Assert.AreEqual(2, alarmInfoList.Count);
            var infoOn = alarmInfoList[0];
            var infoOff = alarmInfoList[1];
            Assert.IsNotNull(infoOn);
            Assert.AreEqual(AlarmId, infoOn.Id);
            Assert.AreEqual(AlarmStateOn, infoOn.State);

            Assert.IsNotNull(infoOff);
            Assert.AreEqual(AlarmId, infoOff.Id);
            Assert.AreEqual(AlarmStateOff, infoOff.State);

            this.mockAggregator.VerifyAll();
            this.mockEvent.VerifyAll();
        }

        /// <summary>
        /// The test constructor subscribes to machine messages.
        /// </summary>
        [TestMethod]
        public void TestConstructorSubscribesToMachineMessages()
        {
            var alarmService = new AlarmService(this.mockAggregator.Object, this.mockMachineDataService.Object);
            Assert.IsNotNull(alarmService);
            alarmService.Start();

            this.mockAggregator.VerifyAll();
            this.mockEvent.VerifyAll();
        }

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            this.mockMachineDataService = new Mock<IMachineDataService<AlarmDto>>();
            this.mockAggregator = new Mock<IEventAggregator>();
            this.mockEvent = new Mock<MachineMessageReceivedEvent>();
            this.mockAggregator.Setup(x => x.GetEvent<MachineMessageReceivedEvent>()).Returns(this.mockEvent.Object);
            this.mockEvent.Setup(
                x =>
                x.Subscribe(
                    It.IsAny<Action<MachineMessage>>(),
                    It.IsAny<ThreadOption>(),
                    It.IsAny<bool>(),
                    It.IsAny<Predicate<MachineMessage>>()));
        }

        /// <summary>
        /// The test no event is published for an AlarmStateOff event when the alarmid was
        /// not open.
        /// Test no event is generated for a null message.
        /// </summary>
        [TestMethod]
        public void TestNoEventForUnknownAlarm()
        {
            const int AlarmId = 123;
            var alarmInfoList = new List<AlarmInfo>();

            var alarmService = new AlarmService(this.mockAggregator.Object, this.mockMachineDataService.Object);
            Assert.IsNotNull(alarmService);
            var alarmOffMessage = new AlarmMachineMessage(AlarmId, AlarmStateOff, MachineMessage.MachineMessageType.JamMessage);
            alarmService.AlarmMachineMessageReceived(alarmOffMessage);

            Assert.AreEqual(0, alarmInfoList.Count);

            alarmService.AlarmMachineMessageReceived(null);

            Assert.AreEqual(0, alarmInfoList.Count);
            this.mockAggregator.VerifyAll();
            this.mockEvent.VerifyAll();
        }

        #endregion Public Methods and Operators
    }
}