using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MitLib.Modules.WaferMap.Interfaces;
using System.IO;
using MitLib.Modules.WaferMap.Data;

namespace MitLib.Modules.WaferMap.Conversion
{
    public class AseKRWaferMap : WaferMapBase
    {
        #region Constructors and Destructors

        public AseKRWaferMap()
        {
            Extension = ".ASC";
        }
        #endregion Constructors and Destructors

        /// <summary>
        /// source file : WaferId.ASC
        /// Contents
        /// 
        /// DEVICE:PCA9468UK
        /// WAFERID:M_SAMPLE
        /// X:58
        /// Y:56
        /// REFDIE:
        /// ..........................1D11D1..........................
        /// .....................1111111111111111.....................
        /// ..................1111111111111111111111..................
        /// ................11111111111111111D11111111................
        /// ..............111111111111111111111111111111..............
        /// .............11D11111111111111111111111111111.............
        /// ...........111111111111111111111111111111111111...........
        /// ..........11111111111111111111D11111111111111111..........
        /// .........1111111111111111111111111111111111111111.........
        /// ........111111111111111111111111111111111111111111........
        /// .......11111111111111111111111111111111111111111111.......
        /// ......1111111111111111111111111111111111111111111111......
        /// ......1111111111111111111111111111111111111111111111......
        /// .....111111111111111111111111111111111111111111111111.....
        /// ....11111111111111111111111111111111111111111111111111....
        /// ....11111111111111111111111111111111111111111111111111....
        /// ...1111111111111111111111111111111111111111111111111111...
        /// ...1111111111111111111111111111111111111111111111111111...
        /// ..111111111111111111111111111111111111111111111111111111..
        /// ..111111111111111111111111111111111111111111111111111111..
        /// ..111111111111111111111111111111111111111111111111111111..
        /// .11111111111111111111111111111111111111111111111111111111.
        /// .1111111111111111111111111111111111111111111111111D111111.
        /// .11111111111111111111111111111111111111111111111111111111.
        /// 111111111111111111111111D111111111111111111111111111111111
        /// 1111111111111111111111111111111111111111111111111111111111
        /// 1111111111111111111111111111111111111111111111111111111111
        /// 11111111111111111111111111111D1111111D11111111111111111111
        /// 111111111111111111111D1111111D1111111111111111111111111111
        /// 111111111111111111111111111D111111111111111111111111111111
        /// 1111111111111111111111111111111111111111111111111111111111
        /// 1111111111111111111111111111111111111111111111111111111111
        /// 1111111111111111111111111111111111D11111111111111111111111
        /// 111111111111111111111111111111111111111111111111111111111D
        /// 1111111111111111111111111111111111111111111111111111111111
        /// .11111111111111111111111111111111111111111111111111111111.
        /// .11111111111111111111111111111111111111111111111111111111.
        /// .11111111111111111111111111111111111111111111111111111111.
        /// ..111111111111111111111111111111111111111111111111111111..
        /// ..111111111111111111111111111111111111111111111111111111..
        /// ..111111111111111111111111111111111111111111111111111111..
        /// ...1111111111111111111111111111111111111111111111111111...
        /// ...1111111111111111111111111111111111111111111111111111...
        /// ....11111111111111111111111111111111111111111111111111....
        /// ....11111111111111111111111111111111111111111111111111....
        /// .....111111111111111111111111111111111111111111111111.....
        /// ......11111111111111111111111111111111111111111D1111......
        /// .......11111111111111111111111111111111111111111111.......
        /// .......11111111111111111111111111111111111111111111.......
        /// ........D11111111111111111111111111111111111111111........
        /// .........1111111111111111111111111111111111111111.........
        /// ..........11111111111111111111111111111111111111..........
        /// ............1111111111111111111111111111111111............
        /// .............11111111111111111111111111111111.............
        /// ...............1111111111111111111111111111...............
        /// .................111111D11111111111111111.................
        /// #M_SAMPLE:    
        /// FLAT ZONE : BOTTOM
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public override MapData ReadCustomerMap(string fileName)
        {
            int cols = 0;
            int rows = 0;
            int row1Cols = 0;
            //read from .imp file
            var mapdata = new MapData();
            StreamReader objReader = new StreamReader(fileName, System.Text.Encoding.Default);  // !! MUST use Default encoding for proper decode bincode > 127 !!
            string textLine = String.Empty;

            try
            {
                do
                {
                    textLine = objReader.ReadLine();
                    if (String.IsNullOrEmpty(textLine))
                    {
                        continue;
                    }
                    if (textLine.IndexOf("DEVICE:")>=0)
                    {
                        continue;
                    }
                    else if (textLine.IndexOf("WAFERID:")>=0)
                    {
                        continue;
                    }
                    else if(textLine.IndexOf("X:")>=0)
                    {
                        continue;
                    }
                    else if(textLine.IndexOf("Y:")>=0)
                    {
                        continue;
                    }
                    else if(textLine.IndexOf("REFDIE:")>=0)
                    {
                        continue;
                    }
                    else if (textLine.IndexOf("#M") >= 0)
                    {
                        continue;
                    }
                    else if (textLine.IndexOf("FLAT ZONE :") >= 0)
                    {
                        break;
                    }
                    rows++;
                    cols = textLine.Length;
                    if (rows == 1)
                    {
                        // track 1st row col for validation
                        row1Cols = cols;
                    }
                    else
                    {
                        if (row1Cols != cols)
                        {
                            // invalid content
                            return null;
                        }
                    }
                    
                    // decode individual col
                    foreach (char bin in textLine)
                    {
                        mapdata.shortarraymap.Add((short)bin);
                    }

                } while (objReader.Peek() != -1);
                objReader.Close();
            }
            catch
            {
                return null;
            }

            mapdata.device.rows = rows;
            mapdata.device.columns = cols;
            // to be review as customer map don't have dieX & dieY info
            if (PkgMapData != null)
            {
                // use loaded pkg info
                mapdata.device.devicesizeX = PkgMapData.device.devicesizeX;
                mapdata.device.devicesizeY = PkgMapData.device.devicesizeY;
            }
            else
            {
                // set some value for viewer to generate ui
                mapdata.device.devicesizeX = 0.8;
                mapdata.device.devicesizeY = 0.8;
            }
            //
            mapdata.device.nullbin = mapdata.shortarraymap[0];
            //
            mapdata.device.bintype = 2;
            mapdata.NotchOrientation = 0;
            mapdata.device.originlocation = 0;

            return mapdata;
        }

        /// <summary>
        /// CreateCustomerMap
        /// </summary>
        /// <param name="strFileName"></param>
        /// <param name="_mapdata"></param>
        /// <returns></returns>
        public override bool CreateCustomerMap(string strFileName, MapData mapdata)
        {
            int rows = 0;
            int cols = 0;

            rows = mapdata.device.rows;
            cols = mapdata.device.columns;

            if (String.IsNullOrEmpty(strFileName))
            {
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
            for (int nRow = 0; nRow < mapdata.device.rows; nRow++)
            {
                string oneLine = "";

                for (int nCol = 0; nCol < mapdata.device.columns; nCol++)
                {
                    oneLine += Convert.ToChar(mapdata.shortarraymap[(nRow * mapdata.device.columns) + nCol]);
                }
                // write a line to file
                file.WriteLine(oneLine);
            }

            file.Flush();
            file.Close();

            return true;
        }

    }
}
