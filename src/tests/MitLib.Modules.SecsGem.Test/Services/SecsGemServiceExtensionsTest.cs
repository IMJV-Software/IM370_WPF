// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemServiceExtensionsTest.cs" company="">
//
// </copyright>
// <summary>
//   The secs gem service extensions test.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.SecsGem.Test.Services
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using MitLib.InfrastructureModules.Data;
    using MitLib.Modules.SecsGem.Data;
    using MitLib.Modules.SecsGem.Interfaces;
    using MitLib.Modules.SecsGem.Models;
    using MitLib.Modules.SecsGem.Services;
    using Moq;

    /// <summary>
    /// The secs gem service extensions test.
    /// </summary>
    [TestClass]
    public class SecsGemServiceExtensionsTest
    {
        #region Fields

        /// <summary>
        /// The data send.
        /// </summary>
        private string dataSend;

        /// <summary>
        /// The service.
        /// </summary>
        private Mock<ISecsGemService> service;

        #endregion Fields

        #region Public Methods and Operators

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            this.dataSend = "NO DATA";
            this.service = new Mock<ISecsGemService>();
            this.service.Setup(x => x.SendData(It.IsAny<string>())).Returns(true).Callback((string str) => this.dataSend = str);
            this.service.Setup(x => x.IsConnected()).Returns(true);
        }

        [TestMethod]
        public void TestFailSendWithNullKey()
        {
            this.service = new Mock<ISecsGemService>();
            this.service.Setup(x => x.SendData(It.IsAny<string>())).Returns(true).Callback((string str) => this.dataSend = str);
            this.service.Setup(x => x.IsConnected()).Returns(false);
            Assert.IsFalse(this.service.Object.SendNonNullMessage(null));
        }

        [TestMethod]
        public void TestFailSendWhenNotConnected()
        {
            this.service = new Mock<ISecsGemService>();
            this.service.Setup(x => x.SendData(It.IsAny<string>())).Returns(true).Callback((string str) => this.dataSend = str);
            this.service.Setup(x => x.IsConnected()).Returns(false);
            Assert.IsFalse(this.service.Object.SendGoLocal());
        }

        /// <summary>
        /// The test send go local.
        /// </summary>
        [TestMethod]
        public void TestSendGoLocalRemote()
        {
            Assert.IsTrue(this.service.Object.SendGoLocal());
            Assert.AreEqual(SecsGemCommand.CMD_H2S_SGCOMMAND_GOLOCAL, this.dataSend);
            Assert.IsTrue(this.service.Object.SendGoRemote());
            Assert.AreEqual(SecsGemCommand.CMD_H2S_SGCOMMAND_GOREMOTE, this.dataSend);
            this.service.VerifyAll();
        }

        /// <summary>
        /// The test send go offline.
        /// </summary>
        [TestMethod]
        public void TestSendGoOnlineOffline()
        {
            Assert.IsTrue(this.service.Object.SendGoOnline());
            Assert.AreEqual(SecsGemCommand.CMD_H2S_SGCOMMAND_GOONLINE, this.dataSend);
            Assert.IsTrue(this.service.Object.SendGoOffline());
            Assert.AreEqual(SecsGemCommand.CMD_H2S_SGCOMMAND_GOOFFLINE, this.dataSend);
            this.service.VerifyAll();
        }

        /// <summary>
        /// The test send go remote.
        /// </summary>
        [TestMethod]
        public void TestSendEnableDisableLink()
        {
            Assert.IsTrue(this.service.Object.SendEnableLink());
            Assert.AreEqual(SecsGemCommand.CMD_H2S_SGCOMMAND_ENABLELINK, this.dataSend);
            Assert.IsTrue(this.service.Object.SendDisableLink());
            Assert.AreEqual(SecsGemCommand.CMD_H2S_SGCOMMAND_DISABLELINK, this.dataSend);
            this.service.VerifyAll();
        }

        [TestMethod]
        public void TestSendDownloadRecipe()
        {
            const string RecipeName = "recipe.txt";
            Assert.IsFalse(this.service.Object.SendDownloadRecipe(null));
            Assert.IsTrue(this.service.Object.SendDownloadRecipe(RecipeName));
            Assert.AreEqual(string.Concat(SecsGemCommand.CMD_H2S_DOWNLOAD_RECIPE, ",", RecipeName), this.dataSend);
            this.service.VerifyAll();
        }

        [TestMethod]
        public void TestSendDeleteRecipe()
        {
            const string RecipeName = "recipe.txt";
            Assert.IsFalse(this.service.Object.SendDeleteRecipe(null));
            Assert.IsTrue(this.service.Object.SendDeleteRecipe(RecipeName));
            Assert.AreEqual(string.Concat(SecsGemCommand.CMD_H2S_DELETE_RECIPE, ",", RecipeName), this.dataSend);
            this.service.VerifyAll();
        }

        [TestMethod]
        public void TestSendSendAddRecipe()
        {
            const string RecipeName = "recipe.txt";
            Assert.IsFalse(this.service.Object.SendAddRecipe(null, false));
            Assert.IsTrue(this.service.Object.SendAddRecipe(RecipeName, false));
            Assert.AreEqual(string.Concat(SecsGemCommand.CMD_H2S_ADD_RECIPE, ",", RecipeName, ",0"), this.dataSend);
            Assert.IsTrue(this.service.Object.SendAddRecipe(RecipeName, true));
            Assert.AreEqual(string.Concat(SecsGemCommand.CMD_H2S_ADD_RECIPE, ",", RecipeName, ",1"), this.dataSend);
            this.service.VerifyAll();
        }

        [TestMethod]
        public void TestSendRecipeVerification()
        {
            const string Result = "FAILED";
            Assert.IsFalse(this.service.Object.SendRecipeVerification(null));
            Assert.IsTrue(this.service.Object.SendRecipeVerification(Result));
            Assert.AreEqual(string.Concat(SecsGemCommand.CMD_H2S_RECIPE_VERIFICATION, ",", Result), this.dataSend);
            this.service.VerifyAll();
        }

        [TestMethod]
        public void TestSendDownloadWaferMap()
        {
            var waferMap = new SecsGemWaferMap { sWaferMapID = "123" };
            Assert.IsTrue(this.service.Object.SendDownloadWaferMap(waferMap));
            Assert.AreEqual("#H2S_WAFER_MAP_DOWNLOAD,123,2,1,0,0,0,0,0", this.dataSend);
            this.service.VerifyAll();
        }

        [TestMethod]
        public void TestSendDownloadWaferMapWithNullValues()
        {
            var waferMap = new SecsGemWaferMap { sWaferMapID = null };
            Assert.IsFalse(this.service.Object.SendDownloadWaferMap(waferMap));

            waferMap.sWaferMapID = "123";
            waferMap.strFNLoc = null;
            waferMap.strRotAngle = null;
            waferMap.strOrgLoc = null;
            waferMap.strBinCodeEq = null;
            waferMap.strNullBinCodeEq = null;

            Assert.IsTrue(this.service.Object.SendDownloadWaferMap(waferMap));
            Assert.AreEqual("#H2S_WAFER_MAP_DOWNLOAD,123,2,1,0,0,0,0,0", this.dataSend);
            this.service.VerifyAll();
        }

        [TestMethod]
        public void TestSendDisplayTerminalMsgDialog()
        {
            Assert.IsTrue(this.service.Object.SendDisplayTerminalMsgDialog());
            Assert.AreEqual(SecsGemCommand.CMD_H2S_DISPLAY_TERMINAL_MSG_DLG, this.dataSend);
            this.service.VerifyAll();
        }

        [TestMethod]
        public void TestSendDownloadData()
        {
            const string DataName = "dataname";
            Assert.IsFalse(this.service.Object.SendDownloadData(null));
            Assert.IsTrue(this.service.Object.SendDownloadData(DataName));
            Assert.AreEqual(string.Concat(SecsGemCommand.CMD_H2S_DOWNLOAD_DATA, ",", DataName), this.dataSend);
            this.service.VerifyAll();
        }

        [TestMethod]
        public void TestSendDownloadStripMap()
        {
            const string StripMapId = "123";
            Assert.IsFalse(this.service.Object.SendDownloadStripMap(null));
            Assert.IsTrue(this.service.Object.SendDownloadStripMap(StripMapId));
            Assert.AreEqual(string.Concat(SecsGemCommand.CMD_H2S_DOWNLOAD_STRIPMAP, ",", StripMapId), this.dataSend);
            this.service.VerifyAll();
        }

        [TestMethod]
        public void TestSendUploadRecipe()
        {
            const string RecipeName = "123";
            Assert.IsFalse(this.service.Object.SendUploadRecipe(null));
            Assert.IsTrue(this.service.Object.SendUploadRecipe(RecipeName));
            Assert.AreEqual(string.Concat(SecsGemCommand.CMD_H2S_UPLOAD_RECIPE, ",", RecipeName), this.dataSend);
            this.service.VerifyAll();
        }

        [TestMethod]
        public void TestSendUploadData()
        {
            const string Arg = "123";
            Assert.IsFalse(this.service.Object.SendUploadData(null));
            Assert.IsTrue(this.service.Object.SendUploadData(Arg));
            Assert.AreEqual(string.Concat(SecsGemCommand.CMD_H2S_UPLOAD_DATA, ",", Arg), this.dataSend);
            this.service.VerifyAll();
        }

        [TestMethod]
        public void TestSendUploadWaferMap()
        {
            const string WaferMapFile = @"C:\temp\file.txt";
            Assert.IsFalse(this.service.Object.SendUploadWaferMap(null));
            Assert.IsTrue(this.service.Object.SendUploadWaferMap(WaferMapFile));
            Assert.AreEqual(string.Concat(SecsGemCommand.CMD_H2S_UPLOAD_WAFERMAP, ",", WaferMapFile), this.dataSend);
            this.service.VerifyAll();
        }

        /// <summary>
        /// The test send go clear all alarms.
        /// </summary>
        [TestMethod]
        public void TestSendClearAllAlarms()
        {
            Assert.IsTrue(this.service.Object.SendClearAllAlarms());
            Assert.AreEqual(SecsGemCommand.CMD_H2S_CLEAR_ALL_ALARM, this.dataSend);
            this.service.VerifyAll();
        }

        /// <summary>
        /// The test send go clear all alarms.
        /// </summary>
        [TestMethod]
        public void TestSendUpdateRecipeList()
        {
            Assert.IsTrue(this.service.Object.SendUpdateRecipeList());
            Assert.AreEqual(SecsGemCommand.CMD_H2S_UPDATE_RECIPE_LIST, this.dataSend);
            this.service.VerifyAll();
        }

        [TestMethod]
        public void TestSendAcknowledgeRemoteCommand()
        {
            Assert.IsFalse(this.service.Object.SendAcknowledgeRemoteCommand(null, 1));
            Assert.IsTrue(this.service.Object.SendAcknowledgeRemoteCommand("COMMAND", 1));
            Assert.AreEqual(string.Concat(SecsGemCommand.CMD_H2S_ACKNOWLEDGE_REMOTE_CMD, ",COMMAND,1"), this.dataSend);

            Assert.IsTrue(this.service.Object.SendAcknowledgeRemoteCommand("COMMAND", -1));
            Assert.AreEqual(string.Concat(SecsGemCommand.CMD_H2S_ACKNOWLEDGE_REMOTE_CMD, ",COMMAND,-1"), this.dataSend);
            this.service.VerifyAll();
        }

        [TestMethod]
        public void TestSendVariableInt()
        {
            const int Value = 123;
            Assert.IsFalse(this.service.Object.SendVariableValue(0, SecsGemConstData.S2_I2, Value));
            Assert.IsTrue(this.service.Object.SendVariableValue(123, SecsGemConstData.S2_I2, Value));
            Assert.AreEqual(string.Concat(SecsGemCommand.CMD_H2S_SET_VARIABLE_VALUE, ",123,", SecsGemConstData.S2_I2, ",", Value), this.dataSend);
            this.service.VerifyAll();
        }

        [TestMethod]
        public void TestSendVariableLong()
        {
            const long Value = 123000129;
            const int Id = 123;

            Assert.IsFalse(this.service.Object.SendVariableValue(0, SecsGemConstData.S2_I8, Value));
            Assert.IsTrue(this.service.Object.SendVariableValue(123, SecsGemConstData.S2_I8, Value));

            var msg = new SecsGemServerMessage(this.dataSend);
            Assert.AreEqual(SecsGemCommand.CMD_H2S_SET_VARIABLE_VALUE, msg.Command);
            Assert.AreEqual(Id, int.Parse(msg.GetArg(0)));
            Assert.AreEqual(SecsGemConstData.S2_I8, int.Parse(msg.GetArg(1)));
            Assert.AreEqual(Value, long.Parse(msg.GetArg(2)));
            this.service.VerifyAll();
        }

        [TestMethod]
        public void TestSendVariableFloat()
        {
            const float Value = (float)1.23;
            const int Id = 123;

            Assert.IsFalse(this.service.Object.SendVariableValue(0, SecsGemConstData.S2_F4, Value));
            Assert.IsTrue(this.service.Object.SendVariableValue(Id, SecsGemConstData.S2_F4, Value));
            var msg = new SecsGemServerMessage(this.dataSend);
            Assert.AreEqual(SecsGemCommand.CMD_H2S_SET_VARIABLE_VALUE, msg.Command);
            Assert.AreEqual(Id, int.Parse(msg.GetArg(0)));
            Assert.AreEqual(SecsGemConstData.S2_F4, int.Parse(msg.GetArg(1)));
            Assert.AreEqual(Value, float.Parse(msg.GetArg(2)));
            this.service.VerifyAll();
        }

        [TestMethod]
        public void TestSendVariableString()
        {
            const string Value = "text";
            const int Id = 123;

            Assert.IsFalse(this.service.Object.SendVariableValue(0, SecsGemConstData.S2_A, Value));
            Assert.IsTrue(this.service.Object.SendVariableValue(Id, SecsGemConstData.S2_A, Value));
            var msg = new SecsGemServerMessage(this.dataSend);
            Assert.AreEqual(SecsGemCommand.CMD_H2S_SET_VARIABLE_VALUE, msg.Command);
            Assert.AreEqual(Id, int.Parse(msg.GetArg(0)));
            Assert.AreEqual(SecsGemConstData.S2_A, int.Parse(msg.GetArg(1)));
            Assert.AreEqual(Value, msg.GetArg(2));
            this.service.VerifyAll();
        }

        #endregion Public Methods and Operators
    }
}