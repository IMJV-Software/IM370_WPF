// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataLogReelAutoChangerDeviceInfoView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for DataLogReelAutoChangerDeviceInfoView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.ReelAutoChanger.Views
{
    using System.Windows.Controls;
    using Microsoft.Practices.Prism.Regions;
    using System.ComponentModel.Composition;
    using MitLib.Modules.ReelAutoChanger.ViewModels;

    /// <summary>
    /// Interaction logic for DataLogReelAutoChangerDeviceInfoView.xaml
    /// </summary>
    [ViewSortHint("08")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class DataLogReelAutoChangerDeviceInfoView : UserControl
    {
        public DataLogReelAutoChangerDeviceInfoView()
        {
            InitializeComponent();
        }

        #region Public Properties

        [Import]
        public ReelAutoChangerDeviceInfoPageModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}
