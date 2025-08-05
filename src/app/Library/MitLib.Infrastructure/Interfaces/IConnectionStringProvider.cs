// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IConnectionStringProvider.cs" company="">
//
// </copyright>
// <summary>
//   The ConnectionStringProvider interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Interfaces
{
    /// <summary>
    /// The ConnectionStringProvider interface.
    /// </summary>
    public interface IConnectionStringProvider
    {
        #region Public Methods and Operators

        /// <summary>
        /// The get jam info connection string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        string GetJamInfoConnectionString();

        /// <summary>
        /// The get mc connection string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        string GetMcConnectionString();

        /// <summary>
        /// The get pkg connection string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        string GetPkgConnectionString();

        /// <summary>
        /// The get lot connection string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        string GetLotConnectionString();

        /// <summary>
        /// The get lot vis stats connection string.
        /// </summary>
        /// <returns></returns>
        string GeLotVisStatsConnectionString();

        /// <summary>
        /// Get MitManual connection string.
        /// </summary>
        /// <returns></returns>
        string GetManualConnectionString();

        /// <summary>
        /// Get McCustom Connection String
        /// </summary>
        /// <returns></returns>
        string GetMcCustomConnectionString();

        /// <summary>
        /// GetLanguageConnectionString
        /// </summary>
        /// <returns></returns>
        string GetLanguageConnectionString();

        #endregion Public Methods and Operators
    }
}