namespace MitLib.Modules.Reports.Models
{
    using Infrastructure.Interfaces;
    using Infrastructure.Logging;
    using Infrastructure.Models;
    using Infrastructure.Views;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.IniFile;
    using MitLib.InfrastructureModules.Data;
    using MitLib.Modules.Reports.Data;
    using MitLib.Modules.Reports.Interfaces;
    using MitLib.Utility.Data;
    using MitLib.Utility.IniFiles;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.IO;
    using System.Linq;
    using System.Text;
    using Utility;
    using MitLib.Infrastructure.Behavior;
    using System.Globalization;
    using System.Collections.ObjectModel;
    using MitLib.Modules.Reports.Enums;
    using MitLib.InfrastructureModules.DataConstant;

    public class LotReport : LotReportBase
    {
        public string UploadFileName = "";
        Dictionary<string, long> dictWaferTotalReject = new Dictionary<string, long>();
        private readonly EnumMapper<GP_RESULT> gpResultMapper = new EnumMapper<GP_RESULT>();
        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
        private IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);
        private string VisionShareFilePath = "";
        private string VisionShareFolderFile = "";

        [ImportingConstructor]
        public LotReport()
        {
            VisionShareFilePath = configIni.GetString(IniConstData.GP_VISION_SECTION_NAME, "Vision Share Folder Path", IniConstData.VisionShareFilePath_INI);
        }

        public override string CreateLotReport(List<LotInfoDto> lotinfolist, bool bOverall)
        {
            string FileName = "";

            if (lotinfolist == null)
            {
                return "";
            }

            if (lotinfolist.Count > 1)
            {
                m_ReportType = REPORT_TYPE.COMBINE_REPORT;
            }
            else
            {
                m_ReportType = REPORT_TYPE.SINGLE_REPORT;
            }

            FileName = GetReportFileName(lotinfolist[0].EndLotTime, lotinfolist[0].LotNumber, m_ReportType, bOverall);

            LotInfoDto lotinfo = new LotInfoDto();
            LotTimeInfoDto lottimeinfo = new LotTimeInfoDto();
            List<LotWaferVisionStatsDto> lotvisionstatslist = new List<LotWaferVisionStatsDto>();

            var Lotdatalist = GetLotInfoData(lotinfolist, bOverall);

            lotinfo = Lotdatalist.Item1;
            lottimeinfo = Lotdatalist.Item2;
            lotvisionstatslist = Lotdatalist.Item3;

            int i = 0;
            string csTemp = "";
            string curdate = DateTime.Now.ToString(DateFormat.DMY_TIME_FORMAT);
            StreamWriter fp = fp = new StreamWriter(FileName);

            // Start to print Csv Lot Report here with the data from LotInfoRs Recordset
            fp.WriteLine("Statistical Report:");
            fp.WriteLine("");

            fp.WriteLine("Lot Report:");
            fp.WriteLine("");

            csTemp = String.Format("Print On,{0}", curdate);
            fp.WriteLine(csTemp);
            fp.WriteLine("");

            string MachineID = configIni.GetString("MachineSetting", "Machine ID", "");
            csTemp = String.Format("Machine ID,{0}", MachineID);
            fp.WriteLine(csTemp);
            csTemp = String.Format("Lot Number,{0}", lotinfo.LotNumber);
            fp.WriteLine(csTemp);
            csTemp = String.Format("Package Name,{0}", lotinfo.PackageName);
            fp.WriteLine(csTemp);
            csTemp = String.Format("Recipe Name,{0}", lotinfo.RecipeName);
            fp.WriteLine(csTemp);

            if (!bOverall)
            {
                csTemp = String.Format("Strip ID,{0}", RunTimeData.GetWaferId());
                fp.WriteLine(csTemp);
            }

            csTemp = String.Format("Operator,{0}", lotinfo.Operator);
            fp.WriteLine(csTemp);
            csTemp = String.Format("Product Number,{0}", lotinfo.ProductNumber);
            fp.WriteLine(csTemp);
            csTemp = String.Format("Mounter,{0}", lotinfo.Mounter);
            fp.WriteLine(csTemp);
            csTemp = String.Format("Post Re-Flow,{0}", lotinfo.PostReFlow);
            fp.WriteLine(csTemp);
            csTemp = String.Format("Inspection Type,{0}", lotinfo.InspectionType);
            fp.WriteLine(csTemp);
            fp.WriteLine("");

            csTemp = String.Format("Start Lot Time,{0}", lotinfo.StartLotTime);
            fp.WriteLine(csTemp);
            csTemp = String.Format("End Lot Time,{0}", lotinfo.EndLotTime);
            fp.WriteLine(csTemp);
            csTemp = String.Format("Strip Uph,{0}", lotinfo.ProcessUph);
            fp.WriteLine(csTemp);
            csTemp = String.Format("Strip Sprint Uph,{0}", lotinfo.SprintUphCycleTime);
            fp.WriteLine(csTemp);
            csTemp = String.Format("Lot Cycle Time,{0}", GetVisionLotInfo("Lot Cycle Time"));
            fp.WriteLine(csTemp);
            csTemp = String.Format("Lot Unit Quantity,{0}", GetVisionLotInfo("Lot Unit Quantity"));
            fp.WriteLine(csTemp);
            csTemp = String.Format("Average Unit Cycle Time,{0}", GetVisionLotInfo("Average Unit Cycle Time"));
            fp.WriteLine(csTemp);
            csTemp = String.Format("Average UPH,{0}", GetVisionLotInfo("Average UPH"));
            fp.WriteLine(csTemp);

            fp.WriteLine("");

            if (lottimeinfo != null)
            {
                fp.WriteLine("SemiE10 Timing(HH::MM::SS.S)");
                csTemp = String.Format("Production Time,{0}", GetHrMinSecFormat(lottimeinfo.RegularProduction));
                fp.WriteLine(csTemp);
                csTemp = String.Format("No Material Time,{0}", GetHrMinSecFormat(lottimeinfo.NoMaterial));
                fp.WriteLine(csTemp);
                csTemp = String.Format("Machine Stopped Time,{0}", GetHrMinSecFormat(lottimeinfo.StopMachine));
                fp.WriteLine(csTemp);
                csTemp = String.Format("Total Jam Ocurrence Time,{0}", GetHrMinSecFormat(lottimeinfo.Jam));
                fp.WriteLine(csTemp);
                double totalTime = (lottimeinfo.RegularProduction + lottimeinfo.NoMaterial + lottimeinfo.StopMachine + lottimeinfo.Jam + lottimeinfo.AssistTime + lottimeinfo.FailureTime);
                csTemp = String.Format("Total Time,{0}", GetHrMinSecFormat(totalTime));
                fp.WriteLine(csTemp);
                csTemp = String.Format("MTBA,{0}", GetHrMinSecFormat(lottimeinfo.AssistTime));
                fp.WriteLine(csTemp);
                csTemp = String.Format("MTBF,{0}", GetHrMinSecFormat(runtimeIni.GetInteger(IniConstData.SEMIE10_SECTION_NAME, "MTBF", 0)));
                fp.WriteLine(csTemp);
                csTemp = String.Format("MTTR,{0}", GetHrMinSecFormat(runtimeIni.GetInteger(IniConstData.SEMIE10_SECTION_NAME, "MTTR", 0)));
                fp.WriteLine(csTemp);
                // Time taken to clear a jam below "Failure Time" set in Runtime (6min) will be counted as "Assist Count"
                csTemp = String.Format("Assist Count,{0}", lottimeinfo.AssistCount);
                fp.WriteLine(csTemp);
                // Total time taken to clear jam under "Assist count"
                csTemp = String.Format("Assist Time,{0}", GetHrMinSecFormat(lottimeinfo.AssistTime));
                fp.WriteLine(csTemp);
                // Time taken to clear a jam that exceed "Failure Time" set in Runtime (6min) will be counted as "Failure Count"
                csTemp = String.Format("Failure Count,{0}", lottimeinfo.FailureCount);
                fp.WriteLine(csTemp);
                // Total time taken to clear jam under Failure count"
                csTemp = String.Format("Failure Time,{0}", GetHrMinSecFormat(lottimeinfo.FailureTime));
                fp.WriteLine(csTemp);
                fp.WriteLine("");
            }

            fp.WriteLine("Lot Performance Data:");
            fp.WriteLine("Input Data:");
            csTemp = String.Format("Total Input Strip Processed,{0}", lotinfo.ProcessedWaferCount);
            fp.WriteLine(csTemp);
            fp.WriteLine("");

            string strReportHandling = runtimeIni.GetString(IniConstData.RECIPE_INFO_SECTION_NAME, "Report Handler", "");
            if (strReportHandling == "By Handler")
            {
                dictWaferTotalReject.Clear();

                if (lotvisionstatslist != null)
                {
                    List<LotWaferVisionStatsDto> datalist = new List<LotWaferVisionStatsDto>();
                    foreach (LotWaferVisionStatsDto visionadata in lotvisionstatslist)
                    {
                        datalist.Add(visionadata);
                    }

                    DisplayVisStats(fp, datalist);

                    // Total Rejects for each Wafer 
                    long lAllWafersReject = 0;
                    foreach (var item in dictWaferTotalReject)
                    {
                        lAllWafersReject += item.Value;
                    }

                    fp.WriteLine(",Total,,");
                    fp.WriteLine("Total Rejects," + String.Format("{0}", lAllWafersReject));
                    fp.WriteLine("");
                }
            }

            // Close the stream:
            fp.Close();

            //CombineLotReportWithJamData(lotinfo, FileName);
            //CloneAndAppendFile(FileName, UploadFileName);

            return FileName;
        }

        private string GetVisionLotInfo(string strVisonLotInfo)
        {
            string VisionLotShareFolderFile = VisionShareFilePath + "LotInfoOutput.txt";
            FileInfo VisionLotFileinfo = new FileInfo(VisionLotShareFolderFile);

            if (!File.Exists(VisionLotShareFolderFile))
            {
                return "";
            }
            else
            {
                string m_stext = System.IO.File.ReadAllText(VisionLotShareFolderFile);
                string m_stextdetail = m_stext.Replace("\n", "");
                string[] m_stextline = m_stextdetail.Split('\r');

                switch(strVisonLotInfo)
                {
                    case "Lot Cycle Time":
                        {
                            string[] m_strResult = m_stextline[1].Split('=');
                            return m_strResult[1];
                        };

                    case "Lot Unit Quantity":
                        {
                            string[] m_strResult = m_stextline[2].Split('=');
                            return m_strResult[1];
                        };

                    case "Average Unit Cycle Time":
                        {
                            string[] m_strResult = m_stextline[3].Split('=');
                            return m_strResult[1];
                        };

                    case "Average UPH":
                        {
                            string[] m_strResult = m_stextline[4].Split('=');
                            return m_strResult[1];
                        };

                    default:
                        {
                            return "";
                        };
                }
            }
        }

        public string GetReportFileName(string printTime, string LotNumber = "", REPORT_TYPE rptype = REPORT_TYPE.SINGLE_REPORT, bool bOverall = true)
        {
            string FileName = "";
            string m_csReportUploadPath = "";

            string csLotName = LotNumber;
            if (String.IsNullOrEmpty(LotNumber))
            {
                csLotName = RunTimeData.GetLotNumber();
            }

            string csTemp = configIni.GetString(IniConstData.LOT_REPORT_SECTION_NAME, "Csv Lot Report Local Path", IniConstData.REPORT_PATH);
            string rptLocalPath;

            rptLocalPath = String.Format("{0}{1}", csTemp, csLotName);

            if (!Directory.Exists(rptLocalPath))
            {
                Directory.CreateDirectory(rptLocalPath);
            }

            bool bUploadLotReport = configIni.GetBool(IniConstData.LOT_REPORT_SECTION_NAME, "Upload Lot Report", "No", true);
            if (bUploadLotReport)
            {
                csTemp = configIni.GetString(IniConstData.LOT_REPORT_SECTION_NAME, "Csv Lot Report Upload Path", @"D:\Machine\UploadReport", true);
                m_csReportUploadPath = String.Format("{0}\\{1}", csTemp, csLotName);
                if (!Directory.Exists(m_csReportUploadPath))
                {
                    Directory.CreateDirectory(m_csReportUploadPath);
                }
            }

            DateTime dtEnd;
            if (printTime == "")
            {
                dtEnd = DateTime.Now;
            }
            else
            {
                dtEnd = Convert.ToDateTime(printTime);
            }

            if (rptype == REPORT_TYPE.COMBINE_REPORT)
            {
                dtEnd = DateTime.Now;
                csLotName = String.Format("Combine_{0}", csLotName);
                rptLocalPath = String.Format("{0}\\CombineLot", rptLocalPath);
                if (!Directory.Exists(rptLocalPath))
                {
                    Directory.CreateDirectory(rptLocalPath);
                }

                m_csReportUploadPath = String.Format("{0}\\CombineLot", m_csReportUploadPath);
                if (!Directory.Exists(m_csReportUploadPath))
                {
                    Directory.CreateDirectory(m_csReportUploadPath);
                }
            }

            string strCurrentTime = dtEnd.ToString(DateFormat.TIME_FORMAT);

            if (bOverall)
            {
                FileName = String.Format("{0}\\{1}_{2}_{3}.csv", rptLocalPath, "Overall", csLotName, strCurrentTime);
                UploadFileName = String.Format("{0}\\{1}_{2}_{3}.csv", m_csReportUploadPath, "Overall", csLotName, strCurrentTime);
            }
            else
            {
                FileName = String.Format("{0}\\{1}_{2}_{3}.csv", rptLocalPath, csLotName, RunTimeData.GetWaferId(), strCurrentTime);
                UploadFileName = String.Format("{0}\\{1}_{2}_{3}.csv", m_csReportUploadPath, csLotName, RunTimeData.GetWaferId(), strCurrentTime);
            }

            return FileName;
        }

        private Tuple<LotInfoDto, LotTimeInfoDto, List<LotWaferVisionStatsDto>> GetLotInfoData(List<LotInfoDto> lotSelectedInfoList, bool bOverall)
        {
            LotInfoDto lotInfo = new LotInfoDto();
            LotTimeInfoDto lotTimeInfo = new LotTimeInfoDto();
            List<LotWaferVisionStatsDto> lotWaferVisionStatsList = new List<LotWaferVisionStatsDto>();
         
            int i = 0;
            foreach (var lotselectedinfo in lotSelectedInfoList)
            {
                //Lot Info
                lotInfo.LotNumber = lotselectedinfo.LotNumber;

                if (i == 0)
                {
                    //take first value
                    lotInfo.PackageName = lotselectedinfo.PackageName;
                    lotInfo.RecipeName = lotselectedinfo.RecipeName;
                    lotInfo.Operator = lotselectedinfo.Operator;
                    lotInfo.ProductNumber = lotselectedinfo.ProductNumber;
                    lotInfo.Mounter = lotselectedinfo.Mounter;
                    lotInfo.PostReFlow = lotselectedinfo.PostReFlow;
                    lotInfo.InspectionType = lotselectedinfo.InspectionType;
                    lotInfo.ReportGenerator = lotselectedinfo.ReportGenerator;
                    lotInfo.StartLotTime = lotselectedinfo.StartLotTime;
                }

                lotInfo.EndLotTime = lotselectedinfo.EndLotTime;
                lotInfo.ProcessUph += lotselectedinfo.ProcessUph;
                lotInfo.SprintUphCycleTime += lotselectedinfo.SprintUphCycleTime;

                //Strip Counter
                lotInfo.ProcessedWaferCount += lotselectedinfo.ProcessedWaferCount;

                i++;

                //Lot Info
                var lotTimeDataList = lotTimeService.FindAll().Where(x => x.LotNumber == lotselectedinfo.LotNumber)
                                                              .Where(x => x.StartLotTime == lotselectedinfo.StartLotTime)
                                                              .OrderBy(x => Convert.ToDateTime(x.StartLotTime));
                foreach (var lottimedata in lotTimeDataList)
                {
                    lotTimeInfo.RegularProduction += lottimedata.RegularProduction;
                    lotTimeInfo.NoMaterial += lottimedata.NoMaterial;
                    lotTimeInfo.StopMachine += lottimedata.StopMachine;
                    lotTimeInfo.Jam += lottimedata.Jam;
                    lotTimeInfo.AssistTime += lottimedata.AssistTime;
                    lotTimeInfo.AssistCount += lottimedata.AssistCount;
                    lotTimeInfo.FailureTime += lottimedata.FailureTime;
                    lotTimeInfo.FailureCount += lottimedata.FailureCount;
                }

                //Lot Wafer Vision Stats
                if (bOverall)
                {
                    var OverallStatisDataList = lotVisionStatsService.FindAll().Where(x => x.LotNumber == lotselectedinfo.LotNumber)
                                                              .Where(x => x.StartLotTime == lotselectedinfo.StartLotTime)
                                                              .OrderBy(x => Convert.ToDateTime(x.StartLotTime)).ToList();

                    foreach (var overallstatisdata in OverallStatisDataList)
                    {
                        lotWaferVisionStatsList.Add((LotWaferVisionStatsDto)overallstatisdata);
                    }
                }
                else
                { 
                    var SingleStatisDataList = lotVisionStatsService.FindAll().Where(x => x.LotNumber == lotselectedinfo.LotNumber)
                                                              .Where(x => x.WaferID == RunTimeData.GetWaferId())
                                                              .OrderBy(x => Convert.ToDateTime(x.StartLotTime)).ToList();

                    foreach (var singlestatisdata in SingleStatisDataList)
                    {
                        lotWaferVisionStatsList.Add((LotWaferVisionStatsDto)singlestatisdata);
                    }
                }
            }

            //Calculate the average value for UPH and SprintUPH
            int totalCount = lotSelectedInfoList.Count();
            lotInfo.ProcessUph = lotInfo.ProcessUph / totalCount;
            lotInfo.SprintUphCycleTime = lotInfo.SprintUphCycleTime / totalCount;

            return Tuple.Create(lotInfo, lotTimeInfo, lotWaferVisionStatsList);
        }

        private string GetHrMinSecFormat(double dSec)
        {
            // sec less than 0
            if (dSec < 0) 
            {
                return "";
            }

            int iHr = (int)(dSec / SEC_IN_HOUR);                                    // get hour in integer
            int iMin = (int)((dSec - (iHr * SEC_IN_HOUR)) / SEC_IN_MIN);            // get min in integer
            int iSec = (int)((dSec - (iHr * SEC_IN_HOUR) - (iMin * SEC_IN_MIN)));   // get sec in integer

            //  get string format in hours:Mins:Secs
            string csTemp = String.Format("{0}:{1:00}:{2:00.00}", iHr, iMin, iSec);

            return csTemp;
        }

        private string GetTotalValue(string strTotalValue, string strNewValue)
        {
            int armIndex = ModuleDataConstant.TURRET_MAX_HD;

            double[] totalValue = new double[armIndex];

            //Use string
            //10,2,3,4,1,1,1,1,2,3 (OR)
            //10,,3,4,1,1,1,1,2,3
            string[] value = new string[armIndex];

            if (!String.IsNullOrEmpty(strTotalValue))
                totalValue = StringArrayDataHelper.Extract<double>(strTotalValue);

            if (!String.IsNullOrEmpty(strNewValue))
            {
                value = StringArrayDataHelper.Extract<string>(strNewValue);
                if (value.Count() == armIndex)
                {
                    for (int i = 0; i < totalValue.Length; i++)
                    {
                        double dnewValue;
                        double.TryParse(value[i], out dnewValue);
                        totalValue[i] += dnewValue;
                    }
                }
            }
            return string.Join(",", totalValue);
        }

        private string GetTotalYield(int nStation, string strPass, string strFail)
        {
            double dtotal = 0.0;
            double dYield = 0.0;

            double[] passList = StringArrayDataHelper.Extract<double>(strPass);
            double[] failList = StringArrayDataHelper.Extract<double>(strFail);

            int armIndex = passList.Count();
            string[] yieldArray = new string[armIndex];
            for (int i = 0; i < armIndex; i++)
            {
                if (nStation == 1 || nStation == 2)
                {
                    dtotal = passList[i];

                    if (dtotal > 0)
                    {
                        dYield = ((double)passList[i] - (double)failList[i]) / (double)dtotal * 100;
                    }
                }
                else
                {
                    dtotal = passList[i] + failList[i];

                    if (dtotal > 0)
                    {
                        dYield = (double)passList[i] / (double)dtotal * 100;
                    }
                }

                yieldArray[i] = String.Format("{0:0.00}", dYield);
            }
            return string.Join(",", yieldArray);
        }

        private string GetYield(long lTotalUnit, long lUnit)
        {
            double dYield = 0.0;

            if (lTotalUnit > 0)
            {
                dYield = (double)lUnit / (double)lTotalUnit * 100;
            }

            return String.Format("{0:0.00}", dYield);
        }

        private string generateArmHeader(string headerPrefix, int numOfArm)
        {
            string header = "";
            for (int arm = 1; arm <= numOfArm; arm++)
            {
                header += headerPrefix + " " + arm + ",";
            }
            // Trim last ,
            header = header.TrimEnd(',');

            return header;
        }

        private string generateArmString(double[] arrayList, int decimalPoint = 0, string unit = "")
        {
            string strItem;
            StringBuilder builder = new StringBuilder();
            foreach (var item in arrayList)
            {
                if (decimalPoint > 0)
                {
                    strItem = item.ToString("N" + decimalPoint);
                }
                else
                {
                    strItem = item.ToString();
                }

                builder.Append(String.Format("{0}{1},", strItem, unit));
            }

            return builder.ToString().TrimEnd(new char[] { ',' });
        }

        private bool DisplayVisStats(StreamWriter fp, List<LotWaferVisionStatsDto> lotwafervisionstatslist)
        {
            int i = 0, j = 0;
            long lTotalUnit = 0;
            long lTempCount = 0;
            GpVisionData gpvisiondata = new GpVisionData();

            List<int> visresultmap = new List<int>();

            long[] vecVisionResultTotal = new long[(int)GP_RESULT.MAX_GP_RESULT];
            string[] vecVisionResultString = new string[(int)GP_RESULT.MAX_GP_RESULT];
            string csTemp = "";
            string csTotalUnit = "";

            visresultmap = gpvisiondata.GetVisionResultMap();

            // To calculate the total count of each vision result for all wafer records
            foreach (LotWaferVisionStatsDto lotvisstats in lotwafervisionstatslist)
            {
                var visresultcnt = gpvisiondata.GetVisionResultCnt(lotvisstats);

                lTotalUnit += lotvisstats.TotalUnit;

                for (j = 0; j < (int)GP_RESULT.MAX_GP_RESULT; j++)
                {
                    vecVisionResultTotal[j] += visresultcnt[j];
                }
            }

            // Those Reject codes are not inside the vision result map will be categorized as Other Fail Codes
            lTempCount = 0;

            foreach (int visresult in visresultmap)
            {
                lTempCount += vecVisionResultTotal[visresult];
            }

            csTemp = string.Format(",{0},", lTotalUnit);
            csTotalUnit = csTemp;

            // To construct total count and percentage for each vision result
            foreach (int visresultindex in visresultmap)
            {
                csTemp = String.Format("{0},{1:0.00}%", vecVisionResultTotal[visresultindex], GetYield(lTotalUnit, vecVisionResultTotal[visresultindex]));
                vecVisionResultString[visresultindex] = csTemp;
            }

            // To construct the string vision count for each wafer
            foreach (LotWaferVisionStatsDto lotvisstats in lotwafervisionstatslist)
            {
                long totalReject = 0;
                var visresultcnt = gpvisiondata.GetVisionResultCnt(lotvisstats);
                foreach (int visresultindex in visresultmap)
                {
                    // exclude good count && any Reject Tray count
                    if (visresultindex != (int)GP_RESULT.PASS_DIE)
                    {
                        totalReject += visresultcnt[visresultindex];
                    }
                }

                // calculate total reject per Wafer
                long lTotal = 0;
                if (dictWaferTotalReject.ContainsKey(lotvisstats.WaferID))
                {
                    lTotal = dictWaferTotalReject[lotvisstats.WaferID];
                    dictWaferTotalReject[lotvisstats.WaferID] = lTotal + totalReject;
                }
                else
                {
                    // new wafer
                    dictWaferTotalReject.Add(lotvisstats.WaferID, totalReject);
                }
            }

            fp.WriteLine("Inspection Result:,Total Quantity,Percentage");
            csTemp = String.Format("Total Unit{0}", csTotalUnit);
            fp.WriteLine(csTemp);

            bool m_bNameFound = InsertVisFile();
            foreach (int visresultindex in visresultmap)
            {
                if (m_bNameFound)
                {
                    csTemp = String.Format("{0},{1}", GetVisonName(visresultindex), vecVisionResultString[visresultindex]);
                }
                else
                    csTemp = String.Format("{0},{1}", gpResultMapper.StringValue(visresultindex), vecVisionResultString[visresultindex]);
                
                fp.WriteLine(csTemp);
            }
            
            fp.WriteLine("");
            return true;
        }

        private bool InsertVisFile()
        {
            VisionShareFolderFile = VisionShareFilePath + "VisionDefectName.txt";
            FileInfo Fileinfo = new FileInfo(VisionShareFolderFile);

            if (!File.Exists(VisionShareFolderFile))
                return false;
            else
                return true;
        }

        private string GetVisonName(int visresultindex)
        {
            string VisionName = "";
            string m_stext = System.IO.File.ReadAllText(VisionShareFolderFile);
            string m_stextdetail = m_stext.Replace("\n", "");
            string[] m_stextline = m_stextdetail.Split('\r');

            int viscoderesultindex = visresultindex;

            if (visresultindex >= (int)GP_RESULT.PASS_DIE && visresultindex < (int)GP_RESULT.MAX_GP_RESULT)
                VisionName = m_stextline[visresultindex].Substring(2, m_stextline[visresultindex].Length - 2);

            return VisionName;
        }

        private void CombineLotReportWithJamData(LotInfoDto lotinfo, string csLotReportFile)
        {
            string csFileName, csLotEndTime;
            DateTime oleEndTime;

            oleEndTime = Convert.ToDateTime(lotinfo.EndLotTime);
            csLotEndTime = oleEndTime.ToString("yyyy-MM-dd-HH_mm_ss");

            try
            {
                string strDestPath = IniConstData.LOT_REPORT_WITH_JAM_DATA_PATH + lotinfo.LotNumber;

                //Auto Create Jam Data Report Directory
                if (!Directory.Exists(strDestPath))
                {
                    if (!Directory.Exists(IniConstData.LOT_REPORT_WITH_JAM_DATA_PATH))
                        Directory.CreateDirectory(IniConstData.LOT_REPORT_WITH_JAM_DATA_PATH);

                    Directory.CreateDirectory(strDestPath);
                }

                csFileName = String.Format("{0}\\{1}_{2}.csv", strDestPath, lotinfo.LotNumber, csLotEndTime);

                CloneAndAppendFile(csLotReportFile, csFileName);
            }
            catch (Exception e)
            {
                this.Log().Error(String.Format("LogReport: LotReportWithJamData file creation failed {0}\n", e.ToString()));
            }
        }

        private void CloneAndAppendFile(string inputFilePath, string outputFilePath)
        {
            if (File.Exists(inputFilePath))
            {
                File.AppendAllText(outputFilePath, File.ReadAllText(inputFilePath));
                File.AppendAllText(outputFilePath, "\n");
            }
        }
    }
}