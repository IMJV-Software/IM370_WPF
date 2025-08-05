// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataReportService.cs" company="">
//
// </copyright>
// <summary>
//   The IDataReportService interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using MitLib.Infrastructure.Data;
using System.Collections.Generic;

namespace MitLib.InfrastructureModules.Interfaces
{
    /// <summary>
    /// The MachineService interface.
    /// </summary>
    public interface IDataReportService
    {
        #region Public Methods and Operators

        /// <summary>
        /// Get report file name
        /// </summary>
        /// <param name="packagename"></param>
        /// <param name="ReportName"></param>
        /// <returns></returns>
        string GetFileName(string packagename, string ReportName);

        /// <summary>
        /// // print moror position to file
        /// </summary>
        /// <param name="filename">full file name without extension</param>
        /// <param name="extension">eg:txt,csv,xml</param>
        /// <returns></returns>
        string PrintMotorPositionToFile(string filename, IList<MotorPositionDto> mplist, string rptFmt);

        ///// <summary>
        ///// // print Device Data to file
        ///// </summary>
        ///// <param name="filename">full file name without extension</param>
        ///// <param name="extension">eg:txt,csv,xml</param>
        ///// <returns></returns>
        //string PrintDeviceInfoToFile(string filename, List<ColumnInfo> collist, string extension);

        /// <summary>
        /// // print Device Data to file
        /// </summary>
        /// <param name="filename">full file name without extension</param>
        /// <param name="extension">eg:txt,csv,xml</param>
        /// <returns></returns>
        string PrintDeviceInfoToFile(string filename, object inputObj, string rptFmt);

        ///// <summary>
        ///// // print RecipeAll Info to file
        ///// </summary>
        ///// <param name="filename">full file name without extension</param>
        ///// <param name="extension">eg:txt,csv,xml</param>
        ///// <returns></returns>
        //string PrintRecipeAllInfoToFile(string filename, List<ColumnInfo> collist, IList<MotorPositionDto> mplist, string extension);

        /// <summary>
        /// // print RecipeAll Info to file
        /// </summary>
        /// <param name="filename">full file name without extension</param>
        /// <param name="extension">eg:txt,csv,xml</param>
        /// <returns></returns>
        string PrintRecipeAllInfoToFile(string filename, object inputObj, IList<MotorPositionDto> mplist, string rptFmt);

        #endregion Public Methods and Operators
    }
}