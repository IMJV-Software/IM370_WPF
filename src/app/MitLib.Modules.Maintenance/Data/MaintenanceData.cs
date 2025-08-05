using System.ComponentModel;
namespace MitLib.Modules.Maintenance.Data
{
    public enum MotionStatus
    {
        [Description("HOMING")]
        MOTION_HOMING,

        [Description("MOVING")]
        MOTION_MOVING,

        [Description("STOPPED")]
        MOTION_END,

        [Description("LIMIT POS HIT")]
        MOTION_LIMIT_POS_HIT,

        [Description("LIMIT NEG HIT")]
        MOTION_LIMIT_NEG_HIT,

        [Description("LIMIT HIT")]
        MOTION_LIMIT_HIT,

        [Description("MOTOR OFF")]
        MOTION_MTR_OFF,

        [Description("DRIVER ALARM")]
        MOTION_DRIVER_ALARM,

        [Description("ERROR")]
        MOTION_ERROR,

        [Description("FAILED TO STOP")]
        MOTION_FAILED_TO_STOP,

        [Description("MOTOR ON")]
        MOTION_MTR_ON,

        [Description("MOTOR COMMAND SUCCESS")]
        MOTION_COMMAND_SUCCESS,

        [Description("EXCEED SOFT LIMIT ERROR")]
        MOTION_EXCEED_SOFT_LIMIT_ERROR,

        [Description("MOTION FORCE STOP")]
        MOTION_FORCE_STOP,
    }
}