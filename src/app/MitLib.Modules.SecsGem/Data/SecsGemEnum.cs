// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemEnum.cs" company="">
//
// </copyright>
// <summary>
//   The sg main mode enum.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.SecsGem.Data
{
    using MitLib.Infrastructure.Attributes;
    using MitLib.Infrastructure.Behavior;

    /// <summary>
    /// The sg main mode enum.
    /// </summary>
    public enum SGMainModeEnum
    {
        /// <summary>
        /// The nomaterial.
        /// </summary>
        [Brush("Magenta")]
        [DisplayString(ResourceKey = "Enum_NOMATERIALMODE")]
        [EnumMap("NOMATERIAL")]
        NOMATERIAL,

        /// <summary>
        /// The production.
        /// </summary>
        [Brush("Green")]
        [DisplayString(ResourceKey = "Enum_PRODUCTIONMODE")]
        [EnumMap("PRODUCTION")]
        PRODUCTION,

        /// <summary>
        /// The engineering.
        /// </summary>
        [Brush("Red")]
        [DisplayString(ResourceKey = "Enum_ENGINEERINGMODE")]
        [EnumMap("ENGINEERING")]
        ENGINEERING,

        /// <summary>
        /// The scheduled.
        /// </summary>
        [Brush("Blue")]
        [DisplayString(ResourceKey = "Enum_SCHEDULEDMODE")]
        [EnumMap("SCHEDULED")]
        SCHEDULED,

        /// <summary>
        /// The nonscheduled.
        /// </summary>
        [Brush("Cyan")]
        [DisplayString(ResourceKey = "Enum_NONSCHEDULEDMODE")]
        [EnumMap("NON-SCHEDULED")]
        NONSCHEDULED
    }

    /// <summary>
    /// The sg user level enum.
    /// </summary>
    public enum SGUserLevelEnum
    {
        /// <summary>
        /// The operator.
        /// </summary>
        [EnumMap("OPERATOR")]
        OPERATOR,

        /// <summary>
        /// The technician.
        /// </summary>
        [EnumMap("TECHNICIAN")]
        TECHNICIAN,

        /// <summary>
        /// The engineer.
        /// </summary>
        [EnumMap("ENGINEER")]
        ENGINEER,

        /// <summary>
        /// The superuser.
        /// </summary>
        [EnumMap("SUPER USER")]
        SUPERUSER,
    }

    /// <summary>
    /// The sg process state enum.
    /// </summary>
    public enum SGProcessStateEnum
    {
        /// <summary>
        /// The idle.
        /// </summary>
        [EnumMap("IDLE")]
        IDLE,

        /// <summary>
        /// The initializing.
        /// </summary>
        [EnumMap("INITIALIZING")]
        INITIALIZING,

        /// <summary>
        /// The initialized.
        /// </summary>
        [EnumMap("INITIALIZED")]
        INITIALIZED,

        /// <summary>
        /// The running.
        /// </summary>
        [EnumMap("RUNNING")]
        RUNNING,

        /// <summary>
        /// The initstop.
        /// </summary>
        [EnumMap("INIT STOP")]
        INITSTOP,

        /// <summary>
        /// The initerror.
        /// </summary>
        [EnumMap("INIT ERROR")]
        INITERROR,

        /// <summary>
        /// The stop.
        /// </summary>
        [EnumMap("STOP")]
        STOP,

        /// <summary>
        /// The jam.
        /// </summary>
        [EnumMap("JAM")]
        JAM,

        /// <summary>
        /// The estop.
        /// </summary>
        [EnumMap("ESTOP")]
        ESTOP,

        /// <summary>
        /// The engineering.
        /// </summary>
        [EnumMap("ENGINEERING")]
        ENGINEERING,

        /// <summary>
        /// The schedule.
        /// </summary>
        [EnumMap("SCHEDULE")]
        SCHEDULE,
    }

    /// <summary>
    /// The sg control state enum.
    /// </summary>
    public enum SGControlStateEnum
    {
        /// <summary>
        /// The s g_ equip offline.
        /// </summary>
        [Brush("Red")]
        [DisplayString(ResourceKey = "Enum_EquipmentOffline")]
        [EnumMap("Equipment Offline")]
        SG_EquipOffline,

        /// <summary>
        /// The s g_ attempt online.
        /// </summary>
        [Brush("Red")]
        [DisplayString(ResourceKey = "Enum_AttemptOnline")]
        [EnumMap("Attempt Online")]
        SG_AttemptOnline,

        /// <summary>
        /// The s g_ host offline.
        /// </summary>
        [Brush("Red")]
        [DisplayString(ResourceKey = "Enum_HostOffline")]
        [EnumMap("Host Offline")]
        SG_HostOffline,

        /// <summary>
        /// The s g_ online local.
        /// </summary>
        [Brush("Green")]
        [DisplayString(ResourceKey = "Enum_SecsGemOnlineLocal")]
        [EnumMap("Online Local")]
        SG_OnlineLocal,

        /// <summary>
        /// The s g_ online remote.
        /// </summary>
        [Brush("Green")]
        [DisplayString(ResourceKey = "Enum_SecsGemOnlineRemote")]
        [EnumMap("Online Remote")]
        SG_OnlineRemote,

        /// <summary>
        /// The s g_ secs gem offline.
        /// </summary>
        [Brush("Red")]
        [DisplayString(ResourceKey = "Enum_SecsGemOffline")]
        [EnumMap("SecsGem Offline")]
        SG_SecsGemOffline
    }

    /// <summary>
    /// The sg link state enum.
    /// </summary>
    public enum SGLinkStateEnum
    {
        /// <summary>
        /// The s g_ disabled.
        /// </summary>
        [Brush("Red")]
        [DisplayString(ResourceKey = "Enum_Disabled")]
        [EnumMap("Disabled")]
        SG_Disabled,

        /// <summary>
        /// The s g_ enabled.
        /// </summary>
        [Brush("Red")]
        [DisplayString(ResourceKey = "Enum_EnabledNotCommunicating")]
        [EnumMap("Enabled/Not Communicating")]
        SG_Enabled,

        /// <summary>
        /// The s g_ communicating.
        /// </summary>
        [Brush("Green")]
        [DisplayString(ResourceKey = "Enum_EnabledCommunicating")]
        [EnumMap("Enabled/Communicating")]
        SG_Communicating,
    }

    /// <summary>
    /// The sg spool state enum.
    /// </summary>
    public enum SGSpoolStateEnum
    {
        /// <summary>
        /// The s g_ spool inactive.
        /// </summary>
        [Brush("Green")]
        [DisplayString(ResourceKey = "Enum_SpoolingNotActive")]
        [EnumMap("Spooling Not Active")]
        SG_SpoolInactive,

        /// <summary>
        /// The s g_ spool active.
        /// </summary>
        [Brush("Red")]
        [DisplayString(ResourceKey = "Enum_SpoolingActive")]
        [EnumMap("Spooling Active")]
        SG_SpoolActive,

        /// <summary>
        /// The s g_ spool full.
        /// </summary>
        [Brush("Red")]
        [DisplayString(ResourceKey = "Enum_SpoolFull")]
        [EnumMap("Spool Full")]
        SG_SpoolFull,
    }

    /// <summary>
    /// The sg e 10 state enum.
    /// </summary>
    public enum SGE10StateEnum
    {
        /// <summary>
        /// The s g_ productive.
        /// </summary>
        [Brush("Green")]
        [DisplayString(ResourceKey = "Enum_Productive")]
        [EnumMap("Productive")]
        SG_Productive,

        /// <summary>
        /// The s g_ standby.
        /// </summary>
        [Brush("Blue")]
        [DisplayString(ResourceKey = "Enum_Standby")]
        [EnumMap("Standby")]
        SG_Standby,

        /// <summary>
        /// The s g_ engineering.
        /// </summary>
        [Brush("Red")]
        [DisplayString(ResourceKey = "Enum_Engineering")]
        [EnumMap("Engineering")]
        SG_Engineering,

        /// <summary>
        /// The s g_ scheduled down time.
        /// </summary>
        [Brush("Cyan")]
        [DisplayString(ResourceKey = "Enum_ScheduledDownTime")]
        [EnumMap("Scheduled Down Time")]
        SG_ScheduledDownTime,

        /// <summary>
        /// The s g_ unscheduled down.
        /// </summary>
        [Brush("Orange")]
        [DisplayString(ResourceKey = "Enum_UnscheduledDown")]
        [EnumMap("Unscheduled Down")]
        SG_UnscheduledDown,

        /// <summary>
        /// The s g_ non scheduled time.
        /// </summary>
        [Brush("Blue")]
        [DisplayString(ResourceKey = "Enum_NonScheduledTime")]
        [EnumMap("Non-scheduled Time")]
        SG_NonScheduledTime,
    }

    /// <summary>
    /// The sg handler link state enum.
    /// </summary>
    public enum SGHandlerLinkStateEnum
    {
        /// <summary>
        /// The s g_ connected.
        /// </summary>
        [Brush("Green")]
        [DisplayString(ResourceKey = "Enum_Connected")]
        [EnumMap("Connected")]
        SG_Connected,

        /// <summary>
        /// The s g_ not connected.
        /// </summary>
        [Brush("Red")]
        [DisplayString(ResourceKey = "Enum_NotConnected")]
        [EnumMap("Not Connected")]
        SG_NotConnected,
    }

    /// <summary>
    /// The sg remote cmd ack.
    /// </summary>
    public enum SGRemoteCmdAck
    {
        /// <summary>
        /// The cm d_ ha s_ bee n_ performe d_ hcack.
        /// </summary>
        CMD_HAS_BEEN_PERFORMED_HCACK,

        /// <summary>
        /// The cm d_ doe s_ no t_ exis t_ hcack.
        /// </summary>
        CMD_DOES_NOT_EXIST_HCACK,

        /// <summary>
        /// The cm d_ canno t_ b e_ performe d_ no w_ hcack.
        /// </summary>
        CMD_CANNOT_BE_PERFORMED_NOW_HCACK,

        /// <summary>
        /// The cm d_ ha s_ ba d_ paramete r_ hcack.
        /// </summary>
        CMD_HAS_BAD_PARAMETER_HCACK,

        /// <summary>
        /// The cm d_ wil l_ perfor m_ late r_ hcack.
        /// </summary>
        CMD_WILL_PERFORM_LATER_HCACK,

        /// <summary>
        /// The cm d_ rejecte d_ alread y_ desire d_ conditio n_ hcack.
        /// </summary>
        CMD_REJECTED_ALREADY_DESIRED_CONDITION_HCACK,

        /// <summary>
        /// The cm d_ n o_ suc h_ objec t_ exis t_ hcack.
        /// </summary>
        CMD_NO_SUCH_OBJECT_EXIST_HCACK,

        /// <summary>
        /// The cm d_ handle r_ rejec t_ hcack.
        /// </summary>
        CMD_HANDLER_REJECT_HCACK,

        /// <summary>
        /// The cm d_ handle r_ timeou t_ hcack.
        /// </summary>
        CMD_HANDLER_TIMEOUT_HCACK,

        /// <summary>
        /// The cm d_ handle r_ proces s_ fai l_ hcack.
        /// </summary>
        CMD_HANDLER_PROCESS_FAIL_HCACK
    }

    /// <summary>
    /// The sg sate.
    /// </summary>
    public enum SGState
    {
        /// <summary>
        /// The idle.
        /// </summary>
        IDLE,

        /// <summary>
        /// The starting.
        /// </summary>
        STARTING,

        /// <summary>
        /// The closing.
        /// </summary>
        CLOSING,

        /// <summary>
        /// The wafer map downloading.
        /// </summary>
        WAFERMAPDOWNLOADING,

        /// <summary>
        /// The wafer map Uploading.
        /// </summary>
        WAFERMAPUPLOADING,

        /// <summary>
        /// Data ser uploading
        /// </summary>
        DATASETUPLOADING,
    }

    /// <summary>
    /// The blockreason.
    /// </summary>
    public enum BLOCKREASON
    {
        /// <summary>
        /// The no t_ blocked.
        /// </summary>
        NOT_BLOCKED,

        /// <summary>
        /// The unknown.
        /// </summary>
        UNKNOWN,

        /// <summary>
        /// The safet y_ threshold.
        /// </summary>
        SAFETY_THRESHOLD,

        /// <summary>
        /// The erro r_ condition.
        /// </summary>
        ERROR_CONDITION,

        /// <summary>
        /// The parametri c_ exception.
        /// </summary>
        PARAMETRIC_EXCEPTION,

        /// <summary>
        /// The abortin g_ aborted.
        /// </summary>
        ABORTING_ABORTED,

        /// <summary>
        /// The pausin g_ paused.
        /// </summary>
        PAUSING_PAUSED,

        /// <summary>
        /// The reserve d 1.
        /// </summary>
        RESERVED1,

        /// <summary>
        /// The reserve d 2.
        /// </summary>
        RESERVED2,

        /// <summary>
        /// The reserve d 3.
        /// </summary>
        RESERVED3,

        /// <summary>
        /// The ma x_ blockedreason.
        /// </summary>
        MAX_BLOCKEDREASON
    }

    /// <summary>
    /// The ep t_ state.
    /// </summary>
    public enum EPT_STATE
    {
        /// <summary>
        /// The ep t_ idle.
        /// </summary>
        EPT_IDLE,

        /// <summary>
        /// The ep t_ busy.
        /// </summary>
        EPT_BUSY,

        /// <summary>
        /// The ep t_ blocked.
        /// </summary>
        EPT_BLOCKED,

        /// <summary>
        /// The ep t_ n o_ state.
        /// </summary>
        EPT_NO_STATE
    }

    /// <summary>
    /// The ep t_ tas k_ type.
    /// </summary>
    public enum EPT_TASK_TYPE
    {
        /// <summary>
        /// The n 0_ task.
        /// </summary>
        N0_TASK,

        /// <summary>
        /// The unspecified.
        /// </summary>
        UNSPECIFIED,

        /// <summary>
        /// The process.
        /// </summary>
        PROCESS,

        /// <summary>
        /// The support.
        /// </summary>
        SUPPORT,

        /// <summary>
        /// The equipmen t_ maintenance.
        /// </summary>
        EQUIPMENT_MAINTENANCE,

        /// <summary>
        /// The equipmen t_ diagnostics.
        /// </summary>
        EQUIPMENT_DIAGNOSTICS,

        /// <summary>
        /// The waiting.
        /// </summary>
        WAITING,

        /// <summary>
        /// The ma x_ tasktype.
        /// </summary>
        MAX_TASKTYPE
    }
}