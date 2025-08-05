using MitLib.Infrastructure.Data;
using MitLib.UserInterface.CustomComponents.UIObjectDataClasses;

namespace MitLib.UserInterface.CustomGroupedComponents.Core.UIObjectDataClasses
{
    public class MainControlButtonsData : ViewModelBase
    {
        public MainControlButtonsData()
        {
            StartButton = new LedButtonData()
            { IsEnabled = true };
            StopButton = new LedButtonData()
            { IsEnabled = true };
            ResetButton = new LedButtonData()
            { IsEnabled = true };
            RestartButton = new LedButtonData();
            RejectInputButton = new LedButtonData(); 
            JogButton = new LedToggleButtonData();
        }

        public LedButtonData StartButton
        {
            get { return (GetValue(() => StartButton)); }
            set { SetValue(() => StartButton, value); }
        }

        public LedButtonData StopButton
        {
            get { return (GetValue(() => StopButton)); }
            set { SetValue(() => StopButton, value); }
        }

        public LedButtonData ResetButton
        {
            get { return (GetValue(() => ResetButton)); }
            set { SetValue(() => ResetButton, value); }
        }

        public LedButtonData RestartButton
        {
            get { return (GetValue(() => RestartButton)); }
            set { SetValue(() => RestartButton, value); }
        }

        public LedButtonData RejectInputButton
        {
            get { return (GetValue(() => RejectInputButton)); }
            set { SetValue(() => RejectInputButton, value); }
        }

        public LedToggleButtonData JogButton
        {
            get { return (GetValue(() => JogButton)); }
            set { SetValue(() => JogButton, value); }
        }

        public void SetButtonEnabled(bool input)
        {
            RestartButton.IsEnabled = input;
            RejectInputButton.IsEnabled = input;
        }
    }
}