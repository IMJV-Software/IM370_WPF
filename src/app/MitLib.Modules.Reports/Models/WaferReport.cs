namespace MitLib.Modules.Reports.Models
{
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Models;
    using MitLib.InfrastructureModules.Data;
    using MitLib.Modules.Reports.Data;
    using MitLib.Utility.IniFiles;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    public class WaferReport
    {
        #region Private Fields
        private bool IsIREnable = false;
        private bool IsTnR1Enable = false;
        private bool IsTnR2Enable = false;
        private IMachineDataService<LotWaferVisionStatsDto> lotwaferinfoservice;
        private IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);
        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
       
        private string LotName = "";
        private string StartLotTime = "";
        private string LotQuantity = "";
        private string RecipeName = "";
        private string PackageName = "";
        private string FileName = "";
        private string UploadFileName = "";

        #endregion Private Fields

        #region Constructors and Destructors

        /// <summary>
        /// Omron CompoWayF Sevice
        /// </summary>
        public WaferReport(IMachineDataService<LotWaferVisionStatsDto> _lotwaferinfoservice)
        {
            lotwaferinfoservice = _lotwaferinfoservice;
            InitParameters();
           
        }

        #endregion Constructors and Destructors

        #region Method and function

        /// <summary>
        /// InitParameters
        /// </summary>
        public void InitParameters()
        {
            LotName = RunTimeData.GetLotNumber();
            StartLotTime = runtimeIni.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "StartTime", "");

            LotQuantity = runtimeIni.GetString("Lot Info", "LotQty", "0");
            RecipeName = runtimeIni.GetString("Recipe Info", "Recipe Name", "");
            PackageName = runtimeIni.GetString("Recipe Info", "Package Name", "");

            string waferID = runtimeIni.GetString(IniConstData.BARCODE_SECTION_NAME, IniConstData.BARCODE_ID, "");

            // path : D:\machine\Report\{LotName}\
            string csTemp = configIni.GetString(IniConstData.LOT_REPORT_SECTION_NAME, "Csv Wafer Report Local Path", IniConstData.REPORT_PATH);
            string reportLocalPath = String.Format("{0}\\{1}", csTemp, LotName);
            Directory.CreateDirectory(reportLocalPath);

            // path : D:\machine\Report\{LotName}\
            bool uploadWaferReport = configIni.GetBool(IniConstData.LOT_REPORT_SECTION_NAME, "Upload Wafer Report", "No");
            csTemp = configIni.GetString(IniConstData.LOT_REPORT_SECTION_NAME, "Csv Wafer Report Upload Path", IniConstData.REPORT_PATH, true);
            string reportUploadPath = String.Format("{0}\\{1}", csTemp, LotName);
            Directory.CreateDirectory(reportUploadPath);

            DateTime dtEnd = DateTime.Now;
            string currentTime = dtEnd.ToString(DateFormat.TIME_FORMAT);
            // path filename : D:\machine\Report\{LotName}\{WaferID}_dd-MM-YYYY_hh-mm-ss.csv
            FileName = String.Format("{0}\\{1}_{2}.csv", reportLocalPath, waferID, currentTime);
            UploadFileName = String.Format("{0}\\{1}_{2}.csv", reportUploadPath, waferID, currentTime);
           
        }

        /// <summary>
        /// // To create a different format of Csv Wafer Report for different customer
        /// </summary>
        /// <returns></returns>
        public bool CreateReport()
        {
            // string waferstarttime = m_oleWaferLoadTime.Format("%d/%m/%Y %H:%M:%S");
            string waferLoadTime = runtimeIni.GetString("Wafer Table", "Wafer Load Time", "");
            string waferUnloadTime = runtimeIni.GetString("Wafer Table", "Wafer Unload Time", "");
            if (String.IsNullOrEmpty(waferLoadTime))
            {
                return false;
            }

            var visionStatsList = lotwaferinfoservice.FindSome("Wafer Load Time", waferLoadTime);
            if (visionStatsList.Count == 0)
            {
                return false;
            }

            int i = 0;
            string csTemp = "";
            string curDate = DateTime.Now.ToString(DateFormat.DMY_TIME_FORMAT);
            using (StreamWriter fp = new StreamWriter(FileName))
            {

                // Start to print Csv Lot Report here with the data from LotInfoRs Recordset
                fp.WriteLine("Statistical Report:\n");
                fp.WriteLine("Wafer Report:\n");

                csTemp = String.Format("Print On,{0}\n", curDate);
                fp.WriteLine(csTemp);

                csTemp = String.Format("Lot Number,{0}", LotName);
                fp.WriteLine(csTemp);

                csTemp = String.Format("Lot Quantity,{0}", LotQuantity);
                fp.WriteLine(csTemp);

                csTemp = String.Format("Package Name,{0}", PackageName);
                fp.WriteLine(csTemp);

                csTemp = String.Format("Recipe Name,{0}", RecipeName);
                fp.WriteLine(csTemp);

                csTemp = String.Format("Start Lot Time,{0}", StartLotTime);
                fp.WriteLine(csTemp);

                csTemp = String.Format("Wafer Load Time,{0}", waferLoadTime);
                fp.WriteLine(csTemp);

                csTemp = String.Format("Wafer Unload Time,{0}", waferUnloadTime);
                fp.WriteLine(csTemp);

                if (visionStatsList != null)
                {
                    List<LotWaferVisionStatsDto> dataList = new List<LotWaferVisionStatsDto>(visionStatsList);
                    DisplayWaferVisStats(fp, dataList[1]);
                }

                // Must close the csv file before upload lot report
                // Close the stream:
                fp.Close();
            }

            return true;
        }

        // This function can only be called by CreateCsvLotReport as m_lotInfoRS recordset is only opened there
        private bool DisplayWaferVisStats(StreamWriter fp, LotWaferVisionStatsDto visionStats)
        {
            int i = 0;
            long lTempCount = 0;
            string csTemp = "";
            GpVisionData gpVisionData = new GpVisionData();

            fp.WriteLine("\nWafer Level Inspection Statistic:");
            csTemp = String.Format("Wafer ID/Barcode:,{0},", visionStats.WaferID);
            fp.WriteLine(csTemp);

            fp.WriteLine("Wafer Die Count Result:,Total Quantity,Percentage");

            csTemp = String.Format("Wafer Total Die Count:,{0},", visionStats.TotalUnit);
            fp.WriteLine(csTemp);

            csTemp = String.Format("Wafer Fail Bin Count:,{0},{1:0.000}%", visionStats.TotalUnit - visionStats.PASS_DIE, GetYield(visionStats.TotalUnit, visionStats.TotalUnit - visionStats.PASS_DIE));
            fp.WriteLine(csTemp);

            csTemp = String.Format("Wafer Good Bin Count:,{0},{1:0.000}%", visionStats.PASS_DIE, GetYield(visionStats.TotalUnit, visionStats.PASS_DIE));
            fp.WriteLine(csTemp);

            fp.WriteLine("");

            fp.WriteLine("Wafer Die Inspection Result:,Total Quantity,Percentage");

            lTempCount = 0;
            var vecVisionRS = gpVisionData.GetWaferVisionResultCnt(visionStats);
            var visResultMap = gpVisionData.GetVisionResultMap();


            // Those Reject codes are not inside the vision result map will be categorized as Other Fail Codes
            foreach (int visResult in visResultMap)
            {
                if (visResult == (int)GP_RESULT.NULL_DIE)
                {
                    vecVisionRS[(int)GP_RESULT.NULL_DIE] = visionStats.TotalUnit - lTempCount;
                }
                else
                {
                    lTempCount += vecVisionRS[visResult];
                }

                csTemp = String.Format("{0},{1},{2:0.000}%", gpVisionData.GetVinCodeKeyName(visResult), vecVisionRS[visResult], GetYield(visionStats.TotalUnit, vecVisionRS[visResult]));
                fp.WriteLine(csTemp);
            }
            
            return true;
        }

        // This function is used to get Yield
        private string GetYield(long lTotalUnit, long lUnit)
        {
            double dYield = 0.0;

            if (lTotalUnit > 0)
            {
                dYield = (double)lUnit / (double)lTotalUnit * 100;
            }

            return String.Format("{0:0.00}", dYield);
        }

        #endregion Method and function
    }
}