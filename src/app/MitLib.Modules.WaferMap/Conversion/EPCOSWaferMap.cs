// --------------------------------------------------------------------------------------------------------------------
// <copyright file="EPCOSWaferMap.cs" company="MIT">
//
// </copyright>
// <summary>
//   The EPCOSWaferMap.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.WaferMap.Conversion
{
    using MitLib.Modules.WaferMap.Data;
    using MitLib.Modules.WaferMap.Interfaces;
    using System;
    using System.IO;

    public class EPCOSWaferMap : WaferMapBase
    {
        #region Constructors and Destructors

        public EPCOSWaferMap()
        {
            Extension = ".txt";
        }
        #endregion Constructors and Destructors

        /// <summary>
        /// EEPCOS Map for C330
        ///File : 5KEH001116.txt
        ///----------------------------------------------------------------------------------------
        ///5KEH001116                    ==> LotNum
        ///32,40                         ==> Col,Row
        ///MODE=HPWM-STD#ANGLE=-0.0166654#CORR_X=0#CORR_Y=0#L->R=1#T->B=1
        ///PMA21,10:33:00_01.07.16
        ///0,0,6,-2099999,2750000        ==> Col,Row,Bin,xx,xx  : Origin = Top Left, Orientation = 0
        ///0,1,6,-2099999,4899999
        ///0,2,6,-2099999,7049999
        ///0,3,6,-2099999,9200000
        ///....
        ///0,37,6,-2099999,82300000
        ///0,38,6,-2099999,84450000
        ///0,39,23,-2099999,86599999
        ///1,0,6,550000,2750000
        ///1,1,6,550000,4899999
        ///1,2,0,550000,7049999
        //...
        /// </summary>
        /// <param name="strFileName"></param>
        /// <param name="_mapdata"></param>
        /// <returns></returns>
        public override MapData ReadCustomerMap(string strFileName)
        {
            int cols = 0;
            int rows = 0;
            //read from .txt file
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
                        string field1 = "";
                        string field2 = "";
                        string field3 = "";
                        splitLine = textLine.Split(',');

                        if (iLine == 1)
                        {
                            if (splitLine.Length == 1)
                            {
                                field1 = splitLine[0].Trim();
                                mapdata.mapname = field1;
                                mapdata.substrateid = field1;
                                mapdata.device.lotid = field1;
                            }
                        }
                        else if (iLine == 2)// row col
                        {
                            if (splitLine.Length == 2)
                            {
                                field1 = splitLine[0].Trim();
                                field2 = splitLine[1].Trim();
                                mapdata.device.columns = Convert.ToInt32(field1);
                                mapdata.device.rows = Convert.ToInt32(field2);
                                cols = Convert.ToInt32(mapdata.device.columns);
                                rows = Convert.ToInt32(mapdata.device.rows);
                                if ((cols > 0) && (rows > 0))
                                {
                                    bincode = new string[cols, rows];
                                }
                                else
                                {
                                    return null;
                                }
                            }
                        }
                        else if (iLine == 3)
                        {
                        }
                        else if (iLine > 4)// all map data
                        {
                            if (splitLine.Length == 5)
                            {
                                field1 = splitLine[0].Trim();
                                field2 = splitLine[1].Trim();
                                field3 = splitLine[2].Trim();
                                int col = Convert.ToInt32(field1);
                                int row = Convert.ToInt32(field2);
                                bincode[col, row] = field3.ToString();
                            }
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
                // this.Log().ErrorFormat("Read EPCOS Map error.");
                return null;
            }

            for (int i = 0; i < rows; i++)
            {
                short bc;
                for (int j = 0; j < cols; j++)
                {
                    bc = Convert.ToInt16(bincode[j, i]);
                    mapdata.shortarraymap.Add(bc);
                }
            }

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
            return false;
        }

    }
}