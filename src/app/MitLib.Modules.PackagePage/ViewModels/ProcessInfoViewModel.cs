// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ProcessInfoViewModel.cs" company="MIT">
//
// </copyright>
// <summary>
//   The Process Info View Model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.PackagePage.ViewModels
{
    using Microsoft.Practices.Prism;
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
    public class ProcessInfoViewModel : ViewModelBase, IHeaderInfoProvider<string>, IActiveAware
    {
        #region Private Field

        /// <summary>
        ///     The _service.
        /// </summary>
        private readonly IMachineDataService<SubSecurityLevelDto> subsecurityservice;

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        private readonly IRegionManager regionManager;

        #endregion Private Field

        #region Constructors and Destructors

        [ImportingConstructor]
        public ProcessInfoViewModel(IRegionManager _regionManager, IEventAggregator _eventAggregator, IMachineDataService<SubSecurityLevelDto> _subsecurityservice, IMachineService _machineService)
        {
            this.regionManager = _regionManager;
            this.cmdUndo = new DelegateCommand(this.OnUndo);
            this.cmdSave = new DelegateCommand(this.OnSave);
            this.cmdExit = new DelegateCommand(this.OnExit);
            // for Secsurity Level
            this.subsecurityservice = _subsecurityservice;
            this.eventAggregator = _eventAggregator;

            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            isenabled = true;
            isaccessright = true;
        }

        #endregion Constructors and Destructors

        #region Active Page Properties and function

        private bool m_active;

        public event EventHandler IsActiveChanged;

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

        #endregion Active Page Properties and function

        #region Public Properties

        /// <summary>
        /// Get and set enable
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

        /// <summary>
        /// Security Data List
        /// </summary>
        public List<SubSecurityLevelDto> SubSecurityList = new List<SubSecurityLevelDto>();

        /// <summary>
        /// Gets or sets the Undo command.
        /// </summary>
        public ICommand cmdUndo { get; set; }

        /// <summary>
        /// Gets or sets the Save command.
        /// </summary>
        public ICommand cmdSave { get; set; }

        /// <summary>
        /// Gets or sets the Exit command.
        /// </summary>
        public ICommand cmdExit { get; set; }

        public string HeaderInfo
        {
            get
            {
                return SubSecurityLevelPage.Process_Parameters;
            }
        }

        #endregion Public Properties

        #region public methods and function

        /// <summary>
        /// click Undo command
        /// </summary>
        public void OnUndo()
        {
        }

        /// <summary>
        /// click Save command
        /// </summary>
        public void OnSave()
        {
        }

        /// <summary>
        /// click Exit command
        /// </summary>
        public void OnExit()
        {
            //this.regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("RecipesView", UriKind.Relative));
            this.regionManager.RequestNavigate(RegionNames.PackageMainViewRegion, new Uri("PackageMgmtView", UriKind.Relative));
        }

        /// <summary>
        /// User Log In change trigger event
        /// </summary>
        /// <param name="sublist"></param>
        public void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;
            SubSecurityList = Datalist.Item2;
            int i = SubSecurityList.FindIndex(x => x.SubPageName == SubSecurityLevelPage.Process_Parameters);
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

        /// <summary>
        /// Run Mode Status
        /// </summary>
        /// <param name="runmode"></param>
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

        #endregion public methods and function
    }
}