using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using GlobalSingleton.ProcessFlow;

namespace GlobalSingleton
{
    public class GlobalInfo
    {
        #region Private Properties

        private RealTimeWaferMap m_RealTimeWaferMap = new RealTimeWaferMap();
        private ProcessFlowFactory m_factory = new ProcessFlowFactory();
        private GPConfiguration m_GPConfig = new GPConfiguration();
      
        #endregion Private Properties

        #region Public Methods

        public ProcessFlowFactory getProcessFlow()
        {
            return m_factory;
        }

        public RealTimeWaferMap getRealTimeWaferMap()
        {
            return m_RealTimeWaferMap;
        }

        public GPConfiguration getGPConfig()
        {
            return m_GPConfig;
        }

        #endregion Public Methods
    }
}
