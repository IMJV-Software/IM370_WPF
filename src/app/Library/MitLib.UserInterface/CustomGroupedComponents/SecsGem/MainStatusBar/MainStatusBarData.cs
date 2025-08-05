using MitLib.Infrastructure.Data;
using MitLib.UserInterface.CustomComponents.UIObjectDataClasses;

namespace MitLib.UserInterface.CustomGroupedComponents.SecsGem.UIObjectDataClasses
{
    public class MainStatusBarData : ViewModelBase
    {
        public MainStatusBarData()
        {
            ControlLedCheckBoxData = new LedCheckBoxData
            {
                DisplayName = "Control",
            };

            LinkLedCheckBoxData = new LedCheckBoxData
            {
                DisplayName = "Link",
            };

            SpoolLedCheckBoxData = new LedCheckBoxData
            {
                DisplayName = "Spool: Spooling Not Active",
                IsOn = false
            };

            HandlerLedCheckBoxData = new LedCheckBoxData
            {
                DisplayName = "Handler",
            };

            E10LedCheckBoxData = new LedCheckBoxData
            {
                DisplayName = "E10:Standby",
            };

            Mode = "No Material";
        }

        public LedCheckBoxData ControlLedCheckBoxData
        {
            get { return (GetValue(() => ControlLedCheckBoxData)); }
            set { SetValue(() => ControlLedCheckBoxData, value); }
        }

        public LedCheckBoxData LinkLedCheckBoxData
        {
            get { return (GetValue(() => LinkLedCheckBoxData)); }
            set { SetValue(() => LinkLedCheckBoxData, value); }
        }

        public LedCheckBoxData SpoolLedCheckBoxData
        {
            get { return (GetValue(() => SpoolLedCheckBoxData)); }
            set { SetValue(() => SpoolLedCheckBoxData, value); }
        }

        public LedCheckBoxData HandlerLedCheckBoxData
        {
            get { return (GetValue(() => HandlerLedCheckBoxData)); }
            set { SetValue(() => HandlerLedCheckBoxData, value); }
        }

        public LedCheckBoxData E10LedCheckBoxData
        {
            get { return (GetValue(() => E10LedCheckBoxData)); }
            set { SetValue(() => E10LedCheckBoxData, value); }
        }

        public string Mode
        {
            get { return (GetValue(() => Mode)); }
            set { SetValue(() => Mode, value); }
        }
    }
}