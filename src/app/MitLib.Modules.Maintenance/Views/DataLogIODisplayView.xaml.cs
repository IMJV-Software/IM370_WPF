// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataLogIODisplayView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for DataLogIODisplayView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Maintenance.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.Maintenance.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Windows.Controls;

    /// <summary>
    /// Interaction logic for DataLogIODisplayView.xaml
    /// </summary>

    //[Export("DataLogIODisplayView")]
    ////[ViewExport(RegionName = RegionNames.DatalogMainRegion)]
    [ViewSortHint("06")]
    [Export]
    public partial class DataLogIODisplayView : UserControl
    {
        public DataLogIODisplayView()
        {
            InitializeComponent();
        }

        #region Public Properties

        /// <summary>
        ///     Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        public DataLogIODisplayViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}