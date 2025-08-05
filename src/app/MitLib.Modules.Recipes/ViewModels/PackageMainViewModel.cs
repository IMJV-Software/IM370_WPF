using Microsoft.Practices.Prism.Events;
using MitLib.Infrastructure.Data;
using MitLib.Infrastructure.Events;
using MitLib.Modules.Recipes.Properties;
using MITUserAccounts;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;

namespace MitLib.Modules.Recipes.ViewModels
{
    [Export]
    public class PackageMainViewModel : ViewModelBase
    {
        private IEventAggregator m_eventAggregator;
        private List<SubSecurityLevelDto> SubSecurityList = new List<SubSecurityLevelDto>();

        public string HeaderInfo
        {
            get
            {
                return Resources.TabHeaderPkgMgmt;
            }
        }

        public bool isaccessright
        {
            get { return GetValue(() => isaccessright); }
            set { SetValue(() => isaccessright, value); }
        }

        [ImportingConstructor]
        public PackageMainViewModel(IEventAggregator _eventAggregator)
        {
            m_eventAggregator = _eventAggregator;

            m_eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
        }

        private void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            SubSecurityList = Datalist.Item2;
            User user = Datalist.Item1;
            isaccessright = ((int)user.m_nAccountType < (int)MITUserAccounts.User.USER_TYPE.USER_ENGINEER) ? false : true;
        }
    }
}