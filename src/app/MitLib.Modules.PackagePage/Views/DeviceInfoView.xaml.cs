// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DeviceInfoView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for DeviceInfoView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.PackagePage.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.PackagePage.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    [ViewSortHint("01")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class DeviceInfoView
    {
        public DeviceInfoView()
        {
            InitializeComponent();
        }

        #region Public Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public DeviceInfoViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}