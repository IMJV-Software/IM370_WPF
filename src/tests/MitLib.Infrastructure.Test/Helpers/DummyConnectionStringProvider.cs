// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DummyConnectionStringProvider.cs" company="">
//
// </copyright>
// <summary>
//   The dummy connection string provider.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.Test.Helpers
{
    using MitLib.Infrastructure.Interfaces;

    /// <summary>
    ///     The dummy connection string provider.
    /// </summary>
    public class DummyConnectionStringProvider : IConnectionStringProvider
    {
        #region Fields

        /// <summary>
        ///     The connection string.
        /// </summary>
        private readonly string connectionString;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DummyConnectionStringProvider"/> class.
        /// </summary>
        /// <param name="connectionString">
        /// The connection string.
        /// </param>
        public DummyConnectionStringProvider(string connectionString)
        {
            this.connectionString = connectionString;
        }

        #endregion Constructors and Destructors

        #region Public Methods and Operators

        /// <summary>
        ///     The get jam info connection string.
        /// </summary>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public string GetJamInfoConnectionString()
        {
            return this.connectionString;
        }

        /// <summary>
        ///     The get mc connection string.
        /// </summary>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public string GetMcConnectionString()
        {
            return this.connectionString;
        }

        /// <summary>
        ///     The get mc pkg connection string.
        /// </summary>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public string GetPkgConnectionString()
        {
            return this.connectionString;
        }

        /// <summary>
        ///     The get Lot connection string.
        /// </summary>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public string GetLotConnectionString()
        {
            return this.connectionString;
        }

        /// <summary>
        /// The get lot vis stats connection string.
        /// </summary>
        /// <returns></returns>
        public string GeLotVisStatsConnectionString()
        {
            return this.connectionString;
        }

        public string GetManualConnectionString()
        {
            return this.connectionString;
        }

        /// <summary>
        /// Get McCustom Connection String
        /// </summary>
        /// <returns></returns>
        public string GetMcCustomConnectionString()
        {
            return this.connectionString;
        }

        /// <summary>
        /// GetLanguageConnectionString
        /// </summary>
        /// <returns></returns>
        public string GetLanguageConnectionString()
        {
            return this.connectionString;
        }

        #endregion Public Methods and Operators
    }
}