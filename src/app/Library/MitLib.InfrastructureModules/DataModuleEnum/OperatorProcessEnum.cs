using MitLib.Infrastructure.Behavior;

namespace MitLib.InfrastructureModules.Data
{
    // For Operator Process
    public enum OPERATOR_PROCESS
    {
        NO_PROCESS_ONGOING,
        VISION_SETUP,
    };

    public enum OPERATOR_PROCESS_STATE
    {
        IDLE,

        [DisplayString(ResourceKey = "Process Done!")]
        PROCESS_DONE,

        [DisplayString(ResourceKey = "Machine Listening Vision Command.")]
        MACHINE_LISTENING_VISION_COMMAND,
    };
}