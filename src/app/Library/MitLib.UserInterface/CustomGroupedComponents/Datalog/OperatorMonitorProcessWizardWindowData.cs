using MitLib.Infrastructure.Data;
using System.Windows.Input;

namespace MitLib.UserInterface.CustomGroupedComponents.Datalog.UIObjectDataClasses
{
    public class OperatorMonitorProcessWizardWindowData : ViewModelBase
    {
        // Constructor
        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="OperatorMonitorProcessWizardWindowData" /> class.
        ///     Parameterless constructor for design time
        /// </summary>
        public OperatorMonitorProcessWizardWindowData()
        {
            IsBtnNextEnable = true;
        }
        ///
        #endregion Constructors and Destructors

        //
        public string Title
        {
            get { return GetValue(() => Title); }
            set { SetValue(() => Title, value); }
        }

        public string DisplayText
        {
            get { return GetValue(() => DisplayText); }
            set { SetValue(() => DisplayText, value); }
        }

        public string MessageDisplayText
        {
            get { return GetValue(() => MessageDisplayText); }
            set { SetValue(() => MessageDisplayText, value); }
        }

        public string ModeText
        {
            get { return GetValue(() => ModeText); }
            set { SetValue(() => ModeText, value); }
        }

        public int ProgressBarValue
        {
            get { return GetValue(() => ProgressBarValue); }
            set { SetValue(() => ProgressBarValue, value); }
        }

        public bool IsProgressBarVisible
        {
            get { return GetValue(() => IsProgressBarVisible); }
            set { SetValue(() => IsProgressBarVisible, value); }
        }

        public bool IsBtnCancelVisible
        {
            get { return GetValue(() => IsBtnCancelVisible); }
            set { SetValue(() => IsBtnCancelVisible, value); }
        }

        public bool IsBtnNextVisible
        {
            get { return GetValue(() => IsBtnNextVisible); }
            set { SetValue(() => IsBtnNextVisible, value); }
        }

        public bool IsBtnFinishVisible
        {
            get { return GetValue(() => IsBtnFinishVisible); }
            set { SetValue(() => IsBtnFinishVisible, value); }
        }

        public bool IsBtnNextEnable
        {
            get { return GetValue(() => IsBtnNextEnable); }
            set { SetValue(() => IsBtnNextEnable, value); }
        }

        public ICommand CmdCancel { get; set; }

        public ICommand CmdNext { get; set; }

        public ICommand CmdFinish { get; set; }
    }
}