namespace MitLib.Modules.Core
{
    using MitLib.Infrastructure.Data;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Windows.Threading;

    public class LampVMHelper : ViewModelBase
    {
        private DispatcherTimer m_LampFlashTimer;
        private List<SignalMode> m_LampSelectedMode = new List<SignalMode>();
        private ObservableCollection<LampInfo> m_LampStatusList = new ObservableCollection<LampInfo>();

        public LampVMHelper()
        {
            InitLampList();
            InitLampTimer();
        }

        public ObservableCollection<LampInfo> LampStatusList
        {
            get { return GetValue(() => LampStatusList); }
            set { SetValue(() => LampStatusList, value); }
        }

        /// <summary>
        /// Update lamp mode of the selected item, either switch to new item or change current item.
        /// </summary>
        /// <param name="currentLampState"></param>
        public void UpdateLampSelectedMode(LightConfigDto currentLampState)
        {
            if (currentLampState != null)
            {
                for (int x = 0; x < (int)LampNameEnum.MaxNumLight; x++)
                {
                    m_LampSelectedMode[x] = currentLampState.LightModeList[x];
                }
            }
            else
                InitLampList();

            ResetLampStatusList();
        }

        #region Private Methods

        private void InitLampList()
        {
            m_LampSelectedMode.Clear();
            m_LampStatusList.Clear();

            for (int i = 0; i < (int)LampNameEnum.MaxNumLight; i++)
            {
                m_LampSelectedMode.Add(SignalMode.On);
                m_LampStatusList.Add(new LampInfo(i, false));
            }
        }

        private void InitLampTimer()
        {
            m_LampFlashTimer = new DispatcherTimer();//MQ must initialize locally, otherwise affect performance.

            m_LampFlashTimer.Tick += (s, args) => { LampFlashTimer_Tick(); };
            m_LampFlashTimer.Interval = new TimeSpan(0, 0, 0, 0, 500);
            m_LampFlashTimer.Start();
        }

        private void LampFlashTimer_Tick()
        {
            for (int i = 0; i < m_LampSelectedMode.Count; i++)
            {
                if (m_LampSelectedMode[i] == SignalMode.OnOff)
                {
                    m_LampStatusList[i] = new LampInfo(i, !m_LampStatusList[i].Status);
                }
                else
                {
                    m_LampStatusList[i] = new LampInfo(i, (m_LampSelectedMode[i] == SignalMode.On) ? true : false);
                }
            }

            LampStatusList = new ObservableCollection<LampInfo>(m_LampStatusList);
        }

        /// <summary>
        /// Reset Lamp Status List to false to avoid alternative flash
        /// </summary>
        private void ResetLampStatusList()
        {
            for (int x = 0; x < (int)LampNameEnum.MaxNumLight; x++)
            {
                m_LampStatusList[x] = new LampInfo(x, false);
            }
        }

        #endregion Private Methods
    }
}