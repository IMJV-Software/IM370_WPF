// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SINFWaferMap.cs" company="MIT">
//
// </copyright>
// <summary>
//   The SINFWaferMap.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.WaferMap.Conversion
{
    using MitLib.Modules.WaferMap.Data;
    using MitLib.Modules.WaferMap.Interfaces;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Globalization;
    using MitLib.Utility.IniFiles;
    using MitLib.Infrastructure.IniFile;

    public class SINFWaferMap : WaferMapBase
    {
        #region Fields

        private enum MAPTYPE
        {
            SINF_ASCII,
            SINF_DEC,
            SINF_HEX,
        }

        private const short SINF_REFP_START = 1;
        private string m_strMapType;
        private readonly short _charOffset = 1000;
        /// <summary>
        /// https://www.artwork.com/package/wmapconvert/map_formats.htm
        /// </summary>
        private readonly short refStartCoor = SINF_REFP_START;  // standardise to 1 according to online reference
        private MAPTYPE maptype = MAPTYPE.SINF_ASCII;

        // table to convert SINF notch to mit map standard
        // according to SINF standard
        // SINF 180 = bottom, 0=top, right=90, left = 270
        private Dictionary<int, int> dictSINFToMitMapNotch = new Dictionary<int, int> 
                                                    {   {0, 180}, 
                                                        {90, 270}, 
                                                        {180, 0}, 
                                                        {270, 90} };
        #endregion Fields

        #region Constructors and Destructors

        public SINFWaferMap(string _maptype)
        {
            Extension = ".txt";
            SetMapType(_maptype);

            // configure to map standard
            IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
            // according to SINF standard
            // SINF 180 = bottom, 0=top, right=90, left = 270
            dictSINFToMitMapNotch[0] = configIni.GetInteger(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "SINF 0 Deg to Mit Notch", 180, false);
            dictSINFToMitMapNotch[90] = configIni.GetInteger(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "SINF 90 Deg to Mit Notch", 270, false);
            dictSINFToMitMapNotch[180] = configIni.GetInteger(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "SINF 180 Deg to Mit Notch", 0, false);
            dictSINFToMitMapNotch[270] = configIni.GetInteger(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "SINF 270 Deg to Mit Notch", 90, false);

            refStartCoor = (short)configIni.GetInteger(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "SINF Ref Start Coordinate", SINF_REFP_START, false);

        }

        #endregion Constructors and Destructors

        #region Public Functions

        /// <summary>
        /// SINF Map
        ///File : G00R11-02B2.txt
        /// ---------------------------------------------------------------
        ///DEVICE:5X
        ///LOT:CL2921507031-01
        ///WAFER:G6
        ///FNLOC:180
        ///ROWCT:159
        ///COLCT:250
        ///BCEQU:001 031 037 039 041 105 106 107
        ///REFPX:1
        ///REFPY:159
        ///DUTMS:mm
        ///XDIES:0.7748
        ///YDIES:1.1764
        ///
        /// => for SINF_DEC
        ///RowData:___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ 046 046 046 046 046 046 046 046 046 046 046 046 ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ 046 046 046 046 046 046 046 046 046 046 046 ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___
        ///RowData:___ ___ ___ ___ ___ ___ @@@ 999 000 001 ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___
        ///RowData:___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___
        ///RowData:___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___
        ///RowData:___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 046 ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___
        ///
        /// => for SINF_HEX
        ///RowData:__ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ 
        ///RowData:__ __ __ __ __ __ __ FF FF 01 __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ 
        ///RowData:__ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ 
        ///RowData:__ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ __ 
        ///
        /// => for SINF_ASCII
        ///RowData:.....1234ABCDEFGH.....
        ///RowData:.....1234ABCDEFGH.....
        ///RowData:.....1234ABCDEFGH.....
        ///RowData:.....1234ABCDEFGH.....

        /// </summary>
        /// <param name="strFileName"></param>
        /// <param name="_mapdata"></param>
        ///// <returns></returns>
        public override MapData ReadCustomerMap(string strFileName)
        {
            //read from .txt file
            var mapdata = new MapData();
            StreamReader objReader = new StreamReader(strFileName);
            string textLine = String.Empty;
            string[] splitLine;
            int iEmptyLineCnt = 0;
            int iLine = 0;
            string refdeviceX = "0";
            bool bUseIndex0AsNullBin = true; // to use map index 0 as null bin code

            mapdata.device.bintype = 4; // use Integer to all value > 999// 2;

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
                        splitLine = textLine.Split(':');
                        if (splitLine.Length == 2)
                        {
                            field1 = splitLine[0].Trim();
                            field2 = splitLine[1].Trim();
                            if (field1 == "DEVICE")
                            {
                                mapdata.devicename = field2;
                            }
                            else if (field1 == "LOT")//  lot id
                            {
                                mapdata.device.lotid = field2;
                            }
                            else if (field1 == "WAFER")//  wafter id
                            {
                                mapdata.mapname = field2;
                                mapdata.substrateid = field2;
                            }
                            else if (field1 == "FNLOC")//  FNLOC
                            {
                                //mapdata.NotchOrientation = Convert.ToInt16(field2);
                                int custNotch = Convert.ToInt16(field2);
                                int mitNotch = custNotch;
                                // convert to mit notch standard
                                if (!dictSINFToMitMapNotch.TryGetValue(custNotch, out mitNotch))
                                {
                                    // default to original customer info
                                    mitNotch = custNotch;
                                }

                                mapdata.NotchOrientation = mitNotch;
                            }
                            else if (field1 == "ROWCT")// rows
                            {
                                mapdata.device.rows = Convert.ToInt32(field2);
                                if (field2 == "0")
                                {
                                    return null;
                                }
                            }
                            else if (field1 == "COLCT")//  cols
                            {
                                mapdata.device.columns = Convert.ToInt32(field2);
                                if (field2 == "0")
                                {
                                    return null;
                                }
                            }
                            else if (field1 == "BCEQU")//  cols
                            {
                                //string str = "";
                                if (field2 == "")
                                {
                                    Bin bin = new Bin(mapdata.device.bintype);
                                    mapdata.binlist.Add(bin);
                                    continue;
                                }
                                string[] bincodes = field2.Split(' ');
                                if (bincodes.Length > 0)
                                {
                                    for (int i = 0; i < bincodes.Length; i++)
                                    {
                                        Bin bin = new Bin(mapdata.device.bintype);

                                        if (maptype == MAPTYPE.SINF_ASCII)
                                        {
                                            /// 0-9, A-Z
                                            // ascii code
                                            bin.shBinCode = (short)bincodes[i][0];
                                        }
                                        else if (maptype == MAPTYPE.SINF_HEX)
                                        {
                                            /// 00 - FF
                                            short shBin;
                                            short.TryParse(bincodes[i], System.Globalization.NumberStyles.HexNumber, null, out shBin);
                                            bin.shBinCode = shBin;
                                        }
                                        else if (maptype == MAPTYPE.SINF_DEC)
                                        {
                                            /// 000 - 999
                                            short shBin;
                                            short.TryParse(bincodes[i], System.Globalization.NumberStyles.Number, null, out shBin);
                                            bin.shBinCode = shBin;
                                        }
                                        //bin.bindescription = "NA";
                                        //bin.bincount = "0";
                                        //bin.binquality = "0";
                                        mapdata.binlist.Add(bin);
                                    }
                                }
                            }
                            else if (field1 == "REFPX")//  REFPX
                            {
                                refdeviceX = field2;
                            }
                            else if (field1 == "REFPY")//  REFPY
                            {
                                ReferenceDevice refdevice = new ReferenceDevice();

                                string RefDieX = refdeviceX;
                                string RefDieY = field2;
                                if (!String.IsNullOrEmpty(RefDieX) && !String.IsNullOrEmpty(RefDieY))
                                {
                                    refdevice.RefDieX = Convert.ToInt16(RefDieX);
                                    refdevice.RefDieY = Convert.ToInt16(RefDieY);
                                    // convert to mit zero based coordinate
                                    refdevice.RefDieX -= refStartCoor;
                                    refdevice.RefDieY -= refStartCoor;

                                    // to avoid -ve value
                                    if (refdevice.RefDieX < 0)
                                        refdevice.RefDieX = 0;

                                    if (refdevice.RefDieY < 0)
                                        refdevice.RefDieY = 0;

                                    mapdata.referencedevicelist.Add(refdevice);
                                }
                            }
                            else if (field1 == "DUTMS")//  DUTMS-mm
                            {
                                mapdata.device.dutms = field2;
                            }
                            else if (field1 == "XDIES")//  XDIES
                            {
                                mapdata.device.devicesizeX = Convert.ToDouble(field2);
                                if (field2 == "0")
                                {
                                    mapdata.device.devicesizeX = 0.0;
                                    // return false;
                                }
                            }
                            else if (field1 == "YDIES")//  YDIES
                            {
                                mapdata.device.devicesizeY = Convert.ToDouble(field2);
                                if (field2 == "0")
                                {
                                    mapdata.device.devicesizeY = 0.0;
                                    //  return false;
                                }
                            }
                            else if (field1 == "RowData")// all map data
                            {
                                string[] rowData = field2.Split('|');
                                List<short> shOneRowBinCode = new List<short>();
                                if (rowData[0] == "")
                                {
                                    return null;
                                }
                                if (maptype == MAPTYPE.SINF_ASCII)
                                {
                                    byte[] array = Encoding.ASCII.GetBytes(rowData[0]);
                                    mapdata.shortarraymap = array.ToList().Select(bc => Convert.ToInt16(bc)).ToList();
                                }
                                else
                                {
                                    string data = rowData[0].Trim();
                                    string[] arrData = data.Split(' ');

                                    /// decide decimal or Hex style
                                    NumberStyles style;
                                    if (maptype == MAPTYPE.SINF_DEC)
                                    {
                                        style = System.Globalization.NumberStyles.Number;
                                    }
                                    else 
                                    {
                                        style = System.Globalization.NumberStyles.HexNumber;
                                    }
                                    ///
                                    for (int j = 0; j < arrData.Length; j++)
                                    {
                                        short shBC = 0;
                       
                                        short binValue;
                                        if (short.TryParse(arrData[j], style, null, out binValue))
                                        {
                                            // proper number
                                            shBC = binValue;
                                        }
                                        else
                                        {
                                            // special char __,@@, ___,@@@ etc
                                            // TBA. remap special char to above 1000 range
                                            // need to revise  mit map file to handle integer type
                                            // FFFF bincode format
                                            short charASCIIcode = (short)arrData[j][0];
                                            shBC = (short)(_charOffset + charASCIIcode);
                                        }

                                        shOneRowBinCode.Add(shBC);
                                    }
                                }

                                mapdata.shortarraymap.AddRange(shOneRowBinCode);
                            }
                        }
                    }
                    else
                    {
                        /// just for monitoring number of empty line.. don't break as some map may have newline between RowData
                        iEmptyLineCnt++;
                        //if (iEmptyLineCnt > 5)
                        //{
                        //    iEmptyLineCnt = 0;
                        //    break;
                        //}
                    }
                } while (objReader.Peek() != -1);
                objReader.Close();
            }
            catch
            {
                return null;
            }

            if (bUseIndex0AsNullBin
                && mapdata.shortarraymap.Count > 0)
            {
                // define item0 as nullbin
                mapdata.device.nullbin = mapdata.shortarraymap[0];
            }
            //
            mapdata.device.originlocation = 2;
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
            double wafersize = 0;
            double diesizex = 0;
            double diesizey = 0;
            int rows = 0;
            int cols = 0;

            wafersize = mapdata.device.wafersize;
            diesizex = mapdata.device.devicesizeX;
            diesizey = mapdata.device.devicesizeY;

            rows = mapdata.device.rows;
            cols = mapdata.device.columns;

            if (wafersize > 0)
            {
                if ((wafersize < (diesizex * cols)) || (mapdata.device.devicesizeX == 0.0))
                {
                    diesizex = wafersize / cols;
                    mapdata.device.devicesizeX = diesizex;
                }
                if ((wafersize < (diesizey * rows)) || (mapdata.device.devicesizeY == 0.0))
                {
                    diesizey = wafersize / rows;
                    mapdata.device.devicesizeY = diesizey;
                }
            }
            // write to mit wafer map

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

            int binFormat = mapdata.device.bintype;// MitMap.BinFormatDict.FirstOrDefault(x => x.Value == mapdata.device.bintype).Key.ToString();

            //Write to Map file
            StreamWriter file = new StreamWriter(strFileName);

            string BinCode = "";
            for (int i = 0; i < mapdata.binlist.Count; i++)
            {
                if (maptype == MAPTYPE.SINF_DEC)
                {
                    /// 000 - 999
                    BinCode += String.Format("{0:D3} ", mapdata.binlist[i].shBinCode);
                }
                else if (maptype == MAPTYPE.SINF_HEX)
                {
                    /// 00 - FF
                    BinCode += String.Format("{0:X2} ", mapdata.binlist[i].shBinCode);
                }
                else if (maptype == MAPTYPE.SINF_ASCII)
                {
                    // 0-9, A-Z
                    BinCode += String.Format("{0} ", (char)mapdata.binlist[i].shBinCode);
                }
            }
            // remove leading trailing space
            BinCode = BinCode.Trim();
            ///

            string strRefX = "";
            string strRefY = "";
            for (int i = 0; i < mapdata.referencedevicelist.Count; i++)
            {
                // mit coordinate start with 0
                short refX = mapdata.referencedevicelist[i].RefDieX;
                short refY = mapdata.referencedevicelist[i].RefDieY;

                // to avoid exceed max value
                if (refX >= (short)cols)
                    refX = (short)(cols - 1);

                if (refY >= (short)rows)
                    refY = (short)(rows - 1);

                // convert to customer based coordinate
                refX += refStartCoor;
                refY += refStartCoor;

                strRefX = String.Format("{0},", refX);
                strRefY = String.Format("{0},", refY);
            }
            // remove last comma
            strRefX = strRefX.TrimEnd(',');
            strRefY = strRefY.TrimEnd(',');
            //
            file.WriteLine(String.Format("DEVICE:{0}", mapdata.devicename));
            file.WriteLine(String.Format("LOT:{0}", mapdata.device.lotid));
            file.WriteLine(String.Format("WAFER:{0}", mapdata.substrateid));
            
            // translate back to customer notch
            int notch = mapdata.NotchOrientation;
            foreach (var item in dictSINFToMitMapNotch)
            {
                if (item.Value == mapdata.NotchOrientation)
                {
                    notch = item.Key;
                    break;
                }
            }

            file.WriteLine(String.Format("FNLOC:{0}", notch));
            file.WriteLine(String.Format("ROWCT:{0}", mapdata.device.rows));
            file.WriteLine(String.Format("COLCT:{0}", mapdata.device.columns));
            file.WriteLine(String.Format("BCEQU:{0}", BinCode));
            file.WriteLine(String.Format("REFPX:{0}", strRefX));
            file.WriteLine(String.Format("REFPY:{0}", strRefY));
            file.WriteLine(String.Format("DUTMS:{0}", mapdata.device.dutms));
            file.WriteLine(String.Format("XDIES:{0:0.0000}", mapdata.device.devicesizeX));
            file.WriteLine(String.Format("YDIES:{0:0.0000}", mapdata.device.devicesizeY));

            for (int nRow = 0; nRow < mapdata.device.rows; nRow++)
            {
                string strdata = "";

                for (int nCol = 0; nCol < mapdata.device.columns; nCol++)
                {
                    short element = mapdata.shortarraymap[(nRow * mapdata.device.columns) + nCol];
                    if (maptype == MAPTYPE.SINF_DEC)
                    {
                        if (element > _charOffset)
                        {
                            // formulate '@' to "@@@" etc
                            // extract ascii code : minus 1000 offset
                            char asciiCode = (char)(element - _charOffset);

                            strdata += new String(asciiCode, 3) + " ";
                        }
                        else
                        {
                            strdata += String.Format("{0:D3} ", element);
                        }
                    }
                    else if (maptype == MAPTYPE.SINF_HEX)
                    {
                        if (element > _charOffset)
                        {
                            // formulate '@' to "@@" etc
                            // extract ascii code : minus 1000 offset
                            char asciiCode = (char)(element - _charOffset);

                            strdata += new String(asciiCode, 2) + " ";
                        }
                        else
                        {
                            strdata += String.Format("{0:X2} ", element);
                        }
                    }
                    else
                    {
                        strdata += (char)element;
                    }
                }
                // Remove last space (not applicable for ASCII map)
                if (maptype == MAPTYPE.SINF_DEC
                    || maptype == MAPTYPE.SINF_HEX)
                {
                    strdata = strdata.TrimEnd(' ');
                }
                // write a line to file
                file.WriteLine(String.Format("RowData:{0}", strdata));
            }

            file.Flush();
            file.Close();

            return true;
        }

        #endregion Public Functions

        /// <summary>
        /// SetMapType
        /// </summary>
        /// <param name="strmaptype"></param>
        private void SetMapType(string strmaptype)
        {
            if (strmaptype == "SINF_ASCII")
            {
                maptype = MAPTYPE.SINF_ASCII;
            }
            else if (strmaptype == "SINF_HEX")
            {
                maptype = MAPTYPE.SINF_HEX;
            }
            else
            {
                maptype = MAPTYPE.SINF_DEC;
            }
            m_strMapType = strmaptype;
        }
    }
}