using System.Windows;
using System.Windows.Controls;

namespace MitLib.UserControls.UCPackagePageViews
{
    public partial class DeviceWaferInfoView : UserControl
    {
        public DeviceWaferInfoView()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty GroupHeaderProperty = DependencyProperty.Register("GroupHeader", typeof(string), typeof(DeviceWaferInfoView), new UIPropertyMetadata("Wafer Setting"));
        public static readonly DependencyProperty IsInputProperty = DependencyProperty.Register("IsInput", typeof(bool), typeof(DeviceWaferInfoView), new UIPropertyMetadata(true));

        public string GroupHeader
        {
            get { return (string)GetValue(GroupHeaderProperty); }
            set { SetValue(GroupHeaderProperty, value); }
        }

        public bool IsInput
        {
            get { return (bool)GetValue(IsInputProperty); }
            set { SetValue(IsInputProperty, value); }
        }
    }
}