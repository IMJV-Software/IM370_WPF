using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MitLib.Modules.ReelAutoChanger.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.ReelAutoChanger.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Windows.Controls;

    /// <summary>
    /// Interaction logic for DatalogReelAutoChangerOperatorView.xaml
    /// </summary>
    [ViewSortHint("05")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class DatalogReelAutoChangerOperatorView : UserControl
    {
        public DatalogReelAutoChangerOperatorView()
        {
            InitializeComponent();
        }

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
               Justification = "Needs to be a property to be composed by MEF")]
        public DatalogReelAutoChangerOperatorViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }
    }
}
