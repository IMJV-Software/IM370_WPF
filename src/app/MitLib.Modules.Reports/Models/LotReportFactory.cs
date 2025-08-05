namespace MitLib.Modules.Reports.Models
{
    using Infrastructure.Interfaces;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Modules.Reports.Data;
    using MitLib.Modules.Reports.Interfaces;
    using MitLib.Utility.IniFiles;
    using System.Collections.Generic;
    using MitLib.Modules.Reports.Enums;

    public class LotReportFactory
    {
        private LotReportBase lotreport;

        public LotReportFactory(IMachineDataService<LotMessageDto> lotMessageService,
           IMachineDataService<AlarmDto> jamInfoService,
           IMachineDataService<LotTimeInfoDto> lottimeinfoservice,
           IMachineDataService<LotWaferVisionStatsDto> lotwaferinfoservice)
        {
            InitParameters(lotMessageService, jamInfoService, lottimeinfoservice, lotwaferinfoservice);
        }

        public void InitParameters(IMachineDataService<LotMessageDto> lotMessageService,
            IMachineDataService<AlarmDto> jamInfoService, IMachineDataService<LotTimeInfoDto> lottimeinfoservice,
            IMachineDataService<LotWaferVisionStatsDto> lotwaferinfoservice)
        {
            
            lotreport = new LotReport();
            lotreport.SetDataBaseService(lotMessageService, jamInfoService, lottimeinfoservice, lotwaferinfoservice);

        }

        public string CreateLotReport(List<LotInfoDto> lotinfolist, bool bOverall)
        {
            string filename = "";
            if (lotreport != null)
            {
                filename = lotreport.CreateLotReport(lotinfolist, bOverall);
            }

            return filename;
        }
    }
}