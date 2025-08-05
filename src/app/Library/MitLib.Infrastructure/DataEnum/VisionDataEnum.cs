namespace MitLib.Infrastructure.Data
{
    using MitLib.Infrastructure.Behavior;
    public enum VisionDataNum
    {
        [EnumMap("DIE_ALIGNMENT")]
        DIE_ALIGNMENT = 1,

        [EnumMap("SAWLINE")]
        SAWLINE,

        [EnumMap("NON_PICK_DIE")]
        NON_PICK_DIE,

        [EnumMap("EJECTOR_PIN_INSPECT")]
        EJECTOR_PIN_INSPECT,

        [EnumMap("TIP_HEIGHT_INSPECT")]
        TIP_HEIGHT_INSPECT,

        [EnumMap("TIP_QUALITY_INSPECT")]
        TIP_QUALITY_INSPECT,
    };

    public enum RefDieEnum
    {
        REF_DIE_1 = 0,
        REF_DIE_2,
        MAX_REFERENCE_DIE
    };

    public enum TargetDieEnum
    {
        TARGET_DIE_1 = 0,
        TARGET_DIE_2,
        MAX_TARGET_DIE
    };
}
