// --------------------------------------------------------------------------------------------------------------------
// <copyright file="HelpNavigationItemView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for HelpNavigationItemView.xaml
// </summary>
// -------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Core.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.Core.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for MainNavigationItemView.xaml
    /// </summary>
    //[Export("MainNavigationItemView")]
    ////[ViewExport(RegionName = RegionNames.NavigatorRegion)]
    [ViewSortHint("09")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class MainNavigationItemView
    {
        #region Constructors and Destructors

        /// <summary>
        /// #region Constructors and Destructors
        /// <summary>
        /// Initializes a new instance of the <see cref="MainNavigationItemView" /> class.
        /// </summary>
        /// </summary>
        public MainNavigationItemView()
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
        public MainNavigationItemViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}