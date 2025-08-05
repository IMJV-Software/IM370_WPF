// --------------------------------------------------------------------------------------------------------------------
// <copyright file="HelpMainView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for HelpMainView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Help.Views
{
    using MitLib.Modules.Help.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for HelpMainView.xaml
    /// </summary>
    //[Export("HelpMainView")]
    //[ViewExport(RegionName = RegionNames.WorkspaceRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class HelpMainView
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="HelpMainView"/> class.
        /// </summary>
        public HelpMainView()
        {
            InitializeComponent();
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        public HelpMainViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}