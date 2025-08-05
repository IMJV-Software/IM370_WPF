using Microsoft.Practices.Prism.Regions;
using MitLib.Modules.Recipes.ViewModels;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;

namespace MitLib.Modules.Recipes.Views
{
    /// <summary>
    /// Interaction logic for PackageMainView.xaml
    /// </summary>
    [PartCreationPolicy(CreationPolicy.Shared)]
    [ViewSortHint("02")]
    [Export]
    public partial class PackageMainView : UserControl
    {
        public PackageMainView()
        {
            InitializeComponent();
        }

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public PackageMainViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }
    }
}