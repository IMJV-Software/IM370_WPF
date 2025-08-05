// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataLogWaferTableModuleView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for DataLogWaferTableModuleView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.PackagePage.DataLogViews
{
    using Microsoft.Practices.Prism.Regions;
    using System.ComponentModel.Composition;

    /// <summary>
    /// Interaction logic for DataLogWaferAlignmentView.xaml
    /// </summary>
    //[Export("DataLogWaferTableModuleView")]
    //[ViewExport(RegionName = RegionNames.DataLogProcessInfoRegion)]
    [ViewSortHint("05")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class DataLogWaferTableModuleView
    {
        public DataLogWaferTableModuleView()
        {
            InitializeComponent();
        }

        #region Public Properties

        //[Import]
        //[SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
        //        Justification = "Needs to be a property to be composed by MEF")]
        //public WaferTableModuleViewModel ViewModel
        //{
        //    set
        //    {
        //        this.DataContext = value;
        //    }
        //}

        #endregion Public Properties
    }
}