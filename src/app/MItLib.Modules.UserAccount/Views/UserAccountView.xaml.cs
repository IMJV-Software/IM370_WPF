using Microsoft.Practices.Prism.Regions;
using MitLib.Modules.UserAccount.ViewModels;
using System.ComponentModel.Composition;
using System.Windows.Controls;

namespace MitLib.Modules.UserAccount.Views
{
    /// <summary>
    /// Interaction logic for ChangePasswordView.xaml
    /// </summary>
    //[Export("UserAccountView")]
    //[ViewExport(RegionName = RegionNames.SetupMainRegion)]
    [ViewSortHint("04")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class UserAccountView : UserControl
    {
        public IRegionManager regionManager;

        public UserAccountView()
        {
            InitializeComponent();
        }

        [Import]
        public UserAccountViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }
    }
}