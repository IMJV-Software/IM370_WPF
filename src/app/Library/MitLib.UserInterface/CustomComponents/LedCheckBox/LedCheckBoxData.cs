using MitLib.Infrastructure.Data;
using System.Windows.Media;

namespace MitLib.UserInterface.CustomComponents.UIObjectDataClasses
{
    public class LedCheckBoxData : ViewModelBase
    {
        public bool IsOn
        {
            get { return (GetValue(() => IsOn)); }
            set { SetValue(() => IsOn, value); }
        }

        public string DisplayName
        {
            get { return (GetValue(() => DisplayName)); }
            set { SetValue(() => DisplayName, value); }
        }

        public string ToolTipContent
        {
            get { return (GetValue(() => ToolTipContent)); }
            set { SetValue(() => ToolTipContent, value); }
        }

        public Brush LedColor
        {
            get { return (GetValue(() => LedColor)); }
            set { SetValue(() => LedColor, value); }
        }

        public bool IsVisible
        {
            get { return (GetValue(() => IsVisible)); }
            set { SetValue(() => IsVisible, value); }
        }
    }
}