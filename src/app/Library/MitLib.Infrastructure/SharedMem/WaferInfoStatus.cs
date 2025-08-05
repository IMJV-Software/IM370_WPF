// --------------------------------------------------------------------------------------------------------------------
// <copyright file="WaferInfoStatus.cs" company="MIT">
//
// </copyright>
// <summary>

// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.SharedMem.Data
{
    /// <summary>
    ///     Lot SPC status is read from from Share momery file.
    /// </summary>
    public class WaferInfoStatus
    {
        #region Public Properties

        public double[] DoubleData = new double[(int)nsWaferData.eWaferDbl.MAX_WAFER_DBL_ITEM];
        public int[] IntData = new int[(int)nsWaferData.eWaferLng.MAX_WAFER_LNG_ITEM];
        public string[] StringData = new string[(int)nsWaferData.eWaferStr.MAX_WAFER_STR_ITEM];
        public byte[] ByteData = new byte[(int)nsWaferData.eWaferByte.MAX_WAFER_BYTE_ITEM];

        public double GetDoubleData(int data)
        {
            return DoubleData[data];
        }

        public int GetIntData(int data)
        {
            return IntData[data];
        }

        public string GetStringData(int data)
        {
            return StringData[data];
        }

        public bool GetByteData(int data)
        {
            int value = ByteData[data];
            if (value == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        #endregion Public Properties
    }
}