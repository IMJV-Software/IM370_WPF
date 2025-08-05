// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RunModeEnum.cs" company="">
//   Types with global usage for machine running.
// </copyright>
// <summary>
//   The run mode enum.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.Data
{
    using MitLib.Infrastructure.Behavior;

    /// <summary>
    /// The sg process state enum.
    /// </summary>
    public enum RunModeEnum
    {
        /// <summary>
        /// The idle.
        /// </summary>
        [EnumMap("Idle")]
        MCIDLE,

        /// <summary>
        /// The initializing.
        /// </summary>
        [EnumMap("Initializing")]
        MCINITIALIZING,

        /// <summary>
        /// The initialized.
        /// </summary>
        [EnumMap("Initialized")]
        MCINITIALIZED,

        /// <summary>
        /// The running.
        /// </summary>
        [EnumMap("Running")]
        MCRUNNING,

        /// <summary>
        /// The initstop.
        /// </summary>
        [EnumMap("Init. Stopped")]
        MCSTOPINI,

        /// <summary>
        /// The initstop.
        /// </summary>
        [EnumMap("Stopped")]
        MCSTOPRUN,

        /// <summary>
        /// The init error.
        /// </summary>
        [EnumMap("Init. Err")]
        MCINITERROR,

        /// <summary>
        /// The Run Jam.
        /// </summary>
        [EnumMap("Jam")]
        MCRUNJAM,

        /// <summary>
        /// The stop.
        /// </summary>
        [EnumMap("Warning")]
        MCWARNING,

        /// <summary>
        /// The jam.
        /// </summary>
        [EnumMap("Maintenance")]
        MCMAINTENANCE,

        /// <summary>
        /// The number of machine state.
        /// </summary>
        [EnumMap(" Num Machine State")]
        MCNUMSTATE,

        /// <summary>
        /// The number of machine state.
        /// </summary>
        [EnumMap("Stopping")]
        MCSTOPPING,

        /// <summary>
        /// The estop.
        /// </summary>
        [EnumMap("E Stop")]
        ESTOP,
    }

    /// <summary>
    /// Maintenance mode enum
    /// </summary>
    public enum MaintenanceModeEnum
    {
        NOT_MAINTENANCE_MODE = -1,
        DISPLAY_MESSAGE = 0,
        CLEAR_MESSAGE = 1
    }

    /// <summary>
    /// Type for machine loading wafer map operation
    /// </summary>
    public class LoadFileInfo
    {
        public string FileName;
        public bool LoadResult;

        public LoadFileInfo(string file, bool result)
        {
            FileName = file;
            LoadResult = result;
        }
    }
}