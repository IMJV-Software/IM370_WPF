// -----------------------------------------------------------------------
// <copyright file="LoggingActivityExtensions.cs" company="Microsoft">
// </copyright>
// -----------------------------------------------------------------------
namespace MitLib.Infrastructure.Logging
{
    using System;
    using System.Globalization;

    /// <summary>
    ///     The log activity extensions.
    /// </summary>
    public static class LogActivityExtensions
    {
        #region Public Methods and Operators

        /// <summary>
        ///     The activity.
        /// </summary>
        /// <param name="log">
        ///     The log.
        /// </param>
        /// <param name="format">
        ///     The format.
        /// </param>
        /// <param name="args">
        ///     The args.
        /// </param>
        /// <returns>
        ///     The <see cref="IDisposable" />.
        /// </returns>
        public static IDisposable Activity(this ILogger log, string format, params object[] args)
        {
            return new LoggingActivity(log, String.Format(CultureInfo.CurrentUICulture, format, args));
        }

        #endregion Public Methods and Operators
    }
}