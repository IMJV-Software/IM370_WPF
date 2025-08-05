using MitLib.Modules.UserAccount.ViewModels;
using System.ComponentModel.Composition;
using System.Windows.Controls;
using System.Windows.Input;

namespace MitLib.Modules.UserAccount.Views
{
    /// <summary>
    /// Interaction logic for UserAccountEditView.xaml
    /// </summary>
    //[Export("UserAccountView")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class UserAccountEditView : UserControl
    {
        public UserAccountEditView()
        {
            InitializeComponent();
        }

        [Import]
        public UserAccountEditViewModel ViewModel
        {
            set
            {
                DataContext = value;
            }
        }

        private void ContextMenu_KeyDown(object sender, KeyEventArgs e)
        {
        }
    }
}