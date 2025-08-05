// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The secs gem view model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.SecsGem.ViewModels
{
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Views;
    using MitLib.Modules.SecsGem.Data;
    using MitLib.Modules.SecsGem.Events;
    using MitLib.Modules.SecsGem.Interfaces;
    using MITUserAccounts;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;

    /// <summary>
    ///     The secs gem view model.
    /// </summary>
    [Export]
    public class SecsGemViewModel : ViewModelBase, IHeaderInfoProvider<string>, IActiveAware
    {
        #region Fields

        /// <summary>
        ///     The _service.
        /// </summary>
        private readonly IMachineDataService<SubSecurityLevelDto> subsecurityservice;

        /// <summary>
        ///     The m_ secsgem service.
        /// </summary>
        private ISecsGemService m_SecsgemService;

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SecsGemViewModel"/> class.
        /// </summary>
        /// <param name="eventAggregator">
        /// The event aggregator.
        /// </param>
        /// <param name="secsgemService">
        /// The secsgem service.
        /// </param>
        [ImportingConstructor]
        public SecsGemViewModel(IEventAggregator _eventAggregator, ISecsGemService secsgemService, IMachineDataService<SubSecurityLevelDto> _subsecurityservice)
        {
            this.m_SecsgemService = secsgemService;
            this.subsecurityservice = _subsecurityservice;
            this.eventAggregator = _eventAggregator;
            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SecsGemConnectedEvent>().Subscribe(this.OnHandlerSecsgemConnected, ThreadOption.UIThread);

            isenabled = true;
            isaccessright = true;
            HandlerConnected = SGHandlerLinkStateEnum.SG_NotConnected;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SecsGemViewModel" /> class.
        /// </summary>
        public SecsGemViewModel()
        {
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
        /// Get and Set enabled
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
        ///     Gets or sets a value indicating whether is connected.
        /// </summary>
        public SGHandlerLinkStateEnum HandlerConnected
        {
            get
            {
                return this.GetValue(() => this.HandlerConnected);
            }

            set
            {
                this.SetValue(() => this.HandlerConnected, value);
            }
        }

        /// <summary>
        /// Security Data List
        /// </summary>
        public List<SubSecurityLevelDto> SubSecurityList = new List<SubSecurityLevelDto>();

        /// <summary>
        ///     Gets the header info.
        /// </summary>
        public string HeaderInfo
        {
            get
            {
                return SubSecurityLevelPage.Secs_Gem;
            }
        }

        #endregion Public Properties

        #region Public Methods

        /// <summary>
        /// User Log In change trigger event
        /// </summary>
        /// <param name="sublist"></param>
        public void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;
            SubSecurityList = Datalist.Item2;
            int i = SubSecurityList.FindIndex(x => x.SubPageName == SubSecurityLevelPage.Secs_Gem);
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

        /// <summary>
        /// Secsgem and handler connection status
        /// </summary>
        /// <param name="handlerconnect"></param>
        public void OnHandlerSecsgemConnected(SGHandlerLinkStateEnum handlerconnect)
        {
            HandlerConnected = handlerconnect;
        }

        #endregion Public Methods
    }
}