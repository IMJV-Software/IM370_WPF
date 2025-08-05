// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IEnumMapper.cs" company="">
//
// </copyright>
// <summary>
//   The EnumMapper interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Behavior
{
    /// <summary>
    /// The EnumMapper interface.
    /// </summary>
    public interface IEnumMapper
    {
        #region Public Methods and Operators

        /// <summary>
        /// The enum value.
        /// </summary>
        /// <param name="value">
        /// The value.
        /// </param>
        /// <returns>
        /// The <see cref="object"/>.
        /// </returns>
        object EnumValue(string value);

        /// <summary>
        /// The has enum value.
        /// </summary>
        /// <param name="stringValue">
        /// The string value.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        bool HasEnumValue(string stringValue);

        /// <summary>
        /// The has string value.
        /// </summary>
        /// <param name="enumValue">
        /// The enum value.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        bool HasStringValue(object enumValue);

        /// <summary>
        /// The string value.
        /// </summary>
        /// <param name="enumValue">
        /// The enum value.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        string StringValue(object enumValue);

        #endregion Public Methods and Operators
    }
}