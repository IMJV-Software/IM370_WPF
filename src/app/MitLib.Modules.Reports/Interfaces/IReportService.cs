// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IReportService.cs" company="">
//
// </copyright>
// <summary>
//   The IReportService interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using MitLib.Infrastructure.Data;
using MitLib.Modules.Reports.Data;
using System.Collections.Generic;

namespace MitLib.Modules.Reports.Interfaces
{
    /// <summary>
    /// The IReportService interface.
    /// </summary>
    public interface IReportService
    {
        #region Public Methods and Operators

        /// <summary>
        /// Get report file name
        /// </summary>
        /// <param name="packagename"></param>
        /// <param name="ReportName"></param>
        /// <returns></returns>
        string GetFileName(string lotnumber, string ReportName);
        /// <summary>
        /// PrintLotReport
        /// </summary>
        /// <param name="lotinfolist"></param>
        string PrintLotReport(List<LotInfoDto> lotinfolist, bool bOverall);
        /// <summary>
        /// print lot message to file
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="mplist"></param>
        /// <param name="extension"></param>
        /// <param name="IsViewStatistics"></param>
        /// <param name="lotstarttime"></param>
        /// <returns></returns>
        string PrintLotMessageInfoToFile(string filename, List<LotMessageInfo> mplist, bool IsViewStatistics, string lotstarttime);

        void AutoCleanupLotData(int keeppreiod);

        #endregion Public Methods and Operators
    }
}