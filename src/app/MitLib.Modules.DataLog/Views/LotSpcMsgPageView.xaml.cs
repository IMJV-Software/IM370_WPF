namespace MitLib.Modules.DataLog.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.DataLog.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Windows.Controls;

    /// <summary>
    /// Interaction logic for LotSpcMsgPageView.xaml
    /// </summary>
    //[Export("LotSpcMsgPageView")]
    ////[ViewExport(RegionName = DatalogRegionNames.LotSpcBaseRegion)]
    [ViewSortHint("05")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class LotSpcMsgPageView : UserControl
    {
        public LotSpcMsgPageView()
        {
            InitializeComponent();
        }

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
               Justification = "Needs to be a property to be composed by MEF")]
        public LotSpcMsgPageViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }
    }
}