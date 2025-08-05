// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMMFInputService.cs" company="">
//
// </copyright>
// <summary>
//   The IMMFInputService interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Interfaces
{
    /// <summary>
    /// The MachineService interface.
    /// </summary>
    public interface IMMFService<T>
    {
        #region Public Methods and Operators

        /// <summary>
        /// start
        /// </summary>
        void Start();

        void UpdateData(T item);

        #endregion Public Methods and Operators
    }
}