// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataLogIODisplayViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The DataLog IO Display View Model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Maintenance.ViewModels
{
    using MitLib.Infrastructure.Data;
    using Properties;
    using System.ComponentModel.Composition;
    using Microsoft.Practices.Prism.Commands;
    using System.Windows.Input;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism;
    using System;
    using MitLib.Infrastructure.Events;
    using MITUserAccounts;
    using System.Collections.Generic;

    [Export]
    public class DataLogIODisplayViewModel : ViewModelBase, IActiveAware
    {

        #region Private Fields
        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        #endregion Private Fields
        #region Public Properties
        public ICommand cmdLoadPage { get; set; }

        public ICommand cmdUnLoadPage { get; set; }

        /// <summary>
        ///     Gets the header info.
        /// </summary>
        public string HeaderInfo
        {
            get
            {
                return Resources.TabHeaderIODisplay;
            }
        }

        #endregion Public Properties

        #region Active Page Properties and function

        private bool m_active;

        public event EventHandler IsActiveChanged;

        public bool IsActive
        {
            /// IActiveAware trigger while tabbed view switching
            /// not applicable for navigation switching
            get { return m_active; }
            set
            {
                if (value != m_active)
                {
                    m_active = value;
                }
            }

        }

        #endregion Active Page Properties and function

        #region Constructors and Destructors

        [ImportingConstructor]
        public DataLogIODisplayViewModel(IEventAggregator _eventAggregator)
        {
            this.eventAggregator = _eventAggregator;

            eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);

            cmdLoadPage = new DelegateCommand(OnLoadPage);
            cmdUnLoadPage = new DelegateCommand(onUnloadPage);

            isaccessright = true;
        }

        #endregion Constructors and Destructors

        #region Methods  and Functions
        private void OnLoadPage()
        {
            if (IsActive)
            {
                this.eventAggregator.GetEvent<MachineInputIODisplayEvent>().Publish(true);
            }
            //
        }

        /// <summary>
        /// The onUnloadPage
        /// </summary>
        private void onUnloadPage()
        {
            this.eventAggregator.GetEvent<MachineInputIODisplayEvent>().Publish(false);
        }
        #endregion Methods  and Functions

        #region === User Access Right ===

        /// Gets or sets the User access right
        /// </summary>
        public bool isaccessright
        {
            get { return GetValue(() => isaccessright); }
            set
            {
                SetValue(() => isaccessright, value);
            }
        }

        /// <summary>
        /// User Log In change trigger event
        /// </summary>
        /// <param name="sublist"></param>
        public void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;
            List<SubSecurityLevelDto> SubSecurityList = new List<SubSecurityLevelDto>();
            SubSecurityList = Datalist.Item2;

            int i = SubSecurityList.FindIndex(x => x.SubPageName == SubSecurityLevelPage.IO_Display);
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
        #endregion
    }
}