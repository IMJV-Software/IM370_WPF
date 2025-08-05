namespace MitLib.Modules.Core.Views
{
    using MitLib.Modules.Core.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for CoreLampsView.xaml
    /// </summary>
    //[Export("CoreLamps")]
    //[ViewExport(RegionName = CoreRegionNames.HeaderLampRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class LampsHeaderView
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="LampsHeaderView" /> class.
        /// </summary>
        public LampsHeaderView()
        {
            InitializeComponent();
        }

        /// <summary>
        ///     Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        public LampsHeaderViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }
    }
}