// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LoggerExtensions.cs" company="">
//
// </copyright>
// <summary>
//   The logger extensions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Logging
{
    using System;

    /// <summary>
    /// The logger extensions.
    /// </summary>
    public static class LoggerExtensions
    {
        #region Public Methods and Operators

        /// <summary>
        /// The debug.
        /// </summary>
        /// <param name="log">
        /// The log.
        /// </param>
        /// <param name="getMessage">
        /// The get message.
        /// </param>
        public static void Debug(this ILogger log, Func<string> getMessage)
        {
            if (!log.IsDebugEnabled)
            {
                return;
            }

            string logMessage = getMessage();
            log.Debug(logMessage);
        }

        /// <summary>
        /// The error.
        /// </summary>
        /// <param name="log">
        /// The log.
        /// </param>
        /// <param name="getMessage">
        /// The get message.
        /// </param>
        public static void Error(this ILogger log, Func<string> getMessage)
        {
            if (!log.IsErrorEnabled)
            {
                return;
            }

            string logMessage = getMessage();
            log.Error(logMessage);
        }

        /// <summary>
        /// The fatal.
        /// </summary>
        /// <param name="log">
        /// The log.
        /// </param>
        /// <param name="getMessage">
        /// The get message.
        /// </param>
        public static void Fatal(this ILogger log, Func<string> getMessage)
        {
            if (!log.IsFatalEnabled)
            {
                return;
            }

            string logMessage = getMessage();
            log.Fatal(logMessage);
        }

        /// <summary>
        /// The info.
        /// </summary>
        /// <param name="log">
        /// The log.
        /// </param>
        /// <param name="getMessage">
        /// The get message.
        /// </param>
        public static void Info(this ILogger log, Func<string> getMessage)
        {
            if (!log.IsInfoEnabled)
            {
                return;
            }

            string logMessage = getMessage();
            log.Info(logMessage);
        }

        /// <summary>
        /// The warn.
        /// </summary>
        /// <param name="log">
        /// The log.
        /// </param>
        /// <param name="getMessage">
        /// The get message.
        /// </param>
        public static void Warn(this ILogger log, Func<string> getMessage)
        {
            if (!log.IsWarnEnabled)
            {
                return;
            }

            string logMessage = getMessage();
            log.Warn(logMessage);
        }

        #endregion Public Methods and Operators
    }
}