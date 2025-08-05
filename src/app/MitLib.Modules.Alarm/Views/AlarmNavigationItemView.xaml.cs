// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AlarmNavigationItemView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for AlarmNavigationItemView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------
#define CODE_ANALYSIS

namespace MitLib.Modules.Alarm.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.Alarm.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    ///     Interaction logic for AlarmNavigationItemView.xaml
    /// </summary>
    //[Export("AlarmNavigationItemView")]
    //[ViewExport(RegionName = RegionNames.NavigatorRegion)]
    [ViewSortHint("06")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class AlarmNavigationItemView
    {
        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="AlarmNavigationItemView" /> class.
        /// </summary>
        public AlarmNavigationItemView()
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
        public AlarmNavigationItemViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}