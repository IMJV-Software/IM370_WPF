// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ProcessInfoView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for ProcessInfoView.xaml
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
    //[Export("ProcessInfoView")]
    //[ViewExport(RegionName = RegionNames.PackageInfoMainRegion)]
    [ViewSortHint("02")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class ProcessInfoView
    {
        public ProcessInfoView()
        {
            InitializeComponent();
        }

        #region Public Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public ProcessInfoViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}