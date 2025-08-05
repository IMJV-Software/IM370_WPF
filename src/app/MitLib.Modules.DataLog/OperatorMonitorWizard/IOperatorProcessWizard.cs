using MitLib.InfrastructureModules.Data;

namespace MitLib.Modules.DataLog.OperatorMonitorWizard
{
    internal interface IOperatorProcessWizard
    {
        event WizardSendMsgToHandlerRequest WizardSendMsgToHandlerRequestEventHandler;

        event WizardCancelRequest WizardCancelRequest;

        event WizardFinishRequest WizardFinishRequest;

        void Begin();

        void Update(OPERATOR_PROCESS_STATE processState);

        void SetMessageDisplay(string Msg);

        void EnableNextBtn(bool bEnable);
    }
}