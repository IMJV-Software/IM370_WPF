// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemRecipeListTest.cs" company="">
//
// </copyright>
// <summary>
//   This is a test class for SecsGemRecipeListTest and is intended
//   to contain all SecsGemRecipeListTest Unit Tests
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.SecsGem.Test.Models
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using MitLib.Modules.SecsGem.Models;

    /// <summary>
    ///     This is a test class for SecsGemRecipeListTest and is intended
    ///     to contain all SecsGemRecipeListTest Unit Tests
    /// </summary>
    [TestClass]
    public class SecsGemRecipeListTest
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the test context which provides
        ///     information about and functionality for the current test run.
        /// </summary>
        public TestContext TestContext { get; set; }

        #endregion Public Properties

        // You can use the following additional attributes as you write your tests:
        // Use ClassInitialize to run code before running the first test in the class
        // [ClassInitialize()]
        // public static void MyClassInitialize(TestContext testContext)
        // {
        // }
        // Use ClassCleanup to run code after all tests in a class have run
        // [ClassCleanup()]
        // public static void MyClassCleanup()
        // {
        // }
        // Use TestInitialize to run code before running each test
        // [TestInitialize()]
        // public void MyTestInitialize()
        // {
        // }
        // Use TestCleanup to run code after each test has run
        // [TestCleanup()]
        // public void MyTestCleanup()
        // {
        // }

        #region Public Methods and Operators

        /// <summary>
        ///     A test for GetName
        /// </summary>
        [TestMethod]
        public void GetNameTest()
        {
            SecsGemServerMessage msg = null; // TODO: Initialize to an appropriate value
            var target = new SecsGemRecipeList(msg); // TODO: Initialize to an appropriate value
            int p = 0; // TODO: Initialize to an appropriate value
            string expected = string.Empty; // TODO: Initialize to an appropriate value
            string actual;
            actual = target.GetName(p);
            Assert.AreEqual(expected, actual);

            // Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///     A test for SecsGemRecipeList Constructor
        /// </summary>
        [TestMethod]
        public void SecsGemRecipeListConstructorTest()
        {
            SecsGemServerMessage msg = null; // TODO: Initialize to an appropriate value
            var target = new SecsGemRecipeList(msg);

            // Assert.Inconclusive("TODO: Implement code to verify target");
        }

        /// <summary>
        ///     A test for getcount
        /// </summary>
        [TestMethod]
        public void getcountTest()
        {
            SecsGemServerMessage msg = null; // TODO: Initialize to an appropriate value
            var target = new SecsGemRecipeList(msg); // TODO: Initialize to an appropriate value
            int expected = 0; // TODO: Initialize to an appropriate value
            int actual;
            target.getcount = expected;
            actual = target.getcount;
            Assert.AreEqual(expected, actual);

            // Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        /// The getcount test 1.
        /// </summary>
        [TestMethod]
        public void getcountTest1()
        {
            string Message = "#COMMAND,arg1\n";
            var msg = new SecsGemServerMessage(Message); // TODO: Initialize to an appropriate value
            var target = new SecsGemRecipeList(msg); // TODO: Initialize to an appropriate value
            int expected = 0; // TODO: Initialize to an appropriate value
            int actual;

            // target.getcount = expected;
            actual = target.getcount;
            Assert.AreEqual(expected, actual);

            // Assert.Inconclusive("Verify the correctness of this test method.");
        }

        #endregion Public Methods and Operators
    }
}