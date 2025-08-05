// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Log4NetLogger.cs" company="">
//
// </copyright>
// <summary>
//   The log 4 net logger.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Logging
{
    using Microsoft.Practices.Prism.Logging;

    /// <summary>
    /// The log 4 net logger.
    /// </summary>
    public class Log4NetLogger : ILoggerFacade
    {
        #region Fields

        /// <summary>
        /// The logger.
        /// </summary>
        private readonly ILogger logger = LogManager.GetLogger<Log4NetLogger>();

        #endregion Fields

        #region Public Methods and Operators

        /// <summary>
        /// Writes a log message.
        /// </summary>
        /// <param name="message">
        /// The message to write.
        /// </param>
        /// <param name="category">
        /// The message category.
        /// </param>
        /// <param name="priority">
        /// Not used by Log4Net; pass Priority.None.
        /// </param>
        public void Log(string message, Category category, Priority priority)
        {
            switch (category)
            {
                case Category.Debug:
                    this.logger.Debug(message);
                    break;

                case Category.Warn:
                    this.logger.Warn(message);
                    break;

                case Category.Exception:
                    this.logger.Error(message);
                    break;

                case Category.Info:
                    this.logger.Info(message);
                    break;
            }
        }

        #endregion Public Methods and Operators
    }
}