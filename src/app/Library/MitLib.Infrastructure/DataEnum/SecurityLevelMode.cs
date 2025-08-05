// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecurityLevelMode.cs" company="">
//
// </copyright>
// <summary>
//   The security level mode enum.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    using MitLib.Infrastructure.Behavior;

    /// <summary>
    /// The signal mode enum.
    /// </summary>
    public enum SecurityLevelMode
    {
        /// <summary>
        /// The Operator.
        /// </summary>
        [DisplayString(ResourceKey = "Operator")]
        Operator = 0,

        /// <summary>
        /// The Technician.
        /// </summary>
        [DisplayString(ResourceKey = "Technician")]
        Technician = 1,

        /// <summary>
        /// The Engineer.
        /// </summary>
        [DisplayString(ResourceKey = "Engineer")]
        Engineer = 2,

        /// <summary>
        /// The Super User.
        /// </summary>
        [DisplayString(ResourceKey = "Super User")]
        SuperUser = 3
    }
}