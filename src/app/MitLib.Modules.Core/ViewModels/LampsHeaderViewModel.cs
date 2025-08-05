namespace MitLib.Modules.Core.ViewModels
{
    using Infrastructure.Utilities;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel;
    using System.ComponentModel.Composition;
    using System.Linq;

    [Export]
    public class LampsHeaderViewModel : ViewModelBase
    {
        #region Private Fields

        private LampVMHelper m_lampVMHelper = new LampVMHelper();
        private IList<LightConfigDto> m_LightConfigList;

        //readonly IEventAggregator m_eventAggregator;
        private string m_machineStatus;

        #endregion Private Fields

        /// <summary>
        /// Initializes a new instance of the <see cref="LampsHeaderViewModel"/> class.
        /// </summary>
        /// <param name="_eventAggregator"></param>
        /// <param name="service"></param>
        [ImportingConstructor]
        public LampsHeaderViewModel(IEventAggregator eventAggregator, IMachineDataService<LightConfigDto> service)
        {
            //m_eventAggregator = eventAggregator;
            m_LightConfigList = service.FindAll();

            eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            eventAggregator.GetEvent<LampConfigUpdateEvent>().Subscribe(OnLampConfigUpdated, ThreadOption.UIThread);

            //m_lampVMHelper = new LampVMHelper();
            m_lampVMHelper.PropertyChanged += LampVMHelper_PropertyChanged;
        }

        private void OnLampConfigUpdated(IList<LightConfigDto> configList)
        {
            m_LightConfigList = configList;

            UpdateLightWithCurrentStatus(m_machineStatus);
        }

        private void OnRunModeStatus(RunModeEnum runMode)
        {
            switch (runMode)
            {
                case RunModeEnum.MCINITIALIZING:
                    m_machineStatus = "MC_INITIALIZING";
                    break;

                case RunModeEnum.MCINITIALIZED:
                    m_machineStatus = "MC_INITIALIZED";
                    break;

                case RunModeEnum.MCMAINTENANCE:
                    m_machineStatus = "MC_MAINTENANCE";
                    break;

                case RunModeEnum.MCRUNNING:
                    m_machineStatus = "MC_RUNNING";
                    break;

                case RunModeEnum.MCRUNJAM:
                    m_machineStatus = "MC_RUN_JAM";
                    break;

                case RunModeEnum.MCSTOPINI:
                    m_machineStatus = "MC_STOP_INIT";
                    break;

                case RunModeEnum.MCSTOPRUN:
                    m_machineStatus = "MC_STOP_RUN";
                    break;

                case RunModeEnum.MCINITERROR:
                    m_machineStatus = "MC_INIT_ERR";
                    break;

                case RunModeEnum.MCWARNING:
                    m_machineStatus = "MC_WARNING";
                    break;

                case RunModeEnum.MCIDLE:
                    m_machineStatus = "MC_BEGIN";
                    break;
            }

            //LightConfigDto config = m_LightConfigList.First(item => item.MachineStatus == m_machineStatus);
            //m_lampVMHelper.UpdateLampSelectedMode(config);
            UpdateLightWithCurrentStatus(m_machineStatus);
        }

        private void UpdateLightWithCurrentStatus(string machineStatus)
        {
            if (machineStatus != null)
            {
                LightConfigDto config = m_LightConfigList.First(item => item.MachineStatus == machineStatus);
                m_lampVMHelper.UpdateLampSelectedMode(config);
            }
        }

        private void LampVMHelper_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            LampVMHelper obj = (LampVMHelper)sender;

            if (e.PropertyName == GenericUtility.GetMemberName(() => obj.LampStatusList))
            {
                LampStatusList = obj.LampStatusList;
            }
        }

        #region Public Properties

        public ObservableCollection<LampInfo> LampStatusList
        {
            get
            {
                return GetValue(() => this.LampStatusList);
            }
            private set
            {
                SetValue(() => LampStatusList, value);
            }
        }

        #endregion Public Properties

        #region Private Methods

        private void OnSelectedLampChange(LightConfigDto lightConfig)
        {
            m_lampVMHelper.UpdateLampSelectedMode(lightConfig);
        }

        #endregion Private Methods
    }
}