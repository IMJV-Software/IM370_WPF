// --------------------------------------------------------------------------------------------------------------------
// <copyright file=" ISecsGemHandlerService.cs" company="">
//
// </copyright>
// <summary>
//   The SecsGemService interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.SecsGem.Interfaces
{
    /// <summary>
    ///     The  SecsGemHandlerService interface.
    /// </summary>
    public interface ISecsGemHandlerService
    {
        #region Public Methods and Operators

        /// <summary>
        ///     The connect.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        bool Connect();

        /// <summary>
        ///     The disconnect.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        bool Disconnect();

        /// <summary>
        ///     The is connected.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        bool IsConnected();

        /// <summary>
        ///     The start.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        bool Start();

        #endregion Public Methods and Operators
    }
}