// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SCKWaferMap.cs" company="MIT">
//
// </copyright>
// <summary>
//   The SCKWaferMap.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.WaferMap.Conversion
{
    using MitLib.Modules.WaferMap.Data;
    using MitLib.Modules.WaferMap.Interfaces;
    using System;
    using System.IO;

    public class SCKWaferMap : WaferMapBase
    {
        #region Constructors and Destructors

        public SCKWaferMap()
        {
            Extension = ".asc";
        }
        #endregion Constructors and Destructors

        /// <summary>
        /// SCk map for C330
        ///File : AHAYR23-06.asc
        /// ---------------------------------------------------------------
        ///DEVICE:DEVICE NAM
        ///WAFERID:AHAYR23-06
        ///X:67
        ///Y:45
        ///REFDIE:
        ///.........................11111111D111111...........................
        ///....................111D111111111111111111D11......................
        ///.................111111111111111111D111111111111...................
        ///..............1111111111111D11111111111111111111111................
        ///............11111111111111111111111111D11111111111111..............
        /// </summary>
        /// <param name="strFileName"></param>
        /// <param name="_mapdata"></param>
        /// <returns></returns>
        public override MapData ReadCustomerMap(string strFileName)
        {
            //read from .asc file
            var mapdata = new MapData();

            StreamReader objReader = new StreamReader(strFileName, System.Text.Encoding.Default);  // !! MUST use Default encoding for proper decode bincode > 127 !!
            string textLine = String.Empty;
            string[] splitLine;
            int iEmptyLineCnt = 0;
            int iLine = 0;
            string[,] bincode = new string[10, 10];
            try
            {
                do
                {
                    textLine = objReader.ReadLine();
                    iLine++;
                    if (!String.IsNullOrEmpty(textLine))
                    {
                        iEmptyLineCnt = 0;
                        if (iLine <= 5)
                        {
                            string field1 = "";
                            string field2 = "";
                            splitLine = textLine.Split(':');
                            if (splitLine.Length == 2)
                            {
                                field1 = splitLine[0].Trim();
                                field2 = splitLine[1].Trim();
                                if (field1 == "WAFERID")//  wafter id
                                {
                                    mapdata.mapname = field2;
                                    mapdata.substrateid = field2;
                                    mapdata.device.lotid = field2;
                                }
                                else if (field1 == "X")//  cols
                                {
                                    mapdata.device.columns = Convert.ToInt32(field2);
                                    if (field2 == "0")
                                    {
                                        return null;
                                    }
                                }
                                else if (field1 == "Y")// rows
                                {
                                    mapdata.device.rows = Convert.ToInt32(field2);
                                    if (field2 == "0")
                                    {
                                        return null;
                                    }
                                }
                            }
                        }
                        else //if (iLine > 5)// all map data
                        {
                            //TODO mapbincode
                            //mapdata.maprowlist.Add(textLine.Trim());
                        }
                    }
                    else
                    {
                        iEmptyLineCnt++;
                        if (iEmptyLineCnt > 5)
                        {
                            iEmptyLineCnt = 0;
                            break;
                        }
                    }
                } while (objReader.Peek() != -1);
                objReader.Close();
            }
            catch
            {
                // MessageBoxView messagebox1 = new MessageBoxView("Read EPCOS Map error.");
                // messagebox1.ShowDialog();

                return null;
            }
            //if (mapdata.maprowlist.Count <= 0)
            //{
            //    return false;
            //}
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
        public override bool CreateCustomerMap(string strFileName, MapData _mapdata)
        {
            //return strFileName;
            return false;
        }


    }
}