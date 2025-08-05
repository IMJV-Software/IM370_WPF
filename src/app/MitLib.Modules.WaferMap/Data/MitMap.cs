// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MitMap.cs" company="MIT">
//
// </copyright>
// <summary>
//   The MitMap.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.WaferMap.Data
{
    using FlatBuffers;
    using Infrastructure.IniFile;
    using Interfaces;
    using MitLib.Infrastructure.Logging;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Globalization;
    using System.IO;
    using Utility.IniFiles;
    using Ude;

    [Export]
    public class MitMap
    {
        #region Fields

        public static string MitMapExt = ".fbm";
        private static readonly ILogger log = LogManager.GetLogger<MitMap>();
        private static IMapDataService m_mapDataService;
        private static IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
        // enable this for auto-detect file encoding
        private static readonly bool _autoDetectFileEncoding = false;  

        public const string BinAscii = "ASCII";
        public const string BinHex = "HexaDecimal";
        public const string BinDec = "Decimal";
        public const string BinInteger = "Integer";
        public static Dictionary<int, string> BinFormatDict = new Dictionary<int, string> { { 1, BinAscii }, { 2, BinHex }, { 3, BinDec }, { 4, BinInteger } };

        #endregion Fields

        [ImportingConstructor]
        public MitMap(IMapDataService serv)
        {
            m_mapDataService = serv;
        }

        #region static

        public static bool WriteMapDataToMapFile(string strFileName, MapData mapdata)
        {
            bool bMapFBEnable = configIni.GetBool("Wafer Map", "Mit FB Map Enable", "TRUE", true);
            bool bLegacyMap = configIni.GetBool("Wafer Map", "Mit Legacy Map", "No");

            string mapfile = strFileName.Substring(0, strFileName.LastIndexOf('.'));

            if (bMapFBEnable)
            {
                MitFbMap fbmap = new MitFbMap();

                if (!fbmap.CreateFBMap(mapfile + ".fbm", mapdata))
                    return false;
            }

            if (bLegacyMap)
            {
                // generate legacy map
                if (!WriteMapDataToMITMapFile(mapfile + ".map", mapdata))
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Create the MIT Wafer Map
        /// </summary>
        /// <returns></returns>
        public static bool WriteMapDataToMITMapFile(string strFileName, MapData mapdata, short nullBinCode = 0xFF)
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
                if (wafersize < (diesizex * cols))
                {
                    diesizex = wafersize / cols;
                    mapdata.device.devicesizeX = diesizex;
                }
                if (wafersize < (diesizey * rows))
                {
                    diesizey = wafersize / rows;
                    mapdata.device.devicesizeY = diesizey;
                }
            }
            // write to mit wafer map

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

            string MapIdType = "2";
            if (mapdata.device.maptype != 1)
            {
                MapIdType = "1";
            }

            //Write to Map file
            StreamWriter file = new StreamWriter(strFileName);

            file.WriteLine(String.Format("Map Data Text File Name = {0}", strFileName));
            file.WriteLine("");
            file.WriteLine(String.Format("WAFER_FAB         = {0}", mapdata.substrateid));
            file.WriteLine(String.Format("FAB_CODE          =  "));
            file.WriteLine(String.Format("INT_CODE          =  "));
            file.WriteLine(String.Format("LOT_NUM           = {0}", mapdata.device.lotid));
            file.WriteLine(String.Format("DEVICE            =  "));
            file.WriteLine(String.Format("DEVICE_ID         = {0}", mapdata.devicename));
            file.WriteLine(String.Format("LAYOUT            =  "));
            file.WriteLine(String.Format("SCRIB_ID          =  "));
            file.WriteLine(String.Format("SCRIB_LOT         =  "));
            file.WriteLine(String.Format("WAFER_NUM         = {0}", mapdata.mapname));
            file.WriteLine(String.Format("MAP_IDTYPE        = {0}", MapIdType));

            file.WriteLine(String.Format("REFCHIP_NO        = {0} ", mapdata.referencedevicelist.Count));
            string strRef = "";
            for (int i = 0; i < mapdata.referencedevicelist.Count; i++)
            {
                strRef = String.Format("{0},{1};", mapdata.referencedevicelist[i].RefDieX, mapdata.referencedevicelist[i].RefDieY);
            }
            // remove last semicolon
            strRef = strRef.TrimEnd(';');
            //
            file.WriteLine(String.Format("REFCHIP_XYLOC     = {0}", strRef));
            file.WriteLine(String.Format("REFCHIP_DIR       = {0}", mapdata.device.originlocation));
            file.WriteLine(String.Format("ROT_ANGLE         = {0}", mapdata.NotchOrientation));
            file.WriteLine(String.Format("MAX ROW/COL       = {0},{1}", mapdata.device.rows, mapdata.device.columns));
            file.WriteLine(String.Format("START_XYLOC       = {0},{1}", mapdata.statLoc.StartDieX, mapdata.statLoc.StartDieY));
            file.WriteLine(String.Format("PRDIE_COUNT       = 0"));
            file.WriteLine(String.Format("DUTMS             = {0}", mapdata.device.dutms));
            file.WriteLine(String.Format("X_SIZE            = {0}", mapdata.device.devicesizeX));
            file.WriteLine(String.Format("Y_SIZE            = {0}", mapdata.device.devicesizeY));
            file.WriteLine(String.Format("BINCODE_FORMAT    = {0}", mapdata.device.bintype));
            file.WriteLine(String.Format(""));

            file.WriteLine(String.Format("Bin Configuration File:"));
            file.WriteLine(String.Format("----------------------"));
            int binFormat = mapdata.device.bintype;
            string BinCode = "";
            for (int i = 0; i < mapdata.binlist.Count; i++)
            {
                BinCode += String.Format("{0} ", GetStrBincodeWithBinFormat(mapdata.binlist[i].shBinCode, mapdata.device.bintype));
            }
            // trim leading trailing space
            BinCode = BinCode.Trim();
            //
            file.WriteLine(String.Format("BINCODE_EQU = {0}", BinCode));

            file.WriteLine(String.Format("NULLBINCODE = {0}", GetStrBincodeWithBinFormat(mapdata.device.nullbin, mapdata.device.bintype)));
            //
            for (int i = 0; i < mapdata.binlist.Count; i++)
            {
                string line;
                if (mapdata.binlist[i].bincount != string.Empty && mapdata.binlist[i].binquality != string.Empty)
                    line = String.Format("BIN_QUALITY = {0},{1},{2}", mapdata.binlist[i].strBinCode, mapdata.binlist[i].bincount, mapdata.binlist[i].binquality);
                else if (mapdata.binlist[i].binquality != string.Empty)
                    line = String.Format("BIN_QUALITY = {0},{1}", mapdata.binlist[i].strBinCode, mapdata.binlist[i].binquality);
                else
                    line = String.Format("BIN_QUALITY = {0}", mapdata.binlist[i].strBinCode);
                file.WriteLine(line);
            }
            file.WriteLine("");
            file.WriteLine("WAFER_DATA:");
            file.WriteLine("----------");

            short[] sdata = mapdata.shortarraymap.ToArray();
            if (sdata.Length != (cols * rows))
            {
                return false;
            }
            for (int i = 0; i < rows; i++)
            {
                string strTemp = "";
                for (int j = 0; j < cols; j++)
                {
                    if (binFormat == 2)
                    {
                        var data = sdata[(int)(i * cols) + j];
                        strTemp += String.Format("{0:X2} ", data);
                    }
                    else if (binFormat == 3)
                    {
                        // decimal
                        var data = sdata[(int)(i * cols) + j];
                        strTemp += String.Format("{0:D3} ", data);
                    }
                    else if (binFormat == 4)
                    {
                        // hex Integer
                        var data = sdata[(int)(i * cols) + j];
                        strTemp += String.Format("{0:X4} ", data);
                    }
                    else
                    {
                        strTemp += String.Format("{0}", (char)sdata[(int)(i * cols) + j]);
                    }
                }
                //
                if (binFormat > 1)
                {
                    // ASCII format have space for bincode. don't trim
                    strTemp = strTemp.TrimEnd(' ');
                }
                //
                file.WriteLine(String.Format("{0}| {1}", strTemp, i));
            }

            string astr = "";
            int iColumn;
            iColumn = mapdata.device.columns;

            for (int i = 0; i < iColumn; i++)
            {
                if (i == 0)
                {
                    if (binFormat == 1)
                    {
                        astr = "0";
                    }
                    else if (binFormat == 2)
                    {
                        astr = "00";
                    }
                    else if (binFormat == 4)
                    {
                        astr = "0000";
                    }
                    else
                    {
                        astr = "000";
                    }
                }
                else if (i == 5)
                {
                    if (binFormat == 1)
                    {
                        astr += "5";
                    }
                    else if (binFormat == 2)
                    {
                        astr += " 05";
                    }
                    else if (binFormat == 4)
                    {
                        astr += " 0005";
                    }
                    else
                    {
                        astr += " 005";
                    }
                }
                else if (i % 5 == 0)
                {
                    if (binFormat == 1)
                    {
                        astr += "+";
                    }
                    else if (binFormat == 2)
                    {
                        astr += " ++";
                    }
                    else if (binFormat == 4)
                    {
                        astr += " ++++";
                    }
                    else
                    {
                        astr += " +++";
                    }
                }
                else
                {
                    if (binFormat == 1)
                    {
                        astr += "-";
                    }
                    else if (binFormat == 2)
                    {
                        astr += " --";
                    }
                    else if (binFormat == 4)
                    {
                        astr += " ----";
                    }
                    else
                    {
                        astr += " ---";
                    }
                }
            }
            file.WriteLine(astr);
            file.Flush();
            file.Close();

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="strFileName"></param>
        /// <returns></returns>
        public static MapData ReadMITWaferMap(string strFileName)
        {
            string ext = Path.GetExtension(strFileName);
            bool bMapFBEnable = configIni.GetBool("Wafer Map", "Mit FB Map Enable", "TRUE", true);
            if (ext == ".fbm")
            {
                MapData mapdata = new MapData();
                MitFbMap fbmap = new MitFbMap();
                bool breturn = fbmap.ReadFBMap(strFileName, out mapdata);

                return mapdata;
            }
            else
            {
                return ReadMITFormatWaferMap(strFileName);
            }
        }

        /// <summary>
        /// This routine is for auto-detect File Encoding
        /// for proper data extraction
        /// </summary>
        /// <param name="srcFile"></param>
        /// <returns></returns>
        public static System.Text.Encoding GetFileEncoding(string srcFile)
        {
            //// *** Use Default of Encoding.Default (Ansi CodePage)
            System.Text.Encoding enc = System.Text.Encoding.Default;

            if (!_autoDetectFileEncoding)
            {
                // tentatively disable as detection will take very long for big file
                // need this feature if UTF-8 file have charset > 127
                return enc;
            }

            using (FileStream fs = File.OpenRead(srcFile))
            {
                ICharsetDetector cdet = new CharsetDetector();
                cdet.Feed(fs);
                cdet.DataEnd();
                if (cdet.Charset != null)
                {
                    enc = System.Text.Encoding.GetEncoding(cdet.Charset);
                    Console.WriteLine("Charset: {0}, confidence: {1}",
                         cdet.Charset, cdet.Confidence);
                }
                else
                {
                    Console.WriteLine("Detection failed.");
                }
            }
            //
            return enc;
        }

        /// <summary>
        /// ReadMITWaferMap
        /// </summary>
        /// <param name="strFileName"></param>
        /// <returns></returns>
        public static MapData ReadMITFormatWaferMap(string strFileName)
        {
            MapData mapdata = new MapData();

            System.Text.Encoding enc = GetFileEncoding(strFileName);

            StreamReader objReader = new StreamReader(strFileName, enc, true);
            string textLine = string.Empty;
            string[] splitLine;
            int iEmptyLineCnt = 0;
            bool bWaferdata = false;
            int numRefDie = 0;

            try
            {
                do
                {
                    textLine = objReader.ReadLine();

                    if (!string.IsNullOrEmpty(textLine))
                    {
                        iEmptyLineCnt = 0;
                        string field2 = "";
                        splitLine = textLine.Split('=');
                        if (splitLine.Length > 1)
                        {
                            field2 = splitLine[1].Trim();
                        }
                        if (splitLine[0].Trim() == "WAFER_FAB")
                        {
                            mapdata.substrateid = field2;
                            continue;
                        }
                        else if (splitLine[0].Trim() == "LOT_NUM")
                        {
                            mapdata.device.lotid = field2;
                            continue;
                        }
                        else if (splitLine[0].Trim() == "DEVICE_ID")
                        {
                            mapdata.devicename = field2;
                            continue;
                        }
                        else if (splitLine[0].Trim() == "MAX ROW/COL")
                        {
                            mapdata.device.rows = Convert.ToInt32(field2.Split(',')[0]);
                            mapdata.device.columns = Convert.ToInt32(field2.Split(',')[1]);
                            continue;
                        }
                        //FORMAT is prior to NULLBINCODE in MIT map format by default, so nullbin will be converted with correct format value.
                        else if (splitLine[0].Trim() == "BINCODE_FORMAT")
                        {
                            if (field2 == "")
                            {
                                mapdata.device.bintype = 1;
                            }
                            else
                            {
                                short idata = Convert.ToInt16(field2);
                                mapdata.device.bintype = idata;
                            }
                            continue;
                        }
                        else if (splitLine[0].Trim() == "NULLBINCODE")
                        {
                            if (string.IsNullOrEmpty(field2))
                                field2 = "";
                            if (field2 != "")
                            {
                                mapdata.device.nullbin = GetBinCodeWithBinFormat(field2, mapdata.device.bintype);
                            }

                            continue;
                        }
                        else if (splitLine[0].Trim() == "BIN_QUALITY")
                        {
                            if (string.IsNullOrEmpty(field2))
                                field2 = "";
                            string[] strarray = field2.Split(',');
                            Bin bin = new Bin(mapdata.device.bintype);
                            if (strarray.Length == 3)
                            {
                                bin.strBinCode = strarray[0];
                                bin.bincount = strarray[1];
                                bin.binquality = strarray[2];
                                mapdata.binlist.Add(bin);
                            }
                            else if (strarray.Length == 2)
                            {
                                bin.strBinCode = strarray[0];
                                bin.bincount = strarray[1];
                                mapdata.binlist.Add(bin);
                            }
                            else if (strarray.Length == 1)
                            {
                                bin.strBinCode = strarray[0];
                                mapdata.binlist.Add(bin);
                            }

                            continue;
                        }
                        else if (splitLine[0].Trim() == "DUTMS")
                        {
                            mapdata.device.dutms = field2;

                            continue;
                        }
                        else if (splitLine[0].Trim() == "X_SIZE")
                        {
                            if (field2 != "")
                            {
                                mapdata.device.devicesizeX = Convert.ToDouble(field2);
                            }
                            continue;
                        }
                        else if (splitLine[0].Trim() == "Y_SIZE")
                        {
                            if (field2 != "")
                            {
                                mapdata.device.devicesizeY = Convert.ToDouble(field2);
                            }

                            continue;
                        }
                        else if (splitLine[0].Trim() == "ROT_ANGLE")
                        {
                            mapdata.NotchOrientation = Convert.ToInt16(field2);
                            continue;
                        }
                        else if (splitLine[0].Trim() == "MAP_IDTYPE")
                        {
                            mapdata.device.maptype = Convert.ToInt16(field2);
                            continue;
                        }
                        else if (splitLine[0].Trim() == "REFCHIP_DIR")
                        {
                            if (field2 != "")
                            {
                                mapdata.device.originlocation = Convert.ToInt16(field2);
                            }
                            continue;
                        }
                        else if (splitLine[0].Trim() == "REFCHIP_NO")
                        {
                            if (field2 != "")
                            {
                                numRefDie = Convert.ToInt32(field2);
                            }
                            continue;
                        }
                        else if (splitLine[0].Trim() == "REFCHIP_XYLOC")
                        {
                            string[] refXYs = field2.Split(';');
                            int count = Math.Min(numRefDie, refXYs.Length);
                            for (int i = 0; i < count; i++)
                            {
                                short valshort = 0;
                                short valdefault = 0;
                                ReferenceDevice refdata = new ReferenceDevice();
                                refdata.RefDieX = ((short.TryParse(refXYs[i].Split(',')[0], out valshort)) ? valshort : valdefault);// x data is col data
                                refdata.RefDieY = ((short.TryParse(refXYs[i].Split(',')[1], out valshort)) ? valshort : valdefault);// y data is row data
                                mapdata.referencedevicelist.Add(refdata);
                            }
                            continue;
                        }
                        else if (splitLine[0].Trim() == "START_XYLOC")
                        {
                            short valshort = 0;
                            short defaultshort = 0;
                            if (field2 != "")
                            {
                                mapdata.statLoc.StartDieX = short.TryParse(field2.Split(',')[0], out valshort) ? valshort : defaultshort;
                                mapdata.statLoc.StartDieY = short.TryParse(field2.Split(',')[1], out valshort) ? valshort : defaultshort;
                            }
                            else
                            {
                                mapdata.statLoc.StartDieX = defaultshort;
                                mapdata.statLoc.StartDieY = defaultshort;
                            }

                            continue;
                        }
                        if (textLine == "WAFER_DATA:")
                        {
                            bWaferdata = true;
                            continue;
                        }
                        if (textLine == "----------")
                        {
                            continue;
                        }
                        if (bWaferdata)
                        {
                            splitLine = textLine.Split('|');
                            if (splitLine.Length > 1)
                            {
                                List<short> shBinCodes = GetRowBinList(splitLine[0], mapdata.device.columns, mapdata.device.bintype);
                                mapdata.shortarraymap.AddRange(shBinCodes);
                            }
                        }
                        else
                        {
                            continue;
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
                if (mapdata.shortarraymap.Count != mapdata.device.rows * mapdata.device.columns)
                {
                    return null;
                }
                return mapdata;
            }
            catch (Exception ex)
            {
                log.ErrorFormat("ReadMITWaferMap exception: " + ex.ToString());

                return null;
            }
        }

        /// <summary>
        /// Get short type BinCode data based on bin format
        /// </summary>
        /// <param name="NullBinCode"></param>
        /// <param name="binformat"></param>
        /// <returns></returns>
        private static short GetBinCodeWithBinFormat(string NullBinCode, int binformat)
        {
            short shNull = 0;
            if (!string.IsNullOrEmpty(NullBinCode))
            {
                if (binformat == 1)
                {
                    shNull = (short)Convert.ToChar(NullBinCode);
                }
                else if (binformat == 2)
                {
                    if (!short.TryParse(NullBinCode, System.Globalization.NumberStyles.HexNumber, null, out shNull))
                    {
                        // force to 0 if error
                        shNull = 0;
                    }

                }
                else if (binformat == 4) // Hex Integer
                {
                    if (!short.TryParse(NullBinCode, System.Globalization.NumberStyles.HexNumber, null, out shNull))
                    {
                        // force to 0 if error
                        shNull = 0;
                    }

                }
                else
                {
                    if (!short.TryParse(NullBinCode, System.Globalization.NumberStyles.Number, null, out shNull))
                    {
                        // force to 0 if error
                        shNull = 0;
                    }

                }
            }
            //
            return shNull;
        }

        /// <summary>
        /// translate bincode to printable ascii format
        /// </summary>
        /// <param name="bincode"></param>
        /// <param name="binformat"></param>
        /// <returns></returns>
        private static string GetStrBincodeWithBinFormat(short bincode, int binformat)
        {
            string strBinCode = string.Empty;
            if (binformat == 1)
            {
                strBinCode = Convert.ToChar(bincode).ToString();
            }
            else if (binformat == 2)  // hex
            {
                strBinCode = String.Format("{0:X2}", bincode);
            }
            else if (binformat == 4)  // hex Integer
            {
                strBinCode = String.Format("{0:X4}", bincode);
            }
            else
            {
                strBinCode = bincode.ToString();
            }

            return strBinCode;
        }

        /// <summary>
        /// decode matrix bincode
        /// </summary>
        /// <param name="rowdata"></param>
        /// <param name="cols"></param>
        /// <param name="binformat"></param>
        /// <returns></returns>
        private static List<short> GetRowBinList(string rowdata, int cols, int binformat)
        {
            List<short> rowbinlist = new List<short>();
            short iBin;
            for (int x = 0; x < cols; x++)
            {
                iBin = 0;

                if (binformat == 1)
                {
                    rowbinlist.Add(Convert.ToInt16(rowdata.Substring(x, 1)[0]));
                }
                else if (binformat == 2)
                {
                    short.TryParse(rowdata.Substring(x * 3, 2), System.Globalization.NumberStyles.HexNumber, null, out iBin);
                    rowbinlist.Add(iBin);
                }
                else if (binformat == 4) // Hex Integer
                {
                    // Integer FFFF
                    short.TryParse(rowdata.Substring(x * 5, 4), System.Globalization.NumberStyles.HexNumber, null, out iBin);
                    rowbinlist.Add(iBin);
                }
                else
                {
                    short.TryParse(rowdata.Substring(x * 4, 3), out iBin);
                    rowbinlist.Add(iBin);
                }
            }
            return rowbinlist;
        }

        #endregion static
    }
}