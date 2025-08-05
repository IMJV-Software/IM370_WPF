using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MitLib.Utility.IniFiles;
using MitLib.Infrastructure.IniFile;

namespace GlobalSingleton.ProcessFlow
{
    public class ProcessFlowFactory
    {
        #region Private Properties

        /// <summary>
        /// Config ini file
        /// </summary>
        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);

        /// <summary>
        /// ProcessFlow Object
        /// </summary>
        private ProcessFlowBase m_ProcessFlow_Obj;

        #endregion Private Properties

        #region Public Methods

        public ProcessFlowFactory()
        {
            string strCustomer = configIni.GetString(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "Customer", "STM");

            if (strCustomer.CompareTo("PTI") == 0)
            {
                m_ProcessFlow_Obj = new PTIProcessFlow();
            }
            else if (strCustomer.CompareTo("TFME") == 0)
            {
                m_ProcessFlow_Obj = new TFMEProcessFlow();
            }
            else
            {
                m_ProcessFlow_Obj = new ProcessFlowBase();
            }
        }

        public void resetProcessHandshake()
        {
            m_ProcessFlow_Obj.resetProcessHandshake();
        }

        public void setProcessHandshake(ProcessFlowBase.ProcessHandshakeEnum eFlag, bool bSet)
        {
            m_ProcessFlow_Obj.setProcessHandshake(eFlag, bSet);
        }

        public bool getProcessHandshake(ProcessFlowBase.ProcessHandshakeEnum eFlag)
        {
            return m_ProcessFlow_Obj.getProcessHandshake(eFlag);
        }

        #endregion Public Methods
    }
}
