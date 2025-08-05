// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DynamicGraphView.xml.cs" company="">
//
// </copyright>
// <summary>
//   The Graph View .
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System.Windows.Controls;

namespace MitLib.Modules.Graph.Views
{
    using MitLib.Modules.Graph.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for GraphView.xaml
    /// </summary>
    /// /// <summary>
    /// Interaction logic for LotSpcView.xaml
    /// </summary>
    [Export("DynamicGraphView")]
    //  //[ViewExport(RegionName = RegionNames.DatalogMainRegion)]
    //  [ViewSortHint("15")]
    public partial class DynamicGraphView : UserControl
    {
        public DynamicGraphView()
        {
            InitializeComponent();
        }

        #region Public Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public DynamicGraphViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}