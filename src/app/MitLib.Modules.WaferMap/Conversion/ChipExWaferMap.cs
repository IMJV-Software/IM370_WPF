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

    public class ChipExWaferMap : WaferMapBase
    {
        #region Constructors and Destructors

        // customer deg vs Mit Degree matching
        Dictionary<string, int> dictFlatString = new Dictionary<string,int>
            { 
              { "Down", 0},
              { "Right", 270},
              { "Up", 180},
              { "Left", 90},
              // base on telecon 1Au19, ChipEx 180Deg == Down == Mit 0 degree
              // no info for 90/270, assume CW order
              { "180 Degree", 0},   //
              { "90 Degree", 270},
              { "0 Degree", 180},
              { "270 Degree", 90}

            };

        const string BACKUP_PATH = @"D:\machine\Temp\";

        enum MAP_TYPE
        {
            MAP_TYPE_UNKNOWN,
            MAP_TYPE01,
            MAP_TYPE02,
        }

        public ChipExWaferMap()
        {
            Extension = ".txt";
        }
        #endregion Constructors and Destructors

        /// <summary>
        /// ChipExWaferMap map for C340
        ///  
        /// </summary>
        /// <param name="strFileName"></param>
        /// <param name="_mapdata"></param>
        /// <returns></returns>
        /// 
        public override MapData ReadCustomerMap(string fileName)
        {
            MAP_TYPE mapFmt = DecodeMapType(fileName);

            MapData mapdata = null;

            switch (mapFmt)
            {
                case MAP_TYPE.MAP_TYPE01:
                    mapdata = ReadType01Map(fileName);
                    break;

                case MAP_TYPE.MAP_TYPE02:
                    mapdata = ReadType02Map(fileName);
                    break;
            }

            return mapdata;
        }

        /// <summary>
        ///File : FT053.txt
        /// 
        /// ----------------------------------------------------------------------------------------------------
        ///.........................................1111111A11115..........................................
        ///.....................................11A111111111111111111......................................
        ///..................................111111111111111A11A11111111...................................
        ///................................11111111111111111111111111111111................................
        ///..............................A11111111111111111111111111111111111..............................
        ///............................11111111A1111111111111111111111111111111............................
        ///..........................11111111111111111111111111A11111111111h111A...........................
        ///..........................11111111111111111111111A11111111A11111111111..........................
        ///..........................1A1A111111111111111111111111A1111111111111111A........................
        ///..........................11111111A1111111111A11111A1111111111111111111111......................
        ///
        /// ============ Wafer Information () ==============
        /// Device: FT053-8-4-01    
        /// Lot NO: MP19060343        
        /// Slot NO: 1
        /// Wafer ID: RHATM13-A1           
        /// Operator: 1404001
        /// Wafer Size: 8 inch
        /// Flat Dir: Down
        /// Wafer Test Start  Time: 20190706 01:13:00
        /// Wafer Test Finish Time: 20190706 05:09:00
        /// Wafer Load Time: 20190706 01:11:00
        /// Wafer Unload Time: 20190706 05:09:00
        /// Wafer Combination Time: 2019/07/07 15:43:20
        /// Wafer Row Number: 259
        /// Wafer Column Number: 169
        /// Total Test Die: 34355
        /// Pass Die: 34125
        /// Fail Die: 192
        /// Para Die: 3
        /// Yield: 99.331%
        /// ----------------------------------------------------------------------------------------------------
        /// 
        /// ..some Wafer Information () don't have row/col 
        /// .. also use Flat Dir "180 Degree" instead of "Down"
        /// ============ Wafer Information () ===========
        ///  Device: PS017-8-1-01    
        ///  Lot NO: NP17110308.A        
        ///  Slot NO: 3
        ///  Wafer ID: 3SVP39055.1 11       
        ///  Operator: 1404001
        ///  Wafer Size: 8 inch 
        ///  Flat Dir: 180 Degree 
        ///  Wafer Test Start Time: 20481211 15:53:00
        ///  Wafer Test Finish Time: 20481211 16:30:00
        ///  Wafer Load Time: 20481211 15:51:00
        ///  Wafer Unload Time: 20481211 16:30:00
        ///  Total test die: 8376
        ///  Pass Die: 8220
        ///  Fail Die: 156
        ///  Yield: 98.14
        ///  
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        private MapData ReadType01Map(string fileName)
        {
            int cols = 0;
            int rows = 0;
            int row1Cols = 0;
            //read from .imp file
            var mapdata = new MapData();
            StreamReader objReader = new StreamReader(fileName, System.Text.Encoding.Default);  // !! MUST use Default encoding for proper decode bincode > 127 !!
            string textLine = String.Empty;

            bool bStartWaferInfo = false;

            try
            {
                do
                {
                    textLine = objReader.ReadLine();
                    if (String.IsNullOrEmpty(textLine))
                    {
                        // skip empty line
                        continue;
                    }
                    else if (textLine.Contains("Wafer Information ()"))
                    {
                        bStartWaferInfo = true;
                    }
                    else if (bStartWaferInfo)
                    {
                        string[] splitLine;

                        if (textLine.Contains("Device"))
                        {
                            splitLine = textLine.Split(':');
                            mapdata.devicename = splitLine[1].Trim();
                        }
                        else if (textLine.Contains("Lot NO"))
                        {
                            splitLine = textLine.Split(':');
                            mapdata.device.lotid = splitLine[1].Trim();
                        }
                        else if (textLine.Contains("Wafer ID"))
                        {
                            splitLine = textLine.Split(':');
                            char[] trimNullSpace = { '\0', ' ', '\r', '\n' };
                            mapdata.mapname = splitLine[1].Trim(trimNullSpace);
                        }
                        else if (textLine.Contains("Flat Dir"))
                        {
                            splitLine = textLine.Split(':');

                            int intValue = 0;
                            if (!dictFlatString.TryGetValue(splitLine[1].Trim(), out intValue))
                            {
                                intValue = 0;
                            }

                            mapdata.NotchOrientation = intValue;

                        }
                        else if (textLine.Contains("Wafer Row Number"))
                        {
                            splitLine = textLine.Split(':');
                            mapdata.device.rows = Convert.ToInt32(splitLine[1].Trim());
                        }
                        else if (textLine.Contains("Wafer Column Number"))
                        {
                            splitLine = textLine.Split(':');
                            mapdata.device.columns = Convert.ToInt32(splitLine[1].Trim());

                            // Stop reading after getting the column number
                            break;
                        }
                    }
                    else
                    {
                        // Decode matrix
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
                    }

                } while (objReader.Peek() != -1);
                objReader.Close();
            }
            catch
            {
                return null;
            }

            // some customer map --- Wafer Information () --- don't have row/col information
            // thus, always use row/col decoded via map matrix
            mapdata.device.rows = rows;
            mapdata.device.columns = cols;

            // to be review as customer map don't have dieX & dieY info
            if (PkgMapData != null)
            {
                // use loaded pkg info
                mapdata.device.devicesizeX = PkgMapData.device.devicesizeX;
                mapdata.device.devicesizeY = PkgMapData.device.devicesizeY;

                if (PkgMapData.NotchOrientation > 0)
                    mapdata.NotchOrientation = PkgMapData.NotchOrientation;

            }
            else
            {
                // set some value for viewer to generate ui
                mapdata.device.devicesizeX = 0.8;
                mapdata.device.devicesizeY = 0.8;
            }

            mapdata.device.bintype = 2;
            mapdata.device.originlocation = 0;
            // use (0,0) corner die as null code to avoid using edge as non-pick die for alignment
            if (mapdata.shortarraymap.Count > 0)
            {
                mapdata.device.nullbin = mapdata.shortarraymap[0];
            }
            //
            BackupOriginalFile(fileName);
            //
            return mapdata;
        }

        /// <summary>
        /// 
        /// lot number  =   TC1747H1F
        /// bin=0   2096
        /// bin=1   2096
        /// bin=2   0
        /// bin=3   0
        /// bin=4   0
        /// bin=5   0
        /// bin=6   0
        /// bin=7   0
        /// bin=8   0
        /// bin=9   0
        /// bin=10   0
        /// bin=11   0
        /// bin=12   0
        /// bin=13   0
        /// bin=14   0
        /// bin=15   0
        /// .............................................................................
        /// ................................................................................................
        /// .........................................R10101010101010101.....................................
        /// ....................................1010101010101010101010101010................................
        /// .................................0101010101010101010101010101010101.............................
        /// ..............................1010101010101010101010101010101010101010..........................
        /// ...........................0101010101010101010101010101010101010101010101.......................
        /// .........................10101010101010101010101010101010101010101010101010.....................
        /// ........................0101010101010101010101010101010101010101010101010101....................
        /// ......................10101010101010101010101010101010101010101010101010101010..................
        /// 
        /// ........................1010101010101010101010101010101010101010101010101010....................
        /// .........................01010101010101010101010101010101010101010101010101.....................
        /// ...........................1010101010101010101010101010101010101010101010.......................
        /// ..............................0101010101010101010101010101010101010101..........................
        /// .................................1010101010101010101010101010101010.............................
        /// ....................................0101010101010101010101010101................................
        /// .........................................101010101010101010.....................................
        /// ................................................................................................
        /// ................................................................................................
        /// ................................................................................................
        /// ................................................................................................
        /// ................................................................................................
        /// ................................................................................................
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        private MapData ReadType02Map(string fileName)
        {
            int cols = 0;
            int rows = 0;
            int row1Cols = 0;
            //read from .imp file
            var mapdata = new MapData();
            StreamReader objReader = new StreamReader(fileName, System.Text.Encoding.Default);  // !! MUST use Default encoding for proper decode bincode > 127 !!
            string textLine = String.Empty;

            List<short> mapMatrix = new List<short>();

            try
            {
                do
                {
                    textLine = objReader.ReadLine();
                    if (String.IsNullOrEmpty(textLine))
                    {
                        // skip empty line
                        continue;
                    }
                    else if (textLine.Contains("lot number"))
                    {
                        string[] splitLine;
                        splitLine = textLine.Split('=');
                        mapdata.device.lotid = splitLine[1].Trim();
                    }
                    else if (textLine.Contains("bin="))
                    {
                        // skip
                        continue;
                    }
                    else
                    {
                        if (IsAllDots(textLine))
                        {
                            // skip all dots row
                            continue;
                        }
                        // Decode matrix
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
                            mapMatrix.Add((short)bin);
                        }
                    }

                } while (objReader.Peek() != -1);
                objReader.Close();
            }
            catch
            {
                return null;
            }

            ///////////////////////////
            // crop left & right dots
            #region crop left & right dots
            int startRow = (int)(rows * 0.25);
            int endRow = (int)(rows * 0.75);
            SortedSet<short> leftDots = new SortedSet<short>();
            SortedSet<short> rightDots = new SortedSet<short>();

            /// scan for left & right dot counts
            /// store in sorted set to find the least count
            for (int row = startRow; row < endRow; row++)
            {
                ///
                short dotCnt = 0;
                for (int col = 0; col < cols * 0.25; col++)
                {
                    if (mapMatrix[(row * cols) + col] != '.')
                    {
                        break;
                    }

                    dotCnt++;
                }
                leftDots.Add(dotCnt);

                ///
                dotCnt = 0;
                for (int col = cols-1; col > cols * 0.75; col--)
                {
                    if (mapMatrix[(row * cols) + col] != '.')
                    {
                        break;
                    }

                    dotCnt++;
                }
                rightDots.Add(dotCnt);
            }
            // use lowest count for cropping
            short leftOffset = leftDots.Min;
            short rightOffset = rightDots.Min;

            for (int row = 0; row < rows; row++)
            {
                for (int col = leftOffset; col < cols - rightOffset; col++)
                {
                    mapdata.shortarraymap.Add(mapMatrix[(row * cols) + col]);
                }
            }

            // reduce cropped cols
            cols -= (leftOffset + rightOffset);
            //
            #endregion crop left & right dots
            // use row/col decoded via map matrix
            mapdata.device.rows = rows;
            mapdata.device.columns = cols;

            // to be review as customer map don't have dieX & dieY info
            if (PkgMapData != null)
            {
                // use loaded pkg info
                mapdata.device.devicesizeX = PkgMapData.device.devicesizeX;
                mapdata.device.devicesizeY = PkgMapData.device.devicesizeY;

                if (PkgMapData.NotchOrientation > 0)
                    mapdata.NotchOrientation = PkgMapData.NotchOrientation;

            }
            else
            {
                // set some value for viewer to generate ui
                mapdata.device.devicesizeX = 0.8;
                mapdata.device.devicesizeY = 0.8;
            }

            mapdata.device.bintype = 2;
            mapdata.device.originlocation = 0;
            // use (0,0) corner die as null code to avoid using edge as non-pick die for alignment
            if (mapdata.shortarraymap.Count > 0)
            {
                mapdata.device.nullbin = mapdata.shortarraymap[0];
            }
            // reconstruct using basic info
            //BackupOriginalFile(fileName);
            //
            return mapdata;
        }

        /// <summary>
        /// check all dots
        /// </summary>
        /// <param name="line"></param>
        /// <returns></returns>
        private bool IsAllDots(string line)
        {
            int count = 0;
            foreach (char item in line)
            {
                if (item == '.')
                {
                    count++;
                }
            }

            return (count == line.Length);
        }
        /// <summary>
        /// CreateCustomerMap
        /// </summary>
        /// <param name="strFileName"></param>
        /// <param name="_mapdata"></param>
        /// <returns></returns>
        public override bool CreateCustomerMap(string strFileName, MapData _mapdata)
        {
            // output to mit format (map)
            //return MitMap.WriteMapDataToMapFile(strFileName, _mapdata);

            int rows = 0;
            int cols = 0;

            rows = _mapdata.device.rows;
            cols = _mapdata.device.columns;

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
            for (int nRow = 0; nRow < _mapdata.device.rows; nRow++)
            {
                string oneLine = "";

                for (int nCol = 0; nCol < _mapdata.device.columns; nCol++)
                {
                    oneLine += Convert.ToChar(_mapdata.shortarraymap[(nRow * _mapdata.device.columns) + nCol]);
                }
                // write a line to file
                file.WriteLine(oneLine);
            }

            // To be review for this update
            /// ============ Wafer Information () ===========
            ///  Device: PS017-8-1-01    
            ///  Lot NO: NP17110308.A        
            ///  Slot NO: 3
            ///  Wafer ID: 3SVP39055.1 11       
            ///  Operator: 1404001
            ///  Wafer Size: 8 inch 
            ///  Flat Dir: 180 Degree 
            ///  Wafer Test Start Time: 20481211 15:53:00
            ///  Wafer Test Finish Time: 20481211 16:30:00
            ///  Wafer Load Time: 20481211 15:51:00
            ///  Wafer Unload Time: 20481211 16:30:00
            ///  Total test die: 8376
            ///  Pass Die: 8220
            ///  Fail Die: 156
            ///  Yield: 98.14
            /// //
            /// 
            file.WriteLine("");

            List<string> copyInfo = GetOriginalWaferInfo(_mapdata.mapname);

            if (copyInfo.Count > 0)
            {
                foreach (string line in copyInfo)
                {
                    file.WriteLine(line);
                }
            }
            else
            {
                // try to reconstruct basic info for proper decoding later

                file.WriteLine("============ Wafer Information () ===========");

                string txtLine = "";
                txtLine = String.Format(" Device: {0}", _mapdata.devicename);
                file.WriteLine(txtLine);

                txtLine = String.Format(" Lot NO: {0}", _mapdata.device.lotid);
                file.WriteLine(txtLine);

                txtLine = String.Format(" Wafer ID: {0}", _mapdata.mapname);//_mapdata.substrateid);
                file.WriteLine(txtLine);

                //txtLine = String.Format(" Wafer Size: {0}", _mapdata.device.wafersize);
                //file.WriteLine(txtLine);

                string strFlat = "Down";
                foreach (var item in dictFlatString)
                {
                    if (item.Value == _mapdata.NotchOrientation)
                    {
                        strFlat = item.Key;
                        break;
                    }
                }
                txtLine = String.Format(" Flat Dir: {0}", strFlat);
                file.WriteLine(txtLine);

                txtLine = String.Format(" Wafer Row Number: {0}", _mapdata.device.rows);
                file.WriteLine(txtLine);

                txtLine = String.Format(" Wafer Column Number: {0}", _mapdata.device.columns);
                file.WriteLine(txtLine);
            }

            file.Flush();
            file.Close();

            return true;
        }

        /// <summary>
        /// for recovery of original wafer info during upload
        /// </summary>
        /// <param name="srcFilename"></param>
        private void BackupOriginalFile(string srcFilename)
        {
            string destFile;
            string destPath = BACKUP_PATH;
            string filename = Path.GetFileName(srcFilename);
            destFile = destPath + filename;

            if (!Directory.Exists(destPath))
            {
                Directory.CreateDirectory(destPath);
            }

            CopyFile(srcFilename, destFile, true);
        }

        /// <summary>
        /// get original wafer info from backup file
        /// </summary>
        /// <param name="waferID"></param>
        /// <returns></returns>
        private List<string> GetOriginalWaferInfo(string waferID)
        {
            char[] trimNullSpace = { '\0', ' ' };
            waferID = waferID.Trim(trimNullSpace);

            string infoFile = BACKUP_PATH + waferID + Extension;
            bool startCopy = false;
            List<string> copyList = new List<string>();
            if (File.Exists(infoFile))
            {
                foreach (var line in File.ReadLines(infoFile, System.Text.Encoding.Default))
                {
                    if (line.Contains("Wafer Information ()"))
                    {
                        startCopy = true;
                    }

                    if (startCopy)
                    {
                        copyList.Add(line);
                    }
                }

                // delete temp info file
                File.Delete(infoFile);
            }
            //
            return copyList;
        }

        /// <summary>
        /// copy file
        /// </summary>
        /// <param name="srcFile"></param>
        /// <param name="destFile"></param>
        /// <returns></returns>
        private bool CopyFile(string srcFile, string destFile, bool overwrite = false, bool promptIfFail = false)
        {
            try
            {
                File.Copy(srcFile, destFile, overwrite);
            }
            catch (IOException copyError)
            {
                //this.Log().Error("CopyFile() : " + copyError.Message);

                //Console.WriteLine(copyError.Message);
                if (promptIfFail)
                {
                    string msg = String.Format("{0}!\nPlease Check File!", copyError.Message);
                    //MessageBoxView msgbox = new MessageBoxView(msg);
                    //msgbox.ShowDialog();
                }

                return false;
            }

            return true;
        }

        /// <summary>
        /// decode file type
        /// </summary>
        /// <param name="pathToFile"></param>
        /// <returns></returns>
        private MAP_TYPE DecodeMapType(string pathToFile)
        {
            MAP_TYPE mapFmt = MAP_TYPE.MAP_TYPE_UNKNOWN;
            // search thru each line for unique identifier
            foreach (var line in File.ReadAllLines(pathToFile))
            {
                if (line.Contains("Wafer Information ()"))
                {
                    mapFmt = MAP_TYPE.MAP_TYPE01;
                    break;
                }
                else if (line.Contains("lot number"))
                {
                    mapFmt = MAP_TYPE.MAP_TYPE02;
                    break;
                }
            }
            //
            return mapFmt;
        }


    }
}