// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SetupNavigationItemView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for SetupNavigationItem.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------
#define CODE_ANALYSIS

namespace MitLib.Modules.Setup.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.Setup.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    ///     Interaction logic for SetupNavigationItem.xaml
    /// </summary>
    //[Export("SetupNavigationItemView")]
    //////[ViewExport(RegionName = RegionNames.NavigatorRegion)]
    [ViewSortHint("04")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class SetupNavigationItemView
    {
        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="SetupNavigationItemView" /> class.
        /// </summary>
        public SetupNavigationItemView()
        {
            this.InitializeComponent();
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        public SetupNavigationItemViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}