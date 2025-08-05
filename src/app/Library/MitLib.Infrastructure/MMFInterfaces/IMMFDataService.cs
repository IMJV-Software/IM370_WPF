// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataService.cs" company="">
//
// </copyright>
// <summary>
//   The DataService interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Interfaces
{
    /// <summary>
    /// The MachineService interface.
    /// </summary>
    public interface IMMFDataService
    {
        #region Public Methods and Operators

        /// <summary>
        /// Write data to MMF
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="filesize"></param>
        /// <param name="offset"></param>
        /// <param name="size"></param>
        /// <param name="data"></param>
        void WriteMMF(string filename, long filesize, long offset, long size, byte[] data);

        /// <summary>
        /// Read data from MMF
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="filesize"></param>
        /// <param name="offset"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        byte[] ReadMMF(string filename, long filesize, long offset, long size, object canceltoken);

        /// <summary>
        /// Read all data from MMF
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="filesize"></param>
        /// <returns></returns>
        byte[] ReadMMFAllBytes(string filename, long filesize);

        /// <summary>
        ///  convert byte to string
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        string BytesToStringConverted(byte[] bytes);

        /// <summary>
        /// copy byte data
        /// </summary>
        /// <param name="source"></param>
        /// <param name="sourceOffset"></param>
        /// <param name="target"></param>
        /// <param name="targetOffset"></param>
        /// <param name="count"></param>
        unsafe void CopyData(byte[] source, int sourceOffset, byte[] target,
           int targetOffset, int count);

        #endregion Public Methods and Operators
    }
}