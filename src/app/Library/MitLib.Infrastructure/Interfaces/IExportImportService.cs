// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IExportImportService.cs" company="">
//
// </copyright>
// <summary>
//   The IExportImportService interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System.Collections.Generic;

namespace MitLib.Infrastructure.Interfaces
{
    /// <summary>
    /// The IExportImportService interface.
    /// </summary>
    public interface IExportImportService
    {
        #region Public Methods and Operators

        /// <summary>
        /// Export Package data
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="optionlist"></param>
        /// <param name="packagelist"></param>
        /// <returns></returns>
        bool ExportData(string filename, List<string> optionlist, List<string> packagelist);

        /// <summary>
        /// Inport Package data
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="optionlist"></param>
        /// <returns></returns>
        bool ImportData(string filename, List<string> optionlist, bool recipeonly);

        /// <summary>
        /// Get Option List
        /// </summary>
        /// <param name="iType"></param>
        /// <returns></returns>
        List<string> GetOptionList(int iType);

        /// <summary>
        /// Get package name
        /// </summary>
        /// <param name="recipename"></param>
        /// <returns></returns>
        List<string> GetPackageList(string recipename);
        /// <summary>
        /// ImportFormattedData
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="bLoadDeviceInfoOnly"></param>
        /// <returns></returns>
        bool ImportFormattedData(string filename, bool bLoadDeviceInfoOnly = true);
        /// <summary>
        /// ExportFormattedData
        /// </summary>
        /// <param name="recipename"></param>
        /// <param name="Filepath"></param>
        /// <returns></returns>
        bool ExportFormattedData(string recipename, string filepath,bool bVisionOption = false);
        /// <summary>
        /// GetGPFormattedFile
        /// </summary>
        /// <param name="recipename"></param>
        /// <param name="gpFileName"></param>
        /// <returns></returns>
        bool GetGPFormattedFile(string recipename);

        #endregion Public Methods and Operators
    }
}