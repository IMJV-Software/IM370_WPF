using MitLib.Infrastructure.Behavior;

namespace MitLib.Infrastructure.Enums
{
    public enum TnRStateEnums
    {
        [DisplayString(ResourceKey = "NOT READY")]
        NOT_READY,

        [DisplayString(ResourceKey = "PEEL FORCE SAMPLE")]
        PEEL_FORCE_SAMPLE,

        [DisplayString(ResourceKey = "TRAILER")]
        TRAILER,

        [DisplayString(ResourceKey = "FILL")]
        FILL,

        [DisplayString(ResourceKey = "LEADER")]
        LEADER,

        [DisplayString(ResourceKey = "AUTOCUT")]
        AUTO_CUT,

        [DisplayString(ResourceKey = "DETAPE")]
        DETAPE,

        [DisplayString(ResourceKey = "STANDBY")]
        STANDBY_STATE = 11,

        [DisplayString(ResourceKey = "TRAILER STANDBY")]
        STANDBY_TRAILER,

        [DisplayString(ResourceKey = "FILL STANDBY")]
        STANDBY_FILL,

        [DisplayString(ResourceKey = "LEADER STANDBY")]
        STANDBY_LEADER,

        [DisplayString(ResourceKey = "AUTO CUT STANDBY")]
        STANDBY_AUTO_CUT,
    }
}