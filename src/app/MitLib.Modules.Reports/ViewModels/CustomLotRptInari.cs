using Microsoft.Practices.Prism.Events;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;

using MitLib.Modules.Reports;
using MitLib.Infrastructure.Data;
using MitLib.Infrastructure.Events;
using MitLib.Infrastructure.IniFile;
using MitLib.Infrastructure.Models;
using MitLib.Infrastructure.SharedMem.Data;
using MitLib.InfrastructureModules.Data;
using MitLib.InfrastructureModules.DataConstant;
using MitLib.Utility.IniFiles;

namespace MitLib.Modules.Reports.ViewModels
{
    class CustomLotRptInari : CustomLotRptBase
    {
        /// <summary>
        /// String to indicate which pnp arm is enabled/disabled.
        /// </summary>
        private string m_strPnpStatus;

        /// <summary>
        /// String to indicate which flipper arm is enabled/disabled.
        /// </summary>
        private string m_strFlipperStatus;

        /// <summary>
        /// Flag to perform task once
        /// </summary>
        private bool m_bDoOnce = true;

        public CustomLotRptInari(IEventAggregator _eventAggregator, LotSPCStatus _lotSpcData)
            : base(_eventAggregator, _lotSpcData)
        {
            //eventAggregator = _eventAggregator;
            //lotSpcData = _lotSpcData;

            m_bDoOnce = true;
        }

        public override void CreateReport()
        {
            DoOnceTask();
            string strFilePath = configIni.GetString(IniConstData.LOT_REPORT_SECTION_NAME, "Interval Report Filename", "D:\\Machine\\xmldata\\");
            if (!Directory.Exists(strFilePath))
            {
                Directory.CreateDirectory(strFilePath);
            }
            string strFileName = strFilePath + "LotIntervalInfo.xml";
            double TotalUnitRun = (double)(lotSpcData.GetIntData((int)nsLotSPC.eSpcLng.TOTALDIEPICKED) + lotSpcData.GetIntData((int)nsLotSPC.eSpcLng.TOTALDIELOST));
            if (Double.IsNaN(TotalUnitRun))
                TotalUnitRun = 0;
            double Yield = (double)(lotSpcData.GetIntData((int)nsLotSPC.eSpcLng.TOTALDIEPICKED) / (double)TotalUnitRun) * 100.0;
            if(Double.IsNaN(Yield))
                Yield = 0;
            double TotalFail = (double)(lotSpcData.GetIntData((int)nsLotSPC.eSpcLng.TOTALDIEPLACED)) - (double)(lotSpcData.GetIntData((int)nsLotSPC.eSpcLng.TOTALDIEPICKED));
            if (Double.IsNaN(TotalFail))
                TotalFail = 0;
            // Create a new file   
            XmlTextWriter textWriter = new XmlTextWriter(strFileName, null);
            // Opens the document  
            //textWriter.WriteStartDocument("");

            textWriter.WriteStartElement("lotinfo");
            textWriter.WriteElementString("lotid", RunTimeData.GetLotNumber());
            textWriter.WriteElementString("qtytested", XmlConvert.ToString(lotSpcData.GetIntData((int)nsLotSPC.eSpcLng.TOTALDIEPICKED)));
            textWriter.WriteElementString("qtyfail", XmlConvert.ToString(TotalFail));
            textWriter.WriteElementString("yield", XmlConvert.ToString(Yield));
            textWriter.WriteElementString("rejects", XmlConvert.ToString(lotSpcData.GetIntData((int)nsLotSPC.eSpcLng.TOTALDIELOST)));
            textWriter.WriteElementString("mtba", XmlConvert.ToString(lotSpcData.GetDoubleData((int)nsLotSPC.eSpcDbl.MTBA_)));
            textWriter.WriteElementString("mtbf", XmlConvert.ToString(runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "MTBF", 0)));
            textWriter.WriteElementString("mttr", XmlConvert.ToString(runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "MTTR", 0)));
            textWriter.WriteElementString("uph", XmlConvert.ToString(lotSpcData.GetIntData((int)nsLotSPC.eSpcLng.PROCESSUPH)));
            textWriter.WriteElementString("pnp", m_strPnpStatus);
            textWriter.WriteElementString("flipper", m_strFlipperStatus);
            textWriter.WriteEndElement();

            // Ends the document.  
            //textWriter.WriteEndDocument();
            // close writer
            textWriter.Close();
            this.eventAggregator.GetEvent<SecsGemVidEvent>().Publish(new Tuple<int, int, string>(Gemcppbase.LotInfoContent, SecsGemConstData.S2_STRING, strFileName));
            this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.LotInfoEvent);

        }
 
        public override void CreateFinalReport()
        {
            DoOnceTask();
            DateTime dtEnd;
            dtEnd = DateTime.Now;
            string strCurrentTime = dtEnd.ToString(DateFormat.TIME_FORMAT);

            string strFilePath = configIni.GetString(IniConstData.LOT_REPORT_SECTION_NAME, "Lot End Report Filename", "D:\\Machine\\Report\\Upload");
            string strFileName = strFilePath + "\\" + RunTimeData.GetLotNumber() + "\\" + RunTimeData.GetLotNumber() + "-" + strCurrentTime + ".xml";
            double TotalUnitRun = (double)(lotSpcData.GetIntData((int)nsLotSPC.eSpcLng.TOTALDIEPICKED) + lotSpcData.GetIntData((int)nsLotSPC.eSpcLng.TOTALDIELOST));
            if (Double.IsNaN(TotalUnitRun))
                TotalUnitRun = 0;
            double Yield = (double)(lotSpcData.GetIntData((int)nsLotSPC.eSpcLng.TOTALDIEPICKED) / (double)TotalUnitRun) * 100.0;
            if (Double.IsNaN(Yield))
                Yield = 0;
            double TotalFail = (double)(lotSpcData.GetIntData((int)nsLotSPC.eSpcLng.TOTALDIEPLACED)) - (double)(lotSpcData.GetIntData((int)nsLotSPC.eSpcLng.TOTALDIEPICKED));
            if (Double.IsNaN(TotalFail))
                TotalFail = 0;
            // Create a new file   
            XmlTextWriter textWriter = new XmlTextWriter(strFileName, null);
            // Opens the document  
            //textWriter.WriteStartDocument("");

            textWriter.WriteStartElement("lotinfo");
            textWriter.WriteElementString("lotid", RunTimeData.GetLotNumber());
            textWriter.WriteElementString("qtytested", XmlConvert.ToString(lotSpcData.GetIntData((int)nsLotSPC.eSpcLng.TOTALDIEPICKED)));
            textWriter.WriteElementString("qtyfail", XmlConvert.ToString(TotalFail));
            textWriter.WriteElementString("yield", XmlConvert.ToString(Yield));
            textWriter.WriteElementString("rejects", XmlConvert.ToString(lotSpcData.GetIntData((int)nsLotSPC.eSpcLng.TOTALDIELOST)));
            textWriter.WriteElementString("mtba", XmlConvert.ToString(lotSpcData.GetDoubleData((int)nsLotSPC.eSpcDbl.MTBA_)));
            textWriter.WriteElementString("mtbf", XmlConvert.ToString(runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "MTBF", 0)));
            textWriter.WriteElementString("mttr", XmlConvert.ToString(runtimeIni.GetDouble(IniConstData.SEMIE10_SECTION_NAME, "MTTR", 0)));
            textWriter.WriteElementString("uph", XmlConvert.ToString(lotSpcData.GetIntData((int)nsLotSPC.eSpcLng.PROCESSUPH)));
            textWriter.WriteElementString("pnp", m_strPnpStatus);
            textWriter.WriteElementString("flipper", m_strFlipperStatus);
            textWriter.WriteElementString("operatingtime", XmlConvert.ToString(lotSpcData.GetDoubleData((int)nsLotSPC.eSpcDbl.TOTALTIME)));
            textWriter.WriteElementString("idletime", XmlConvert.ToString(lotSpcData.GetDoubleData((int)nsLotSPC.eSpcDbl.STOPMACHINETIME)));
            textWriter.WriteElementString("unplanneddowntime", XmlConvert.ToString(lotSpcData.GetDoubleData((int)nsLotSPC.eSpcDbl.FAILURETIME_)));
            textWriter.WriteElementString("planneddowntime", XmlConvert.ToString(lotSpcData.GetDoubleData((int)nsLotSPC.eSpcDbl.ASSISTTIME)));
            textWriter.WriteEndElement();

            // Ends the document.  
            //textWriter.WriteEndDocument();
            // close writer
            textWriter.Close();

        }

        public void DoOnceTask()
        {
            if (m_bDoOnce)
            {
                string sTempArm;
                string sTempArmStatus;
                for (int i = 0; i < ModuleDataConstant.TURRET_MAX_HD; i++)
                {
                    if (i > 0)
                        m_strPnpStatus += ",";
                    sTempArm = String.Format("Arm {0} Enable", i + 1);
                    sTempArmStatus = "0";
                    if (runtimeIni.GetBool(IniConstData.PNP_TURRET_SETTING_SECTION_NAME, sTempArm, "No"))
                        sTempArmStatus = "1";
                    m_strPnpStatus += sTempArmStatus;
                    if (i < ModuleDataConstant.FLIPPER_MAX_HD)
                    {
                        if (i > 0)
                            m_strFlipperStatus += ",";
                        sTempArm = String.Format("Arm {0} Enable", i + 1);
                        sTempArmStatus = "0";
                        if (runtimeIni.GetBool(IniConstData.FLIPPER_TURRET_SETTING_SECTION_NAME, sTempArm, "No"))
                            sTempArmStatus = "1";
                        m_strFlipperStatus += sTempArmStatus;
                    }
                }
                m_bDoOnce = false;
            }
        }
    }
}
