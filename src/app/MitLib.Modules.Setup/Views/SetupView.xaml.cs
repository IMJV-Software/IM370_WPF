// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SetupView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for SetupView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.Setup.Views
{
    using MitLib.Modules.Setup.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Windows.Controls;

    /// <summary>
    ///     Interaction logic for SetupView.xaml
    /// </summary>
    //[Export("SetupView")]
    //////[ViewExport(RegionName = RegionNames.WorkspaceRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class SetupView : UserControl
    {
        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="SetupView" /> class.
        /// </summary>

        public SetupView()
        {
            this.InitializeComponent();
        }

        /// <summary>
        ///     Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        private SetupViewMode ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Constructors and Destructors
    }
}