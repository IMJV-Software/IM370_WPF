using MitLib.Infrastructure.Data;
using MitLib.Modules.Reports.Data;
using System.Collections.Generic;
using MitLib.Modules.Reports.Enums;
using MitLib.Utility.IniFiles;
using MitLib.Infrastructure.IniFile;
using MitLib.Infrastructure.Interfaces;
using MitLib.Infrastructure.Models;

namespace MitLib.Modules.Reports.Models
{
    public abstract class LotReportBase
    {
        public IMachineDataService<LotMessageDto> m_lotMessageService;
        public IMachineDataService<AlarmDto> m_jamInfoService;
        public IMachineDataService<LotTimeInfoDto> lotTimeService;
        public IMachineDataService<LotWaferVisionStatsDto> lotVisionStatsService;

        public REPORT_TYPE m_ReportType = REPORT_TYPE.SINGLE_REPORT;
        public IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
        public IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);
        public const int SEC_IN_HOUR = 3600; // 60 min * 60 sec
        public const int SEC_IN_MIN = 60;   // 60 sec

        public LotReportBase()
        {
        }

        public virtual void SetDataBaseService(IMachineDataService<LotMessageDto> lotMessageService,
            IMachineDataService<AlarmDto> jamInfoService, IMachineDataService<LotTimeInfoDto> lottimeinfoservice,
            IMachineDataService<LotWaferVisionStatsDto> lotwaferinfoservice)
        {
            m_lotMessageService = lotMessageService;
            m_jamInfoService = jamInfoService;
            lotTimeService = lottimeinfoservice;
            lotVisionStatsService = lotwaferinfoservice;
        }

        public virtual string CreateLotReport(List<LotInfoDto> lotinfolist, bool bOverall) 
        { 
            return ""; 
        } 
    }
}