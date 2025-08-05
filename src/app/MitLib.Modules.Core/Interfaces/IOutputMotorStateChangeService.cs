// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IExportImportService.cs" company="">
//
// </copyright>
// <summary>
//   The IExportImportService interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Core.Interfaces
{
    /// <summary>
    /// The IExportImportService interface.
    /// </summary>
    public interface IOutputMotorStateChangeService
    {
        #region Public Methods and Operators

        bool CheckOpMtrStateChange();
        void ResetMcStopList();

        #endregion Public Methods and Operators
    }
}