// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ISecsGemService.cs" company="">
//
// </copyright>
// <summary>
//   The SecsGemService interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.SecsGem.Interfaces
{
    using MitLib.Modules.SecsGem.Data;

    /// <summary>
    ///     The SecsGemService interface.
    /// </summary>
    public interface ISecsGemService
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the control state.
        /// </summary>
        SGControlStateEnum ControlState { get; set; }

        /// <summary>
        ///     Gets or sets the e 10 state.
        /// </summary>
        SGE10StateEnum E10State { get; set; }

        /// <summary>
        ///     Gets or sets the hander link state.
        /// </summary>
        SGHandlerLinkStateEnum HanderLinkState { get; set; }

        /// <summary>
        ///     Gets or sets the link state.
        /// </summary>
        SGLinkStateEnum LinkState { get; set; }

        /// <summary>
        ///     Gets or sets the spool state.
        /// </summary>
        SGSpoolStateEnum SpoolState { get; set; }

        #endregion Public Properties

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
        ///     The send closed secs gem application.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        bool SendClosedSecsGemApplication();

        /// <summary>
        /// The send data.
        /// </summary>
        /// <param name="data">
        /// The data.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        bool SendData(string data);

        /// <summary>
        /// The send main mode.
        /// </summary>
        /// <param name="mainMode">
        /// The main mode.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        bool SendMainMode(SGMainModeEnum mainMode);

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