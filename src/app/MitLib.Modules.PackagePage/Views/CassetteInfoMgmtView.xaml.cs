namespace MitLib.Modules.PackagePage.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.PackagePage.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    [ViewSortHint("03")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class CassetteInfoMgmtView
    {
        public CassetteInfoMgmtView()
        {
            InitializeComponent();
        }

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public CassetteInfoMgmtViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }
    }
}