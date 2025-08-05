using System.ComponentModel;

namespace MitLib.Infrastructure.DataEnum
{
    // For Operator Process
    public enum SYSTEM_WARNING
    {
        [Description("ESTOP ACTIVATED")]
        SYSTEM_ESTOP_ACTIVATE_WARN = 1,

        [Description("DOOR OPEN")]
        SYSTEM_DOOR_OPEN_WARN,

        [Description("SYSTEM AIR PRESURE LOW")]
        SYSTEM_AIR_LOW_WARN,

        [Description("SYSTEM CURTAIN SENSOR ACTIVATED")]
        SYSTEM_CURTAIN_ACTIVATE_WARN,

        [Description("SYSTEM VACUUM OFF")]
        SYSTEM_VACUUM_LOW_WARN,

        [Description("SYSTEM NO MATERIAL")]
        SYSTEM_MC_NO_MATERIAL_WARN,

        [Description("Engineering Mode Activated")]
        SYSTEM_ENGINEERING_MODE_ACTIVATE_WARN,

        //    SYSTEM_WARNING_1,
        [Description("DOOR OPEN")]
        SYSTEM_DOOR1_FRONT_OPEN_WARN = 10,

        //[Description("REAR DOOR OPEN")]
        //SYSTEM_DOOR2_REAR_OPEN_WARN,

        //[Description("REAR LEFT SIDE DOOR OPEN")]
        //SYSTEM_DOOR3_REAR_LEFT_SIDE_OPEN_WARN,

        //[Description("FRONT LEFT DOOR OPEN")]
        //SYSTEM_DOOR4_FRONT_LEFT_SIDE_OPEN_WARN,

        //[Description("FRONT RIGHT DOOR OPEN")]
        //SYSTEM_DOOR5_FRONT_RIGHT_OPEN_WARN,

        //[Description("REAR BOTTOM DOOR OPEN")]
        //SYSTEM_DOOR6_REAR_BOTTOM_OPEN_WARN,
    };

 }