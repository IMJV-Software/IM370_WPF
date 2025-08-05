namespace MitLib.Infrastructure.Data
{
    public class MessageConstantData
    {
        public const int WM_ON_SWITCH_DOWN = 0;
        public const int WM_ON_JAM = 1;
        public const int WM_ON_JAM_RESET = 2;
        public const int WM_ON_WARNING = 3;
        public const int WM_ON_POWER_UP_COMPLETE = 6;
        public const int WM_ON_CLOSE_LOT_COMPLETE = 7;
        public const int WM_ON_MAINT_MESSAGE = 9;
        public const int WM_ON_GENERAL_MESSAGE = 10;
        public const int WM_ON_MACHINE_STOPPING = 16;
        public const int WM_ON_MACHINE_INITIALISING = 18;

        // cater for feedback from control upon open lot complete (CRun::OnOpenLot() completion)
        public const int WM_ON_OPEN_LOT_COMPLETE = 21;

        public const int WM_THIRDPARTY_MESSAGE = 80;

        // to close loop ui<->control tcp handshake
        public const int WM_ON_CONTROL_MESSAGE = 81;

        // for ThirdParty Messages (WM)
        public const int WM_OPE_STATUS_UPDATE = 100;

        public const int WM_DATALOG_OPERATOR_PROCESS_BEGIN = 600;
        public const int WM_DATALOG_OPERATOR_OFF_FLIPPER_TURRET_FAIL = 601;
        public const int WM_DATALOG_OPERATOR_OFF_PNP_TURRET_FAIL = 602;

        public const int WM_ON_GUI_TO_HANDLER = 1000;

        public const int GUI_TO_HANDLER_CONNECT_SEC_GEM = 0;
        public const int GUI_TO_HANDLER_SECSGEM_WAFERMAP_DOWNLOADED = 3000;
        public const int GUI_TO_HANDLER_SECSGEM_STRIPMAP_DOWNLOADED = 3001;
        public const int GUI_TO_HANDLER_SECSGEM_DATASET_DOWNLOADED = 3002;
        public const int GUI_TO_HANDLER_SECSGEM_DATASET_UPLOADED = 3003;

        // for ThirdParty Messages (LP)
        public enum OPE_MACHINE_STATUS
        {
            OPE_APPLICATION_START,
            OPE_IDLE,
            OPE_LOT_OPEN,
            OPE_LOT_CLOSE,
            OPE_MC_START,
            OPE_MC_AUTO_STOP,
            OPE_MC_MANUAL_STOP,
            OPE_MC_JAM_STOP,
            OPE_MC_EMERGENCY_STOP,
            OPE_MC_JAM,
            OPE_MC_JAM_RESET,
            OPE_MC_STOP_DUE_TO_WARNING,
            OPE_NO_MATERIAL_MODE,
            OPE_PRODUCTION_MODE,
            OPE_SCHEDULED_ACTIVITY_MODE,
            OPE_ENGINEERING_MODE,
        };

        // wp param for WM_ON_CONTROL_MESSAGE
        public enum CONTROL_MSG_ENUM
        {
            CTRL_ALL_RUNS_RDY,
            CTRL_INITPARAMS_DONE,
            CTRL_RESTART_DONE,
            CTRL_OPEN_LOT_COMPLETE,
        };

        public enum CUSTOM_MSG_RES_ENUM
        {
            CUSTOM_MSG_RES_FAIL,
            CUSTOM_MSG_RES_PASS,
        };
    }
}