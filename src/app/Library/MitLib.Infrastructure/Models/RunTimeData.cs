// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RunTimeData.cs" company="MIT">
//
// </copyright>
// <summary>
//   The RunTimeData
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Models
{
    using MitLib.Infrastructure.IniFile;
    using MitLib.Utility.IniFiles;

    /// <summary>
    /// RunTimeData
    /// </summary>
    public class RunTimeData
    {
        #region Private Field

        private static IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);
        private static IniFile ConfigIni = new IniFile(IniConstData.CONFIG_INI);

        #endregion Private Field



        #region Constructors and Destructor

        public RunTimeData()
        {
        }

        #endregion Constructors and Destructor

        /// <summary>
        /// Checking for lot is already opened
        /// </summary>
        /// <returns></returns>
        public static bool IsLotOpened()
        {
            return runtimeIni.GetBool(IniConstData.LOT_INFORMATION_SECTION_NAME, "LotOpened", "FALSE");
        }

        /// <summary>
        /// GetLotNumber
        /// </summary>
        /// <returns></returns>
        public static string GetLotNumber()
        {
            return runtimeIni.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "LotName", "");
        }

        /// <summary>
        /// GetRecipeName
        /// </summary>
        /// <returns></returns>
        public static string GetRecipeName()
        {
            return runtimeIni.GetString(IniConstData.RECIPE_INFO_SECTION_NAME, "Recipe Name", "");
        }

        /// <summary>
        /// GetPackageName
        /// </summary>
        /// <returns></returns>
        public static string GetPackageName()
        {
            return runtimeIni.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "Package", "");
        }

        public static string GetOperatorID()
        {
            return runtimeIni.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "OperatorID", "");
        }

        public static string GetProductNumber()
        {
            return runtimeIni.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "ProductNumber", "");
        }

        public static string GetMounter()
        {
            return runtimeIni.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "Mounter", "");
        }

        public static string GetPostReFlow()
        {
            return runtimeIni.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "PostReFlow", "");
        }

        public static string GetInspectionType()
        {
            return runtimeIni.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "InspectionType", "");
        }

        public static string GetReportGenerator()
        {
            return runtimeIni.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "ReportGenerator", "");
        }

        /// <summary>
        /// GetWaferId
        /// </summary>
        /// <returns></returns>
        public static string GetWaferId()
        {
            return runtimeIni.GetString(IniConstData.BARCODE_SECTION_NAME, IniConstData.BARCODE_ID, "");
        }

        /// <summary>
        /// IsClusterWaferEnable
        /// </summary>
        /// <returns></returns>
        public static bool IsClusterWaferEnable()
        {
            return ConfigIni.GetBool(IniConstData.CLUSTER_WAFER_SECTION_NAME, "Enable", "No",true);
        }

    }
}