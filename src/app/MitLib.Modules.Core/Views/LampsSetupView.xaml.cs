namespace MitLib.Modules.Core.Views
{
    using MitLib.Modules.Core.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for SetupLampsView.xaml
    /// </summary>
    //[Export("SetupLamps")]
    //[ViewExport(RegionName = RegionNames.SetupLampRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class SetupLampsView
    {
        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="SetupLightsView" /> class.
        /// </summary>
        public SetupLampsView()
        {
            this.InitializeComponent();
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        ///     Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        public LampsSetupViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}