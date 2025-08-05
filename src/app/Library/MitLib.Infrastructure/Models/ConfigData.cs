// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RunTimeData.cs" company="MIT">
//
// </copyright>
// <summary>
//   The ConfigData
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Models
{
    using MitLib.Infrastructure.IniFile;
    using MitLib.Utility.IniFiles;
    using MitLib.Infrastructure.PnPStnConfig;
    /// <summary>
    /// RunTimeData
    /// </summary>
    public class ConfigData
    {
        private static PnPStnConfiguration pnpStnConfig = new PnPStnConfiguration();

        private static IniFile configIni = new IniFile(IniConstData.CONFIG_INI);

        private static bool _isClusterEnable = false;

        public static bool IsClusterEnable
        {
            get { return _isClusterEnable; }
        }

        private static bool _isMapViewerEnable = false;

        public static bool IsMapViewerEnable
        {
            get { return _isMapViewerEnable; }
        }

        private static bool _isWaferTypeEnable = false;

        public static bool IsWaferTypeEnable
        {
            get { return _isWaferTypeEnable; }
        }

        private static bool _isWaferMapOrientatioEnable = false;

        public static bool IsWaferMapOrientatioEnable
        {
            get { return _isWaferMapOrientatioEnable; }
        }

        #region Constructors and Destructor

        public ConfigData()
        {
        }

        #endregion Constructors and Destructor
        public static void ReadConfigData()
        {
            
            _isClusterEnable = configIni.GetBool(IniConstData.CLUSTER_WAFER_SECTION_NAME, "Enable", "No");
            _isMapViewerEnable = configIni.GetBool("Map Viewer", "Enable", "No", true);
            _isWaferTypeEnable = configIni.GetBool(IniConstData.WAFER_TYPE_SECTION_NAME, "Enable", "No", true);
            _isWaferMapOrientatioEnable = configIni.GetBool(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "Option Use Package Map Orientation", "No", true);
        }
    }
}