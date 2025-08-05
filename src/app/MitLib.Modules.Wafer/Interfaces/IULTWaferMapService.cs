// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IULTWaferMapService.cs" company="">
//
// </copyright>
// <summary>
//   The IULTWaferMapService interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Wafer.Interfaces
{
    using MitLib.Modules.Wafer.Data;
    using System.Collections.Generic;

    #region Interface

    /// <summary>
    /// Defines the <see cref="IULTWaferMapService" />
    /// </summary>
    public interface IULTWaferMapService
    {
        /// <summary>
        /// Get ULT MIt Wafer Map Data
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        WaferMapInfo GetULTMITWaferMapData(string filename);

        /// <summary>
        /// Checking map file is exist
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        bool IsFileExist(string filename);

        /// <summary>
        /// GetULTTotalIntapeCount
        /// </summary>
        /// <returns></returns>
        int GetULTTotalIntapeCount();

        /// <summary>
        /// GetULTRejectCount
        /// </summary>
        /// <returns></returns>
        int[] GetULTRejectCount();

        List<string> GetAllVisionModuleName();

        int GetRejectCountIndexBasedOnVisionModule(string visionName);

        string GetULTColorStringBasedOnVisionModule(string visionName);

        List<string> GetULTColorStringList();

        int GetAppNumBasedOnVisionModule(string visionName);
    }

    #endregion Interface
}