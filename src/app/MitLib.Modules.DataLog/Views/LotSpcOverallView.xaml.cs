// </copyright>
// <summary>
//   Interaction logic for LotSpcOverallView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.DataLog.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.DataLog.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for LotSpcOverallView.xaml
    /// </summary>
    //[Export("LotSpcOverallView")]
    ////[ViewExport(RegionName = DatalogRegionNames.LotSpcBaseRegion)]
    [ViewSortHint("01")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class LotSpcOverallView
    {
        #region Constructors and Destructors

        public LotSpcOverallView()
        {
            InitializeComponent();
        }

        #endregion Constructors and Destructors

        #region Public Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public LotSpcOverallViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}