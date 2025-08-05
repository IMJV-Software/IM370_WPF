// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IHeaderProvider.cs" company="">
//
// </copyright>
// <summary>
//   The HeaderInfoProvider interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Interfaces
{
    /// <summary>
    /// The HeaderInfoProvider interface.
    /// </summary>
    /// <typeparam name="T">
    /// </typeparam>
    public interface IHeaderInfoProvider<T>
    {
        #region Public Properties

        /// <summary>
        /// Gets the header info.
        /// </summary>
        T HeaderInfo { get; }

        #endregion Public Properties
    }
}