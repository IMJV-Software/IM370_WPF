using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MitLib.Infrastructure.IniFile;
using MitLib.Utility.IniFiles;

namespace GlobalSingleton
{
    public class RealTimeWaferMap
    {
        private bool m_bOptionUpdateRealtimeWaferMap = false;
        private bool m_bOptionRealTimeUltToolTip = false;
        private Dictionary<RealTimeRejBinCode, short> m_dicRejBinCode = new Dictionary<RealTimeRejBinCode, short>();
        private IniFile UltIni = new IniFile(IniConstData.ULT_INI);

        public RealTimeWaferMap()
        {
            m_bOptionUpdateRealtimeWaferMap = UltIni.GetBool("Realtime Wafer Map", "Option Update Realtime Wafer Map", "No");
            m_bOptionRealTimeUltToolTip     = UltIni.GetBool("Realtime Wafer Map", "Real Time Ult Tooltip", "No");
    
            m_dicRejBinCode.Add(RealTimeRejBinCode.eWaferTableRejBinCode, (short)UltIni.GetInteger("Realtime Wafer Map", "Wafer Table Reject BinCode", 200));     // Wafer Table Inspection     
            m_dicRejBinCode.Add(RealTimeRejBinCode.eFlipperRejBinCode, (short)UltIni.GetInteger("Realtime Wafer Map", "Flipper Reject BinCode", 201));     // Flipper Backside Inspection     
            m_dicRejBinCode.Add(RealTimeRejBinCode.eLookUpRejBinCode,   (short)UltIni.GetInteger("Realtime Wafer Map", "Lup Reject BinCode",        202));     // PnP LUP Inspection
            m_dicRejBinCode.Add(RealTimeRejBinCode.e1st2sRejBinCode,    (short)UltIni.GetInteger("Realtime Wafer Map", "1st 2s Reject BinCode",     203));     // PnP 1st 2S Inspection
            m_dicRejBinCode.Add(RealTimeRejBinCode.e2nd2sRejBinCode,    (short)UltIni.GetInteger("Realtime Wafer Map", "2nd 2s Reject BinCode",     204));     // PnP 2nd 2S Inspection
            m_dicRejBinCode.Add(RealTimeRejBinCode.e1st2sIRRejBinCode,  (short)UltIni.GetInteger("Realtime Wafer Map", "1st 2s IR Reject BinCode",  205));     // PnP 1st 2S IR Inspection
            m_dicRejBinCode.Add(RealTimeRejBinCode.e2nd2sIRRejBinCode,  (short)UltIni.GetInteger("Realtime Wafer Map", "2nd 2s IR Reject BinCode",  206));     // PnP 2nd 2S IR Inspection
            m_dicRejBinCode.Add(RealTimeRejBinCode.eTnR1OFPRejBinCode,  (short)UltIni.GetInteger("Realtime Wafer Map", "TnR1 OFP Reject BinCode",   207));     // TnR1 OFP Inspection
            m_dicRejBinCode.Add(RealTimeRejBinCode.eTnR2OFPRejBinCode,  (short)UltIni.GetInteger("Realtime Wafer Map", "TnR2 OFP Reject BinCode",   208));     // TnR2 OFP Inspection
            m_dicRejBinCode.Add(RealTimeRejBinCode.eTnR1ITIRejBinCode,  (short)UltIni.GetInteger("Realtime Wafer Map", "TnR1 ITI Reject BinCode",   209));     // TnR1 ITI Inspection
            m_dicRejBinCode.Add(RealTimeRejBinCode.eTnR2ITIRejBinCode,  (short)UltIni.GetInteger("Realtime Wafer Map", "TnR2 ITI Reject BinCode",   210));     // TnR2 ITI Inspection
        }

        public enum RealTimeRejBinCode
        {
            eWaferTableRejBinCode,
            eFlipperRejBinCode,
            eLookUpRejBinCode,
            e1st2sRejBinCode,
            e2nd2sRejBinCode,
            e1st2sIRRejBinCode,
            e2nd2sIRRejBinCode,
            eTnR1OFPRejBinCode,
            eTnR2OFPRejBinCode,
            eTnR1ITIRejBinCode,
            eTnR2ITIRejBinCode,

            eMAX_RealTimeRejBinCode,
        }

        public bool isUltReject(short shBinCode)
        {
            if (m_bOptionUpdateRealtimeWaferMap && m_bOptionRealTimeUltToolTip)
            {
                if (m_dicRejBinCode.ContainsValue(shBinCode))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
