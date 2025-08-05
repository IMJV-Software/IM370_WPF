// --------------------------------------------------------------------------------------------------------------------
// <copyright file="GenericLoggingExtensions.cs" company="">
//
// </copyright>
// <summary>
//   The generic logging extensions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Logging
{
    /// <summary>
    /// The generic logging extensions.
    /// </summary>
    public static class GenericLoggingExtensions
    {
        #region Public Methods and Operators

        /// <summary>
        /// The log.
        /// </summary>
        /// <param name="thing">
        /// The thing.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="ILogger"/>.
        /// </returns>
        public static ILogger Log<T>(this T thing)
        {
            return LogManager.GetLogger(thing.GetType());
        }

        #endregion Public Methods and Operators
    }
}