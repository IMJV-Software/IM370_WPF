using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using MitLib.Infrastructure.IniFile;
using MitLib.Infrastructure.Data;

namespace MitLib.Infrastructure.PathConfigs
{
    public class PathConfig
    {
        #region Fields
        Dictionary<string, string> dictKeyValue = new Dictionary<string,string>();
        string[] arrPath = new string[(int)PATH_LIST.MAX_PATH_LIST] 
                            { 
                                "", 
                                "", 
                                //
                                "",
                                "",
                                //
                                "",
                                "",
                                "",
                                "",
                                "",
                                "",
                                //
                                "",
                            };

        private MitLib.Utility.IniFiles.IniFile configIni = new MitLib.Utility.IniFiles.IniFile(IniConstData.CONFIG_INI);

        readonly string sectionName = "Path Configuration";

        enum PATH_LIST
        {
            eDownloadPath,
            eUploadPath,
            // cater for secsgem
            eSecsGemDownloadPath,
            eSecsGemUploadPath,
            // cater for interprocess design
            eInterprocessInMapPath,
            eInterprocessRejectMapPath,
            eInterprocessOutMapPath,
            eProcessedPath,
            eProcessedRejectPath,
            eProcessedOutPath,
            // cater for nepes design concept
            eMasterMapPath,
            MAX_PATH_LIST,
        }
        #endregion Fields

        #region Properties
        public bool isEnable { get; set; }
        /// <summary>
        /// Property of download Path
        /// </summary>
        public string downloadMapPath 
        { 
            get 
            {
                return decodePath(arrPath[(int)PATH_LIST.eDownloadPath]); 
            }
        }

        /// <summary>
        /// Property of upload Path
        /// </summary>
        public string uploadMapPath
        {
            get
            {
                return decodePath(arrPath[(int)PATH_LIST.eUploadPath]);
            }
        }

        /// <summary>
        /// Property of processed Path
        /// </summary>
        public string processedMapPath
        {
            get
            {
                return decodePath(arrPath[(int)PATH_LIST.eProcessedPath]);
            }
        }

        /// <summary>
        /// Property of secsgem download Path
        /// </summary>
        public string secsgemDownloadMapPath
        {
            get
            {
                return decodePath(arrPath[(int)PATH_LIST.eSecsGemDownloadPath]);
            }
        }

        /// <summary>
        /// Property of secsgem upload Path
        /// </summary>
        public string secsgemUploadMapPath
        {
            get
            {
                return decodePath(arrPath[(int)PATH_LIST.eSecsGemUploadPath]);
            }
        }

        public string interprocessInMapPath
        {
            get
            {
                return decodePath(arrPath[(int)PATH_LIST.eInterprocessInMapPath]);
            }
        }

        public string interprocessRejectMapPath
        {
            get
            {
                return decodePath(arrPath[(int)PATH_LIST.eInterprocessRejectMapPath]);
            }
        }

        public string interprocessOutMapPath
        {
            get
            {
                return decodePath(arrPath[(int)PATH_LIST.eInterprocessOutMapPath]);
            }
        }

        /// <summary>
        /// Property of master Map Path
        /// </summary>
        public string masterMapPath
        {
            get
            {
                return decodePath(arrPath[(int)PATH_LIST.eMasterMapPath]);
            }
        }

        #endregion Properties

        /// <summary>
        /// constructor
        /// </summary>
        public PathConfig(string _sectionName = "Path Configuration")
        {
            this.sectionName = _sectionName;

            InitKeyValue();

            InitParameters();
        }

        #region Private Methods

        /// <summary>
        /// initialize key valu dictionary
        /// </summary>
        void InitKeyValue()
        {
            dictKeyValue.Add("{parent}", @"D:\MapData");
            dictKeyValue.Add("{parent_upload}", @"D:\MapData");
            // secsgem
            dictKeyValue.Add("{parent_secsgem}", @"D:\MapData");
            // interprocess
            dictKeyValue.Add("{parent_interprocess_inmap}", InterProcessData.IPC_FBM_INPUT_PATH);
            dictKeyValue.Add("{parent_interprocess_rejectmap}", InterProcessData.IPC_FBM_REJECT_PATH);
            dictKeyValue.Add("{parent_interprocess_outmap}", InterProcessData.IPC_FBM_OUTPUT_PATH);

            dictKeyValue.Add("{parent_processed}", InterProcessData.IPC_FBM_INPUT_PATH);
            dictKeyValue.Add("{parent_rejectprocessed}", InterProcessData.IPC_FBM_REJECT_PATH);
            dictKeyValue.Add("{parent_outprocessed}", InterProcessData.IPC_FBM_OUTPUT_PATH);

            // eg. NEPES map design
            dictKeyValue.Add("{parent_mastermap}", @"D:\MapData");

            // runtime key
            dictKeyValue.Add("{recipe}", "RecipeA");
            dictKeyValue.Add("{package}", "PackageB");
            dictKeyValue.Add("{lotname}", "LotABCD");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_pathFormat"></param>
        /// <returns></returns>
        string decodePath(string _pathFormat)
        {
            string pathName = _pathFormat;
            //
            foreach (var item in dictKeyValue)
            {
                pathName = pathName.Replace(item.Key, item.Value);
            }
            // append \ if missing
            if (!pathName.EndsWith(@"\"))
            {
                pathName += @"\";
            }
            //
            return pathName;
        }
        #endregion Private Methods

        #region Public Methods
        
        public void InitParameters()
        {
            isEnable = configIni.GetBool(sectionName, "Enable", "No", true);

            // configurable path
            arrPath[(int)PATH_LIST.eDownloadPath] = configIni.GetString(sectionName, "Download Path", @"{parent}\{lotname}\", false);
            arrPath[(int)PATH_LIST.eUploadPath] = configIni.GetString(sectionName, "Upload Path", @"{parent_upload}\{lotname}\", false);
            // for secsgem
            arrPath[(int)PATH_LIST.eSecsGemDownloadPath] = configIni.GetString(sectionName, "SecsGem Download Path", @"{parent_secsgem}\", false);
            arrPath[(int)PATH_LIST.eSecsGemUploadPath] = configIni.GetString(sectionName, "SecsGem Upload Path", @"{parent_secsgem}\upload\", false);
            // for interprocess
            arrPath[(int)PATH_LIST.eInterprocessInMapPath] = configIni.GetString(sectionName, "Interprocess InMap Path", @"{parent_interprocess_inmap}\{lotname}\", false);
            arrPath[(int)PATH_LIST.eInterprocessRejectMapPath] = configIni.GetString(sectionName, "Interprocess InMap Path", @"{parent_interprocess_rejectmap}\{lotname}\", false);
            arrPath[(int)PATH_LIST.eInterprocessOutMapPath] = configIni.GetString(sectionName, "Interprocess OutMap Path", @"{parent_interprocess_outmap}\{lotname}\", false);
            arrPath[(int)PATH_LIST.eProcessedPath] = configIni.GetString(sectionName, "Processed Path", @"{parent_processed}\{lotname}\", false);
            arrPath[(int)PATH_LIST.eProcessedRejectPath] = configIni.GetString(sectionName, "Processed Path", @"{parent_rejectprocessed}\{lotname}\", false);
            arrPath[(int)PATH_LIST.eProcessedOutPath] = configIni.GetString(sectionName, "Processed Path", @"{parent_outprocessed}\{lotname}\", false);

            // eg. NEPES master map concept
            arrPath[(int)PATH_LIST.eMasterMapPath] = configIni.GetString(sectionName, "Master Map Path", @"{parent_mastermap}\", false);

            string newValue;
            foreach (var key in dictKeyValue.Keys.ToList())
            {
                newValue = configIni.GetString(sectionName, key, dictKeyValue[key], false);

                SetKeyValue(key, newValue);
            }

        }

        /// <summary>
        /// set key value
        /// - to update runtime value
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void SetKeyValue(string key, string value)
        {
            if (dictKeyValue.ContainsKey(key))
            {
                dictKeyValue[key] = value;
            }
            else
            {
                dictKeyValue.Add(key, value);
            }
        }

        /// <summary>
        /// create directory for given path
        /// </summary>
        /// <param name="_fullPath"></param>
        /// <returns>true = success, false = fail</returns>
        public bool createPath(string _fullPath)
        {
            try
            {
                DirectoryInfo info = Directory.CreateDirectory(_fullPath);
            }
            catch (Exception ex)
            {
                var msg = "ERROR: Failed To Create Directories in " + this.ToString() + " path: " + _fullPath;
                return false;
            }

            return true;
        }
        #endregion Public Methods


    }
}
