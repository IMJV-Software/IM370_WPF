using MitLib.Infrastructure.Behavior;
namespace MitLib.Infrastructure.Enums.WaferMap
{
    public enum MapEditMode
    {
        None, //MQ mode to avoid conflict with runtime update event.
        SingleSet,
        SingleReset,
        GroupSet,
        GroupReset,
        LastUnitSet,
        LastUnitReset
    }

    public enum MAPBINTYPE
    {
        NONE,
        ASCII = 1,
        HEX,
        DEC,
        INT2,
    }

    public enum WAFERTYPE
    {
        [EnumMap("CIRCLE")]
        CIRCLE = 0,

        [EnumMap("SQUARE")]
        SQUARE = 1,

        MAX_WAFERTYPE_DATA,

    };
}