// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemServerMessageTest.cs" company="">
//
// </copyright>
// <summary>
//   The secs gem server message test.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.SecsGem.Test.Models
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using MitLib.Modules.SecsGem.Models;

    /// <summary>
    /// The secs gem server message test.
    /// </summary>
    [TestClass]
    public class SecsGemServerMessageTest
    {
        #region Public Methods and Operators

        /// <summary>
        /// The test parse argument.
        /// </summary>
        [TestMethod]
        public void TestParseArgument()
        {
            string Message = "#COMMAND,arg1";
            var msg = new SecsGemServerMessage(Message);
            Assert.AreEqual(1, msg.ArgCount);
            Assert.AreEqual("arg1", msg.GetArg(0));
        }

        /// <summary>
        /// The test parse command.
        /// </summary>
        [TestMethod]
        public void TestParseCommand()
        {
            string Message = "#COMMAND,arg1\n";
            var msg = new SecsGemServerMessage(Message);
            Assert.AreEqual("#COMMAND", msg.Command);
        }

        /// <summary>
        /// The test parse to many argument.
        /// </summary>
        [TestMethod]
        public void TestParseToManyArgument()
        {
            string Message = "#COMMAND,arg1,arg2";
            var msg = new SecsGemServerMessage(Message);
            Assert.AreEqual(2, msg.ArgCount);
            Assert.IsNull(msg.GetArg(2));
            Assert.IsNull(msg.GetArg(-1));
        }

        /// <summary>
        /// The test parse two argument.
        /// </summary>
        [TestMethod]
        public void TestParseTwoArgument()
        {
            string Message = "#COMMAND,arg1,arg2";
            var msg = new SecsGemServerMessage(Message);
            Assert.AreEqual(2, msg.ArgCount);
            Assert.AreEqual("arg1", msg.GetArg(0));
            Assert.AreEqual("arg2", msg.GetArg(1));
        }

        #endregion Public Methods and Operators
    }
}