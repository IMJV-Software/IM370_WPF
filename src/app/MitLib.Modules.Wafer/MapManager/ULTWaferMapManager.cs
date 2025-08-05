namespace MitLib.Modules.Wafer.MapManager
{
    using MitLib.Infrastructure.IniFile;
    using MitLib.Modules.Wafer.Data;
    using MitLib.Modules.Wafer.Helpers;
    using MitLib.Modules.Wafer.Interfaces;
    using MitLib.Modules.Wafer.Service;
    using MitLib.Utility;
    using MitLib.Utility.IniFiles;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Windows.Media;
    using GlobalSingleton;
    using System.Text.RegularExpressions;

    public class ULTWaferMapManager : IULTWaferMapManager
    {
        public ULTWaferMapManager()
        {
            ReadInitDataFromIniAndInitAppModules();
        }
        private bool m_bPickDegreeEnable = false;
        private int m_rotatedegree = 0;
        private IniFile mapviewerultIni = new IniFile(IniConstData.MITVIEWER_ULT_INI);
        private ULTFbMapService ULTFbMapService = new ULTFbMapService();
        private ULTMapDataHelper uLTMapDataHelper = new ULTMapDataHelper();
        private ULTMapDrawingHelper uLTMapDrawingHelper = new ULTMapDrawingHelper();

        private ULTMapInfo ULTMapInfo = new ULTMapInfo();
        private ULTMapDrawingInfo ULTMapDrawingInfo = new ULTMapDrawingInfo();

        private ImageSource ULTMapImage;
        private int amplificationFactor;

        public int MaxVisionCount { get; set; }
        public SortedDictionary<short, ULTModule> AppModules { get; set; }
        public List<UltAppSetting> GpUltAppSetting { get; set; }
        public Dictionary<string, ULTModule> GoodandNullModules { get; set; }  

        public string LotId
        {
            get { return ULTMapInfo.LotId; }
        }

        public string DeviceName
        {
            get { return ULTMapInfo.DeviceName; }
        }

        public int Notch
        {
            get { return ULTMapInfo.Notch; }
        }

        public int PickDegree
        {
            get { return ULTMapInfo.PickDegree; }
        }

        public ImageSource DrawULTMap(string path)
        {
            ULTMapDrawingInfo uLTMapDrawingInfo = new ULTMapDrawingInfo();
                
            ULTMapInfo uLTMapInfo = ULTFbMapService.GetULTMITWaferMapData(path);

            if (uLTMapInfo == null)
                return null;

            ResetULTBinCount();
            uLTMapDataHelper.SetPickDegreeEnable(m_bPickDegreeEnable);
            uLTMapDrawingInfo.DrawingDieSize = uLTMapDataHelper.CalDrawingDieSize(uLTMapInfo);
            uLTMapDrawingInfo.DrawingDieSize = uLTMapDataHelper.RotateDrawingDieSize(uLTMapInfo, uLTMapDrawingInfo);
            uLTMapDrawingInfo.DrawingMapSize = uLTMapDataHelper.CalDrawingMapSize(uLTMapInfo, uLTMapDrawingInfo);
            amplificationFactor = uLTMapDataHelper.GetAmplificationFactor(uLTMapInfo);
            uLTMapInfo.ULTBins = uLTMapDataHelper.UltRotateBinCodeMatrix(uLTMapInfo);
            ULTMapImage = uLTMapDrawingHelper.DrawMap(uLTMapInfo.ULTBins, AppModules, GoodandNullModules, uLTMapDrawingInfo.DrawingMapSize, uLTMapDrawingInfo.DrawingDieSize);
            if (ULTMapImage != null)
            {
                UpdateULTBinCount(uLTMapInfo);
                ULTMapInfo = uLTMapInfo;
                ULTMapDrawingInfo = uLTMapDrawingInfo;

                int pickdeg = m_bPickDegreeEnable ? uLTMapInfo.PickDegree : 0;
                m_rotatedegree = Math.Abs(uLTMapInfo.Notch - pickdeg);
            }
            return ULTMapImage;
        }

        public void SetPickDegreeEnable(bool bPickDegreeEnable)
        {
            m_bPickDegreeEnable = bPickDegreeEnable;
        }
        public int GetUltMapRotateDegree()
        {
            return m_rotatedegree;
        }
        public ImageSource EditAllRelatedDie(short parent, bool isParentDraw, short childPCNo, short childAppNo, bool isChildDraw)
        {
            List<Tuple<int, int, int>> rowColColorInts = new List<Tuple<int, int, int>>();

            // Search for index of correct module based on PC No and App No
            short shKey = GetAppModuleIndex(childPCNo, childAppNo);
            //
            if (parent == -1)
            {
                var EditModule = AppModules[shKey];
                for (int i = 0; i < ULTMapInfo.ULTBins.Count; i++)
                {
                    for (int j = 0; j < ULTMapInfo.ULTBins[0].Count; j++)
                    {
                        if (ULTMapInfo.ULTBins[i][j].AppCodeInt == EditModule.AppNo)
                        {
                            rowColColorInts.Add(new Tuple<int, int, int>(i, j, isChildDraw ? EditModule.MainColorInt : MethodPool.ColorToInt(Colors.White)));
                        }
                    }
                }
            }
            else
            {
                var parentModule = AppModules[shKey];
                var EditModule = AppModules[shKey].RejectCodes[childAppNo];
                for (int i = 0; i < ULTMapInfo.ULTBins.Count; i++)
                {
                    for (int j = 0; j < ULTMapInfo.ULTBins[0].Count; j++)
                    {
                        if (ULTMapInfo.ULTBins[i][j].AppCodeInt == parentModule.AppNo && ULTMapInfo.ULTBins[i][j].RejectCodeInt == childAppNo)
                        {
                            if (isChildDraw)
                            {
                                rowColColorInts.Add(new Tuple<int, int, int>(i, j, EditModule.ColorInt));
                            }
                            else
                            {
                                if (isParentDraw)
                                {
                                    rowColColorInts.Add(new Tuple<int, int, int>(i, j, parentModule.MainColorInt));
                                }
                                else
                                {
                                    rowColColorInts.Add(new Tuple<int, int, int>(i, j, MethodPool.ColorToInt(Colors.White)));
                                }
                            }
                        }
                    }
                }
            }

            ULTMapImage = uLTMapDrawingHelper.UpdateDiesColor(ULTMapInfo, ULTMapDrawingInfo, rowColColorInts.ToArray());

            return ULTMapImage;
        }

        public bool ValidatePosition(double[] position)
        {
            var rowCol = uLTMapDataHelper.CalSelectedRowCol(position, new Tuple<int, int>(ULTMapInfo.ULTBins.Count, ULTMapInfo.ULTBins[0].Count), ULTMapDrawingInfo.DrawingDieSize);
            var ultInfo = ULTMapInfo.ULTBins[rowCol.Item1][rowCol.Item2];

            if (ultInfo.RejectCodeInt == 0)
            {
                if ((ultInfo.BinCodeInt == 0) && 
                    (ultInfo.ReelNumberInt == 0 && ultInfo.PocketNumberInt == 0))
                    return false;
                else
                    return true;
            }
            return true;
        }

        public string GenerateToolTipContent(double[] position)
        {
            var rowCol = uLTMapDataHelper.CalSelectedRowCol(position, new Tuple<int, int>(ULTMapInfo.ULTBins.Count, ULTMapInfo.ULTBins[0].Count), ULTMapDrawingInfo.DrawingDieSize);
            var ultInfo = ULTMapInfo.ULTBins[rowCol.Item1][rowCol.Item2];
            if (ultInfo.RejectCodeInt == 0)
            {
                if ((ultInfo.BinCodeInt == 0) &&
                    (ultInfo.ReelNumberInt == 0 && ultInfo.PocketNumberInt == 0))
                {
                    var temp = String.Format("Row: {0},Col: {1},BinCode: {2}", 
                                                rowCol.Item1, rowCol.Item2, ultInfo.BinCodeInt);
                    temp = temp.Replace(",", Environment.NewLine);
                    return temp.Replace(":", "\t:");
                }
                else
                {
                    var temp = String.Format("Row: {0},Col: {1},BinCode: {2},ReelNo: {3},PocketNo: {4}",
                                                rowCol.Item1, rowCol.Item2, ultInfo.BinCodeInt, ultInfo.ReelNumberInt, ultInfo.PocketNumberInt);
                    temp = temp.Replace(",", Environment.NewLine);
                    return temp.Replace(":", "\t:");
                }
            }
            else
            {
                // Search for index of correct module based on PC No and App No
                short shKey = GetAppModuleIndex(ultInfo.PCNoInt, ultInfo.AppCodeInt);
                //
                string strRejDescription = AppModules[shKey].RejectCodes[ultInfo.RejectCodeInt].Description;

                if (String.IsNullOrEmpty(strRejDescription))
                {
                    strRejDescription = "Undefined Reject Code";
                }

                var temp = String.Format("Module: {0},Row: {1},Col: {2},BinCode: {3},Reject: {4}-{5},ReelNo: {6},PocketNo: {7}",
                                        AppModules[shKey].ApplicationDescription, rowCol.Item1, rowCol.Item2, ultInfo.BinCodeInt, 
                                        ultInfo.RejectCodeInt, strRejDescription, ultInfo.ReelNumberInt, ultInfo.PocketNumberInt);
                temp = temp.Replace(",", Environment.NewLine);
                return temp.Replace(":", "\t:");
            }

            return string.Empty;
        }

        public void SaveIniData()
        {
            IniFile ultinifile = new IniFile(IniConstData.ULT_INI);
            Dictionary<string, string> showWrites = new Dictionary<string, string>();
            Dictionary<string, string> colorWrites = new Dictionary<string, string>();
            List<string> AppKey = new List<string>();

            for (int i = 0; i < GlobalSingleton.Instance.getGPConfig().getGPVisionPCNo(); i++)
            {
                AppKey.Add(GlobalSingleton.Instance.getGPConfig().getKey(i));
            }

            foreach (var appModule in AppModules)
            {
                short shPCNo = (short)(appModule.Value.PCNo - 1);
                short shAppNo = (short)appModule.Value.AppNo;

                showWrites.Clear();
                colorWrites.Clear();

                var colorSectionString = String.Format("{0} {1} Color", AppKey[shPCNo], shAppNo);

                colorWrites.Add("Main Color", appModule.Value.MainColorInt.ToString());

                var showSectionString = String.Format("{0} {1} Show", AppKey[shPCNo], shAppNo);

                showWrites.Add("App Show", appModule.Value.IsShow ? "YES" : "NO");
                foreach (var rejectCode in appModule.Value.RejectCodes)
                {
                    var rejectCodeShowString = "Reject Code " + rejectCode.Key + " Show";
                    showWrites.Add(rejectCodeShowString, rejectCode.Value.IsShow ? "YES" : "NO");

                    var rejectCodeColorString = "Reject Code " + rejectCode.Key + " Color";
                    colorWrites.Add(rejectCodeColorString, rejectCode.Value.ColorInt.ToString());
                }

                if (showWrites.Count > 0)
                    ultinifile.IniWriteSection(showSectionString, showWrites);
                if (colorWrites.Count > 0)
                {
                    ultinifile.IniWriteSection(colorSectionString, colorWrites);
                    mapviewerultIni.IniWriteSection(colorSectionString, colorWrites);
                }
            }
        }

        public bool IsWithinZoomScale(double currentScaleX, double currentScaleY, double[] originalScale, bool isZoomIn)
        {
            double minScaleX, maxScaleX, minScaleY, maxScaleY;
            if (isZoomIn)
            {
                maxScaleX = originalScale[0] * amplificationFactor;
                maxScaleY = originalScale[1] * amplificationFactor;
                return currentScaleX < maxScaleX && currentScaleY < maxScaleY;
            }
            else
            {
                minScaleX = originalScale[0];
                minScaleY = originalScale[1];
                return currentScaleX > minScaleX && currentScaleY > minScaleY;
            }
        }

        public Tuple<List<ScaleNumber>, List<ScaleNumber>> GetScaleNumbersTuple()
        {
            return uLTMapDataHelper.GenerateMapScaleAxes(ULTMapInfo);
        }

        private bool IsCommentLine(string strLine)
        {
            //Regex regex = new Regex("\\/;+");
            //bool bComment = regex.IsMatch(strLine);
            bool bComment = false;
            if (strLine.Length > 0)
            {
                if (strLine[0] == '\\'
                    || strLine[0] == ';'
                    || strLine[0] == '/')
                {
                    bComment = true;
                }
            }

            return bComment;
        }

        private bool IsKeyValuePair(string strLine)
        {
            Regex regex = new Regex("^([^/\\=;\r\n]+)=([^;\r\n]*)");
            bool bKeyValue = regex.IsMatch(strLine);

            return bKeyValue;
        }
        /// <summary>
        /// ReadInitDataFromIniAndInitAppModules
        /// </summary>
        public void ReadInitDataFromIniAndInitAppModules()
        {
            IniFile ultIni = new IniFile(IniConstData.ULT_INI);
            IniFile configIni = new IniFile(IniConstData.CONFIG_INI);

            GoodandNullModules = new Dictionary<string, ULTModule>();
            GoodandNullModules.Add("Good", new ULTModule(0) { ApplicationDescription = "Good Die" });
            GoodandNullModules.Add("Null", new ULTModule(0) { ApplicationDescription = "Null Die" });

            var goodDieColorInt = ultIni.GetInteger("General", "Good Die Color", MethodPool.ColorToInt(Colors.White));
            var nullDieColorInt = ultIni.GetInteger("General", "Null Die Color", MethodPool.ColorToInt(Colors.Silver));
            GoodandNullModules["Good"].MainColor = MethodPool.IntToColor(goodDieColorInt);
            GoodandNullModules["Null"].MainColor = MethodPool.IntToColor(nullDieColorInt);

            List<string> GPSectionKey = new List<string>();
            List<string> AppKey = new List<string>();

            for (int i = 0; i < GlobalSingleton.Instance.getGPConfig().getGPVisionPCNo(); i++)
            {
                GPSectionKey.Add(GlobalSingleton.Instance.getGPConfig().getSection(i));
                AppKey.Add(GlobalSingleton.Instance.getGPConfig().getKey(i));
            }
            // read customer Rejectcode descriptions
            List<string> CustomerRejectCodeDes = new List<string>();
            for (int n = 0; n < UltAppSetting.maxRejectCode; n++)
            {
                string keyname = String.Format("{0:00}",n);
                string rejdata = ultIni.GetString("Reject Code Description", keyname, "", true);
                CustomerRejectCodeDes.Add(rejdata);
            }
            MaxVisionCount = 0;
            GpUltAppSetting = new List<UltAppSetting>();

            for (int i = 0; i < GPSectionKey.Count; i++) // Maximum 2 PCs
            {
                MaxVisionCount += ULTAppsTables.ULT_GPPCInspectionNames[i].Count;

                for (int j = 0; j < ULTAppsTables.ULT_GPPCInspectionNames[i].Count; j++)
                {
                    // Create ult App Object
                    UltAppSetting ultAppObject = new UltAppSetting();
                    //

                    // Set PC No
                    ultAppObject.PCNo = (short)(i + 1);
                    //

                    // Reading App No from config.ini
                    string[] split;
                    ultAppObject.mainAppName = ULTAppsTables.ULT_GPPCInspectionNames[i][j].Replace(" App No", "");
                    int AppNo = configIni.GetInteger(GPSectionKey[i], ULTAppsTables.ULT_GPPCInspectionNames[i][j], 0);
                    ultAppObject.AppNo = (short)AppNo;
                    //

                    // Read ult setting from Ult.ini
                    {
                        // Initialize Reject Code Dictionary
                        for (int l = 0; l < UltAppSetting.maxRejectCode; l++)
                        {
                            ultAppObject.dicRejectCode.Add(l, new List<string>());
                        }
                        //

                        // Reading Reject Code from Ult.ini
                        string[] strRejCodeArray = ultIni.ReadSection(String.Format("{0} {1} Reject Code", AppKey[i], AppNo));
                        if (strRejCodeArray.Length > 0)
                        {
                            for (int m = 0; m < strRejCodeArray.Length; m++)
                            {
                                List<string> strList = new List<string>();

                                bool bKeyValue = IsKeyValuePair(strRejCodeArray[m]);
                                if (bKeyValue)
                                {
                                    split = strRejCodeArray[m].Split('=');
                                    int nRejCode = 0;
                                    int.TryParse(split[1], out nRejCode);

                                    if (nRejCode >= UltAppSetting.maxRejectCode)
                                    {
                                        continue;
                                    }
                                    // Read from existing buffer
                                    strList = ultAppObject.dicRejectCode[nRejCode];
                                    strList.Add(split[0]);
                                    ultAppObject.dicRejectCode[nRejCode] = strList;
                                }
                            }
                        }
                        //Update Customer Reject Code Description if have.
                        for (int m = 0; m < UltAppSetting.maxRejectCode; m++)
                        {
                            if (CustomerRejectCodeDes[m] != String.Empty)
                            {
                                List<string> strList = new List<string>();
                                strList.Add(CustomerRejectCodeDes[m]);
                                ultAppObject.dicRejectCode[m] = strList;
                            }
                        }
                        //
                        // Initialize Color Code Dictionary
                        string colorsecname = String.Format("{0} {1} Color", AppKey[i], AppNo);
                        ultAppObject.mainAppColor = ultIni.GetInteger(colorsecname, "Main Color", UltAppSetting.defaultColor, true);
                        for (int n = 0; n < UltAppSetting.maxRejectCode; n++)
                        {
                            string colrkeyname = String.Format("Reject Code {0} Color", n);
                            // Reading Color Code from Ult.ini
                            int ncolor = ultIni.GetInteger(colorsecname, colrkeyname, UltAppSetting.defaultColor, true);
                            ultAppObject.dicColor.Add(n, ncolor);
                        }

                        // Initialize Show setting Dictionary
                        string showsecname = String.Format("{0} {1} Show", AppKey[i], AppNo);
                        ultAppObject.mainAppShow = ultIni.GetString(showsecname, "App Show", "NO", true) == "YES" ? true : false;
                        for (int q = 0; q < UltAppSetting.maxRejectCode; q++)
                        {
                            string showkeyname = String.Format("Reject Code {0} Show", q);
                            // Reading Show Setting from Ult.ini
                            bool bshow = ultIni.GetString(showsecname, showkeyname, "NO", true) == "YES" ? true : false;
                            bool bRejCodeDefined = ultAppObject.dicRejectCode[q].Count > 0;
                            ultAppObject.dicShow.Add(q, bshow & bRejCodeDefined);
                        }
                    }
                    //

                    // Add ult App setting object into GP ult App setting dictionary
                    GpUltAppSetting.Add(ultAppObject);
                    //
                }
            }

            InitAppModules();
        }

        private void GenerateSectionWithDefaultIniData(IniFile iniFile, string SectionName, int rejectCodeCount)
        {
            Random random = new Random();

            var splits = SectionName.Split(' ');
            switch (splits[splits.Length - 1])
            {
                case "Color":
                    {
                        Dictionary<string, string> colorWrites = new Dictionary<string, string>();
                        var colorSectionString = String.Format(SectionName);
                        colorWrites.Add("Main Color", System.Drawing.Color.FromArgb(random.Next(256), random.Next(256), random.Next(256)).ToArgb().ToString());

                        for (int i = 0; i < rejectCodeCount; i++)
                        {
                            colorWrites.Add("Reject Code " + i + " Color", System.Drawing.Color.FromArgb(random.Next(256), random.Next(256), random.Next(256)).ToArgb().ToString());
                        }

                        if (colorWrites.Count > 0)
                            iniFile.IniWriteSection(colorSectionString, colorWrites);
                    }
                    break;

                case "Show":
                    {
                        Dictionary<string, string> showWrites = new Dictionary<string, string>();
                        var showSectionString = String.Format(SectionName);
                        showWrites.Add("App Show", "NO");

                        for (int i = 0; i < rejectCodeCount; i++)
                        {
                            showWrites.Add("Reject Code " + i + " Show", "NO");
                        }

                        if (showWrites.Count > 0)
                            iniFile.IniWriteSection(showSectionString, showWrites);
                    }
                    break;
            }
        }

        private void InitAppModules()
        {
            AppModules = new SortedDictionary<short, ULTModule>();
            for (short i = 0; i < MaxVisionCount; i++)
            {
                AppModules.Add(i, new ULTModule(GpUltAppSetting[i].dicRejectCode.Count));
            }

            for (short i = 0; i < MaxVisionCount; i++)
            {
                AppModules[i].PCNo = GpUltAppSetting[i].PCNo;
                AppModules[i].AppNo = GpUltAppSetting[i].AppNo;
                AppModules[i].ApplicationDescription = GpUltAppSetting[i].mainAppName;
                AppModules[i].MainColor = MethodPool.IntToColor(GpUltAppSetting[i].mainAppColor);
                AppModules[i].IsShow = GpUltAppSetting[i].mainAppShow;

                for (short j = 0; j < GpUltAppSetting[i].dicRejectCode.Count; j++)
                {
                    List<string> rejectCodeList = new List<string>();
                    rejectCodeList = GpUltAppSetting[i].dicRejectCode[j];

                    if (rejectCodeList.Count > 0)
                    {
                        AppModules[i].RejectCodes[j].Description = String.Join("/", rejectCodeList);
                    }
                }

                for (short k = 0; k < GpUltAppSetting[i].dicColor.Count; k++)
                {
                    var color = MethodPool.IntToColor(GpUltAppSetting[i].dicColor[k]);
                    AppModules[i].RejectCodes[k].Color = color;
                }

                for (short l = 0; l < GpUltAppSetting[i].dicShow.Count; l++)
                {
                    AppModules[i].RejectCodes[l].IsShow = GpUltAppSetting[i].dicShow[l];
                }
            }
        }

        private void UpdateULTBinCount(ULTMapInfo uLTMapInfo)
        {
            GoodandNullModules["Good"].TotalCount = 0;
            GoodandNullModules["Null"].TotalCount = 0;

            foreach (var ultBinRow in uLTMapInfo.ULTBins)
            {
                foreach (var ultBin in ultBinRow)
                {
                    if (ultBin.RejectCodeInt == 0)
                    {
                        if ((ultBin.BinCodeInt == 0) && 
                            (ultBin.ReelNumberInt == 0 && ultBin.PocketNumberInt == 0))
                        {
                            GoodandNullModules["Null"].TotalCount++;
                        }
                        else
                        {
                            GoodandNullModules["Good"].TotalCount++;
                        }
                    }
                    else
                    {
                        // Search for index of correct module based on PC No and App No
                        short shKey = GetAppModuleIndex(ultBin.PCNoInt, ultBin.AppCodeInt);
                        //

                        AppModules[shKey].RejectCodes[ultBin.RejectCodeInt].RejectCount++;
                        AppModules[shKey].TotalCount++;
                    }
                }
            }
        }

        private void ResetULTBinCount()
        {
            foreach (var appModule in AppModules.Values)
            {
                appModule.TotalCount = 0;
                foreach (var rejectCode in appModule.RejectCodes.Values)
                {
                    rejectCode.RejectCount = 0;
                }
            }
        }

        private short GetAppModuleIndex(short shPCNo, short shAppNo)
        {
            // Search for index of correct module based on PC No and App No
            short shKey = 0;
            foreach (var appModule in AppModules)
            {
                if (((appModule.Value.PCNo - 1) == shPCNo) && (appModule.Value.AppNo == shAppNo))
                {
                    break;
                }

                shKey++;
            }
            //

            if (shKey >= AppModules.Count)
            {
                shKey = 0;
            }

            return shKey;
        }
    }
}