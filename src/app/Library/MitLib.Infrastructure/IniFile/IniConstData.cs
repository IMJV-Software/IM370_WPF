// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IniConstData.cs" company="MIT">
//
// </copyright>
// <summary>
//   The secs gem const data.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.IniFile
{
    /// <summary>
    /// ini file constant data
    /// </summary>
    public class IniConstData
    {
        #region Constants

        #region INI folder files

        public const string MACHINE_INI = @"D:\Machine\Ini\Machine.ini";

        /// <summary>
        ///     The run time ini file.
        /// </summary>
        public const string RUNTIME_INI = @"D:\Machine\Ini\RunTime.ini";

        /// <summary>
        ///     The config ini file.
        /// </summary>
        public const string CONFIG_INI = @"D:\Machine\Ini\Config.ini";
        public const string PLC_INI = @"D:\Machine\Ini\PLC.ini";
        /// <summary>
        ///     The Guidll ini file.
        /// </summary>
        public const string GUIDLL_INI = @"D:\Machine\Ini\Guidll.ini";
        
        public const string GUIWPF_INI = @"D:\Machine\Ini\Guiwpf.ini";

        public const string MITVIEWER_BINCODE_INI = @"D:\Machine\Application\bin.ini";

        public const string MITVIEWER_ULT_INI = @"D:\Machine\Application\ultbin.ini";

        #endregion INI folder files

        public const string VisionShareFilePath_INI = @"\\127.0.0.1\VisionShareFolder\";

        public const string GUIFilePath = @"D:\Machine\DebugLog\GUILog";

        public const string DEBUGLOG_PATH = @"D:\Machine\DebugLog";

        public const string REPORT_PATH = @"D:\Machine\Report";

        public const string LOT_REPORT_WITH_JAM_DATA_PATH = REPORT_PATH + @"\LotReportWithJamData\";

        public const string TOHANDLER_INI = @"C:\GEM\GWGemCPP\TiSecsgem\TOHANDLER.INI";

        public const string SECSGEM_CONFIG_INI = @"C:\GEM\GWGemCPP\TiSecsgem\CONFIG.INI";

        public const string TICONFIG_INI = @"C:\GEM\GWGemCPP\TiSecsgem\CONFIG.INI";

        // For Ult Configuration
        public const string ULT_INI = @"D:\Machine\Ini\Ult.ini";

        public const string MANUAL_PATH = @"D:\Machine\Manual\PDF\";

        public const string VISION_GROUP_INI = @"D:\\Machine\Ini\VisionResultGroup.ini";

        public const string ULT_MAP_PATH = @"D:\Machine\Ult-MapData\";

        #region INI Files Section Name Constant

        public const string GANTRY_TABLE_SECTION_NAME = "Gantry Table";
        public const string CONVEYOR_AWA_SECTION_NAME = "Conveyor AWA";
        public const string GP_VISION_SECTION_NAME = "GP Vision";
        public const string LOADER_SECTION_NAME = "Loader";
        public const string UNLOADER_SECTION_NAME = "Unloader";
        public const string PLC_COMMAND_CODE = "CommandCode";
        public const string PLC_VALUE_SET = "ValueSet";
        public const string SECSGEM_SECTION_NAME = "SECSGEM";

        public const string WAFER_TABLE_SECTION_NAME = "Wafer Table";
        public const string REJECT_TRAY_SECTION_NAME = "Reject Tray";
        public const string OUTPUT_TRAY_SECTION_NAME = "Output Tray";
        public const string TNR_COMMON_SECTION_NAME = "Tape And Reel";
        public const string ELEVATOR_SECTION_NAME = "Elevator";
        public const string RECIPE_INFO_SECTION_NAME = "Recipe Info";
        public const string PKG_INFO_SECTION_NAME = "Package Info";
        public const string BARCODE_SECTION_NAME = "Barcode Info";
        public const string LOT_REPORT_SECTION_NAME = "Lot Report";
        public const string LOT_INFORMATION_SECTION_NAME = "Lot Info";
        public const string MOTOR_POS_SECTION_NAME = "Motor Pos";
        public const string MOTOR_SUBPOS_SECTION_NAME = "Motor Sub Position";
        public const string LIGHT_CONFIG_SECTION_NAME = "Light Config";
        public const string WAFER_MAP_FILE_SECTION_NAME = "Wafer Table Wafer Map File";
        public const string PRESSURE_REGULATOR_SECTION_NAME = "Pressure Regulator";
        public const string LOAD_CELL_SECTION_NAME = "LoadCell";
        public const string PNP_TURRET_SETTING_SECTION_NAME = "PnP Turret Setting";
        public const string FLIPPER_TURRET_SETTING_SECTION_NAME = "Flipper Turret Setting";
        public const string CLUSTER_WAFER_SECTION_NAME = "Cluster Wafer";
        public const string WAFER_TYPE_SECTION_NAME = "Wafer Type";

        //public const string OCR_STATUS_SECTION_NAME = "ORC Status";
        public const string SESGEM_RECIPE_SECTION_NAME = "SecGem Recipe Event";

        public const string LOW_YIELD_PROMPT_SECTION_NAME = "Low Yield Prompt";
        public const string SEMIE10_SECTION_NAME = "SEMIE10";
        public const string YIELD_MONITORING_SETTING = "Yield Monitoring Setting";
        public const string RFID_SECTION_NAME = "RFID";

        public const string PNP_TURRET_SECTION_NAME = "PnP Turret";
        public const string FLIPPER_TURRET_SECTION_NAME = "Flipper Turret";
        public const string SETUP_TURRET_PAGE = "Setup Turret Page";

        #region Guidll ini Sections Name

        public const string GUI_RUN_VIEW_SECTION_NAME = "Run View";

        #endregion Guidll ini Sections Name

        #region Guiwpf ini Sections Name

        public const string GUI_JOBS_LOTS_CONTROL_VIEW_SECTION_NAME = "JobslotsControlView";
        
        public const string GUI_CONTROL_BUTTON_VIEW_SECTION_NAME = "ControlButtonView";

        #endregion  Guiwpf ini Sections Name

        #region Machine ini Sections Name

        public const string VIRTUAL_HOME_SECTION_NAME = "Virtual Home";
        public const string MECHANICAL_DISTANCE_SECTION_NAME = "Mechanical Design Distance Common";

        #endregion Machine ini Sections Name

        #endregion INI Files Section Name Constant

        #region INI Files Key Name Constant

        public const string UPDATE_CUSTOMER_MAP_FILE_NAME_KEYNAME = "Update Customer Map File Name";
        public const string UPLOAD_MAP_FILE_NAME_KEYNAME = "Upload Map File Name";
        public const string MAP_FILE_KEYNAME = "Map File Name";
        public const string REEL_ID = "Reel ID";
        public const string TNR2_REEL_ID = "TnR2 Reel ID";
        public const string RAC_REEL_ID = "RAC Reel ID";

        public const string BARCODE_ID = "Barcode ID";
        public const string BARCODE_DATA = "Barcode Data";

        #endregion INI Files Key Name Constant

        #endregion Constants

    }
}