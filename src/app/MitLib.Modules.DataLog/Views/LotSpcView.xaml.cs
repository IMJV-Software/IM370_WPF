// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LotSpcView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for LotSpcView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.DataLog.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.DataLog.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for LotSpcView.xaml
    /// </summary>
    //[Export("LotSpcView")]
    ////[ViewExport(RegionName = RegionNames.DatalogMainRegion)]
    [ViewSortHint("01")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class LotSpcView
    {
        #region Constructor and Destructor

        public LotSpcView()
        {
            InitializeComponent();
        }

        #endregion Constructor and Destructor

        #region Public Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public LotSpcViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}