namespace MitLib.Modules.Help.Views
{
    using MitLib.Modules.Help.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for HelpDisplayContainerView.xaml
    /// </summary>
    ///  using MitLib.Infrastructure.Behavior;
    //[Export("HelpDisplayContainerView")]
    //[ViewExport(RegionName = HelpRegionNames.HelpDisplayRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class HelpDisplayContainerView
    {
        public HelpDisplayContainerView()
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
        public HelpDisplayContainerViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Properties
    }
}