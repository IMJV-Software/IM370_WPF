// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LotSpcViewModel.cs" company="MIT">
//
// </copyright>
// <summary>
//   The Lot Spc view model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.DataLog.ViewModels
{
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MITUserAccounts;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;

    [Export]
    public class LotSpcViewModel : ViewModelBase, IHeaderInfoProvider<string>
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

        private IRegionManager _regionManager;

        #endregion Private Field

        #region Constructors and Destructors

        [ImportingConstructor]
        public LotSpcViewModel(IEventAggregator _eventAggregator, IMachineDataService<SubSecurityLevelDto> _subsecurityservice, IRegionManager regionManager)
        {
            // for Security Level
            this.subsecurityservice = _subsecurityservice;
            this.eventAggregator = _eventAggregator;
            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            isaccessright = true;

            _regionManager = regionManager;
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
                    //if (!isaccessright)
                    //{
                    //    MessageBoxView messagebox = new MessageBoxView("Unauthorized User ! Please Login As a Higher Level!!");
                    //    messagebox.ShowDialog();
                    //    return;
                    //}
                }
            }
        }

        #endregion Active Page Properties and function

        #region Public Properties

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

        public string HeaderInfo
        {
            get
            {
                return SubSecurityLevelPage.Lot_Spc;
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
            int i = SubSecurityList.FindIndex(x => x.SubPageName == SubSecurityLevelPage.Lot_Spc);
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

        #endregion Public Methods
    }
}