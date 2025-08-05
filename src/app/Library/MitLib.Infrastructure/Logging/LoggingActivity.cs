// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LoggingActivity.cs" company="">
// </copyright>
// <summary>
//   The log activity extensions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.Logging
{
    using System;

    /// <summary>
    ///     The logging activity.
    /// </summary>
    internal class LoggingActivity : IDisposable
    {
        #region Fields

        /// <summary>
        ///     The _activity name.
        /// </summary>
        private readonly string activityName;

        /// <summary>
        ///     The _log.
        /// </summary>
        private readonly ILogger log;

        /// <summary>
        ///     The _scope.
        /// </summary>
        private readonly IDisposable scope;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="LoggingActivity" /> class.
        /// </summary>
        /// <param name="log">
        ///     The log.
        /// </param>
        /// <param name="activityName">
        ///     The activity name.
        /// </param>
        public LoggingActivity(ILogger log, string activityName)
        {
            this.log = log;
            this.activityName = activityName;

            this.scope = this.log.PushActivity(activityName);
            log.DebugFormat(">> Entering activity [{0}]", activityName);
        }

        #endregion Constructors and Destructors

        #region Public Methods and Operators

        /// <summary>
        ///     The dispose.
        /// </summary>
        public void Dispose()
        {
            this.log.DebugFormat("<< Leaving activity [{0}]", this.activityName);
            this.scope.Dispose();
            GC.SuppressFinalize(this);
        }

        #endregion Public Methods and Operators
    }
}