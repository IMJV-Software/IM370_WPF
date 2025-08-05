// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LotSPCStatus.cs" company="MIT">
//
// </copyright>
// <summary>

// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System;
namespace MitLib.Infrastructure.SharedMem.Data
{
    /// <summary>
    ///     Lot SPC status is read from from Share momery file.
    /// </summary>
    public class LotSPCStatus
    {
        #region Public Properties

        public double[] DoubleData = new double[(int)nsLotSPC.eSpcDbl.MAX_SPC_DBL_ITEM];
        public int[] IntData = new int[(int)nsLotSPC.eSpcLng.MAX_SPC_LNG_ITEM];
        public byte[] ByteData = new byte[(int)nsLotSPC.eSpcByte.MAX_SPC_BYTE_ITEM];

        public double GetDoubleData(int data)
        {
            return DoubleData[data];
        }

        public int GetIntData(int data)
        {
            return IntData[data];
        }

        public int[] GetIntDataRange(int startIndex, int range)
        {
            int[] tmpData = new int[range];

            tmpData[range - 1] = 999;
            Array.Copy(IntData, startIndex, tmpData, 0, range);
            return tmpData;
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