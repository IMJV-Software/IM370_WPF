// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MachineDatabaseConnectionStringTest.cs" company="">
//
// </copyright>
// <summary>
//   The machine database connection string test.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.Test.Services
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using MitLib.Infrastructure.Services;

    /// <summary>
    ///     The machine database connection string test.
    /// </summary>
    [TestClass]
    public class MachineDatabaseConnectionStringTest
    {
        #region Public Methods and Operators

        /// <summary>
        ///     The test method 1.
        /// </summary>
        [TestMethod]
        public void TestMethod1()
        {
            var mdcs = new MachineDatabaseConnectionStringProvider();
            Assert.IsNotNull(mdcs.GetMcConnectionString());
        }

        #endregion Public Methods and Operators
    }
}