// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IAlarmService.cs" company="">
//
// </copyright>
// <summary>
//   The AlarmService interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using MitLib.Infrastructure.Data;
using System.Collections.Generic;

namespace MitLib.Infrastructure.Interfaces
{
    /// <summary>
    /// The AlarmService interface.
    /// </summary>
    public interface IAlarmService
    {
        #region Public Methods and Operators

        /// <summary>
        /// The start.
        /// </summary>
        void Start();

        IList<AlarmDto> GetAlarmDataList();

        int Update(AlarmDto item);

        #endregion Public Methods and Operators
    }
}