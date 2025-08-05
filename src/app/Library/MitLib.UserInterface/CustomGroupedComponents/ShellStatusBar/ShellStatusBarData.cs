using MitLib.UserInterface.CustomComponents.UIObjectDataClasses;

namespace MitLib.UserInterface.CustomGroupedComponents.UIObjectDataClasses
{
    public class ShellStatusBarData
    {
        public string Version { get; set; }
        public LedCheckBoxData ControlLedCheckBoxData { get; set; }
        public LedCheckBoxData LinkLedCheckBoxData { get; set; }
        public LedCheckBoxData SpoolLedCheckBoxData { get; set; }
        public LedCheckBoxData GreenLedCheckBoxData { get; set; }
        public LedCheckBoxData E10LedCheckBoxData { get; set; }
        public LedCheckBoxData ModeLedCheckBoxData { get; set; }
    }
}