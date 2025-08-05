// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IBackupSystemSevice.cs" company="">
//
// </copyright>
// <summary>
//   The Backup System Sevice interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Interfaces
{
    /// <summary>
    /// The Backup System Sevice interface.
    /// </summary>
    public interface IBackupSystemService
    {
        #region Public Methods and Operators

        /// <summary>
        /// Backup System File
        /// </summary>
        /// <param name="startup"></param>
        bool BackupSystemFile(bool startup);

        /// <summary>
        /// Manual Backup System file
        /// </summary>
        void ManualBackupSystemfile();

        /// <summary>
        /// Set Direct Backup
        /// </summary>
        /// <param name="bDirectbackup"></param>
        void SetDirectBackup(bool bDirectbackup);

        #endregion Public Methods and Operators
    }
}