// --------------------------------------------------------------------------------------------------------------------
// <copyright file="JamInfoServiceTest.cs" company="">
//
// </copyright>
// <summary>
//   The jam info service test.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.Test.Services
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Services;
    using MitLib.Infrastructure.Test.Helpers;
    using System.Linq;

    /// <summary>
    ///     The jam info service test.
    /// </summary>
    [TestClass]
    [DeploymentItem("MitJamInfoDB.mdb")]
    public class JamInfoServiceTest
    {
        #region Constants

        /// <summary>
        ///     The connection string.
        /// </summary>
        private const string ConnectionString = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=.\MitJamInfoDB.mdb;";

        #endregion Constants

        #region Fields

        /// <summary>
        ///     The _service.
        /// </summary>
        private JamInfoService service;

        #endregion Fields

        #region Public Methods and Operators

        /// <summary>
        ///     The setup.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            this.service = new JamInfoService(new DummyConnectionStringProvider(ConnectionString));
        }

        /// <summary>
        ///     The test find 1001.
        /// </summary>
        [TestMethod]
        public void TestFind1001()
        {
            AlarmDto jamInfo = this.service.Find(1001);
            Assert.IsNotNull(jamInfo);
            Assert.AreEqual("E1001", jamInfo.MessageId);
            Assert.AreEqual("Wafer Table X Axis Fail To Home", jamInfo.Message);
            Assert.AreEqual(AlarmType.Jam, jamInfo.AlarmType);
            Assert.AreEqual("Wafer Table", jamInfo.ModuleName);
        }

        /// <summary>
        ///     The test find 101.
        /// </summary>
        [TestMethod]
        public void TestFind101()
        {
            AlarmDto jamInfo = this.service.Find(101);
            Assert.IsNotNull(jamInfo);
            Assert.AreEqual("A0101", jamInfo.MessageId);
            Assert.AreEqual("Wafer Table Power Up Operation In Progress...", jamInfo.Message);
            Assert.AreEqual(AlarmType.WarningWithAssist, jamInfo.AlarmType);
            Assert.AreEqual("Wafer Table", jamInfo.ModuleName);
            Assert.AreEqual(AlarmCategory.NoCategory, jamInfo.AlarmCategory);
        }

        /// <summary>
        ///     The test find all.
        /// </summary>
        [TestMethod]
        public void TestFindAll()
        {
            var allItems = this.service.FindAll();
            Assert.IsNotNull(allItems);

            // The test database contains 558 items, update if you change the database
            Assert.AreEqual(558, allItems.Count);
            var jamInfo = allItems.First(e => e.Id == 101);
            Assert.IsNotNull(jamInfo);
            Assert.AreEqual(101, jamInfo.Id);
        }

        /// <summary>
        ///     The test find null.
        /// </summary>
        [TestMethod]
        public void TestFindNull()
        {
            Assert.IsNull(this.service.Find(-1));
        }

        /// <summary>
        ///     The test find one.
        /// </summary>
        [TestMethod]
        public void TestFindOne()
        {
            AlarmDto jamInfo = this.service.Find(1);
            Assert.IsNotNull(jamInfo);
            Assert.AreEqual("A0001", jamInfo.MessageId);
            Assert.AreEqual("EMO is activated. Please clear wafer on XY Table", jamInfo.Message);
            Assert.AreEqual(AlarmType.Warning, jamInfo.AlarmType);
            Assert.AreEqual("Main System", jamInfo.ModuleName);
            Assert.AreEqual(AlarmCategory.Category1, jamInfo.AlarmCategory);
        }

        #endregion Public Methods and Operators
    }
}