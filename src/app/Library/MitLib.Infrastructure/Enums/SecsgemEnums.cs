namespace MitLib.Infrastructure.Enums.SecsgemEnums
{
    // remark!!!!!do not change enum number, this is base on SEMI Standard
    public enum SECSGEM_REMOTEACK
    {
        ACCEPT=0, //Acknowledge, command has been performed.
        RCMD_DOES_NOTEXIT=1,//Command does not exist.
        CANNOT_PERFORM=2,//Cannot perform now.
        PARAMETER_INVALID=3,//At least one parameter is invalid.
        ACCEPT_WITHEVENT=4,//Acknowledge, command will be performed with completion signaled later by an event
        REJECT_ALREADY_DONE=5,//Rejected, Already in Desired Condition
        NOT_EXIST = 6,//No such object exits.
        EQUIP_REJECT = 7,//Equipment Reject.
        EQUIP_TIMEOUT = 8,//Equipment Reply Timeout.
        EQUIP_PROCESS_FAIL = 9//Equipment Process Fail.
    }

    public enum MAPBINTYPE
    {
        NONE,
        ASCII = 1,
        HEX,
        DEC,
        INT2,
    }
}