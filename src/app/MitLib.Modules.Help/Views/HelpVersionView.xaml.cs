using MitLib.Modules.Help.ViewModels;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace MitLib.Modules.Help.Views
{
    /// <summary>
    /// Interaction logic for HelpVersionView.xaml
    /// </summary>
    //[Export("HelpVersionView")]
    //[ViewExport(RegionName = HelpRegionNames.HelpDisplayRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class HelpVersionView
    {
        public HelpVersionView()
        {
            InitializeComponent();
        }

        #region Properties

        /// <summary>
        ///     Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        public HelpVersionViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Properties
    }
}