using MitLib.Infrastructure.Behavior;
using MitLib.InfrastructureModules.Data;
using MitLib.UserInterface.CustomGroupedComponents.Datalog.UIComponents;
using MitLib.UserInterface.CustomGroupedComponents.Datalog.UIObjectDataClasses;
using System.Linq;

namespace MitLib.Modules.DataLog.OperatorMonitorWizard
{
    public class OperatorMonitorWizardBase
    {
        public OperatorMonitorWizardBase()
        {
 
            Timer = new System.Timers.Timer(500)
            {
                AutoReset = true,
                Enabled = true,
            };

            Timer.Elapsed += Timer_Elapsed;
            Timer.Stop();
        }

        private ModeEnums modeEnums;
        private System.Timers.Timer Timer;

        internal ModeEnums ModeEnums
        {
            get { return modeEnums; }
            set
            {
                modeEnums = value;
                OnModeEnumsChanged(value);
            }
        }

        internal OPERATOR_PROCESS_STATE currentState;

        internal OperatorMonitorProcessWizardWindow operatorMonitorProcessWizardWindow;
        internal OperatorMonitorProcessWizardWindowData operatorMonitorProcessWizardWindowData;

        public event WizardSendMsgToHandlerRequest WizardSendMsgToHandlerRequestEventHandler;

        public event WizardCancelRequest WizardCancelRequest;

        public event WizardFinishRequest WizardFinishRequest;

        public void Begin()
        {
            operatorMonitorProcessWizardWindow = new OperatorMonitorProcessWizardWindow();
            operatorMonitorProcessWizardWindow.LostKeyboardFocus += OperatorMonitorProcessWizardWindow_LostKeyboardFocus;
            operatorMonitorProcessWizardWindow.DataContext = operatorMonitorProcessWizardWindowData;

        }

        private void OperatorMonitorProcessWizardWindow_LostKeyboardFocus(object sender, System.Windows.Input.KeyboardFocusChangedEventArgs e)
        {
            ///
            ///remove : causing the ui kept set focus to this dialog.
            /// thus unable to click on other boxes
            ///
            //var window = sender as OperatorMonitorProcessWizardWindow;
            //window.Activate();
            //window.Focus();
        }

        protected virtual void OnWizardSendMsgToHandlerRequest()
        {
            if (WizardSendMsgToHandlerRequestEventHandler != null)
                WizardSendMsgToHandlerRequestEventHandler.Invoke(currentState);

            // clear message
            SetMessageDisplay("");
        }

        protected virtual void OnWizardCancelRequest()
        {
            if (WizardCancelRequest != null)
                WizardCancelRequest.Invoke();
        }

        protected virtual void OnWizardFinishRequest()
        {
            if (WizardFinishRequest != null)
                WizardFinishRequest.Invoke();
        }

        protected void ShowWizard()
        {
            if (!operatorMonitorProcessWizardWindow.IsVisible)
            {
                operatorMonitorProcessWizardWindow.Show();
            }
        }

        public virtual void Update(OPERATOR_PROCESS_STATE processState)
        {
        }

        public void SetMessageDisplay(string Msg)
        {
            operatorMonitorProcessWizardWindowData.MessageDisplayText = Msg;
        }

        public void EnableNextBtn(bool bEnable)
        {
            operatorMonitorProcessWizardWindowData.IsBtnNextEnable = bEnable;
        }

        internal void SetDisplayText(OPERATOR_PROCESS_STATE processState)
        {
            string displayText = string.Empty;
            var attributes = (DisplayStringAttribute[])processState.GetType().GetMember(processState.ToString()).First().GetCustomAttributes(typeof(DisplayStringAttribute), false);
            if (attributes.Length > 0 && (!string.IsNullOrEmpty(attributes[0].ResourceKey)))
                displayText = attributes[0].ResourceKey;

            operatorMonitorProcessWizardWindowData.DisplayText = displayText;
        }

        private void Timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            switch (modeEnums)
            {
                case ModeEnums.Wait:
                    {
                        operatorMonitorProcessWizardWindowData.ProgressBarValue += 5;

                        if (operatorMonitorProcessWizardWindowData.ProgressBarValue == 100)
                        {
                            operatorMonitorProcessWizardWindowData.ProgressBarValue = 0;
                        }
                    }
                    break;
            }
        }

        private void OnModeEnumsChanged(ModeEnums modeEnums)
        {
            string displayText = string.Empty;
            var attributes = (DisplayStringAttribute[])modeEnums.GetType().GetMember(modeEnums.ToString()).First().GetCustomAttributes(typeof(DisplayStringAttribute), false);
            if (attributes.Length > 0 && (!string.IsNullOrEmpty(attributes[0].ResourceKey)))
                displayText = attributes[0].ResourceKey;

            operatorMonitorProcessWizardWindowData.ModeText = displayText;

            switch (modeEnums)
            {
                case ModeEnums.None:
                    {
                        operatorMonitorProcessWizardWindowData.IsProgressBarVisible = false;
                        Timer.Stop();
                    }
                    break;

                case ModeEnums.Wait:
                    {
                        operatorMonitorProcessWizardWindowData.IsProgressBarVisible = true;
                        Timer.Start();
                    }
                    break;

                case ModeEnums.WaitForRespond:
                    {
                        operatorMonitorProcessWizardWindowData.IsProgressBarVisible = false;
                        Timer.Stop();
                    }
                    break;

                case ModeEnums.Completed:
                    {
                        operatorMonitorProcessWizardWindowData.ProgressBarValue = 100;
                        Timer.Stop();
                    }
                    break;
            }
        }


    }
}