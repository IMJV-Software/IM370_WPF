// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemConstData.cs" company="">
//
// </copyright>
// <summary>
//   The secs gem const data.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

#define CODE_ANALYSIS

namespace MitLib.InfrastructureModules.Data
{
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    ///     The secs gem const data.
    /// </summary>
    public class SecsGemConstData
    {
        #region Constants

        /// <summary>
        ///     The failed.
        /// </summary>
        public const string FAILED = "FAILED";

        /// <summary>
        ///     The tisecsge m_ exe.
        /// </summary>
        public const string TISECSGEM_EXE = "C:\\Gem\\GWGemCPP\\TISecsGem\\Bin\\TISecsGem.exe";

        #endregion Constants

        #region Static Fields

        /// <summary>
        /// ASCII
        /// </summary>
        [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1310:FieldNamesMustNotContainUnderscore", Justification = "Secs Gem constant")]
        public static readonly int S2_A = S2Type(4, 0);

        /// <summary>
        /// Binary
        /// </summary>
        [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1310:FieldNamesMustNotContainUnderscore", Justification = "Secs Gem constant")]
        public static readonly int S2_B = S2Type(2, 0);

        /// <summary>
        /// Boolean
        /// </summary>
        [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1310:FieldNamesMustNotContainUnderscore", Justification = "Secs Gem constant")]
        public static readonly int S2_BOOLEAN = S2Type(3, 0);

        /// <summary>
        /// Char type
        /// </summary>
        [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1310:FieldNamesMustNotContainUnderscore", Justification = "Secs Gem constant")]
        public static readonly int S2_CHAR = S2Type(12, 0);

        /// <summary>
        /// Double
        /// </summary>
        [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1310:FieldNamesMustNotContainUnderscore", Justification = "Secs Gem constant")]
        public static readonly int S2_DOUBLE = S2Type(13, 3);

        /// <summary>
        /// Floating point 32-bits
        /// </summary>
        [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1310:FieldNamesMustNotContainUnderscore", Justification = "Secs Gem constant")]
        public static readonly int S2_F4 = S2Type(8, 2);

        /// <summary>
        /// Floating point 64-bits
        /// </summary>
        [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1310:FieldNamesMustNotContainUnderscore", Justification = "Secs Gem constant")]
        public static readonly int S2_F8 = S2Type(8, 3);

        /// <summary>
        /// Signed Integer 1-byte
        /// </summary>
        [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1310:FieldNamesMustNotContainUnderscore", Justification = "Secs Gem constant")]
        public static readonly int S2_I1 = S2Type(7, 0);

        /// <summary>
        /// Signed Integer 2-byte
        /// </summary>
        [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1310:FieldNamesMustNotContainUnderscore", Justification = "Secs Gem constant")]
        public static readonly int S2_I2 = S2Type(7, 1);

        /// <summary>
        /// Signed Integer 4-byte
        /// </summary>
        [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1310:FieldNamesMustNotContainUnderscore", Justification = "Secs Gem constant")]
        public static readonly int S2_I4 = S2Type(7, 2);

        /// <summary>
        /// Signed Integer 8-byte
        /// </summary>
        [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1310:FieldNamesMustNotContainUnderscore", Justification = "Secs Gem constant")]
        public static readonly int S2_I8 = S2Type(7, 3);

        /// <summary>
        /// Long
        /// </summary>
        [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1310:FieldNamesMustNotContainUnderscore", Justification = "Secs Gem constant")]
        public static readonly int S2_LONG = S2Type(12, 2);

        /// <summary>
        /// String
        /// </summary>
        [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1310:FieldNamesMustNotContainUnderscore", Justification = "Secs Gem constant")]
        public static readonly int S2_STRING = S2Type(9, 0);

        /// <summary>
        /// Unsigned Integer 1-Byte
        /// </summary>
        [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1310:FieldNamesMustNotContainUnderscore", Justification = "Secs Gem constant")]
        public static readonly int S2_U1 = S2Type(6, 0);

        /// <summary>
        /// Unsigned Integer 2-Byte
        /// </summary>
        [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1310:FieldNamesMustNotContainUnderscore", Justification = "Secs Gem constant")]
        public static readonly int S2_U2 = S2Type(6, 1);

        /// <summary>
        /// Unsigned Integer 4-Byte
        /// </summary>
        [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1310:FieldNamesMustNotContainUnderscore", Justification = "Secs Gem constant")]
        public static readonly int S2_U4 = S2Type(6, 2);

        /// <summary>
        /// Unsigned Integer 8-Byte
        /// </summary>
        [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1310:FieldNamesMustNotContainUnderscore", Justification = "Secs Gem constant")]
        public static readonly int S2_U8 = S2Type(6, 3);

        #endregion Static Fields

        #region Methods

        /// <summary>
        /// The s 2_ typ.
        /// </summary>
        /// <param name="x">
        /// The x.
        /// </param>
        /// <param name="y">
        /// The y.
        /// </param>
        /// <returns>
        /// The <see cref="int"/>.
        /// </returns>
        private static int S2Type(int x, int y)
        {
            return (x << 2) | y;
        }

        #endregion Methods
    }
}