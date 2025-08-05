using MitLib.Infrastructure.Data;
using System.Windows.Input;

namespace MitLib.UserInterface.CustomComponents.UIObjectDataClasses
{
    public class GlossyButtonData : ViewModelBase
    {
        public ICommand Command
        {
            get { return (GetValue(() => Command)); }
            set { SetValue(() => Command, value); }
        }

        public bool IsEnabled
        {
            get { return (GetValue(() => IsEnabled)); }
            set { SetValue(() => IsEnabled, value); }
        }
    }
}