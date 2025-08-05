// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SignalModeEnum.cs" company="">
//
// </copyright>
// <summary>
//   The signal mode enum.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    using MitLib.Infrastructure.Behavior;

    /// <summary>
    /// The signal mode enum.
    /// </summary>
    public enum SignalMode
    {
        /// <summary>
        /// The off.
        /// </summary>
        [DisplayString(ResourceKey = "Enum_Off")]
        Off = 0,

        /// <summary>
        /// The on.
        /// </summary>
        [DisplayString(ResourceKey = "Enum_On")]
        On = 1,

        /// <summary>
        /// The on off.
        /// </summary>
        [DisplayString(ResourceKey = "Enum_OnOff")]
        OnOff = 2
    }
}