using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MitLib.UserControls.UCPkgSetting
{
    /// <summary>
    /// Interaction logic for DeviceWaferInfoView.xaml
    /// </summary>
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
