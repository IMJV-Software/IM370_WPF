// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AlarmType.cs" company="">
//
// </copyright>
// <summary>
//   The alarm type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    using MitLib.Infrastructure.Behavior;

    /// <summary>
    /// The alarm type.
    /// </summary>
    public enum AlarmType
    {
        /// <summary>
        /// The jam.
        /// </summary>
        [EnumMap("Jam")]
        Jam,

        /// <summary>
        /// The warning.
        /// </summary>
        [EnumMap("Warning")]
        Warning,

        /// <summary>
        /// The warning with assist.
        /// </summary>
        [EnumMap("Warning With Assist")]
        WarningWithAssist
    }
}