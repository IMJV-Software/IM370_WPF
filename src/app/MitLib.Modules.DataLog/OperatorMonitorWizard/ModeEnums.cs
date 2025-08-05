using MitLib.Infrastructure.Behavior;

namespace MitLib.Modules.DataLog.OperatorMonitorWizard
{
    public enum ModeEnums
    {
        None,

        [DisplayString(ResourceKey = "Please Wait...")]
        Wait,

        [DisplayString(ResourceKey = "Click Next When it is Done.")]
        WaitForRespond,

        Completed,
    }
}