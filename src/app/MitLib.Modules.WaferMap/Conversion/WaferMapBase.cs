using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MitLib.Modules.WaferMap.Data;
using System.IO;

namespace MitLib.Modules.WaferMap.Conversion
{
    public abstract class WaferMapBase
    {
        #region Fields
        protected string _outputFolder;
        protected string _outputFilename;

        protected string _errorMessage;

        MapData _pkgMapData;

        #endregion

        #region Properties
        public string Extension { get; set; }

        public string ExtensionMaster { get; set; }

        public string ExtensionLegacy { get; set; }

        public string OutputFolder
        {
            get { return _outputFolder; }
        }

        public string OutputFilename 
        { 
            get { return _outputFilename; }
        }

        public MapData PkgMapData
        {
            get { return _pkgMapData; }
            set { _pkgMapData = value; }
        }

        public string ErrorMessage
        {
            get { return _errorMessage; }
        }

        #endregion Properties

        /// <summary>
        /// validation of file
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public virtual string ValidateFile(string filename)
        {
            string extension = Path.GetExtension(filename);
            if (extension.ToLower() != Extension.ToLower())
            {
                return "Error: This is not " + Extension + " file. Please select correct file";
            }

            return "";
        }

        /// <summary>
        /// validation of file
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public virtual string ValidateMasterFile(string filename)
        {
            string extension = Path.GetExtension(filename);
            if (extension.ToLower() != ExtensionMaster.ToLower())
            {
                return "Error: This is not " + ExtensionMaster + " master file. Please select correct file";
            }

            return "";
        }
        /// <summary>
        /// entry point to convert customer format to mit fbm format
        /// </summary>
        /// <param name="inputFilename"></param>
        /// <returns></returns>
        public virtual bool ConvertToMitMap(string inputFilename)
        {
            MapData mapdata = new MapData();

            string filename = Path.GetFileNameWithoutExtension(inputFilename);
            string outputFilename = Path.GetDirectoryName(inputFilename) + "\\" + filename + MitMap.MitMapExt;;

            // read customer format map
            mapdata = ReadCustomerMap(inputFilename);
            if (mapdata != null)
            {
                if (mapdata.shortarraymap.Count != (mapdata.device.columns * mapdata.device.rows))
                {
                    return false;
                }
                // output to mit format (fbm)
                //
                _outputFilename = outputFilename;

                return MitMap.WriteMapDataToMapFile(outputFilename, mapdata);
            }

            return false;
        }

        /// <summary>
        /// entry point to output customer map from mit format (fbm)
        /// </summary>
        /// <param name="destFilename"></param>
        /// <param name="mitMapFilename"></param>
        /// <returns></returns>
        public virtual bool ConvertToCustomerMap(string destFilename, string mitMapFilename)
        {
            if (String.IsNullOrEmpty(destFilename))
            {
                string filenameonly = Path.GetFileNameWithoutExtension(mitMapFilename);
                destFilename = Path.GetDirectoryName(mitMapFilename) + "\\" + filenameonly + Extension;
            }
            var mapdata = MitMap.ReadMITWaferMap(mitMapFilename);
            if (mapdata == null)
            {
                return false;
            }
            //
            _outputFilename = destFilename;

            return CreateCustomerMap(destFilename, mapdata);
        }

        /// <summary>
        /// Convert to Customer format from ult MIT .fbm format file
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="mitultfbfilename"></param>
        /// <param name="bInput"></param>
        /// <returns></returns>
        public virtual string ConvertUltToCustomerMap(string filename, string mitultfbfilename, bool bInput = true)
        {
            return "";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="lotNumber"></param>
        /// <param name="checkRowCol"></param>
        /// <returns></returns>
        public virtual bool ConvertMasterMapFile(string lotNumber, bool checkRowCol)
        {
            // to be reviewed
            return true;
        }

        /// <summary>
        /// implement customer map creation
        /// </summary>
        /// <param name="strFileName"></param>
        /// <param name="mapdata"></param>
        /// <returns></returns>
        public abstract bool CreateCustomerMap(string strFileName, MapData mapdata);

        /// <summary>
        /// implement customer map decoding
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public abstract MapData ReadCustomerMap(string fileName);

    }
}
