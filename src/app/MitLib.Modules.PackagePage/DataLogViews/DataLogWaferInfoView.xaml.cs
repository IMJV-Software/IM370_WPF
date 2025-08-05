// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataLogWaferInfoView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for DataLogWaferInfoView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.PackagePage.DataLogViews
{
    using Microsoft.Practices.Prism.Regions;
    using System.ComponentModel.Composition;

    /// <summary>
    /// Interaction logic for DataLogWaferInfoView.xaml
    /// </summary>
    //[Export("DataLogWaferInfoView")]
    //[ViewExport(RegionName = RegionNames.DataLogDeviceInfoRegion)]
    [ViewSortHint("02")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class DataLogWaferInfoView
    {
        public DataLogWaferInfoView()
        {
            InitializeComponent();
        }

        #region Public Properties

        //[Import]
        //[SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
        //        Justification = "Needs to be a property to be composed by MEF")]
        //public WaferInfoViewModel ViewModel
        //{
        //    set
        //    {
        //        this.DataContext = value;
        //    }
        //}

        #endregion Public Properties
    }
}