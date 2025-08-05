// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RunModeStatus.cs" company="MIT">
//
// </copyright>
// <summary>

// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.SharedMem.Data
{
    /// <summary>
    ///     Lot SPC status is read from from Share momery file.
    /// </summary>
    public class RunModeStatus
    {
        #region Public Properties

        public int[] IntData = new int[(int)nsRunMode.eRunModeLng.MAX_RUNMODE_LNG_ITEM];

        public int GetIntData(int data)
        {
            return IntData[data];
        }

        #endregion Public Properties
    }
}