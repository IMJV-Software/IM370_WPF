// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IOStatus.cs" company="MIT">
//
// </copyright>
// <summary>
//   The IO status.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    using MitLib.Infrastructure.Behavior;

    /// <summary>
    /// The IO Status.
    /// </summary>
    public enum IOStatus
    {
        /// <summary>
        /// The Off.
        /// </summary>
        [EnumMap("Off")]
        Off,

        /// <summary>
        /// The On.
        /// </summary>
        [EnumMap("On")]
        On,

        /// <summary>
        /// The Alarm On.
        /// </summary>
        [EnumMap("AlarmOn")]
        AlarmOn,
    }
}