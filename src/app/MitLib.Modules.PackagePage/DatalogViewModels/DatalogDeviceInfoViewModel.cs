// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DatalogDeviceInfoViewModel.cs" company="MIT">
//   
// </copyright>
// <summary>
//   The Device Info View Model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.PackagePage.ViewModels
{
    using System.ComponentModel.Composition;
    using System.Linq;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;
    using System.Windows.Input;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure;
    using System;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Views;
    using MITUserAccounts;
    using MitLib.Infrastructure.Events;
    using Microsoft.Practices.Prism;
    using System.Collections.Generic;

    [Export]
    public class DatalogDeviceInfoViewModel : ViewModelBase, IHeaderInfoProvider<string>, IActiveAware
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
        #endregion

        #region Constructors and Destructors
        [ImportingConstructor]
        public DatalogDeviceInfoViewModel(IEventAggregator _eventAggregator, IMachineDataService<SubSecurityLevelDto> _subsecurityservice, IMachineService _machineService)
        {
            // for Security Level
            this.subsecurityservice = _subsecurityservice;
            this.eventAggregator = _eventAggregator;

            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            //this.eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);

            isaccessright = true;

        }
        #endregion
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
                IsDeviceInfoEditable = false;//disable edit in DatalogDeviceInfo
            }
        }
        #endregion
        #region Public Properties
        /// <summary>
        /// Get and set enable
        /// </summary>
        public bool IsDeviceInfoEditable
        {
            get { return GetValue(() => IsDeviceInfoEditable); }
            set { SetValue(() => IsDeviceInfoEditable, value,false); }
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

        public string HeaderInfo
        {
            get
            {
                return SubSecurityLevelPage.Device_Info;
            }
        }
        #endregion
        

        #region public methods and function
       
        /// <summary>
        /// Run Mode Status
        /// </summary>
        /// <param name="runmode"></param>
        //public void OnRunModeStatus(RunModeEnum runmode)
        //{
        //    if ((runmode == RunModeEnum.MCINITIALIZING) || (runmode == RunModeEnum.MCRUNNING))
        //    {
        //        IsDeviceInfoEditable = false;
        //    }
        //    else
        //    {
        //        IsDeviceInfoEditable = true;
        //    }
        //}

        /// <summary>
        /// User Log In change trigger event
        /// </summary>
        /// <param name="sublist"></param>
        public void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;
            SubSecurityList = Datalist.Item2;

            int i = SubSecurityList.FindIndex(x => x.SubPageName == SubSecurityLevelPage.Device_Info);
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
