// --------------------------------------------------------------------------------------------------------------------
// <copyright file="HelpNavigationItemViewModel.cs" company="MIT">
//
// </copyright>
// <summary>
//   TODO: Update summary.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.Help.ViewModels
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
    ///  The HelpNavigationItemViewModel
    /// </summary>
    [Export]
    public class HelpNavigationItemViewModel : ViewModelBase
    {
        #region Fields

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        /// <summary>
        ///     The _service.
        /// </summary>
        private readonly IMachineDataService<SecurityLevelDto> securityservice;

        /// <summary>
        /// The region manager.
        /// </summary>
        private readonly IRegionManager regionManager;

        /// <summary>
        /// The show alarm view command.
        /// </summary>
        private readonly ICommand showHelpViewCommand;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="AlarmNavigationItemViewModel"/> class.
        /// </summary>
        /// <param name="regionManager">
        /// The region manager.
        /// </param>
        [ImportingConstructor]
        public HelpNavigationItemViewModel(IRegionManager regionManager, IEventAggregator _eventAggregator, IMachineDataService<SecurityLevelDto> _securityservice)
        {
            // for Secsurity Level
            this.securityservice = _securityservice;
            this.eventAggregator = _eventAggregator;
            this.regionManager = regionManager;
            this.showHelpViewCommand = new DelegateCommand(this.ShowHelpView);
            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineSecsgemMainPageDisplayEvent>().Subscribe(OnDisableButton, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<OperatorProcessEvent>().Subscribe(OnDisableButton, ThreadOption.UIThread);

            isenabled = true;
            isaccessright = true;
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Enable button
        /// </summary>
        public bool isenabled
        {
            get { return GetValue(() => isenabled); }
            set { SetValue(() => isenabled, value); }
        }

        /// <summary>
        /// Security Data List
        /// </summary>
        public List<SecurityLevelDto> SecurityList = new List<SecurityLevelDto>();

        /// <summary>
        /// Gets the show alarm view command.
        /// </summary>
        public ICommand ShowHelpViewCommand
        {
            get
            {
                return this.showHelpViewCommand;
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

        /// <summary>
        /// User Log In change trigger event
        /// </summary>
        /// <param name="sublist"></param>
        public void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;
            SecurityList = Datalist.Item3;
            int i = SecurityList.FindIndex(x => x.PageName == SecurityLevelPage.Help_Page);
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

        #endregion Public Properties

        #region Methods

        /// <summary>
        /// The show Help view.
        /// </summary>
        private void ShowHelpView()
        {
            if (!isaccessright)
            {
                MessageBoxView messagebox = new MessageBoxView("Unauthorized User ! Please Login As a Higher Level!!");
                messagebox.ShowDialog();
                return;
            }
            this.regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("HelpMainView", UriKind.Relative));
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