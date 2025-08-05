// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataLogNavigationItemView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for DataLogNavigationItemView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.DataLog.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.DataLog.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for DataLogNavigationItemView.xaml
    /// </summary>
    //[Export("DataLogNavigationItemView")]
    ////[ViewExport(RegionName = RegionNames.NavigatorRegion)]
    [ViewSortHint("05")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class DataLogNavigationItemView
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DataLogNavigationItemView" /> class.
        /// </summary>
        public DataLogNavigationItemView()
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
        public DataLogNavigationItemViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}