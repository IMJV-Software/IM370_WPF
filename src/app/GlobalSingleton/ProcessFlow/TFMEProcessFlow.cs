using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MitLib.Infrastructure.IniFile;
using MitLib.Utility.IniFiles;

namespace GlobalSingleton.ProcessFlow
{
    public class TFMEProcessFlow : ProcessFlowBase
    {
        #region Private Properties

        /// <summary>
        /// Config ini file
        /// </summary>
        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);

        #endregion Private Properties

        #region Public Methods

        public override bool getProcessHandshake(ProcessHandshakeEnum eFlag)
        {
            switch(eFlag)
            {
                case ProcessHandshakeEnum.eCARRIER_GRANTED:
                {
                    if (configIni.GetBool(IniConstData.ELEVATOR_SECTION_NAME, "ByPass Carrier ID Verification", "No"))
                    {
                        return true;
                    }
                    else
                    {
                        return m_bProcessHandshakeFlag[(int)eFlag];
                    }
                }

                case ProcessHandshakeEnum.eQUERY_RECIPE_DONE:
                {
                    // Bypass Query Recipe Temporary -- Waiting for PHASE 2
                    return true;
                }

                default:
                {
                    return m_bProcessHandshakeFlag[(int)eFlag];
                }
            }
        }

        #endregion Public Methods
    }
}
