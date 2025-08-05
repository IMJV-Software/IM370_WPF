// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AlarmNavigationItemViewModel.cs" company="MIT">
//
// </copyright>
// <summary>
//   TODO: Update summary.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.Alarm.ViewModels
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
    public class AlarmNavigationItemViewModel : ViewModelBase
    {
        #region Fields
        private bool m_bWaferMsgdispaly = false;
        /// <summary>
        ///     The _service.
        /// </summary>
        private readonly IMachineDataService<SecurityLevelDto> securityservice;

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        /// <summary>
        /// The region manager.
        /// </summary>
        private readonly IRegionManager regionManager;

        /// <summary>
        /// The show alarm view command.
        /// </summary>
        private readonly ICommand showAlarmViewCommand;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="AlarmNavigationItemViewModel"/> class.
        /// </summary>
        /// <param name="regionManager">
        /// The region manager.
        /// </param>
        [ImportingConstructor]
        public AlarmNavigationItemViewModel(IEventAggregator _eventAggregator, IRegionManager regionManager, IMachineDataService<SecurityLevelDto> _securityservice)
        {
            // for Secsurity Level
            this.securityservice = _securityservice;
            this.eventAggregator = _eventAggregator;
            this.regionManager = regionManager;
            this.showAlarmViewCommand = new DelegateCommand(this.ShowAlarmView);
            this.eventAggregator.GetEvent<MachineReceivedAlarmWarningEvent>().Subscribe(this.ShowAlarmViewPage, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineSecsgemMainPageDisplayEvent>().Subscribe(OnDisableButton, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<OperatorProcessEvent>().Subscribe(OnDisableButton, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<DataLogDisplayWaferMapPromptEvent>().Subscribe(OnWaferMessagePrompt, ThreadOption.UIThread);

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
        /// Gets the show alarm view command.
        /// </summary>
        public ICommand ShowAlarmViewCommand
        {
            get
            {
                return this.showAlarmViewCommand;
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
        /// The show alarm view.
        /// </summary>
        private void ShowAlarmView()
        {
            if (!isaccessright)
            {
                MessageBoxView messagebox = new MessageBoxView("Unauthorized User ! Please Login As a Higher Level!!");
                messagebox.ShowDialog();
                return;
            }
            DisplayAlarmPage();
        }

        public void ShowAlarmViewPage(string str)
        {
            if (m_bWaferMsgdispaly)
            {
                return;
            }
            DisplayAlarmPage();
        }

        /// <summary>
        /// Display alarm page
        /// </summary>
        public void DisplayAlarmPage()
        {
            this.regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("AlarmView", UriKind.Relative));
        }

        /// <summary>
        /// User Log In change trigger event
        /// </summary>
        /// <param name="sublist"></param>
        public void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;
            SecurityList = Datalist.Item3;
            int i = SecurityList.FindIndex(x => x.PageName == SecurityLevelPage.Alarms_Page);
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
        }

        public void OnWaferMessagePrompt(bool bmsgdispaly)
        {
            m_bWaferMsgdispaly = bmsgdispaly;
        }
        #endregion Methods
    }
}