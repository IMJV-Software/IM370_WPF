// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IControlService.cs" company="">
//
// </copyright>
// <summary>
//   The MachineService interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Interfaces
{
    /// <summary>
    /// The IControlService interface.
    /// </summary>
    public interface IControlService
    {
        #region Public Methods and Operators

        /// <summary>
        /// The send command.
        /// </summary>
        /// <param name="command">
        /// The command.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        void SendCommand(string command);

        /// <summary>
        /// The start.
        /// </summary>
        void Start();

        /// <summary>
        /// Stop the control service. Close the connection of the pipe.
        /// </summary>
        /// <returns>
        /// Returns true if the threads were terminated.
        /// </returns>
        void Stop();

        #endregion Public Methods and Operators
    }
}