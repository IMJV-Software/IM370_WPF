using FlatBuffers;
using System;
using System.IO;
using System.Linq;

namespace MitLib.Infrastructure.PnPStnConfig
{
    public class PnPStnConfiguration
    {
        #region Fields

        private nsPnPStnConfig.PnPConfigFb m_pnpConfigFb = new nsPnPStnConfig.PnPConfigFb();
        private readonly string m_strFileName = "D:\\Machine\\Ini\\PnPStnConfig.fb";
        private short[] m_shPnPStnConfig = new short[(int)nsPnPStnConfig.ePnPStn.eMAX_PNP_STN];

        #endregion Fields

        #region Constructors and Destructors

        public PnPStnConfiguration()
        {
            if (!m_pnpConfigFb.LoadPnPConfigFb(m_strFileName, ref m_shPnPStnConfig)
                || (m_shPnPStnConfig == null))
            {
                m_shPnPStnConfig = new short[(int)nsPnPStnConfig.ePnPStn.eMAX_PNP_STN];

                // Create Default PnP Stn Setting if fails to load file
                m_shPnPStnConfig[(int)nsPnPStnConfig.ePnPStn.ePICK]         = (short)nsPnPStnConfig.eStn.eSTN1;
                m_shPnPStnConfig[(int)nsPnPStnConfig.ePnPStn.eTIP_H]        = (short)nsPnPStnConfig.eStn.eSTN7;
                m_shPnPStnConfig[(int)nsPnPStnConfig.ePnPStn.eTIP_Q]        = (short)nsPnPStnConfig.eStn.eSTN7;
                m_shPnPStnConfig[(int)nsPnPStnConfig.ePnPStn.eCLEAN]        = (short)nsPnPStnConfig.eStn.eSTN5;
                m_shPnPStnConfig[(int)nsPnPStnConfig.ePnPStn.ePRECISOR]     = (short)nsPnPStnConfig.eStn.eSTN6;
                m_shPnPStnConfig[(int)nsPnPStnConfig.ePnPStn.e5S]           = (short)nsPnPStnConfig.eStn.eSTN7;
                m_shPnPStnConfig[(int)nsPnPStnConfig.ePnPStn.e5S_CF]        = (short)nsPnPStnConfig.eStn.eSTN8;
                m_shPnPStnConfig[(int)nsPnPStnConfig.ePnPStn.e3D]           = (short)nsPnPStnConfig.eStn.eSTN8;
                m_shPnPStnConfig[(int)nsPnPStnConfig.ePnPStn.e3D_CF]        = (short)nsPnPStnConfig.eStn.eSTN9;
                m_shPnPStnConfig[(int)nsPnPStnConfig.ePnPStn.eB4_RJT]       = (short)nsPnPStnConfig.eStn.eSTN10;
                m_shPnPStnConfig[(int)nsPnPStnConfig.ePnPStn.eRJT]          = (short)nsPnPStnConfig.eStn.eSTN11;
                m_shPnPStnConfig[(int)nsPnPStnConfig.ePnPStn.eB4_OXY]       = (short)nsPnPStnConfig.eStn.eSTN13;
                m_shPnPStnConfig[(int)nsPnPStnConfig.ePnPStn.eOXY]          = (short)nsPnPStnConfig.eStn.eSTN14;
                m_shPnPStnConfig[(int)nsPnPStnConfig.ePnPStn.eOXY_BIN1]     = (short)nsPnPStnConfig.eStn.eSTN14;
                m_shPnPStnConfig[(int)nsPnPStnConfig.ePnPStn.eOXY_BIN2]     = (short)nsPnPStnConfig.eStn.eSTN15;
                m_shPnPStnConfig[(int)nsPnPStnConfig.ePnPStn.eREJ]          = (short)nsPnPStnConfig.eStn.eSTN16;
                m_shPnPStnConfig[(int)nsPnPStnConfig.ePnPStn.ePURGE]        = (short)nsPnPStnConfig.eStn.eSTN17;
                m_shPnPStnConfig[(int)nsPnPStnConfig.ePnPStn.eBEFORE_PICK]  = (short)nsPnPStnConfig.eStn.eSTN20;

            }
        }

        #endregion Constructors and Destructors

        #region public function

        /// <summary>
        /// isEnable
        /// </summary>
        /// <param name="eStation"></param>
        public bool isEnable(nsPnPStnConfig.ePnPStn eStation)
        {
            if ((nsPnPStnConfig.eStn)m_shPnPStnConfig[(int)eStation] != nsPnPStnConfig.eStn.eSTN_DISABLE)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// getStn
        /// </summary>
        /// <param name="eStation"></param>
        public nsPnPStnConfig.eStn getStn(nsPnPStnConfig.ePnPStn eStation)
        {
            return (nsPnPStnConfig.eStn)m_shPnPStnConfig[(int)eStation];
        }

        #endregion public function
    }
}
