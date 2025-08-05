// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataLogAllInputIODisplayView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for DataLogAllInputIODisplayView.xaml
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
    /// Interaction logic for DataLogAllInputIODisplayView.xaml
    /// </summary>
    //[Export("DataLogAllInputIODisplayView")]
    ////[ViewExport(RegionName = RegionNames.DatalogMainRegion)]
    [ViewSortHint("07")]
    [Export]
    public partial class DataLogAllInputIODisplayView : UserControl
    {
        public DataLogAllInputIODisplayView()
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
        public DataLogAllInputIODisplayViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}