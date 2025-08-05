namespace MitLib.Modules.Recipes.ViewModels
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

    [Export]
    public class RecipesNavigationItemViewModel : ViewModelBase
    {
        #region Fields

        /// <summary>
        ///     The _service.
        /// </summary>
        private readonly IMachineDataService<SecurityLevelDto> m_securityService;

        private readonly IRegionManager m_regionManager;
        private readonly IEventAggregator m_eventAggregator;
        //private readonly IEventAggregator eventAggregator;

        #endregion Fields

        #region Public Properties

        /// <summary>
        /// Security Data List
        /// </summary>
        public List<SecurityLevelDto> SecurityList = new List<SecurityLevelDto>();

        /// <summary>
        /// Recipe view command
        /// </summary>
        public ICommand ShowRecipesViewCommand
        {
            get; set;
        }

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

        public bool ischecked
        {
            get { return GetValue(() => ischecked); }
            set
            {
                SetValue(() => ischecked, value);

                if (value == false)
                    m_eventAggregator.GetEvent<NavigatedAwayFromRecipesEvent>().Publish(true);
            }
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

        #region Constructors and Destrcutors

        [ImportingConstructor]
        public RecipesNavigationItemViewModel(IEventAggregator _eventAggregator, IRegionManager regionManager, IMachineDataService<SecurityLevelDto> _securityservice)
        {
            // for Secsurity Level
            m_securityService = _securityservice;
            m_regionManager = regionManager;
            this.m_eventAggregator = _eventAggregator;
            this.ShowRecipesViewCommand = new DelegateCommand(ShowRecipesView);
            this.m_eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            this.m_eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            this.m_eventAggregator.GetEvent<MachineSecsgemMainPageDisplayEvent>().Subscribe(OnDisableButton, ThreadOption.UIThread);
            this.m_eventAggregator.GetEvent<OperatorProcessEvent>().Subscribe(OnDisableButton, ThreadOption.UIThread);
            this.m_eventAggregator.GetEvent<SetupTaskOperationEvent>().Subscribe(OnSetupTaskOperation, ThreadOption.UIThread);
            this.m_eventAggregator.GetEvent<SetupLoaderUnloaderSequenceLockedEvent>().Subscribe(OnEnablePage, ThreadOption.UIThread);

            isenabled = true;
            isaccessright = true;
            isSetupTaskInProgress = false;
        }

        #endregion Constructors and Destrcutors

        #region Private/public  Methods

        private void ShowRecipesView()
        {
            if (!isaccessright)
            {
                MessageBoxView messagebox = new MessageBoxView("Unauthorized User ! Please Login As a Higher Level!!");
                messagebox.ShowDialog();
                return;
            }
            m_regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("RecipesView", UriKind.Relative));
        }

        public void OnRunModeStatus(RunModeEnum runmode)
        {
            if ((runmode == RunModeEnum.MCINITIALIZING) || (runmode == RunModeEnum.MCRUNNING)
                || isSetupTaskInProgress) // lock recipe navigation view while Setup Task Operation in Progress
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
            int i = SecurityList.FindIndex(x => x.PageName == SecurityLevelPage.Recipe_Page);
            if (i < 0) return;

            if ((int)user.m_nAccountType < (int)SecurityList[i].SecurityLevel)
            {
                isaccessright = false;
                if (ischecked)
                {
                    m_regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("MainView", UriKind.Relative));
                    m_eventAggregator.GetEvent<HomeNavigatedEvent>().Publish(true);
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

        #endregion Private/public  Methods
    }
}