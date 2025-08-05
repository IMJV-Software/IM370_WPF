// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LotReportView.xaml.cs" company="MIT">
//   
// </copyright>
// <summary>
//   Interaction logic for LotReportView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Reports.Views
{
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Behavior;
    using MitLib.Modules.Reports.ViewModels;
    using Microsoft.Practices.Prism.Regions;
    using Microsoft.Practices.Prism.Commands;
    using System.Windows.Controls;
    using System.ComponentModel;
    using System.Windows;
    using System.Windows.Data;
    using System.Linq;
    using System.Windows.Shapes;
    /// <summary>
    /// Interaction logic for LotReportView.xaml
    /// </summary>
   // [Export("GUILogView")]
   // [ViewExport(RegionName = RegionNames.DatalogMainRegion)]
    [ViewSortHint("20")]
    [Export]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public partial class GUILogView
    {
        #region Constructors and Destructors
        /// <summary>
        ///  The Lot Report View
        /// </summary>
        public GUILogView()
        {
            InitializeComponent();
        }
        #endregion

        #region Public Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public GUILogViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }

            get { return (GUILogViewModel)this.DataContext; }
        }
        #endregion

        private void DataGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ViewModel.OnMouseDoubleClick();
        }
    }
}
