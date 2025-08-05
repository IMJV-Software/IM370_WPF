// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LogManager.cs" company="">
//
// </copyright>
// <summary>
//   The log manager.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Logging
{
    using log4net.Config;
    using System;
    using System.IO;

    /// <summary>
    /// The log manager.
    /// </summary>
    public class LogManager
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes static members of the <see cref="LogManager"/> class.
        /// </summary>
        static LogManager()
        {
            XmlConfigurator.Configure(new FileInfo("log4net.config"));
        }

        #endregion Constructors and Destructors

        #region Public Methods and Operators

        /// <summary>
        /// The get logger.
        /// </summary>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="ILogger"/>.
        /// </returns>
        public static ILogger GetLogger<T>()
        {
            return GetLogger(typeof(T));
        }

        /// <summary>
        /// The get logger.
        /// </summary>
        /// <param name="type">
        /// The type.
        /// </param>
        /// <returns>
        /// The <see cref="ILogger"/>.
        /// </returns>
        public static ILogger GetLogger(Type type)
        {
            var logger = log4net.LogManager.GetLogger(type);
            return new LoggerAdapter(logger);
        }

        #endregion Public Methods and Operators
    }
}