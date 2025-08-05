// --------------------------------------------------------------------------------------------------------------------
// <copyright file="HelpNavigationItemView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for HelpNavigationItemView.xaml
// </summary>
// -------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Help.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.Help.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for HelpNavigationItemView.xaml
    /// </summary>
    //[Export("HelpNavigationItemView")]
    ////[ViewExport(RegionName = RegionNames.NavigatorRegion)]
    [ViewSortHint("07")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class HelpNavigationItemView
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="HelpNavigationItemView" /> class.
        /// </summary>
        public HelpNavigationItemView()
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
        public HelpNavigationItemViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}