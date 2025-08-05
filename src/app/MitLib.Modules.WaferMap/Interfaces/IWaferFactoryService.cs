// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IWaferFactoryService.cs" company="">
//
// </copyright>
// <summary>
//   The IWaferFactoryService interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.WaferMap.Interfaces
{
    using Data;
    using MitLib.Modules.WaferMap.Conversion;

    public interface IWaferFactoryService
    {
        #region Public Methods and Operators

        WaferMapBase WaferMapObj { get; set; }

        /// <summary>
        /// Checking map file is exist
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        bool IsFileExist(string filename);

        /// <summary>
        /// ConvertMITMapData
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        bool ConvertToMitMapData(string filename);

        /// <summary>
        /// ConvertCustomerMapData
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="mitmapfilename"></param>
        /// <returns></returns>
        bool ConvertToCustomerMapData(string filename, string mitmapfilename);

        /// <summary>
        /// ConvertToUltCustomerMapData
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="mitultfbfilename"></param>
        /// <param name="bInput"></param>
        /// <returns></returns>
        string ConvertToUltCustomerMapData(string filename, string mitultfbfilename, bool bInput = true);

        /// <summary>
        /// convert group of data into individual map file
        /// </summary>
        /// <param name="lotNum"></param>
        /// <param name="checkRow"></param>
        /// <returns></returns>
        bool ConvertMasterMapFile(string lotNum, bool checkRowCol = false);

        /// <summary>
        /// ConvertFbmToLegacy
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        bool ConvertFbmToLegacy(string filename, short bintype = 2);

        /// <summary>
        /// ConvertLegacyToFbm
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        bool ConvertLegacyToFbm(string filename);

        /// <summary>
        /// Check Correct cMap File extension
        /// </summary>
        /// <param name="filename"></param>
        /// <returns>
        /// empty : valid
        /// 
        /// </returns>
        string ValidateMapFileCorrect(string filename);

        /// <summary>
        /// Check Correct Master Map File extension
        /// </summary>
        /// <param name="filename"></param>
        /// <returns>
        /// empty : valid
        /// 
        /// </returns>
        string ValidateMasterMapFile(string filename);

        /// <summary>
        /// Is Map File
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        bool IsMapFile(string filename);

        /// <summary>
        /// IsUltMapFile
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        bool IsUltMapFile(string filename);

        /// <summary>
        /// IsFbmFile
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        bool IsFbmFile(string filename);

        /// <summary>
        /// IsFbuMapFile
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        bool IsFbuMapFile(string filename);

        string GetCustomerMapExtension();

        string GetLegacyMapExtension();

        /// <summary>
        /// for master map file extension
        /// </summary>
        /// <returns></returns>
        string GetMasterMapExtension();

        #endregion Public Methods and Operators
    }
}