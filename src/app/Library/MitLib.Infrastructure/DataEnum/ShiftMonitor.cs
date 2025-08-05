// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ShiftMonitor.cs" company="MIT">
//
// </copyright>
// <summary>
//   The shift monitor.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
using System.ComponentModel;
namespace MitLib.Infrastructure.Data
{
    /// <summary>
    /// The shift monitor.
    /// </summary>
    public enum ShiftMonitor
    {
        /// <summary>
        /// The init error none.
        /// </summary>
        [Description("No Error")]
        INIT_ERROR_NONE,

        /// <summary>
        /// The init error shift total.
        /// </summary>
        [Description("Total Number")]
        INIT_ERROR_SHIFT_TOTAL,

        /// <summary>
        /// The init error shift name.
        /// </summary>
        [Description("Name")]
        INIT_ERROR_SHIFT_NAME,

        /// <summary>
        /// The init error shift time start.
        /// </summary>
        [Description("Start Time")]
        INIT_ERROR_SHIFT_TIME_START = 0x04,

        /// <summary>
        /// The init error shift time end.
        /// </summary>
        [Description("End Time")]
        INIT_ERROR_SHIFT_TIME_END = 0x08,

        /// <summary>
        /// The init error shift time 24hrs.
        /// </summary>
        [Description("More Than 24 Hours")]
        INIT_ERROR_SHIFT_TIME_24HRS = 0x10,

        /// <summary>
        /// The max init error.
        /// </summary>
        [Description("Max Init Error")]
        MAX_INIT_ERROR,
    }
}