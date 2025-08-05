// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FBWaferMap.cs" company="MIT">
//
// </copyright>
// <summary>
//   The SampleWaferMap.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.WaferMap.FlatBuffers
{
    using MitLib.Modules.WaferMap.Data;
    using MitLib.Modules.WaferMap.Interfaces;
    using System;
    using System.IO;
    using MitLib.Modules.WaferMap.Conversion;

    //   [Export]
    public class FBWaferMap : WaferMapBase
    {
        #region Fields

        private MitFbMap fbmap = new MitFbMap();

        public short Bintype = 2;

        #endregion Fields
 
        #region Constructors and Destructors

        //   [ImportingConstructor]
        public FBWaferMap()
        {
            Extension = ".fbm";
        }

        #endregion Constructors and Destructors

        #region public function

        /// <summary>
        /// generate .fbm file from .map file
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="inputFilename"></param>
        /// <returns></returns>
        public override bool ConvertToMitMap(string inputFilename)
        {
            string ext = Path.GetExtension(inputFilename);
            if (ext == Extension)
            {
                // already fbm format
                return true;
            }

            string outputFilename = Path.GetDirectoryName(inputFilename) + "\\"
                                    + Path.GetFileNameWithoutExtension(inputFilename) + Extension;

            var mapdata = ReadCustomerMap(inputFilename);

            if (mapdata == null)
            {
                return false;
            }
            else if (mapdata.shortarraymap.Count==0)
            {
                return false;
            }

            // output to mit format (fbm)
            //
            _outputFilename = outputFilename;

            return fbmap.CreateFBMap(outputFilename, mapdata);
        }

        /// <summary>
        /// generate .map file from .fbm file
        /// </summary>
        /// <param name="destFilename">destination path of .map file</param>
        /// <param name="mitMapFilename"> .fbm file path</param>
        /// <returns></returns>
        public override bool ConvertToCustomerMap(string destFilename, string mitMapFilename)
        {
            MapData mapdata = new MapData();

            if (String.IsNullOrEmpty(destFilename))
            {
                destFilename = Path.GetDirectoryName(mitMapFilename) + "\\" 
                               + Path.GetFileNameWithoutExtension(mitMapFilename) + ".map";
            }

            bool bret = fbmap.ReadFBMap(mitMapFilename, out mapdata);
            if (bret)
            {
                if (mapdata.device.bintype == 1) // Ascii type
                {
                    // if ascii type (obsolete type)
                    //  default to Hex (type2)
                    // else 
                    //  follow original map bin format setting (Hex / decimal / Integer)
                    mapdata.device.bintype = Bintype;
                }
                // output to mit format (map)
                //
                _outputFilename = destFilename;
                //
                return CreateCustomerMap(destFilename, mapdata);
            }

            //return cfilename;
            return false;
        }

        public override MapData ReadCustomerMap(string fileName)
        {
            return MitMap.ReadMITWaferMap(fileName);
        }

        public override bool CreateCustomerMap(string strFileName, MapData mapdata)
        {
            return MitMap.WriteMapDataToMITMapFile(strFileName, mapdata);
        }

        #endregion public function
    }
}