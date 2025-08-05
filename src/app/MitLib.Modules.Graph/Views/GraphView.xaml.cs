// --------------------------------------------------------------------------------------------------------------------
// <copyright file="GraphView.xml.cs" company="">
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
    [Export("GraphView")]
    //   //[ViewExport(RegionName = RegionNames.DatalogMainRegion)]
    //  [ViewSortHint("15")]
    public partial class GraphView : UserControl
    {
        public GraphView()
        {
            InitializeComponent();
        }

        #region Public Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public GraphViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}