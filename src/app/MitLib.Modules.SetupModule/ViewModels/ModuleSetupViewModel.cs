namespace MitLib.Modules.SetupModule.ViewModels
{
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

    [Export]
    public class ModuleSetupViewModel : ViewModelBase, IActiveAware
    {
        private readonly IMachineDataService<SubSecurityLevelDto> subsecurityservice;
        private IEventAggregator eventAggregator { get; set; }
        private readonly IMachineService machineService;
        public List<SubSecurityLevelDto> SubSecurityList = new List<SubSecurityLevelDto>();
        public event EventHandler IsActiveChanged;

        public ICommand cmdMouseClick { get; set; }
        public ICommand cmdLoadedPage { get; set; }
        public ICommand cmdUnLoadedPage { get; set; }

        public bool isaccessright
        {
            get { return GetValue(() => isaccessright); }
            set { SetValue(() => isaccessright, value); }
        }

        private bool m_active;
        private bool m_bIsMaintenanceMode;

        [ImportingConstructor]
        public ModuleSetupViewModel(IEventAggregator _eventAggregator, IMachineService _machineService, IMachineDataService<SubSecurityLevelDto> _subsecurityservice)
        {
            this.subsecurityservice = _subsecurityservice;
            this.eventAggregator = _eventAggregator;
            this.machineService = _machineService;

            this.cmdMouseClick = new DelegateCommand(this.OnSelectTab);
            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);

            cmdLoadedPage = new DelegateCommand(OnLoadPage);
            cmdUnLoadedPage = new DelegateCommand(onUnloadPage);

            isaccessright = true;
        }

        public string HeaderInfo
        {
            get
            {
                return SubSecurityLevelPage.Module_Setup;
            }
        }

        public bool IsActive
        {
            get { return m_active; }
            set
            {
                m_active = value;
                if (value == true)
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

        public void OnSelectTab()
        {
            this.eventAggregator.GetEvent<MachineButtonStartEvent>().Publish("");
        }

        public void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;
            SubSecurityList = Datalist.Item2;
            int i = SubSecurityList.FindIndex(x => x.SubPageName == SubSecurityLevelPage.Module_Setup);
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

        private void OnLoadPage()
        {
            if (m_active)
            {
                machineService.SendString(StringMessageConstData.MC_MAINTENANCEMODE);
                m_bIsMaintenanceMode = true;
            }
        }

        private void onUnloadPage()
        {
            if (m_bIsMaintenanceMode)
            {
                machineService.SendString(StringMessageConstData.MC_MAINTENANCEMODE_RESET);
                m_bIsMaintenanceMode = false;
            }
        }
    }
}