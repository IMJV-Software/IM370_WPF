using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using MitLib.Modules.WaferMap.Data;

namespace MitLib.Modules.WaferMap.Conversion
{
    class JCAPWaferMap : WaferMapBase
    {
        #region Constants
        private const short MAP_START_ROW = 3;
        private const short MAP_START_COL = 5;
        #endregion

        #region Fields
        private string  m_strDevice = "";
        private string  m_strLotNo = "";
        private string  m_strSlotNo = "";
        private string  m_strWaferID = "";
        private string  m_strOperator = "";
        private int     m_nWaferSize = 0;
        private int     m_nFlatDir = 0;
        private string  m_strWaferTestStartTime = "";
        private string  m_strWaferTestFinishTime = "";
        private string  m_strWaferLoadTime = "";
        private string  m_strWaferUnloadTime = "";
        private int     m_nTotalTestDie = 0;
        private int     m_nPassDie = 0;
        private int     m_nFailDie = 0;
        private double  m_dYield = 0;
        private string  m_strSampleMarking = "";
        
        #endregion
        #region Constructors and Destructors
        public JCAPWaferMap()
        {
            Extension = ".tma";
        }
        #endregion Constructors and Destructors

        /// <summary>
        ///
        /// </summary>
        /// <param name="strFileName"></param>
        /// <param name="_mapdata"></param>
        /// <returns></returns>
        public override MapData ReadCustomerMap(string fileName)
        {
            int nLastLine = 0;
            int nCharPerLine = 0;
            int rows = 0;
            int nMapRow = 0;
            //read from .tma file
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

                    ++rows;
                    if (rows < MAP_START_ROW || textLine.StartsWith("="))
                    {
                        continue;
                    }
                    else if (textLine.StartsWith(" "))
                    {
                        DecipherWaferDetails(textLine);
                        continue;
                    }
                    else
                    {
                        ++nMapRow;
                        nLastLine = nLastLine + nCharPerLine;
                        string trimText = (textLine.Split('|'))[1].Trim().Replace(" ", string.Empty);
                        nCharPerLine = trimText.Length;
                        foreach (char bin in trimText)
                            mapdata.shortarraymap.Add((short)bin);
                    }

                } while (objReader.Peek() != -1);
                objReader.Close();
            }
            catch
            {
                return null;
            }

            mapdata.device.rows = nMapRow;
            mapdata.device.columns = nCharPerLine;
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
            mapdata.NotchOrientation = m_nFlatDir;
            mapdata.device.originlocation = 0;

            return mapdata;
        }

        private void DecipherWaferDetails(string strTextLine)
        {
            if (strTextLine.Contains("Device"))
            {
                m_strDevice = DecodeStringWaferInformationToString(strTextLine);
            }
            else if (strTextLine.Contains("Lot NO"))
            {
                m_strLotNo = DecodeStringWaferInformationToString(strTextLine);
            }
            else if (strTextLine.Contains("Slot NO"))
            {
                m_strSlotNo = DecodeStringWaferInformationToString(strTextLine);
            }
            else if (strTextLine.Contains("Wafer ID"))
            {
                m_strWaferID = DecodeStringWaferInformationToString(strTextLine);
            }
            else if (strTextLine.Contains("Operater")) //Seems like spelling error on customer map. Hence use Operater to compare
            {
                m_strOperator = DecodeStringWaferInformationToString(strTextLine);
            }
            else if (strTextLine.Contains("Wafer Size"))
            {
                m_nWaferSize = DecodeStringWaferInformationToInt(strTextLine);
            }
            else if (strTextLine.Contains("Flat Dir"))
            {
                m_nFlatDir = DecodeStringWaferInformationToInt(strTextLine);
            }
            else if (strTextLine.Contains("Wafer Test Start Time"))
            {
                m_strWaferTestStartTime = DecodeStringWaferInformationToString(strTextLine);
            }
            else if (strTextLine.Contains("Wafer Test Finish Time"))
            {
                m_strWaferTestFinishTime = DecodeStringWaferInformationToString(strTextLine);
            }
            else if (strTextLine.Contains("Wafer Load Time"))
            {
                m_strWaferLoadTime = DecodeStringWaferInformationToString(strTextLine);
            }
            else if (strTextLine.Contains("Wafer Unload Time"))
            {
                m_strWaferUnloadTime = DecodeStringWaferInformationToString(strTextLine);
            }
            else if (strTextLine.Contains("Total test die"))
            {
                m_nTotalTestDie = DecodeStringWaferInformationToInt(strTextLine);
            }
            else if (strTextLine.Contains("Pass Die"))
            {
                m_nPassDie = DecodeStringWaferInformationToInt(strTextLine);
            }
            else if (strTextLine.Contains("Fail Die"))
            {
                m_nFailDie = DecodeStringWaferInformationToInt(strTextLine);
            }
            else if (strTextLine.Contains("Yield"))
            {
                strTextLine = strTextLine.Replace("%", string.Empty);
                m_dYield = DecodeStringWaferInformationToDouble(strTextLine);
            }
            else if (strTextLine.Contains("Sample marking"))
            {
                m_strSampleMarking = DecodeStringWaferInformationToString(strTextLine);
            }
        }

        private string DecodeStringWaferInformationToString(string strTextLine)
        {
            return strTextLine.Split(':')[1].Trim();
        }

        private int DecodeStringWaferInformationToInt(string strTextLine)
        {
            return Int32.Parse(strTextLine.Split(':')[1].Trim().Replace(" ", string.Empty));
        }

        private double DecodeStringWaferInformationToDouble(string strTextLine)
        {
            return double.Parse(strTextLine.Split(':')[1].Trim().Replace(" ", string.Empty));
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

            //Write Header with number
            string oneLine = "   ";
            for (int nCol = 1; nCol <= mapdata.device.columns; nCol++)
            {
                if (nCol < 10)
                    oneLine += " " + "0" + nCol.ToString();
                else
                    oneLine += " " + nCol.ToString();
            }
            file.WriteLine(oneLine);

            //Write Header with sign
            oneLine = "   ";
            for (int nCol = 0; nCol <= mapdata.device.columns; nCol++)
            {
                if (nCol == mapdata.device.columns)
                    oneLine += "+";
                else
                    oneLine += "++-";
            }
            file.WriteLine(oneLine);

            //Write a Map line by line to file
            for (int nRow = 0; nRow < mapdata.device.rows; nRow++)
            {
                oneLine = "";
                oneLine += (nRow+1).ToString("D3")+"|";

                for (int nCol = 0; nCol < mapdata.device.columns; nCol++)
                {
                    oneLine += "  "+Convert.ToChar(mapdata.shortarraymap[(nRow * mapdata.device.columns) + nCol]);
                }
                // write a line to file
                file.WriteLine(oneLine);
            }

            //Write Wafer Information
            oneLine= "";
            file.WriteLine(oneLine);
            oneLine= "";
            file.WriteLine(oneLine);
            oneLine = "============ Wafer Information () ===========";
            file.WriteLine(oneLine);

            oneLine = "  Device: " + m_strDevice;
            file.WriteLine(oneLine);

            oneLine = "  Lot NO: " + m_strLotNo;
            file.WriteLine(oneLine);

            oneLine = "  Slot NO: " + m_strSlotNo;
            file.WriteLine(oneLine);

            oneLine = "  Wafer ID: " + m_strWaferID;
            file.WriteLine(oneLine);

            oneLine = "  Operater: " + m_strOperator;
            file.WriteLine(oneLine);

            oneLine = "  Wafer Size: " + m_nWaferSize.ToString();
            file.WriteLine(oneLine);

            oneLine = "  Flat Dir: " + m_nFlatDir.ToString();
            file.WriteLine(oneLine);

            oneLine = "  Wafer Test Start Time: " + m_strWaferTestStartTime;
            file.WriteLine(oneLine);

            oneLine = "  Wafer Test Finish Time: " + m_strWaferTestFinishTime;
            file.WriteLine(oneLine);

            oneLine = "  Wafer Load Time: " + m_strWaferLoadTime;
            file.WriteLine(oneLine);

            oneLine = "  Wafer Unload Time: " + m_strWaferUnloadTime;
            file.WriteLine(oneLine);

            oneLine = "  Total test die: " + m_nTotalTestDie.ToString();
            file.WriteLine(oneLine);

            oneLine = "  Pass Die: " + m_nPassDie.ToString();
            file.WriteLine(oneLine);

            oneLine = "  Fail Die: " + m_nFailDie.ToString();
            file.WriteLine(oneLine);

            oneLine = "  Yield: " + m_dYield.ToString() + "%";
            file.WriteLine(oneLine);

            oneLine = "  Sample marking:" + m_strSampleMarking;
            file.WriteLine(oneLine);
            
            file.Flush();
            file.Close();

            return true;
        }
    }
}
