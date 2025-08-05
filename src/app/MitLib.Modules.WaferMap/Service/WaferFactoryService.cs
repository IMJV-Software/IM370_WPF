// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IWaferFactoryService.cs" company="MIT">
//
// </copyright>
// <summary>
//   The Wafer Factory Service class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.WaferMap.Service
{
    using MitLib.Infrastructure.IniFile;
    using MitLib.Modules.WaferMap.Conversion;
    using MitLib.Modules.WaferMap.Data;
    using MitLib.Modules.WaferMap.FlatBuffers;
    using MitLib.Modules.WaferMap.Interfaces;
    using MitLib.Utility.IniFiles;
    using System.ComponentModel.Composition;
    using System.IO;
    using System;

    /// <summary>
    /// The Wafer Conversion Service
    /// </summary>
    [Export(typeof(IWaferFactoryService))]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public class WaferFactoryService : IWaferFactoryService
    {
        #region Fields

        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
        private IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);

        private string Customer = "";
        private string MapType = "";
        private WaferMapBase _waferMapObj;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="WaferConversionService"/> class.
        /// </summary>
        /// <param name="eventAggregator">
        /// The event aggregator.
        /// </param>
        public WaferFactoryService()
        {
            InitializeMapObject();
        }

        #endregion Constructors and Destructors

        #region Properties

        public WaferMapBase WaferMapObj
        {
            get { return _waferMapObj; }
            set { _waferMapObj = value; }
        }

        #endregion Properties

        #region Public Methods and Operators

        #region MapFile Common Service


        public bool IsFileExist(string filename)
        {
            if (File.Exists(filename))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public bool IsMapFile(string filename)
        {
            string extension = Path.GetExtension(filename);
            if (extension.ToLower() != ".map")
            {
                return false;
            }

            StreamReader objReader = new StreamReader(filename, System.Text.Encoding.Default);  // !! MUST use Default encoding for proper decode bincode > 127 !!
            string textLine = String.Empty;
            do
            {
                textLine = objReader.ReadLine();
                if (String.IsNullOrEmpty(textLine))
                    continue;
                if (textLine.Contains("WAFER_DATA:"))
                {
                    objReader.Close();
                    return true;
                }
            } while (objReader.Peek() != -1);
            objReader.Close();
            return false;
        }

        /// <summary>
        /// IsFbmFile
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public bool IsFbmFile(string filename)
        {
            string extension = Path.GetExtension(filename);
            if (extension.ToLower() != ".fbm")
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// IsUltMapFile
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public bool IsUltMapFile(string filename)
        {
            if (filename.ToLower().Contains(".ult"))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// IsUltMapFile
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public bool IsFbuMapFile(string filename)
        {
            if (filename.ToLower().Contains(".fbu"))
            {
                return true;
            }
            return false;
        }

        public void InitializeMapObject()
        {
            Customer = configIni.GetString(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "Customer", "STM");
            MapType = configIni.GetString(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "Type Of Wafer Map", "MIT");

            if (MapType == "G85")
                _waferMapObj = new G85WaferMap();
            else if ((MapType == "SINF_ASCII") || (MapType == "SINF_HEX") || (MapType == "SINF_DEC"))
                _waferMapObj = new SINFWaferMap(MapType);
            else
            {
                if (Customer == "EPCOS")
                    _waferMapObj = new EPCOSWaferMap();
                else if (Customer == "SCK")
                    _waferMapObj = new SCKWaferMap();
                else if (Customer == "SIGURD")
                    _waferMapObj = new SINFWaferMap("SINF_DEC");
                else if (Customer == "NEPES")
                    _waferMapObj = new NEPESWaferMap();
                else if (Customer == "LB SEMI")  // LB Semi use similar master file as NEPES. also it have another single file with .tnr ext
                    _waferMapObj = new LBSemiWaferMap();
                else if (Customer == "LB LUSEM")
                {
                    _waferMapObj = new LBLusemWaferMap();
                    // Get default extension for customer map generation. If none, it depends if user loads a map, else create customer map will fail.
                    // If user loads a map it uses the loaded map extension to generate the map and make Extension = ""
                    // So generate customer map extension is overwritten with user loaded map extension
                    _waferMapObj.Extension = configIni.GetString(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "Generate Customer Wafer Map Extension", "");
                }
                else if (Customer == "ASEKH")
                    _waferMapObj = new AseWaferMap();
                else if (Customer == "ChipEx")
                    _waferMapObj = new ChipExWaferMap();
                else if (Customer == "HANA MICRON")
                    _waferMapObj = new HanaMicronWaferMap();
                else if (Customer == "ASEKR")
                    _waferMapObj = new AseKRWaferMap();
                else if (Customer == "INARI")
                    _waferMapObj = new InariWaferMap();
                else if (Customer == "AMKORSH")
                    _waferMapObj = new AmkorSHWaferMap();
                else if (Customer == "JCAP")
                    _waferMapObj = new JCAPWaferMap();
                else
                    _waferMapObj = new FBWaferMap();
            }
        }

        /// <summary>
        /// Convert .fbm map file to .map format
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public bool ConvertFbmToLegacy(string filename, short bintype = 2)
        {
            if (IsFbmFile(filename))
            {
                FBWaferMap fbmap = new FBWaferMap();
                fbmap.Bintype = bintype;
                bool bStatus = fbmap.ConvertToCustomerMap("", filename);
                //fbmap.OutputFilename;
                return bStatus;
            }
            return false;
        }

        /// <summary>
        /// Convert .map map file to .fbm format
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public bool ConvertLegacyToFbm(string filename)
        {
            if (IsMapFile(filename))
            {
                FBWaferMap fbmap = new FBWaferMap();
                return fbmap.ConvertToMitMap(filename);
            }
            return false;
        }

        /// <summary>
        /// ValidateMapFileCorrect
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public string ValidateMapFileCorrect(string filename)
        {
            if (MapType == "MIT" || MapType == "")
            {
                return "";
            }

            if (_waferMapObj == null)
            {
                return "Missing Wafer Map Object";
            }

            return _waferMapObj.ValidateFile(filename);
            
        }

        /// <summary>
        /// ValidateMapFileCorrect
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public string ValidateMasterMapFile(string filename)
        {
            if (_waferMapObj == null)
            {
                return "Missing Wafer Map Object";
            }

            return _waferMapObj.ValidateMasterFile(filename);

        }

        #endregion MapFile Common Service

        #region Interface Implementation

        /// <summary>
        /// Convert to MIT map Format
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public bool ConvertToMitMapData(string filename)
        {
            if (_waferMapObj == null)
            {
                return false;
            }

            return _waferMapObj.ConvertToMitMap(filename);
        }

        /// <summary>
        /// Convert to Customer Map data from MIT map Format
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public bool ConvertToCustomerMapData(string filename, string mitmapfilename)
        {
            if (_waferMapObj == null)
            {
                return false;
            }

            return _waferMapObj.ConvertToCustomerMap(filename, mitmapfilename);
        }

        public string ConvertToUltCustomerMapData(string filename, string mitultfbfilename, bool bInput = true)
        {
            if (_waferMapObj == null)
            {
                return mitultfbfilename;
            }

            return _waferMapObj.ConvertUltToCustomerMap(filename, mitultfbfilename, bInput);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="lotNum"></param>
        /// <param name="checkRow"></param>
        /// <returns></returns>
        public bool ConvertMasterMapFile(string lotNum, bool checkRowCol = false)
        {
            if (_waferMapObj == null)
            {
                return false;
            }

            return _waferMapObj.ConvertMasterMapFile(lotNum, checkRowCol);
        }

        public string GetCustomerMapExtension()
        {
            return _waferMapObj.Extension;
        }

        public string GetMasterMapExtension()
        {
            return _waferMapObj.ExtensionMaster;
        }

        public string GetLegacyMapExtension()
        {
            return _waferMapObj.ExtensionLegacy;
        }

        #endregion Interface Implementation

        #endregion Public Methods and Operators
    }
}