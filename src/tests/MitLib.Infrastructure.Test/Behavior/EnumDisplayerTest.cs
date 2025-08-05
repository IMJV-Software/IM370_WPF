// --------------------------------------------------------------------------------------------------------------------
// <copyright file="EnumDisplayerTest.cs" company="">
//
// </copyright>
// <summary>
//   The enum mapper test enum.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.Test.Behavior
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using MitLib.Infrastructure.Behavior;
    using System;
    using System.Globalization;

    /// <summary>
    ///     The enum mapper test enum.
    /// </summary>
    public enum EnumDisplayerTestEnum
    {
        /// <summary>
        ///     The value 1.
        /// </summary>
        [DisplayString(ResourceKey = "Enum_Value1")]
        Value1,

        /// <summary>
        ///     The value with space.
        /// </summary>
        [DisplayString(ResourceKey = "Enum_Value2")]
        Value2,

        /// <summary>
        ///     The other value.
        /// </summary>
        [DisplayString(ResourceKey = "Enum_Value3")]
        Value3,

        /// <summary>
        /// The value 4.
        /// </summary>
        Value4
    }

    /// <summary>
    /// The enum displayer test.
    /// </summary>
    [TestClass]
    public class EnumDisplayerTest
    {
        #region Public Methods and Operators

        /// <summary>
        /// An exception will be thrown when trying to instantiate
        /// an EnumDisplayer with a type other than enum.
        /// </summary>
        [TestMethod]
        public void TestExceptionForNonEnum()
        {
            Exception ex = null;
            try
            {
                new EnumDisplayer(typeof(string));
            }
            catch (ArgumentException e)
            {
                ex = e;
            }

            Assert.IsInstanceOfType(ex, typeof(ArgumentException));
        }

        /// <summary>
        /// Expect the EnumDisplayer to return the value of the string
        /// when the DisplayString attribute is not found.
        /// </summary>
        [TestMethod]
        public void TestMissingAttribute()
        {
            var displayer = new EnumDisplayer(typeof(EnumDisplayerTestEnum));
            var value4 = displayer.Convert(EnumDisplayerTestEnum.Value4, typeof(string), null, CultureInfo.InvariantCulture);
            Assert.AreEqual(EnumDisplayerTestEnum.Value4.ToString(), value4);
            value4 = displayer.ConvertBack(EnumDisplayerTestEnum.Value4.ToString(), displayer.GetType(), null, CultureInfo.InvariantCulture);
            Assert.AreEqual(EnumDisplayerTestEnum.Value4, value4);
        }

        /// <summary>
        /// The test missing value 3.
        /// </summary>
        [TestMethod]
        public void TestMissingValue3()
        {
            var displayer = new EnumDisplayer(typeof(EnumDisplayerTestEnum));
            var value3 = displayer.Convert(EnumDisplayerTestEnum.Value3, typeof(string), null, CultureInfo.InvariantCulture);
            Assert.AreEqual(EnumDisplayerTestEnum.Value3.ToString(), value3);
            value3 = displayer.ConvertBack(EnumDisplayerTestEnum.Value3.ToString(), displayer.GetType(), null, CultureInfo.InvariantCulture);
            Assert.AreEqual(EnumDisplayerTestEnum.Value3, value3);
        }

        /// <summary>
        /// The test number of entries is correct.
        /// </summary>
        [TestMethod]
        public void TestNumberOfEntriesIsCorrect()
        {
            var displayer = new EnumDisplayer(typeof(EnumDisplayerTestEnum));
            Assert.IsNotNull(displayer.DisplayNames);
            Assert.AreEqual(4, displayer.DisplayNames.Count);
            Assert.AreEqual(typeof(EnumDisplayerTestEnum), displayer.Type);
        }

        /// <summary>
        /// The test value 1.
        /// </summary>
        [TestMethod]
        public void TestValue1()
        {
            var displayer = new EnumDisplayer(typeof(EnumDisplayerTestEnum));
            var value1 = displayer.Convert(EnumDisplayerTestEnum.Value1, typeof(string), null, CultureInfo.InvariantCulture);
            Assert.AreEqual(Properties.Resources.Enum_Value1, value1);
            value1 = displayer.ConvertBack(Properties.Resources.Enum_Value1, displayer.GetType(), null, CultureInfo.InvariantCulture);
            Assert.AreEqual(EnumDisplayerTestEnum.Value1, value1);
        }

        /// <summary>
        /// The test value 2.
        /// </summary>
        [TestMethod]
        public void TestValue2()
        {
            var displayer = new EnumDisplayer(typeof(EnumDisplayerTestEnum));
            var value2 = displayer.Convert(EnumDisplayerTestEnum.Value2, typeof(string), null, CultureInfo.InvariantCulture);
            Assert.AreEqual(Properties.Resources.Enum_Value2, value2);
            value2 = displayer.ConvertBack(Properties.Resources.Enum_Value2, displayer.GetType(), null, CultureInfo.InvariantCulture);
            Assert.AreEqual(EnumDisplayerTestEnum.Value2, value2);
        }

        #endregion Public Methods and Operators
    }
}