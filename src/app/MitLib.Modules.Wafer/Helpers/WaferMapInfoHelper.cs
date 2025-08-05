using MitLib.Infrastructure.Logging;
using MitLib.Modules.Wafer.Data;
using MitLib.Modules.WaferMap.Data;
using System;
using System.Collections.Generic;

namespace MitLib.Modules.Wafer.Helpers
{
    public class WaferMapInfoHelper
    {
        /// <summary>
        /// Convert <see cref="WaferMapInfo"/> to <see cref="MapData"/> to generate map file
        /// </summary>
        /// <param name="mapInfo"></param>
        /// <returns></returns>
        private MapData ConvertWaferMapInfoToMapData(WaferMapInfo mapInfo, List<List<short>> binCodeMatrix)
        {
            MapData mapData = new MapData();

            //Note:!!!!! Need to clear before update data
            mapInfo.MapData.binlist.Clear();
            mapInfo.MapData.shortarraymap.Clear();

            mapData = mapInfo.MapData;
            mapData.device.rows = binCodeMatrix.Count;
            mapData.device.columns = binCodeMatrix[0].Count;

            foreach (KeyValuePair<short, int> binInfo in mapInfo.SelectedBinCounters)
                mapData.binlist.Add(new Bin(mapInfo.MapData.device.bintype) { shBinCode = binInfo.Key, binquality = binInfo.Value.ToString() });
            //foreach (ReferenceDevice refDie in mapInfo.MapData.referencedevicelist)
            //    mapData.referencedevicelist.Add(new ReferenceDevice() { RefDieX = refDie.RefDieX, RefDieY = refDie.RefDieY });

            mapData.device.nullbin = mapInfo.NullBinCode;

            List<short> shRowBins = new List<short>();
            foreach (List<short> rowBins in binCodeMatrix)
            {
                for (int i = 0; i < rowBins.Count; i++)
                {
                    if (rowBins[i] == WaferMapInfo.NonWaferCode)
                        rowBins[i] = mapInfo.NullBinCode;
                }
                shRowBins = rowBins.ConvertAll(ch => (short)ch);
                mapData.shortarraymap.AddRange(shRowBins);
            }
            return mapData;
        }

        /// <summary>
        /// The WriteMITWaferMapFile
        /// </summary>
        /// <param name="filePath">The <see cref="string"/></param>
        /// <param name="mapInfo">The <see cref="WaferMapInfo"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool WriteMITWaferMapFile(string filePath, WaferMapInfo mapInfo, List<List<short>> binCodeMatrix)
        {
            try
            {
                mapInfo.MapData.substrateid = System.IO.Path.GetFileNameWithoutExtension(filePath);
                MapData mapData = ConvertWaferMapInfoToMapData(mapInfo, binCodeMatrix);
                if (!MitMap.WriteMapDataToMapFile(filePath, mapData))
                    return false;
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                this.Log().ErrorFormat("WriteMITWaferMapFile exception: " + ex.Message);

                return false;
            }
        }
    }
}