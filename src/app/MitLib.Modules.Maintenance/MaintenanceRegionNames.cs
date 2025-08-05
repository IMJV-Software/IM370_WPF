// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ModuleRegionNames.cs" company="">
//
// </copyright>
// <summary>
//   The Module region names.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.Maintenance
{
    /// <summary>
    /// The Module region names.
    /// </summary>
    public class MaintenanceRegionNames
    {
        #region Constants

        /// <summary>
        /// The Maintenance display region.
        /// </summary>
        public const string MaintenanceMainRegion = "MaintenanceMainRegion";

        /// <summary>
        /// The Maintenance main mode region.
        /// </summary>
        public const string MaintenanceIOInputRegion = "MaintenanceIOInputRegion";

        /// <summary>
        /// The Maintenance recipe region.
        /// </summary>
        public const string MaintenanceIOOutputRegion = "MaintenanceIOOutputRegion";

        /// <summary>
        /// The Maintenance status region.
        /// </summary>
        public const string MaintenanceMotorRegion = "MaintenanceMotorRegion";

        #region === Export to Datalog ===

        public const string DatalogMainRegion = "DatalogMainRegion";

        #endregion === Export to Datalog ===

        #endregion Constants
    }
}