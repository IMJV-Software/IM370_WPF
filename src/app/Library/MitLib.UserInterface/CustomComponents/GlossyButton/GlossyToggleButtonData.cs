using MitLib.Infrastructure.Data;
using System.ComponentModel;

namespace MitLib.UserInterface.CustomComponents.UIObjectDataClasses
{
    public class GlossyToggleButtonData : ViewModelBase
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public bool IsChecked
        {
            get { return (GetValue(() => IsChecked)); }
            set
            {
                SetValue(() => IsChecked, value);
                OnPropertyChanged("IsChecked");
            }
        }

        public bool IsEnabled
        {
            get { return (GetValue(() => IsEnabled)); }
            set { SetValue(() => IsEnabled, value); }
        }

        protected new void OnPropertyChanged(string name)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(name));
            }
        }
    }
}