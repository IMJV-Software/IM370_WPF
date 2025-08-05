using MitLib.Infrastructure.Data;
using System.ComponentModel.Composition;

namespace MitLib.Modules.UserAccount.ViewModels
{
    [Export]
    public class UpdateUserTypeListViewModel : ViewModelBase
    {
        [ImportingConstructor]
        public UpdateUserTypeListViewModel()
        {
            UserTypeList = LoadUserTypeList();
        }

        private string[] LoadUserTypeList()
        {
            string[] strArray =
            {
                "Operator",
                "Technician",
                "Engineer",
                "SuperUser",
            };
            return strArray;
        }

        public string[] UserTypeList
        {
            get { return GetValue(() => UserTypeList); }

            set { SetValue(() => UserTypeList, value); }
        }
    }
}