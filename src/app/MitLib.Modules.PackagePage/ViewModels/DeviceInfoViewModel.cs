namespace MitLib.Modules.PackagePage.ViewModels
{
    using Infrastructure.Models;
    using Infrastructure.PackageDatas;
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Views;
    using MITUserAccounts;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Windows.Input;
    using MitLib.Infrastructure.Enums;
    using MitLib.Utility.IniFiles;
    using MitLib.Infrastructure.IniFile;

    [Export]
    public class DeviceInfoViewModel : ViewModelBase, IHeaderInfoProvider<string>, IActiveAware
    {
        private IEventAggregator eventAggregator { get; set; }
        private readonly IMachineDataService<SubSecurityLevelDto> subsecurityservice;
        public List<SubSecurityLevelDto> SubSecurityList = new List<SubSecurityLevelDto>();
        public event EventHandler IsActiveChanged;

        public ICommand cmdLoadPage { get; set; }

        private bool m_active;
        private bool m_bIsLoadedPackage;

        public bool isaccessright
        {
            get { return GetValue(() => isaccessright); }
            set { SetValue(() => isaccessright, value); }
        }

        public string HeaderInfo
        {
            get
            {
                return SubSecurityLevelPage.Device_Info;
            }
        }

        public bool IsDeviceInfoEditable
        {
            get { return GetValue(() => IsDeviceInfoEditable); }
            set { SetValue(() => IsDeviceInfoEditable, value); }
        }

        [ImportingConstructor]
        public DeviceInfoViewModel(IEventAggregator _eventAggregator, IMachineDataService<SubSecurityLevelDto> _subsecurityservice, IMachineService _machineService)
        {
            eventAggregator         = _eventAggregator;
            subsecurityservice      = _subsecurityservice;

            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SelectedPackageEditRequestEvent>().Subscribe(OnRecipeSelectedPackageDisplay, ThreadOption.UIThread);
            
            cmdLoadPage = new DelegateCommand(OnLoadPage);

            isaccessright = true;
        }

        public bool IsActive
        {
            get { return m_active; }
            set
            {
                m_active = value;
                if (value)
                {
                    if (!isaccessright)
                    {
                        MessageBoxView messagebox = new MessageBoxView("Unauthorized User ! Please Login As a Higher Level!!");
                        messagebox.ShowDialog();
                        return;
                    }
                }
            }
        }

        public void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;
            SubSecurityList = Datalist.Item2;

            int i = SubSecurityList.FindIndex(x => x.SubPageName == SubSecurityLevelPage.Device_Info);
            if (i < 0) return;

            if ((int)user.m_nAccountType < (int)SubSecurityList[i].SecurityLevel)
            {
                isaccessright = false;
            }
            else
            {
                isaccessright = true;
            }
        }

        private void OnRecipeSelectedPackageDisplay(object obj)
        {
            PackageData pkgpackageData = obj as PackageData;
            m_bIsLoadedPackage = pkgpackageData.SelectionStatus == SelectionStatus.Loaded;
        }

        private void OnLoadPage()
        {
            IsDeviceInfoEditable = (RunTimeData.IsLotOpened() && m_bIsLoadedPackage) ? false : true;
        }
    }
}