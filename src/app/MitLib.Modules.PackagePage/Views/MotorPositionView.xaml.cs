// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MotorPositionView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for MotorPositionView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.PackagePage.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.PackagePage.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for ProcessInfoView.xaml
    /// </summary>
    //[Export("MotorPositionView")]
    //[ViewExport(RegionName = RegionNames.PackageInfoMainRegion)]
    [ViewSortHint("04")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class MotorPositionView
    {
        public MotorPositionView()
        {
            InitializeComponent();
        }

        #region Public Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public MotorPositionViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}