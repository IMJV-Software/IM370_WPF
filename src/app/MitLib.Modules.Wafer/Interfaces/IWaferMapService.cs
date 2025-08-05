// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IWaferMapService.cs" company="">
//
// </copyright>
// <summary>
//   The IWaferMapService interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Wafer.Interfaces
{
    using MitLib.Modules.Wafer.Data;
    using System.Collections.Generic;

    #region Interface

    /// <summary>
    /// Defines the <see cref="IWaferMapService" />
    /// From map files to data
    /// </summary>
    public interface IWaferMapService
    {
        /// <summary>
        /// Get MIt Wafer Map Data
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        WaferMapInfo GetMITWaferMapInfo(WaferMapInfo waferMapInfo, string filename);

        /// <summary>
        /// Checking map file is exist
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        bool IsFileExist(string filename);

        /// <summary>
        /// The CheckMapSizeVailidty
        /// </summary>
        /// <param name="pkgRow">The <see cref="long"/></param>
        /// <param name="pkgCol">The <see cref="long"/></param>
        /// <param name="filePath">The <see cref="string"/></param>
        /// <returns>The <see cref="bool"/></returns>
        bool CheckMapSizeVailidty(long pkgRow, long pkgCol, string filePath);

        /// <summary>
        ///
        /// </summary>
        /// <param name="pickBins"></param>
        /// <param name="bincodeMatrix"></param>
        /// <returns></returns>
        bool CheckPickBincodeValidity(List<short> pickBins, List<List<short>> bincodeMatrix);

        /// <summary>
        ///
        /// </summary>
        /// <param name="bincodeMatrix"></param>
        /// <returns></returns>
        bool CheckMapNotEmpty(List<List<short>> bincodeMatrix);
    }

    #endregion Interface
}