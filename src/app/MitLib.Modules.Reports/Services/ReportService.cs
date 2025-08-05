namespace MitLib.Modules.Reports.Services
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.SharedMem.Data;
    using MitLib.InfrastructureModules.Events;
    using MitLib.Modules.Reports.Data;
    using MitLib.Modules.Reports.Interfaces;
    using MitLib.Modules.Reports.Models;
    using MitLib.Utility.IniFiles;
    using MitLib.Utility.SerializeData;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using System.Xml;
    using System.Xml.Linq;
    using MitLib.Infrastructure.Enums;
    using MitLib.Infrastructure.Models;

    [Export(typeof(IReportService))]
    public class ReportService : IReportService
    {
        private IEventAggregator eventAggregator { get; set; }
        private IMachineDataService<LotWaferVisionStatsDto> lotwaferinfoservice;
        private readonly IMachineDataService<LotMessageDto> lotmsgservice;
        private readonly IMachineDataService<LotTimeInfoDto> lottimeinfoservice;
        private readonly IMachineDataService<LotInfoDto> lotinfoservice;
        private IMachineDataService<AlarmDto> jamInfoService;

        private LotReportFactory lotreport;

        [ImportingConstructor]
        public ReportService(IEventAggregator _eventAggregator,
            IMachineDataService<LotWaferVisionStatsDto> _lotwaferinfoservice,
            IMachineDataService<LotMessageDto> _lotmsgservice,
            IMachineDataService<LotTimeInfoDto> _lottimeinfoservice,
            IMachineDataService<LotInfoDto> _lotinfoservice,
            IMachineDataService<AlarmDto> _JamInfoService)
        {
            this.eventAggregator = _eventAggregator;
            this.lotwaferinfoservice = _lotwaferinfoservice;
            this.lotmsgservice = _lotmsgservice;
            this.lottimeinfoservice = _lottimeinfoservice;
            this.lotinfoservice = _lotinfoservice;
            this.jamInfoService = _JamInfoService;

            this.eventAggregator.GetEvent<WaferReportEvent>().Subscribe(OnWaferReport, ThreadOption.UIThread);
           
            lotreport = new LotReportFactory(lotmsgservice, jamInfoService, lottimeinfoservice, lotwaferinfoservice);
        }

        private void OnWaferReport(string str)
        {
            WaferReport wreport = new WaferReport(lotwaferinfoservice);
            wreport.CreateReport();
        }

        public string PrintLotReport(List<LotInfoDto> lotinfolist, bool bOverall)
        {
            if (lotreport == null)
            {
                return "";
            }

            string filename = lotreport.CreateLotReport(lotinfolist, bOverall);

            return filename;
        }

        public void AutoCleanupLotData(int keeppreiod)
        {
            CleanupReportFile(keeppreiod);
            CleanupDebuglogFile(keeppreiod);
            CleanupLotDatabase(keeppreiod);
        }

        public void CleanupReportFile(int keeppreiod)
        {
            if (keeppreiod <= 0)
            {
                return;
            }

            DeleteFile(IniConstData.REPORT_PATH, "*.csv", keeppreiod);
            DeleteFile(IniConstData.REPORT_PATH, "*.txt", keeppreiod);
            DeleteFile(IniConstData.REPORT_PATH, "*.xml", keeppreiod);

            Thread.Sleep(500);

            CheckFolderEmpty(IniConstData.REPORT_PATH);
        }

        private void DeleteFile(string foldername, string ext, int periodtokeep)
        {
            var filearray = GetFileFromFolder(foldername, ext, true);
            var filelist = filearray.ToList();

            DateTime fromfiletime = GetFileTimeToCheck(periodtokeep);

            foreach (string filename in filelist)
            {
                DateTime dtime = System.IO.File.GetLastWriteTime(filename);
                if (fromfiletime > dtime)
                {
                    File.Delete(filename);
                }
            }
        }

        private string[] GetFileFromFolder(string foldername, string ext, bool bfindalldirectory)
        {
            List<string> filelist = new List<string>();
            string[] files;

            if (bfindalldirectory)
            {
                files = System.IO.Directory.GetFiles(foldername, ext, SearchOption.AllDirectories);
            }
            else
            {
                files = System.IO.Directory.GetFiles(foldername, ext);
            }

            for (int i = 0; i < files.Length; i++)
            {
                filelist.Add(files[i]);
            }

            return filelist.ToArray();
        }

        private DateTime GetFileTimeToCheck(int periodtokeep)
        {
            DateTime currenttime = DateTime.Now;
            TimeSpan datespan = new TimeSpan(periodtokeep, 0, 0, 0);
            DateTime fromfiletime = currenttime - datespan;

            return fromfiletime;
        }

        public void CheckFolderEmpty(string folderPath)
        {
            var directories = Directory.GetDirectories(folderPath);
            var dirlist = directories.ToList();

            foreach (string dirname in dirlist)
            {
                if (Directory.GetFiles(dirname).Length == 0 && Directory.GetDirectories(dirname).Length == 0)
                {
                    Directory.Delete(dirname);
                }
            }
        }

        public void CleanupDebuglogFile(int keeppreiod)
        {
            if (keeppreiod <= 0)
            {
                return;
            }

            DeleteFile(IniConstData.DEBUGLOG_PATH, "*.log", keeppreiod);
        }

        public void CleanupLotDatabase(int keeppreiod)
        {
            if (keeppreiod <= 0)
            {
                return;
            }

            DeleteDataFromTable(keeppreiod);
        }

        public void DeleteDataFromTable(int periodtokeep)
        {
            DateTime fromfiletime = GetFileTimeToCheck(periodtokeep);

            // lot info table
            string deletelotnumber = "";
            var lotdatalist = lotinfoservice.FindAll();
            foreach (LotInfoDto data in lotdatalist)
            {
                if (deletelotnumber == data.LotNumber)
                {
                    continue;
                }
                if (fromfiletime > Convert.ToDateTime(data.StartLotTime))
                {
                    lotinfoservice.Delete("Lot Number", data.LotNumber);
                    deletelotnumber = data.LotNumber;
                }
            }
            // vision stats table
            deletelotnumber = "";
            var lotvisiondatalist = lotwaferinfoservice.FindAll();
            foreach (LotWaferVisionStatsDto data in lotvisiondatalist)
            {
                if (deletelotnumber == data.LotNumber)
                {
                    continue;
                }
                if (fromfiletime > Convert.ToDateTime(data.StartLotTime))
                {
                    lotwaferinfoservice.Delete("Lot Number", data.LotNumber);
                    deletelotnumber = data.LotNumber;
                }
            }

            // wafer stats table
            deletelotnumber = "";
            var lotwaferdatalist = lotwaferinfoservice.FindAll();
            foreach (LotWaferVisionStatsDto data in lotwaferdatalist)
            {
                if (deletelotnumber == data.LotNumber)
                {
                    continue;
                }
                if (fromfiletime > Convert.ToDateTime(data.StartLotTime))
                {
                    lotwaferinfoservice.Delete("Lot Number", data.LotNumber);
                    deletelotnumber = data.LotNumber;
                }
            }
            // lot time table
            deletelotnumber = "";
            var lottimedatalist = lottimeinfoservice.FindAll();
            foreach (LotTimeInfoDto data in lottimedatalist)
            {
                if (deletelotnumber == data.LotNumber)
                {
                    continue;
                }
                if (fromfiletime > Convert.ToDateTime(data.StartLotTime))
                {
                    lottimeinfoservice.Delete("Lot Number", data.LotNumber);
                    deletelotnumber = data.LotNumber;
                }
            }
            // message table
            deletelotnumber = "";
            var lotmsgdatalist = lotmsgservice.FindAll();
            foreach (LotMessageDto data in lotmsgdatalist)
            {
                if (deletelotnumber == data.LotNumber)
                {
                    continue;
                }
                if (fromfiletime > Convert.ToDateTime(data.LotStartDateTime))
                {
                    lotmsgservice.Delete("Lot Number", data.LotNumber);
                    deletelotnumber = data.LotNumber;
                }
            }
        }

































        private string m_TypeName = "";


        public string GetFileName(string lotnumber, string ReportName)
        {
            m_TypeName = lotnumber;
            string Printfilename = "";
            string curdate = DateTime.Now.ToString(DateFormat.TIME_FORMAT);

            string filename = ReportName + "_" + lotnumber + "-" + curdate;
            string currentdirpath = IniConstData.REPORT_PATH + "\\" + lotnumber;

            if (!Directory.Exists(currentdirpath))
            {
                Directory.CreateDirectory(currentdirpath);
            }

            Printfilename = String.Format("{0}\\{1}", currentdirpath, filename);
            return Printfilename;
        }

        public string PrintLotMessageInfoToFile(string filename, List<LotMessageInfo> mplist, bool IsViewStatistics, string lotstarttime)
        {
            IniFile confinifile = new IniFile(IniConstData.CONFIG_INI);
            string extType = confinifile.GetString("Lot Report", "Lot Message Report Type", "txt");

            extType = extType.ToLower();
            string fullfilename = String.Format("{0}.{1}", filename, extType);
            LotMsgReport rpt;

            if (extType == "xml")
            {
                rpt = (LotMsgReport)new LotMsgXmlReport();
            }
            else if (extType == "csv")
            {
                rpt = (LotMsgReport)new LotMsgCsvReport();
            }
            else
            {
                // txt
                rpt = (LotMsgReport)new LotMsgTxtReport();
            }

            // report creation
            rpt.LotNumber = m_TypeName;
            rpt.LotStartTime = lotstarttime;
            rpt.PrintToFile(fullfilename, mplist, IsViewStatistics);

            rpt = null;

            return fullfilename;
        }
    }
}