using MitLib.InfrastructureModules.Data;

namespace MitLib.Modules.DataLog.OperatorMonitorWizard
{
    public delegate void WizardSendMsgToHandlerRequest(OPERATOR_PROCESS_STATE state);

    public delegate void WizardCancelRequest();

    public delegate void WizardFinishRequest();
}