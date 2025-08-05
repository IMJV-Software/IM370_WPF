using MitLib.Modules.WaferMap.Data;
using MitLib.Modules.WaferMap.Interfaces;
using System;
using System.IO;
using MitLib.Modules.WaferMap.FlatBuffers;
using MitLib.Utility;
using MitLib.Infrastructure.PathConfigs;
using System.Collections.Generic;
using MitLib.Utility.IniFiles;
using MitLib.Infrastructure.IniFile;

namespace MitLib.Modules.WaferMap.Conversion
{
    /// <summary>
    /// get master file from below
    /// - master map config in {parent_mastermap}\lotname*.dat
    /// decode to individual map file
    /// - converted map store in {parent}\lotname\waferid.fbm
    /// </summary>
    public class NEPESWaferMap : WaferMapBase
    {
        private PathConfig mapPathConfig = new PathConfig();
        // update this table after getting the neccessary info (Key = Customer Angle, Value = Mit)
        // based on reference code not implemented, below seem like the original intention
        // There is two type of format. Type1 = Without notch info (default to Mit 0), Type2 = with notch info
        private readonly Dictionary<int, int> dictCustomerToMitMapNotch = new Dictionary<int, int>
            { 
              { 0, 180},
              { 90, 270},
              { 180, 0},
              { 270, 90},
            };

        enum INFO_ITEM
        {
            SAMPLE,
            PASS,
            PASS_YIELD,
            FAIL,
            FAIL_YIELD,
            X_MIN,
            Y_MIN,
            COLS,
            ROWS,
            D_CONTACT,
            NOTCH,
        }

        #region Constructors and Destructors

        public NEPESWaferMap()
        {
            // upon open lot, will convert master map file into individual .fbm map file
            ExtensionMaster = ".dat";
            //
            Extension = ".fbm";
            // configure to map standard
            IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
            //
            ExtensionLegacy = configIni.GetString(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "Customer Legacy Extension", "", false);

            // according to SINF standard
            // SINF 180 = bottom, 0=top, right=90, left = 270
            dictCustomerToMitMapNotch[0] = configIni.GetInteger(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "Customer 0 Deg to Mit Notch", 180, false);
            dictCustomerToMitMapNotch[90] = configIni.GetInteger(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "Customer 90 Deg to Mit Notch", 270, false);
            dictCustomerToMitMapNotch[180] = configIni.GetInteger(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "Customer 180 Deg to Mit Notch", 0, false);
            dictCustomerToMitMapNotch[270] = configIni.GetInteger(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "Customer 270 Deg to Mit Notch", 90, false);
        }

        #endregion Constructors and Destructors

        /// <summary>
        /// master file name : D:\MapData\LotName*.dat
        /// SDW749032.1(P060374).DAT
        /// - contents
        /// W/F ID : SDW749032.1 -01  (avi + test)MERGE
        /// 1                                                                                 /////////////////////////////////////////////////////////////////////////////////////////////                                                                               
        /// 2                                                                             ////////////////////////////////////////////////////////////////////////////////////////////////////                                                                            
        /// 3                                                                          /////////////v/////////////////////////////////////////////////////////////////////////////////////////////                                                                        
        /// 4                                                                       /////////////////////////////////////////////////////////////////////////////////////////////////////////////////                                                                     
        /// 5                                                                    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////                                                                  
        /// 6                                                                 ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////                                                                
        /// 7                                                               ///////////////////////////////////////////////////v/////////////////////////////////////////////////////////////////////////////                                                             
        /// 8                                                            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////                                                           
        /// 9                                                          ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////                                                        
        /// 10                                                       ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////                                                      
        /// 11                                                    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////                                                    
        /// .....
        /// 51                                                                      ////////////////////////////////////////////////////////////////////////////////////////////////////////////                                                                          
        /// 52                                                                         V////////////////////////////////////////////////////////////////////////////////////////////////////////                                                                          
        /// 53                                                                             //////////////////////////////////////////////////////////////////////////////////////////////////V                                                                            
        /// 54                                                                                V//////////////////////////////////////////////////////////////////////////////////V////////                                                                                
        /// 55                                                                                    V//////////////////////////////////////////////////////////////V////////////V///////                                                                                    
        /// 56                                                                                         //////////////////////////////////////////////////////////////////////////V                                                                                        
        /// 57                                                                                              V///////////////////////////////////////////////////////////////                                                                                              
        /// 58                                                                                                     //////////////////////////////////////////////////V                                                                                                    
        /// 59                                                                                                             V/////////////V//////////////////V                                                                                                             
        /// X=>+-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------+
        ///       Sample     Pass    Pass(%)    Fail    Fail(%)    Xmin     Ymin     Xmax     Ymax  D-Contact  Notch/Flat location
        ///       31589     31512   99.76         77     0.2       1        1        251     159    0          180
        /// W/F ID : SDW749032.1 -02  (avi + test)MERGE
        /// 1                                                                                 /////////////////////////////////////////////////////////////////////////////////////////////                                                                               
        /// 2                                                                             ////////////////////////////////////////////////////////////////////////////////////////////////////                                                                            
        /// 3                                                                          /////////////v/////////////////////////////////////////////////////////////////////////////////////////////                                                                        
        /// 4                                                                       /////////////////////////////////////////////////////////////////////////////////////////////////////////////////                                                                     
        /// 5                                                                    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////                                                                  
        /// 6                                                                 ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////                                                                
        /// 7                                                               ///////////////////////////////////////////////////v/////////////////////////////////////////////////////////////////////////////                                                             
        /// 8                                                            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////                                                           
        /// 9                                                          ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////                                                        
        /// 10                                                       ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////                                                      
        /// 11                                                    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////                                                    
        /// .....
        /// 51                                                                      ////////////////////////////////////////////////////////////////////////////////////////////////////////////                                                                          
        /// 52                                                                         V////////////////////////////////////////////////////////////////////////////////////////////////////////                                                                          
        /// 53                                                                             //////////////////////////////////////////////////////////////////////////////////////////////////V                                                                            
        /// 54                                                                                V//////////////////////////////////////////////////////////////////////////////////V////////                                                                                
        /// 55                                                                                    V//////////////////////////////////////////////////////////////V////////////V///////                                                                                    
        /// 56                                                                                         //////////////////////////////////////////////////////////////////////////V                                                                                        
        /// 57                                                                                              V///////////////////////////////////////////////////////////////                                                                                              
        /// 58                                                                                                     //////////////////////////////////////////////////V                                                                                                    
        /// 59                                                                                                             V/////////////V//////////////////V                                                                                                             
        /// X=>+-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------+
        /// Sample     Pass    Pass(%)    Fail    Fail(%)    Xmin     Ymin     Xmax     Ymax  D-Contact  Notch/Flat location
        /// 31589     31523   99.79         66     0.2       1        1        251     159    0          180

        /// </summary>
        /// <param name="lotNumber"></param>
        /// <param name="checkRowCol"></param>
        /// <returns></returns>
        public override bool ConvertMasterMapFile(string lotNumber, bool checkRowCol)
        {
            _errorMessage = "";
            // steps
            // 1. search for {parent_mastermap}\Lotname*.dat  ({parent_mastermap})
            // 2. decode the file into individual wafer map. New method : split into individual wafer map file.
            // 3. store to {parent}\{lotname}\waferid.fbm
            // 4. during wafer processing, barcode load will get from {parent}\{lotname}\waferid.fbm
            // 5. ?? need to upload process map ? convert to .fbm to .nps and upload to {parent_upload}\{lotname}
            // 6. if needed, consoldate .nps to .dat
            // to be reviewed
            bool status = false;
            string wildcard = lotNumber + "*" + ExtensionMaster;

            // search for file with the lotname prefix under parent_masterpath ({parent_mastermap}\)
            string parent_masterpath = mapPathConfig.masterMapPath;
            string[] arrFiles = Directory.GetFiles(parent_masterpath, wildcard);

            if (arrFiles.Length == 0)
            {
                // not found
                return false;
            }

            string filename = arrFiles[0];

            /// check lotnumber at prefix is matching
            /// possible naming convention
            /// <lotnumber>(xxx).dat
            /// <lotnumber>.dat
            string filenameOnly = Path.GetFileNameWithoutExtension(filename);
            string[] filenameItem = filenameOnly.Split('(');

            if (filenameItem[0].ToUpper() != lotNumber.ToUpper()) // ToUpper() to make case-insensitive
            {
                // lotnumber mismatch
                return false;
            }
            ///

            // decode file content
            var mapdata = new MapData();
            StreamReader objReader = new StreamReader(filename, System.Text.Encoding.Default);  // !! MUST use Default encoding for proper decode bincode > 127 !!
            string textLine = String.Empty;
            bool bMapContent = false;
            bool bInfoHeader = false;
            int rows = 0;
            int cols = 0;
            int notch = 0;
            int passCnt = 0;
            int failCnt = 0;
            try
            {
                do
                {
                    textLine = objReader.ReadLine();
                    if (String.IsNullOrEmpty(textLine))
                    {
                        continue;
                    }

                    if (textLine.StartsWith("W/F ID :"))
                    {
                        // start of wafer ID
                        bMapContent = true;
                        // clear matrix for new decode
                        mapdata.shortarraymap.Clear();
                        //
                        char[] separator = { ':', '(' };
                        string [] token = textLine.Split(separator);
                        mapdata.device.lotid = lotNumber;
                        mapdata.substrateid = token[1].Trim();
                    }
                    else if (textLine.StartsWith("X=>+"))
                    {
                        // end of wafer content
                        bMapContent = false;
                    }
                    else if (textLine.StartsWith("      Sample"))
                    { 
                        // decode info
                        bInfoHeader = true;
                    }
                    else if (bMapContent)
                    {
                        // decode map matrix
                        int maxChar = textLine.Length;
                        for (int index = 3; index < maxChar; index++)
                        {
                            mapdata.shortarraymap.Add((short)textLine[index]);
                        }
                    }
                    else if (bInfoHeader)
                    { 
                        // decode info value
                        char [] separator = { ' ', '\t'  };
                        string[] token = textLine.Split(separator, StringSplitOptions.RemoveEmptyEntries);

                        int.TryParse(token[(int)INFO_ITEM.COLS], out cols); // x
                        int.TryParse(token[(int)INFO_ITEM.ROWS], out rows); // y

                        notch = -1;
                        if ((int)INFO_ITEM.NOTCH < token.Length) // some map don't have notch info
                        {
                            // only type2 map have notch info
                            int.TryParse(token[(int)INFO_ITEM.NOTCH], out notch); // notch
                        }

                        // C330 use this info for report printing. need to update fbm schema to store this info if required
                        int.TryParse(token[(int)INFO_ITEM.PASS], out passCnt); // pass count
                        int.TryParse(token[(int)INFO_ITEM.FAIL], out failCnt); // fail count
                        //
                        mapdata.device.columns = cols; 
                        mapdata.device.rows = rows;
                        int mitNotch = 0;
                        if (dictCustomerToMitMapNotch.TryGetValue(notch, out mitNotch))
                        {
                            // update to mit convention according to dictionary definition
                            mapdata.NotchOrientation = mitNotch;
                        }
                        // use (0,0) corner die as null code to avoid using edge as non-pick die for alignment
                        if (mapdata.shortarraymap.Count > 0)
                        {
                            mapdata.device.nullbin = mapdata.shortarraymap[0];
                        }
                        //
                        mapdata.device.devicesizeX = 0.8;
                        mapdata.device.devicesizeY = 0.8;
                        //
                        mapdata.device.bintype = 2;  // default to Hex format
                        //
                        bInfoHeader = false; // reset header value decoding
                        //
                        if (checkRowCol
                            && !ValidateRowCol(rows, cols, notch))
                        {
                            // !!! add validate row/col against setup package HERE !!!
                            _errorMessage = "Row / Col Mismatch";
                            break;
                        }
                        // Write to fbm file
                        // {parent}\<lotname>\waferid.fbm
                        mapPathConfig.SetKeyValue("{lotname}", lotNumber);
                        _outputFolder = mapPathConfig.downloadMapPath;
                        mapPathConfig.createPath(_outputFolder);

                        string outputFilename = _outputFolder + mapdata.substrateid + Extension;
                        MitFbMap fbmap = new MitFbMap();
                        status = fbmap.CreateFBMap(outputFilename, mapdata);
                    }
                } while (objReader.Peek() != -1);
                objReader.Close();
            }
            catch
            {
                _errorMessage = "Decode File Error";
                return false;
            }
            //
            return status;
        }

        public override bool ConvertToCustomerMap(string destFilename, string mitMapFilename)
        {
            string legacyDestFilename = "";

            if (String.IsNullOrEmpty(destFilename))
            {
                string filenameonly = Path.GetFileNameWithoutExtension(mitMapFilename);
                destFilename = Path.GetDirectoryName(mitMapFilename) + "\\" + filenameonly + Extension;
                if (!String.IsNullOrEmpty(ExtensionLegacy))
                {
                    // tentatively option to generate other format
                    legacyDestFilename = Path.GetDirectoryName(mitMapFilename) + "\\" + filenameonly + ExtensionLegacy;
                }
            }

            var mapdata = MitMap.ReadMITWaferMap(mitMapFilename);
            if (mapdata == null)
            {
                return false;
            }
            //
            _outputFilename = destFilename;

            bool bStatus = true;
            if (!String.IsNullOrEmpty(legacyDestFilename))
            {
                // also generate legacy map format for backward compatibiliy with C330
                bStatus = CreateCustomerMap(legacyDestFilename, mapdata);
            }
            //
            return bStatus;
        }

        /// <summary>
        /// CreateCustomerMap
        /// - tentatively create in .map format
        /// </summary>
        /// <param name="strFileName"></param>
        /// <param name="_mapdata"></param>
        /// <returns></returns>
        public override bool CreateCustomerMap(string strFileName, MapData mapdata)
        {
            if (String.IsNullOrEmpty(strFileName))
            {
                return false;
            }

            FBWaferMap fbmap = new FBWaferMap();
            fbmap.Bintype = 2;

            // use format 2 (hex) to allow proper realtime ult bincode (>200)
            mapdata.device.bintype = 2;

            return fbmap.CreateCustomerMap(strFileName, mapdata);
        }

        public override MapData ReadCustomerMap(string fileName)
        {
            return null;
        }

        /// <summary>
        /// validate decode info against loaded Pkg info
        /// </summary>
        /// <param name="rows"></param>
        /// <param name="cols"></param>
        /// <param name="notch"></param>
        /// <returns></returns>
        private bool ValidateRowCol(int rows, int cols, int notch)
        {
            int diffDeg = Math.Abs(PkgMapData.NotchOrientation - notch);

            int loadedRows = PkgMapData.device.rows;
            int loadedCols = PkgMapData.device.columns;

            if (diffDeg == 90 || diffDeg == 270)
            {
                //MethodPool.Swap<int>(ref loadedCols, ref loadedRows);

                int tmp = loadedCols;
                loadedRows = loadedCols;
                loadedCols = tmp;
            }

            if (loadedRows != rows
                || loadedCols != cols)
            {
                return false;
            }

            return true;
        }
    }
}