using Microsoft.Practices.Prism.Events;
using MitLib.Infrastructure.Data;
using MitLib.Infrastructure.Events;
using MitLib.Infrastructure.Interfaces;
using MitLib.Infrastructure.Views;
using MITUserAccounts;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;

namespace MitLib.Modules.DataLog.ViewModels
{
    [Export]
    public class DeviceInfoViewModel : ViewModelBase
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

        #endregion Private Field

        #region Constructors and Destructors

        [ImportingConstructor]
        public DeviceInfoViewModel(IEventAggregator _eventAggregator, IMachineDataService<SubSecurityLevelDto> _subsecurityservice, IMachineService _machineService)
        {
            // for Security Level
            this.subsecurityservice = _subsecurityservice;
            this.eventAggregator = _eventAggregator;

            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            //this.eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);

            isaccessright = true;
            IsRecipeModule = false;
            IsTnRInfoEditable = false;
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
                IsDeviceInfoEditable = false;//disable edit in DatalogDeviceInfo
            }
        }

        #endregion Active Page Properties and function

        #region Public Properties

        /// <summary>
        /// Get and set enable
        /// </summary>
        public bool IsDeviceInfoEditable
        {
            get { return GetValue(() => IsDeviceInfoEditable); }
            set { SetValue(() => IsDeviceInfoEditable, value, false); }
        }

        public bool IsRecipeModule
        {
            get { return GetValue(() => IsRecipeModule); }
            set { SetValue(() => IsRecipeModule, value); }
        }
        public bool IsTnRInfoEditable
        {
            get { return GetValue(() => IsTnRInfoEditable); }
            set { SetValue(() => IsTnRInfoEditable, value); }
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

        #endregion Public Properties

        #region public methods and function

        /// <summary>
        /// Run Mode Status
        /// </summary>
        /// <param name="runmode"></param>
        //public void OnRunModeStatus(RunModeEnum runmode)
        //{
        //    if ((runmode == RunModeEnum.MCINITIALIZING) || (runmode == RunModeEnum.MCRUNNING))
        //    {
        //        IsDatalogDeviceInfoEditable = false;
        //    }
        //    else
        //    {
        //        IsDatalogDeviceInfoEditable = true;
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

        #endregion public methods and function
    }
}