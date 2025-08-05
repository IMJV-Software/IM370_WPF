// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MaintenanceNavigationItemViewModel.cs" company="">
//
// </copyright>
// <summary>
//   TODO: Update summary.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.Maintenance.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Views;
    using MITUserAccounts;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Windows.Input;

    /// <summary>
    ///     TODO: Update summary.
    /// </summary>
    [Export]
    public class MaintenanceNavigationItemViewModel : ViewModelBase
    {
        #region Fields

        /// <summary>
        ///     The _service.
        /// </summary>
        private readonly IMachineDataService<SecurityLevelDto> securityservice;

        /// <summary>
        /// Send command to Handler
        /// </summary>
        private readonly IMachineService machineService;

        /// <summary>
        /// The region manager.
        /// </summary>
        private readonly IRegionManager regionManager;

        /// <summary>
        /// The show alarm view command.
        /// </summary>
        private readonly ICommand showMaintenanceViewCommand;

        private readonly IEventAggregator eventAggregator;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MaintenanceNavigationItemViewModel"/> class.
        /// </summary>
        /// <param name="regionManager">
        /// The region manager.
        /// </param>
        [ImportingConstructor]
        public MaintenanceNavigationItemViewModel(IEventAggregator _eventAggregator, IRegionManager regionManager, IMachineService _machineService, IMachineDataService<SecurityLevelDto> _securityservice)
        {
            // for Secsurity Level
            this.securityservice = _securityservice;
            this.regionManager = regionManager;
            this.machineService = _machineService;
            this.eventAggregator = _eventAggregator;
            this.showMaintenanceViewCommand = new DelegateCommand(this.ShowMaintenanceView);
            this.eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineSecsgemMainPageDisplayEvent>().Subscribe(OnDisableButton, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<OperatorProcessEvent>().Subscribe(OnDisableButton, ThreadOption.UIThread);

            isenabled = true;
            isaccessright = true;
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Security Data List
        /// </summary>
        public List<SecurityLevelDto> SecurityList = new List<SecurityLevelDto>();

        /// <summary>
        /// Gets the show Maintenance view command.
        /// </summary>
        public ICommand ShowMaintenanceViewCommand
        {
            get
            {
                return this.showMaintenanceViewCommand;
            }
        }

        public bool isenabled
        {
            get { return GetValue(() => isenabled); }
            set { SetValue(() => isenabled, value); }
        }

        public bool ischecked
        {
            get { return GetValue(() => ischecked); }
            set { SetValue(() => ischecked, value); }
        }

        /// <summary>
        /// User access right
        /// </summary>
        public bool isaccessright
        {
            get { return GetValue(() => isaccessright); }
            set { SetValue(() => isaccessright, value); }
        }

        #endregion Public Properties

        #region Methods

        /// <summary>
        /// The show Maintenance view.
        /// </summary>
        private void ShowMaintenanceView()
        {
            if (!isaccessright)
            {
                MessageBoxView messagebox = new MessageBoxView("Unauthorized User ! Please Login As a Higher Level!!");
                messagebox.ShowDialog();
                return;
            }
            this.regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("MaintenanceView", UriKind.Relative));
        }

        public void OnRunModeStatus(RunModeEnum runmode)
        {
            if ((runmode == RunModeEnum.MCINITIALIZING) || (runmode == RunModeEnum.MCRUNNING))
            {
                isenabled = false;
            }
            else
            {
                isenabled = true;
            }
        }

        /// <summary>
        /// User Log In change trigger event
        /// </summary>
        /// <param name="sublist"></param>
        public void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;
            SecurityList = Datalist.Item3;
            int i = SecurityList.FindIndex(x => x.PageName == SecurityLevelPage.Maintenance_Page);
            if (i < 0) return;

            if ((int)user.m_nAccountType < (int)SecurityList[i].SecurityLevel)
            {
                isaccessright = false;
                if (ischecked)
                {
                    regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("MainView", UriKind.Relative));
                    eventAggregator.GetEvent<HomeNavigatedEvent>().Publish(true);
                }
            }
            else
            {
                isaccessright = true;
            }
        }

        /// <summary>
        /// NoMaterial Mode
        /// </summary>
        /// <param name="str"></param>
        public void OnDisableButton(bool bshow)
        {
            isenabled = !bshow;
        }

        #endregion Methods
    }
}