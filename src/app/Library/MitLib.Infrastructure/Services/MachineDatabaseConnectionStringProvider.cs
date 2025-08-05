// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MachineDatabaseConnectionStringProvider.cs" company="">
//
// </copyright>
// <summary>
//   The machine database connection string provider.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Services
{
    using MitLib.Infrastructure.Interfaces;
    using System.ComponentModel.Composition;
    using System.Configuration;

    /// <summary>
    /// The machine database connection string provider.
    /// </summary>
    [Export(typeof(IConnectionStringProvider))]
    public class MachineDatabaseConnectionStringProvider : IConnectionStringProvider
    {
        #region Public Methods and Operators

        /// <summary>
        /// The get jam info connection string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public string GetJamInfoConnectionString()
        {
            ConnectionStringSettings connection = ConfigurationManager.ConnectionStrings["MitJamInfoConnectionString"];
            return connection.ConnectionString;
        }

        /// <summary>
        /// The get mc connection string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public string GetMcConnectionString()
        {
            ConnectionStringSettings connection = ConfigurationManager.ConnectionStrings["MitMcConnectionString"];
            return connection.ConnectionString;
        }

        /// <summary>
        /// The get mc pkg connection string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public string GetPkgConnectionString()
        {
            ConnectionStringSettings connection = ConfigurationManager.ConnectionStrings["MitPkgConnectionString"];
            return connection.ConnectionString;
        }

        /// <summary>
        /// The get  mc lot connection string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public string GetLotConnectionString()
        {
            ConnectionStringSettings connection = ConfigurationManager.ConnectionStrings["MitLotConnectionString"];
            return connection.ConnectionString;
        }

        /// <summary>
        /// GeLotVisStatsConnectionString
        /// </summary>
        /// <returns></returns>
        public string GeLotVisStatsConnectionString()
        {
            ConnectionStringSettings connection = ConfigurationManager.ConnectionStrings["MitLotVisStatsConnectionString"];
            return connection.ConnectionString;
        }

        /// <summary>
        /// The get  machine manual connection string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public string GetManualConnectionString()
        {
            ConnectionStringSettings connection = ConfigurationManager.ConnectionStrings["MitManualConnectionString"];
            return connection.ConnectionString;
        }

        /// <summary>
        /// The get mc connection string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public string GetMcCustomConnectionString()
        {
            ConnectionStringSettings connection = ConfigurationManager.ConnectionStrings["MitMcCustomConnectionString"];
            return connection.ConnectionString;
        }

        /// <summary>
        /// GetLanguageConnectionString
        /// </summary>
        /// <returns></returns>
        public string GetLanguageConnectionString()
        {
            ConnectionStringSettings connection = ConfigurationManager.ConnectionStrings["MitLanguageConnectionString"];
            return connection.ConnectionString;
        }

        #endregion Public Methods and Operators
    }
}