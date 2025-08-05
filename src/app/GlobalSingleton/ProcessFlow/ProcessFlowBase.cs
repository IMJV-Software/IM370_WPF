using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GlobalSingleton.ProcessFlow
{
    public class ProcessFlowBase
    {
        #region Constructors and Destructors

        public ProcessFlowBase()
        {
            resetProcessHandshake();
        }

        #endregion Constructors and Destructors

        #region Private Field

        protected bool[] m_bProcessHandshakeFlag = new bool[(int)ProcessHandshakeEnum.eMAX_PROCESS_HANDSHAKE];

        #endregion Private Field

        #region Public Properties

        public enum ProcessHandshakeEnum
        {
            eCARRIER_GRANTED,
            eQUERY_RECIPE_DONE,
            eLOT_STARTED,
            ePPSELECTED,

            eMAX_PROCESS_HANDSHAKE,
        }

        #endregion Public Properties

        #region Public Methods

        public void resetProcessHandshake()
        {
            Array.Clear(m_bProcessHandshakeFlag, 0, (int)ProcessHandshakeEnum.eMAX_PROCESS_HANDSHAKE);
        }

        virtual public void setProcessHandshake(ProcessHandshakeEnum eFlag, bool bSet)
        {
            m_bProcessHandshakeFlag[(int)eFlag] = bSet;
        }

        virtual public bool getProcessHandshake(ProcessHandshakeEnum eFlag)
        {
            return true;// m_bProcessHandshakeFlag[(int)eFlag];
        }

        #endregion Public Methods
    }
}
