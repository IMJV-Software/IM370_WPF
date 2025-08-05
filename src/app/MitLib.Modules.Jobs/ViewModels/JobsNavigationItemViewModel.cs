namespace MitLib.Modules.Jobs.ViewModels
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
    /// This ViewModel is responsible for using the RegionManager to navigate to the Jobs Menu.
    /// </summary>
    [Export]
    public class JobsNavigationItemViewModel : ViewModelBase
    {
        #region Fields

        /// <summary>
        ///     The _service.
        /// </summary>
        private readonly IMachineDataService<SecurityLevelDto> securityservice;

        /// <summary>
        /// The region manager.
        /// </summary>
        private readonly IRegionManager regionManager;

        /// <summary>
        /// The show Jobs view command.
        /// </summary>
        private readonly ICommand showJobsViewCommand;

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        #endregion Fields

        #region Constructors and Distructors

        /// <summary>
        /// Initializes a new instance of the <see cref="JobsNavigationItemViewModel"/> class.
        /// </summary>
        /// <param name="regionManager">
        /// The region manager.
        /// </param>
        [ImportingConstructor]
        public JobsNavigationItemViewModel(IEventAggregator _eventAggregator, IRegionManager regionManager, IMachineDataService<SecurityLevelDto> _securityservice)
        {
            // for Secsurity Level
            this.securityservice = _securityservice;
            this.eventAggregator = _eventAggregator;
            this.regionManager = regionManager;
            this.showJobsViewCommand = new DelegateCommand(this.ShowJobsView);
            this.eventAggregator.GetEvent<MachineJobPageDisplayEvent>().Subscribe(OnJobPageDisplay, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineSecsgemMainPageDisplayEvent>().Subscribe(OnDisableButton, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<OperatorProcessEvent>().Subscribe(OnDisableButton, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SetupTaskOperationEvent>().Subscribe(OnSetupTaskOperation, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SetupLoaderUnloaderSequenceLockedEvent>().Subscribe(OnEnablePage, ThreadOption.UIThread);

            isenabled = true;
            isaccessright = true;
            isSetupTaskInProgress = false;
        }

        #endregion Constructors and Distructors

        #region Public Properties

        /// <summary>
        /// Gets the show Jobs view command.
        /// </summary>
        public ICommand ShowJobsViewCommand
        {
            get
            {
                return this.showJobsViewCommand;
            }
        }

        /// <summary>
        /// Enable button
        /// </summary>
        public bool isenabled
        {
            get { return GetValue(() => isenabled); }
            set { SetValue(() => isenabled, value); }
        }

        public bool isSetupTaskInProgress
        {
            get { return GetValue(() => isSetupTaskInProgress); }
            set { SetValue(() => isSetupTaskInProgress, value); }
        }

        /// <summary>
        /// User access right
        /// </summary>
        public bool isaccessright
        {
            get { return GetValue(() => isaccessright); }
            set { SetValue(() => isaccessright, value); }
        }

        /// <summary>
        /// Security Data List
        /// </summary>
        public List<SecurityLevelDto> SecurityList = new List<SecurityLevelDto>();

        #endregion Public Properties

        #region Methods

        /// <summary>
        /// The show Jobs view.
        /// </summary>
        private void ShowJobsView()
        {
            if (!isaccessright)
            {
                MessageBoxView messagebox = new MessageBoxView("Unauthorized User ! Please Login As a Higher Level!!");
                messagebox.ShowDialog();
                return;
            }

            this.regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("JobsView", UriKind.Relative));
        }

        public void OnJobPageDisplay(string str)
        {
            this.regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("JobsView", UriKind.Relative));
        }

        public void OnRunModeStatus(RunModeEnum runmode)
        {
            if ((runmode == RunModeEnum.MCINITIALIZING) || (runmode == RunModeEnum.MCRUNNING)
                || isSetupTaskInProgress) // lock jobs navigation view while Setup Task Operation in Progress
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
            int i = SecurityList.FindIndex(x => x.PageName == SecurityLevelPage.Job_Page);
            if (i < 0) return;

            if ((int)user.m_nAccountType < (int)SecurityList[i].SecurityLevel)
            {
                isaccessright = false;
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
            isSetupTaskInProgress = false;
        }

        public void OnSetupTaskOperation(bool bInProgress)
        {
            isenabled = !bInProgress;
            isSetupTaskInProgress = bInProgress;
        }

        public void OnEnablePage(bool bEnable)
        {
            isenabled = !bEnable;
        }

        #endregion Methods
    }
}