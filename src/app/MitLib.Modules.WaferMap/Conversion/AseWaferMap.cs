using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MitLib.Modules.WaferMap.Interfaces;
using System.IO;
using MitLib.Modules.WaferMap.Data;

namespace MitLib.Modules.WaferMap.Conversion
{
    public class AseWaferMap : WaferMapBase
    {
        #region Constructors and Destructors

        public AseWaferMap()
        {
            Extension = ".imp";
        }
        #endregion Constructors and Destructors

        /// <summary>
        /// source file : WaferId.imp
        /// Contents
        /// 
        /// ....................111111111....................
        /// .................111111111111111.................
        /// ..............111111111X1X111111111..............
        /// ............111111111111111111X111111............
        /// ...........111111111111111111111111111...........
        /// .........1111X111111111X1111111111111111.........
        /// ........1111111111111111111111111X1111111........
        /// .......1X111111111111111111111111111111111.......
        /// ......1111111111111111111111111111111111111......
        /// .....111111111111111111111111111111111111X11.....
        /// .....111111111111111111111111111111111111111.....
        /// ....111111111111111111111X1111111111111111111....
        /// ...1111111111111111111X111111111111111111X1111...
        /// ...1111111111111111111111111111111111111111111...
        /// ..111111111111111111X111111X1111111111111111111..
        /// ..111111111111111111111111111111111111111111111..
        /// .11111111111111111X11111111111111111111111111111.
        /// .11111111X11111111111111111111111111111111111111.
        /// .111111111111111111111111111111111111111111111X1.
        /// 111111111111111111111111111111111111X111111111111
        /// 1X1111X111111111111111111111111111111111111111111
        /// X111111111111111111111111111111111111111111111111
        /// 1111111111111111111111111X11111111X11111111111111
        /// 111111X1X111X111111111111111111111111111111111111
        /// 111111111111111111111111XX11111111111111111111111
        /// 111111111111111111111111111111111X11111111X111111
        /// 111111111111111111111111111111111111111111X111111
        /// 111111111111111111111111111X11111X111111111111111
        /// 1111X111111111111111111111111111111X1111111111111
        /// 11111111111111111111111X11111111111111111111X1111
        /// .11111111111111111111111111111111111111111111111.
        /// .1111X1111111111111X1111111111111111111111111111.
        /// .1111111111111111X111111111111111111111111111111.
        /// ..11111111111111111111111111111111111111X111111..
        /// ..111111111111111111111111111111111111111111111..
        /// ..111111111111111111111111111111111111111111111..
        /// ...1X11111111111111111111111111111111111111111...
        /// ....11111111111111111111111111111111111111111....
        /// ....11X11111111111111111111111111111111111X11....
        /// .....111X11111111111111111111111111111111111.....
        /// ......1111111111111111111111111111111111X11......
        /// .......1111111111X111111111111111111111111.......
        /// ........1111111111111X1111111111111111111........
        /// .........111111111X1111111111111111X1111.........
        /// ..........11111111111111111111111111111..........
        /// ...........111111111111111111111X11111...........
        /// .............1111111111111111111111X.............
        /// ...............1111XX1111111111111...............
        /// ..................1X11111111111..................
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
                            objReader.Close();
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

            if (strFileName == "")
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
