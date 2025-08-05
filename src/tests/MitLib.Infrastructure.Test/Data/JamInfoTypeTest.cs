// --------------------------------------------------------------------------------------------------------------------
// <copyright file="JamInfoTypeTest.cs" company="">
//
// </copyright>
// <summary>
//   The jam info type test.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.Test.Data
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using MitLib.Infrastructure.Behavior;
    using MitLib.Infrastructure.Data;

    /// <summary>
    ///     The jam info type test.
    /// </summary>
    [TestClass]
    public class JamInfoTypeTest
    {
        #region Constants

        /// <summary>
        ///     The jam.
        /// </summary>
        private const string Jam = "Jam";

        /// <summary>
        ///     The warning.
        /// </summary>
        private const string Warning = "Warning";

        /// <summary>
        ///     The warning with assist.
        /// </summary>
        private const string WarningWithAssist = "Warning With Assist";

        #endregion Constants

        #region Public Methods and Operators

        /// <summary>
        ///     The enum to string test.
        /// </summary>
        [TestMethod]
        public void EnumToStringTest()
        {
            var mapper = new EnumMapper<AlarmType>();

            string jam = mapper.StringValue(AlarmType.Jam);
            string warning = mapper.StringValue(AlarmType.Warning);
            string warningWithAssist = mapper.StringValue(AlarmType.WarningWithAssist);
            Assert.AreEqual(Warning, warning);
            Assert.AreEqual(WarningWithAssist, warningWithAssist);
            Assert.AreEqual(Jam, jam);
            Assert.IsFalse(mapper.HasEnumValue("Dummy"));
        }

        /// <summary>
        ///     The string to enum test.
        /// </summary>
        [TestMethod]
        public void StringToEnumTest()
        {
            var mapper = new EnumMapper<AlarmType>();

            AlarmType jam = mapper.EnumValue(Jam);
            AlarmType warning = mapper.EnumValue(Warning);
            AlarmType warningWithAssist = mapper.EnumValue(WarningWithAssist);
            Assert.AreEqual(AlarmType.Warning, warning);
            Assert.AreEqual(AlarmType.WarningWithAssist, warningWithAssist);
            Assert.AreEqual(AlarmType.Jam, jam);
            Assert.IsTrue(mapper.HasStringValue(jam));
        }

        #endregion Public Methods and Operators
    }
}