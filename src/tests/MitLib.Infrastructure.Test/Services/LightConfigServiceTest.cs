// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LightConfigServiceTest.cs" company="">
//
// </copyright>
// <summary>
//   The light config service test.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.Test.Services
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Services;
    using MitLib.Infrastructure.Test.Helpers;

    /// <summary>
    ///     The light config service test.
    /// </summary>
    [TestClass]
    [DeploymentItem("MitMc.mdb")]
    public class LightConfigServiceTest
    {
        #region Constants

        /// <summary>
        ///     The connection string.
        /// </summary>
        private const string ConnectionString = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=.\mitmc.mdb;";

        #endregion Constants

        #region Fields

        /// <summary>
        ///     The _service.
        /// </summary>
        private LightConfigService service;

        #endregion Fields

        #region Public Methods and Operators

        /// <summary>
        ///     The setup.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            this.service = new LightConfigService(new DummyConnectionStringProvider(ConnectionString));
        }

        /// <summary>
        ///     The test find all.
        /// </summary>
        [TestMethod]
        public void TestFindAll()
        {
            var allItems = this.service.FindAll();
            Assert.IsNotNull(allItems);
            Assert.AreEqual(10, allItems.Count);
        }

        /// <summary>
        ///     The test find and update.
        /// </summary>
        [TestMethod]
        public void TestFindAndUpdate()
        {
            LightConfigDto tc = this.service.Find(1);
            Assert.IsNotNull(tc);
            tc.GreenLight = SignalMode.Off;
            Assert.AreEqual(1, this.service.Update(tc));
            LightConfigDto tc2 = this.service.Find(1);
            Assert.AreEqual(SignalMode.Off, tc2.GreenLight);

            tc.GreenLight = SignalMode.OnOff;
            Assert.AreEqual(1, this.service.Update(tc));

            tc2 = this.service.Find(1);
            Assert.AreEqual(SignalMode.OnOff, tc2.GreenLight);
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
            LightConfigDto tc = this.service.Find(1);
            Assert.IsNotNull(tc);
            Assert.AreEqual("MC_BEGIN", tc.MachineStatus);
        }

        /// <summary>
        ///     The test light config create.
        /// </summary>
        [TestMethod]
        public void TestLightConfigCreate()
        {
            Assert.IsNotNull(this.service);
        }

        #endregion Public Methods and Operators
    }
}