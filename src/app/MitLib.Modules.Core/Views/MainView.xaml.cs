// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MainView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for MainView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Core.Views
{
    using MitLib.Modules.Core.ViewModels;
    using System.ComponentModel.Composition;

    /// <summary>
    ///     Interaction logic for MainView.xaml
    /// </summary>
    //[Export("MainView")]
    //[ViewExport(RegionName = RegionNames.WorkspaceRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class MainView
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MainView"/> class.
        /// </summary>
        public MainView()
        {
            this.InitializeComponent();
        }

        #endregion Constructors and Destructors

        #region Properties

        /// <summary>
        /// Sets the view model.
        /// </summary>
        [Import]
        private MainViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Properties
    }
}