// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataLogCassetteInfoView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for DataLogCassetteInfoView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.PackagePage.DataLogViews
{
    using Microsoft.Practices.Prism.Regions;
    using System.ComponentModel.Composition;

    /// <summary>
    /// Interaction logic for ProcessInfoView.xaml
    /// </summary>
    //[Export("DataLogCassetteInfoView")]
    //[ViewExport(RegionName = RegionNames.DataLogDeviceInfoRegion)]
    [ViewSortHint("01")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class DataLogCassetteInfoView
    {
        public DataLogCassetteInfoView()
        {
            InitializeComponent();
        }

        #region Public Properties

        //[Import]
        //[SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
        //        Justification = "Needs to be a property to be composed by MEF")]
        //public CassetteInfoViewModel ViewModel
        //{
        //    set
        //    {
        //        this.DataContext = value;
        //    }
        //}

        #endregion Public Properties
    }
}