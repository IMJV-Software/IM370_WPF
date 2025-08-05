// --------------------------------------------------------------------------------------------------------------------
// <copyright file="EnumMapperTest.cs" company="">
//
// </copyright>
// <summary>
//   The enum mapper test.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.Test.Behavior
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using MitLib.Infrastructure.Behavior;
    using System;

    /// <summary>
    ///     The enum mapper test enum.
    /// </summary>
    public enum EnumMapperTestEnum
    {
        /// <summary>
        ///     The value 1.
        /// </summary>
        [EnumMap("Value1")]
        Value1,

        /// <summary>
        ///     The value with space.
        /// </summary>
        [EnumMap("Value With Space")]
        ValueWithSpace,

        /// <summary>
        ///     The other value.
        /// </summary>
        [EnumMap("Other Value")]
        OtherValue
    }

    /// <summary>
    ///     The contains enumfield.
    /// </summary>
    public class ContainsEnumfield
    {
        #region Fields

        /// <summary>
        ///     The field 1.
        /// </summary>
        public EnumMapperTestEnum Field1;

        #endregion Fields
    }

    /// <summary>
    ///     The enum mapper test.
    /// </summary>
    [TestClass]
    public class EnumMapperTest
    {
        #region Public Methods and Operators

        /// <summary>
        /// The get mapper by example.
        /// </summary>
        /// <param name="item">
        /// The item.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="EnumMapper"/>.
        /// </returns>
        public EnumMapper<T> GetMapperByExample<T>(T item)
        {
            var enumType = typeof(T);
            var enumMapperType = typeof(EnumMapper<>).GetGenericTypeDefinition().MakeGenericType(enumType);
            var mapper = Activator.CreateInstance(enumMapperType);
            return mapper as EnumMapper<T>;
        }

        /// <summary>
        /// The get mapper by type.
        /// </summary>
        /// <param name="type">
        /// The type.
        /// </param>
        /// <returns>
        /// The <see cref="IEnumMapper"/>.
        /// </returns>
        public IEnumMapper GetMapperByType(Type type)
        {
            var enumMapperType = typeof(EnumMapper<>).GetGenericTypeDefinition().MakeGenericType(type);
            var mapper = Activator.CreateInstance(enumMapperType);
            return mapper as IEnumMapper;
        }

        /// <summary>
        ///     The test exist key.
        /// </summary>
        [TestMethod]
        public void TestExistKey()
        {
            var mapper = new EnumMapper<EnumMapperTestEnum>();
            Assert.IsFalse(mapper.HasEnumValue("No Key"));
            Assert.IsTrue(mapper.HasEnumValue("Value With Space"));
        }

        /// <summary>
        ///     The test generic creator.
        /// </summary>
        [TestMethod]
        public void TestGenericCreator()
        {
            const EnumMapperTestEnum Val = EnumMapperTestEnum.ValueWithSpace;
            var mapper = this.GetMapperByExample(Val);
            Assert.AreEqual("Value With Space", mapper.StringValue(EnumMapperTestEnum.ValueWithSpace));
        }

        /// <summary>
        ///     The test generic creator from type.
        /// </summary>
        [TestMethod]
        public void TestGenericCreatorFromType()
        {
            var type = typeof(EnumMapperTestEnum);
            var mapper = this.GetMapperByType(type);
            Assert.AreEqual(EnumMapperTestEnum.ValueWithSpace, mapper.EnumValue("Value With Space"));
        }

        /// <summary>
        ///     The test simple conversion.
        /// </summary>
        [TestMethod]
        public void TestSimpleConversion()
        {
            var mapper = new EnumMapper<EnumMapperTestEnum>();
            Assert.AreEqual("Value1", mapper.StringValue(EnumMapperTestEnum.Value1));
            Assert.AreEqual("Other Value", mapper.StringValue(EnumMapperTestEnum.OtherValue));
            Assert.AreEqual("Value With Space", mapper.StringValue(EnumMapperTestEnum.ValueWithSpace));
        }

        #endregion Public Methods and Operators
    }
}