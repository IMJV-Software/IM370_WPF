using System.ComponentModel.Composition;

namespace MitLib.Infrastructure.Interfaces
{
    [InheritedExport]
    public interface ISharedMemService
    {
        /// <summary>
        /// Get int value from shared mem
        /// </summary>
        /// <param name="offset"></param>
        /// <returns></returns>
        int GetIntValue(int blockOffset);

        /// <summary>
        /// Get int raw byte data from shared mem
        /// </summary>
        /// <param name="offset"></param>
        /// <returns></returns>
        byte[] GetIntBuffer(int blockOffset, int byteSize = sizeof(int));

        /// <summary>
        /// Get double value from shared mem
        /// </summary>
        /// <param name="offset"></param>
        /// <returns></returns>
        double GetDoubleValue(int blockOffset);

        /// <summary>
        /// Get int raw byte data from shared mem
        /// </summary>
        /// <param name="offset"></param>
        /// <returns></returns>
        byte[] GetDoubleBuffer(int blockOffset, int byteSize = sizeof(double));

        /// <summary>
        /// Get byte value from shared mem
        /// </summary>
        /// <param name="blockOffset"></param>
        /// <returns></returns>
        byte GetByteValue(int blockOffset);

        /// <summary>
        /// Get int raw byte data from shared mem
        /// </summary>
        /// <param name="offset"></param>
        /// <returns></returns>
        byte[] GetByteBuffer(int blockOffset, int byteSize = sizeof(byte));
    }
}