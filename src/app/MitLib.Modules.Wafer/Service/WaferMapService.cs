// --------------------------------------------------------------------------------------------------------------------
// <copyright file="WaferMapService.cs" company="MIT">
//
// </copyright>
// <summary>
//   The Wafer Map Service class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Wafer.Service
{
    using Infrastructure.Views;
    using MitLib.Modules.Wafer.Data;
    using MitLib.Modules.Wafer.Interfaces;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.IO;
    using System.Linq;
    using WaferMap.Data;

    /// <summary>
    /// The Wafer Map Service
    /// </summary>
    [Export(typeof(IWaferMapService))]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public class WaferMapService : IWaferMapService
    {
        #region Constructor & Destructor

        /// <summary>
        /// Initializes a new instance of the <see cref="WaferMapService"/> class.
        /// </summary>
        /// <param name="eventAggregator">
        /// The event aggregator.
        /// </param>
        [ImportingConstructor]
        public WaferMapService()
        {
        }

        #endregion Constructor & Destructor

        #region Private Methods

        /// <summary>
        /// extract necessary wafermapinfo from raw bincode map data and do some checking, in case there is no direct info in file or mismatching
        /// </summary>
        private bool MapDataRefactor(WaferMapInfo mapdata)
        {
            ////generate BinCodeMatrix
            int start = 0;
            mapdata.BinCodeMatrix = new List<List<short>>();
            for (int i = 0; i < mapdata.MapData.device.rows; i++)
            {
                // convert short array to List<List<short>>
                mapdata.BinCodeMatrix.Add(mapdata.MapData.shortarraymap.GetRange(start, mapdata.MapData.device.columns));
                start += mapdata.MapData.device.columns;
            }

            //get counter information from BinCodeMatrix
            if (mapdata.SelectedBinCounters.Count == 0)
            {
                if (mapdata.BinCodeMatrix.Count != 0)
                {
                    for (int i = 0; i < mapdata.BinCodeMatrix.Count; i++)
                    {
                        foreach (short bin in mapdata.BinCodeMatrix[i])
                        {
                            if (!mapdata.SelectedBinCounters.ContainsKey(bin))
                                mapdata.SelectedBinCounters.Add(bin, 0);
                        }
                    }
                }
            }

            //compare the real map size with value of "MAX ROW/COL"
            if (mapdata.BinCodeMatrix.Count != 0)
            {
                int row, col;
                row = mapdata.BinCodeMatrix.Count();
                col = mapdata.BinCodeMatrix[0].Count();

                if (row != mapdata.MapData.device.rows || col != mapdata.MapData.device.columns)
                {
                    mapdata.MapData.device.rows = row;
                    mapdata.MapData.device.columns = col;
                }
            }
            return true;
        }

        /// <summary>
        /// The InvalidMapFileMsg
        /// </summary>
        private void InvalidMapFileMsg()
        {
            MessageBoxView messagebox = new MessageBoxView("It is not a standard MIT wafer map file. Please selecte a valid file.");
            messagebox.ShowDialog();
        }

        #endregion Private Methods

        #region Public Methods

        /// <summary>
        /// The IsFileExist
        /// </summary>
        /// <param name="filename">The <see cref="string"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool IsFileExist(string filename)
        {
            if (File.Exists(filename))
            {
                // log.Info("no files present")
                return true;
            }
            return false;
        }

        /// <summary>
        /// Get the map file row&col data before read the whole file, and compare to pkg setting.
        /// </summary>
        /// <param name="pkgRow">wafer row number in pkgInfo </param>
        /// <param name="pkgCol">wafer column number in pkgInfo</param>
        /// <param name="filePath">file path to load</param>
        /// <returns></returns>
        public bool CheckMapSizeVailidty(long pkgRow, long pkgCol, string filePath)
        {
            long mapRow = 0;
            long mapCol = 0;
            StreamReader reader = new StreamReader(filePath);
            string textLine, item2;
            string[] splitItems;

            do
            {
                textLine = reader.ReadLine();
                if (!string.IsNullOrEmpty(textLine))
                {
                    splitItems = textLine.Split('=');
                    if (splitItems.Length > 1)
                    {
                        item2 = splitItems[1].Trim();

                        if (splitItems[0].TrimEnd() == "MAX ROW/COL")
                        {
                            mapRow = Convert.ToInt64(item2.Split(',')[0]);
                            mapCol = Convert.ToInt64(item2.Split(',')[1]);
                            break;
                        }
                    }
                }
            } while (reader.Peek() != -1);
            reader.Close();

            if (pkgRow != mapRow || pkgCol != mapCol)
            {
                MessageBoxView msg = new MessageBoxView("The map data size is different from package setting! Please load matched map file.");
                msg.ShowDialog();
                return false;
            }
            else
                return true;
        }

        /// <summary>
        /// Read map data from MiT map file and return null if file format is inconsitant.
        /// </summary>
        /// <param name="filename">Saving path of map file</param>
        /// <returns>Map data</returns>
        public WaferMapInfo GetMITWaferMapInfo(WaferMapInfo waferMapInfo, string filename)
        {
            //WaferMapInfo mapInfo = new WaferMapInfo();
            WaferMapInfo mapInfo = waferMapInfo.DeepCopy();

            MapData mitmapdata = new MapData();
            mitmapdata = MitMap.ReadMITWaferMap(filename);
            if (mitmapdata == null)
            {
                InvalidMapFileMsg();
                return null;
            }
            mapInfo.MapData = mitmapdata;
            mapInfo.NullBinCode = mitmapdata.device.nullbin;
            //mapInfo.DefaultMap.DieSizeX = mitmapdata.device.devicesizeX;
            //mapInfo.DefaultMap.DieSizeY = mitmapdata.device.devicesizeY;

            if (!MapDataRefactor(mapInfo))
            {
                InvalidMapFileMsg();
                return null;
            }

            return mapInfo;
        }

        ///// <summary>
        ///// convert null bincode string to char
        ///// </summary>
        ///// <param name="NullBinCode"></param>
        ///// <param name="binformat"></param>
        ///// <returns></returns>
        //public short GetNullBincode(string NullBinCode, int binformat)
        //{
        //    short nullbin = WaferMapInfo.NullBinCode;
        //    if(!string.IsNullOrEmpty(NullBinCode))
        //    {
        //        if (binformat == 1)
        //        {
        //            nullbin = (short)Convert.ToChar(NullBinCode);
        //        }
        //        else if (binformat == 2)
        //        {
        //            if (NullBinCode.Length == 2)
        //            {
        //                if (IsValidHexCode(NullBinCode))
        //                {
        //                    nullbin = Convert.ToInt16((byte)Convert.ToByte(NullBinCode, 16));
        //                }
        //            }
        //        }
        //        else
        //        {
        //            if (NullBinCode.Length == 3)
        //            {
        //                if (IsValidDecimalCode(NullBinCode))
        //                {
        //                    int data = Convert.ToInt32(NullBinCode);
        //                    nullbin = (short)(data);
        //                }
        //            }
        //        }
        //    }
        //    return Convert.ToInt16(nullbin);
        //}

        /// <summary>
        /// Check hex code is valid
        /// </summary>
        /// <param name="bincode"></param>
        /// <returns></returns>
        public bool IsValidHexCode(string bincode)
        {
            char[] charArr = bincode.ToCharArray();
            foreach (char ch in charArr)
            {
                if ((ch >= 65 && ch <= 70) || (ch >= 48 && ch <= 57))
                {
                    continue;
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Check decimal code is valid
        /// </summary>
        /// <param name="bincode"></param>
        /// <returns></returns>
        public bool IsValidDecimalCode(string bincode)
        {
            char[] charArr = bincode.ToCharArray();
            foreach (char ch in charArr)
            {
                if (ch >= 48 && ch <= 57)
                {
                    continue;
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// <summary>        /// The CheckPickBincodeValidity
        /// </summary>
        /// <param name="pickBins">The <see cref="List{char}"/></param>
        /// <param name="bincodeMatrix">The <see cref="List{List{char}}"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool CheckPickBincodeValidity(List<short> pickBins, List<List<short>> bincodeMatrix)
        {
            foreach (List<short> rowBins in bincodeMatrix)
            {
                if (pickBins.Any(rowBins.Contains))
                    return true;
            }

            MessageBoxView msg = new MessageBoxView("There is no Pick Bincode in map file! Please set proper Pick Bincode after load.");
            msg.ShowDialog();
            return false;
        }

        /// <summary>
        /// The CheckMapNotEmpty
        /// </summary>
        /// <param name="bincodeMatrix">The <see cref="List{List{char}}"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool CheckMapNotEmpty(List<List<short>> bincodeMatrix)
        {
            if ((bincodeMatrix != null) && (bincodeMatrix.Any()))
                return true;

            MessageBoxView msg = new MessageBoxView("The map file is empty! Please load valid map file.");
            msg.ShowDialog();
            return false;
        }

        #endregion Public Methods
    }
}