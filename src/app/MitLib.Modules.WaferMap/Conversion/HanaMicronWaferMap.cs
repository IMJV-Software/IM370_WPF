// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ChipExWaferMap.cs" company="MIT">
//
// </copyright>
// <summary>
//   The ChipExWaferMap.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.WaferMap.Conversion
{
    using MitLib.Modules.WaferMap.Data;
    using MitLib.Modules.WaferMap.Interfaces;
    using System;
    using System.IO;
    using System.Collections.Generic;
    using System.Text;

    public class HanaMicronWaferMap : WaferMapBase
    {
        #region Constructors and Destructors

        public HanaMicronWaferMap()
        {
            Extension = ".asc";
        }
        #endregion Constructors and Destructors

        /// <summary>
        /// HanaMicronWaferMap map for C340
        ///File : FT053.asc
        /// ----------------------------------------------------------------------------------------------------
        ///BNB0002-01.ASC
        ///DEVICE:NXLION1608F4B
        ///WAFERID:M_BNB0002-01
        ///X:58
        ///Y:56
        ///REFDIE:
        ///..........................DDDDDD..........................
        ///.....................DDDDDDDDDDDDDDDD.....................
        ///..................DDDDDDDDDDDDDDDDDDDDDD..................
        ///................DDDDDDDDDDDDDDDDDDDDDDDDDD................
        ///..............DDDDDDDDDDDDDDDDDDDDDDDDDDDDDD..............
        ///.............DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.............
        ///...........DDDDDDDDDDDDD1D1D1D1D1D1D1D1DDDDDDDD...........
        ///..........DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD..........
        ///.........DDDDDDDDDDDDDDD1D1D1D1D1D1D1D1DDDDDDDDDD.........
        ///........DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD........
        ///.......DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.......
        ///......DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD......
        ///......DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD......
        ///.....DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.....
        ///....DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD....
        ///....DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD....
        ///...DDDDD1D1D1D1D1D1D1D1DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD...
        ///...DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD1D1D1D1D1D1D1D1DD...
        ///..DDDDDD1D1D1D1D1D1D1D1DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD..
        ///..DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD1D1D1D1D1D1D1D1DDD..
        ///..DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD..
        ///.DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.
        ///.DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.
        ///.DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.
        ///DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD
        ///DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD
        ///DDDDDDDDDDDDDDDDDDDDD1D1D1D1D1D1D1D1DDDDDDDDDDDDDDDDDDDDDD
        ///DD1D1D1D1D1D1D1D1DDDDDDDDDDDDDDDDDDDDDDD1D1D1D1D1D1D1D1DDD
        ///DDDDDDDDDDDDDDDDDDDDD1D1D1D1D1D1D1D1DDDDDDDDDDDDDDDDDDDDDD
        ///DD1D1D1D1D1D1D1D1DDDDDDDDDDDDDDDDDDDDDDD1D1D1D1D1D1D1D1DDD
        ///DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD
        ///DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD
        ///DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD
        ///DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD
        ///DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD
        ///.DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.
        ///.DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD1D1D1D1D1D1D1D1DDDD.
        ///.DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.
        ///..DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD1D1D1D1D1D1D1D1DDD..
        ///..DDDDDDD1D1D1D1D1D1D1D1DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD..
        ///..DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD..
        ///...DDDDDD1D1D1D1D1D1D1D1DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD...
        ///...DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD...
        ///....DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD....
        ///....DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD....
        ///.....DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.....
        ///......DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD......
        ///.......DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.......
        ///.......DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.......
        ///........DDDDDDDDDDDDDDDD1D1D1D1D1D1D1D1DDDDDDDDDDD........
        ///.........DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.........
        ///..........DDDDDDDDDDDDDD1D1D1D1D1D1D1D1DDDDDDDDD..........
        ///............DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD............
        ///.............DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.............
        ///...............DDDDDDDDDDDDDDDDDDDDDDDDDDDD...............
        ///.................DDDDDDDDDDDDDDDDDDDDDDDD.................
        ///#M_BNB0002-01:    
        ///FLAT ZONE : BOTTOM
        /// ----------------------------------------------------------------------------------------------------
        /// </summary>
        /// <param name="strFileName"></param>
        /// <param name="_mapdata"></param>
        /// <returns></returns>
        public override MapData ReadCustomerMap(string strFileName)
        {
            //read from .txt file
            var mapdata = new MapData();

            int nRow = 0;
            string[] splitLine;
            IList<string> mapdatalist = new List<string>();

            try
            {
                // Read all wafer information needed
                if (File.Exists(strFileName))
                {
                    foreach (var line in File.ReadLines(strFileName, System.Text.Encoding.Default))
                    {
                        if (line.IndexOf("DEVICE:") == 0)
                        {
                            splitLine = line.Split(':');
                            mapdata.devicename = splitLine[1].Trim();
                        }
                        else if (line.IndexOf("WAFERID:") == 0)
                        {
                            splitLine = line.Split(':');
                            mapdata.mapname = splitLine[1].Trim();
                        }
                        else if (line.IndexOf("X:") == 0)
                        {
                            splitLine = line.Split(':');
                            mapdata.device.columns = Convert.ToInt32(splitLine[1].Trim());
                        }
                        else if (line.IndexOf("Y:") == 0)
                        {
                            splitLine = line.Split(':');
                            mapdata.device.rows = Convert.ToInt32(splitLine[1].Trim());
                        }
                        else if (line.IndexOf("REFDIE:") == 0)
                        {
                            // Data not in used
                        }
                        else if (nRow < mapdata.device.rows)
                        {
                            nRow++;

                            // Add all map data into a list for decoding later on
                            mapdatalist.Add(line);
                        }
                        else if (line.IndexOf("#") == 0)
                        {
                            // Data not in used
                        }
                        else if (line.Contains("FLAT ZONE "))
                        {
                            splitLine = line.Split(':');
                            switch (splitLine[1].Trim())
                            {
                                default:
                                case "BOTTOM":
                                    mapdata.NotchOrientation = 0;
                                    break;

                                case "RIGHT":
                                    mapdata.NotchOrientation = 270;
                                    break;

                                case "UP":
                                    mapdata.NotchOrientation = 180;
                                    break;

                                case "LEFT":
                                    mapdata.NotchOrientation = 90;
                                    break;
                            }

                            // Stop reading after getting the flat zone
                            break;
                        }
                        
                    }
                }
                //
                
                // Map Decoding
                for (int row = 0; row < mapdata.device.rows; row++)
                {
                    string strRowLine = mapdatalist[row];

                    for (int col = 0; col < mapdata.device.columns; col++)
                    {
                        mapdata.shortarraymap.Add((short)strRowLine[col]);
                    }
                }
                //
                bool bUseIndex0AsNullBin = true;
                if (bUseIndex0AsNullBin
                    && mapdata.shortarraymap.Count > 0)
                {
                    // define item0 as nullbin
                    mapdata.device.nullbin = mapdata.shortarraymap[0];
                }

            }
            catch
            {
                return null;
            }
            
            mapdata.device.bintype = 2;
            mapdata.device.originlocation = 0;

            return mapdata;
        }

        /// <summary>
        /// CreateCustomerMap
        /// </summary>
        /// <param name="strFileName"></param>
        /// <param name="_mapdata"></param>
        /// <returns></returns>
        public override bool CreateCustomerMap(string strFileName, MapData _mapdata)
        {
            if (String.IsNullOrEmpty(strFileName))
            {
                // missing filename
                return false;
            }

            FileStream stream = File.Create(strFileName);
            if (stream == null)
            {
                return false;
            }
            stream.Close();

            //Write to Map file
            StreamWriter file = new StreamWriter(strFileName, false, System.Text.Encoding.Default, 10240);

            file.WriteLine(String.Format("DEVICE:{0}", _mapdata.devicename));
            file.WriteLine(String.Format("WAFERID:{0}", _mapdata.mapname));
            file.WriteLine(String.Format("X:{0}", _mapdata.device.columns));
            file.WriteLine(String.Format("Y:{0}", _mapdata.device.rows));
            file.WriteLine("REFDIE:");

            for (int nRow = 0; nRow < _mapdata.device.rows; nRow++)
            {
                string strdata = "";

                for (int nCol = 0; nCol < _mapdata.device.columns; nCol++)
                {
                    short element = _mapdata.shortarraymap[(nRow * _mapdata.device.columns) + nCol];
                    strdata += (char)element;
                }

                // write a line to file
                file.WriteLine(strdata);
            }

            file.WriteLine(String.Format("#{0}:", _mapdata.mapname));

            string strFlatZone = "";
            switch (_mapdata.NotchOrientation)
            {
                default:
                case 0:
                    strFlatZone = "BOTTOM";
                    break;

                case 270:
                    strFlatZone = "RIGHT";
                    break;

                case 180:
                    strFlatZone = "UP";
                    break;

                case 90:
                    strFlatZone = "LEFT";
                    break;
            }

            file.WriteLine(String.Format("FLAT ZONE : {0}", strFlatZone));

            file.Flush();
            file.Close();

            return true;
        }
    }
}