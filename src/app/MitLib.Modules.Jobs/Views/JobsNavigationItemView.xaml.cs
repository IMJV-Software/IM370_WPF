// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SetupNavigationItemView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for SetupNavigationItem.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

#define CODE_ANALYSIS

namespace MitLib.Modules.Jobs.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.Jobs.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for JobsNavigationItemView.xaml
    /// </summary>
    //[Export("JobsNavigationItemView")]// MQ: where to import?
    //[ViewExport(RegionName = RegionNames.NavigatorRegion)]
    [ViewSortHint("01")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class JobsNavigationItemView // : UserControl
    {
        #region Constructors and Distructors

        /// <summary>
        ///  Initializes a new instance of the <see cref=" JobsNavigationItemView"/> class.
        /// </summary>
        public JobsNavigationItemView()
        {
            this.InitializeComponent();
        }

        #endregion Constructors and Distructors

        #region Public Properties

        /// <summary>
        /// Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        public JobsNavigationItemViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}