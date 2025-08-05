// --------------------------------------------------------------------------------------------------------------------
// <copyright file="WaferMapManager.cs" company="MIT">
// Copyright 2019 All Rights Reserved
// </copyright>
// <summary>
//
// </summary>
// <author> MIT-SGP\mqli </author>
// <date> 26/03/2019 </date>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Wafer.MapManager
{
    using MitLib.Infrastructure.Enums.WaferMap;
    using MitLib.Infrastructure.PackageDatas;
    using MitLib.Modules.Wafer.Data;
    using MitLib.Modules.Wafer.Delegates;
    using MitLib.Modules.Wafer.Helpers;
    using MitLib.Modules.Wafer.Interfaces;
    using MitLib.Modules.Wafer.Service;
    using MitLib.Modules.WaferMap.Data;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Windows;
    using System.Windows.Media;
    using System.Collections.Specialized;
    using MitLib.InfrastructureModules.DataConstant;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Modules.Wafer.MapManager;
    using MitLib.Infrastructure.Models;
    using GlobalSingleton;
    using MitLib.Utility;
    using MitLib.Utility.IniFiles;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Events;
    using System.Text.RegularExpressions;
    using MitLib.Infrastructure.Logging;

    /// <summary>
    /// Defines the <see cref="WaferMapManager" />
    /// </summary>
    public class WaferMapManager : IWaferMapManager
    {
        #region Fields & Constant

        #region Private Fields

        private readonly WaferMapDataHelper waferMapDataHelper = new WaferMapDataHelper();

        private readonly WaferMapDrawingHelper waferMapDrawingHelper = new WaferMapDrawingHelper();

        private readonly WaferMapInfoHelper waferMapInfoHelper = new WaferMapInfoHelper();

        private readonly WaferMapService waferMapService = new WaferMapService();

        private ULTFbMapService ULTFbMapService = new ULTFbMapService();
        /// <summary>
        ///     The log.
        /// </summary>
        private readonly ILogger log = LogManager.GetLogger<WaferMapManager>();

        //private bool pkgMapOversize;
        private IniFile ultIni = new IniFile(IniConstData.ULT_INI);

        private ImageSource waferMapImage;

        //private Dictionary<short, Tuple<BinCodeColor, bool>> pickBinCodeList = new Dictionary<short, Tuple<BinCodeColor, bool>>(); //Bincode, BinCodeColor, IsShow
        private WaferMapInfo WaferMapInfo;

        private WaferMapDrawingInfo WaferMapDrawingInfo;

        private int amplificationFactor;

        private List<MapInfoItem> mapInfoItems;
        private int MaxVisionCount;
        public SortedDictionary<short, ULTModule> AppModules { get; set; }
        public List<UltAppSetting> GpUltAppSetting { get; set; }

        #endregion Private Fields

        #endregion Fields & Constant

        #region Constructor & Destructor

        public WaferMapManager(IEventAggregator _eventAggregator)
        {
            eventAggregator = _eventAggregator;

            WaferMapInfo = new WaferMapInfo();
            WaferMapDrawingInfo = new WaferMapDrawingInfo();
            WaferMapDrawingInfo.DrawingMapSize = new Size(2000, 2000);

            eventAggregator.GetEvent<ULTRejectCodeDataUpdateEvent>().Subscribe(OnULTRejDataUpdate, ThreadOption.UIThread);

            ReadInitDataFromIniAndInitAppModules();
        }

        #endregion Constructor & Destructor

        #region Private Properties

        /// <summary>
        /// Event Aggregator
        /// </summary>
        private readonly IEventAggregator eventAggregator;

        private Tuple<int, int> TargetDie1
        {
            get { return WaferMapInfo.TargetDies[0]; }
            set
            {
                //UndoDrawTargetDie(0);
                WaferMapInfo.TargetDies[0] = value;
            }
        }

        private Tuple<int, int> TargetDie2
        {
            get { return WaferMapInfo.TargetDies[1]; }
            set
            {
                //UndoDrawTargetDie(1);
                WaferMapInfo.TargetDies[1] = value;
            }
        }

        private Size drawingDieSize
        {
            get { return WaferMapDrawingInfo.DrawingMapDieSize; } //1903

            set
            {
                WaferMapDrawingInfo.DrawingMapDieSize = value;
                //InitBinCodeDrawingMatrix();
            }
        }

        private DefaultMap DefaultMap
        {
            get { return WaferMapInfo.DefaultMap; }
            set
            {
                WaferMapInfo.DefaultMap = value;
                OnDefaultMapChanged(value);
            }
        }

        private SortedList<short, int> SelectedBinCounters
        {
            get { return WaferMapInfo.SelectedBinCounters; }
            set
            {
                WaferMapInfo.SelectedBinCounters = value;
                if (BinCountersChanged != null)
                    BinCountersChanged.Invoke(value);
            }
        }

        #endregion Private Properties

        #region Public Properties

        public ProcessResult DrawWaferResult { get; private set; }

        public short NullBinCode
        {
            get { return WaferMapInfo.NullBinCode; }
        }

        public double[] ZoomedRectangleCenter
        {
            private get { return new double[] { WaferMapDrawingInfo.ZoomedRectangle.X, WaferMapDrawingInfo.ZoomedRectangle.Y }; }
            set
            {
                WaferMapDrawingInfo.ZoomedRectangle = waferMapDataHelper.Cal5x5Rectangle(WaferMapInfo, WaferMapDrawingInfo, value);
            }
        }

        public Size MapSize
        {
            private get { return WaferMapDrawingInfo.DrawingMapSize; }
            set
            {
                WaferMapDrawingInfo.DrawingMapSize = value;
                OnMapSizeUpdate();
            }
        }

        public Size ZoomedMapSize
        {
            private get { return WaferMapDrawingInfo.DrawingZoomedMapSize; }
            set { WaferMapDrawingInfo.DrawingZoomedMapSize = value; }
        }

        public Device WaferDevice
        {
            get { return WaferMapInfo.DrawMapData.Device; }
        }

        public Tuple<int, int> DefaultMapMaxRowCol
        {
            get { return new Tuple<int, int>(WaferMapInfo.DefaultMap.MaxRows, WaferMapInfo.DefaultMap.MaxCols); }
            private set
            {
                WaferMapInfo.DefaultMap.MaxRows = value.Item1;
                WaferMapInfo.DefaultMap.MaxCols = value.Item2;
                InitBinCodeDrawingMatrix();
            }
        }

        public Tuple<int, int> ZoomedRectangleStartRowCol
        {
            private get { return WaferMapInfo.zoomedMapRectStartRowCol; }
            set
            {
                var rowCol = waferMapDataHelper.MapDataNDrawingDataConverter2(WaferMapInfo, WaferMapDrawingInfo, value, false);
                WaferMapInfo.zoomedMapRectStartRowCol = new Tuple<int, int>(
                    rowCol.Item1 - (int)(Math.Floor(WaferMapInfo.ZoomedMapPerRowCol.Item1 / 2.0f)),
                    rowCol.Item2 - (int)(Math.Floor(WaferMapInfo.ZoomedMapPerRowCol.Item1 / 2.0f)));
            }
        }

        //public bool IsBasedOnPickOri { private get; set; }
        public List<List<short>> BinCodeMatrix
        {
            get { return WaferMapInfo.BinCodeMatrix; }
        }

        public Tuple<int, int> WaferRowsCols
        {
            get { return new Tuple<int, int>(WaferMapInfo.DrawMapData.WaferRows, WaferMapInfo.DrawMapData.WaferCols); }
        }

        public Dictionary<short, Tuple<BinCodeColor, BitVector32, bool>> PickBinCodeList
        {
            get { return WaferMapInfo.DrawMapData.Bins; }
            set
            {
                WaferMapInfo.DrawMapData.Bins = value;
                if (BinsChanged != null)
                    BinsChanged.Invoke();
            }
        }

        public int TargetDieCount { private get; set; }

        public Tuple<int, int> CurrentDieRowCol
        {
            get { return WaferMapInfo.CurrentDieRowCol; }
        }

        //public int AmplificationFactor
        //{
        //    get { return waferMapDataHelper.GetAmplificationFactor(WaferMapInfo.DefaultMap); }
        //}

        public List<MapInfoItem> MapInfoDataGridList
        {
            get { return mapInfoItems; }
            private set
            {
                mapInfoItems = value;
                if (MapFileInfoChanged != null)
                    MapFileInfoChanged.Invoke(mapInfoItems);
            }
        }

        #endregion Public Properties

        #region Private Methods

        private ProcessResult UpdateDrawMapData(DefaultMap inputDefaultMap = null)
        {
            var defaultMap = inputDefaultMap ?? WaferMapInfo.DefaultMap;
            WaferMapInfo.DrawMapData.Device = new WaferMap.Data.Device();
            WaferMapInfo.DrawMapData.WaferSize = defaultMap.WaferSize;
            WaferMapInfo.DrawMapData.StripSizeX = defaultMap.StripSizeX;
            WaferMapInfo.DrawMapData.StripSizeY = defaultMap.StripSizeY;
            WaferMapInfo.DrawMapData.StripIsland = defaultMap.StripIsland;
            WaferMapInfo.DrawMapData.WaferEdgeClearance = defaultMap.WaferEdgeClearance;
            WaferMapInfo.DrawMapData.WaferRotateDegree = defaultMap.NotchOrientation;
            WaferMapInfo.DrawMapData.WaferType = (WAFERTYPE)1; ;

            for (int i = 0; i < defaultMap.PickBinCodes.Count; i++)
            {
                var bincode = defaultMap.PickBinCodes[i];
                var pickmode = defaultMap.PickBinModes[i];
                WaferMapInfo.DrawMapData.Bins[bincode] = new Tuple<BinCodeColor, BitVector32, bool>(WaferMapInfo.DrawMapData.Bins[bincode].Item1, pickmode, WaferMapInfo.DrawMapData.Bins[bincode].Item3);
            }
            WaferMapInfo.DrawMapData.WaferRadius = (WaferMapInfo.DrawMapData.WaferSize - 2 * WaferMapInfo.DrawMapData.WaferEdgeClearance) / 2;

            WaferMapInfo.DrawMapData.WaferRows = defaultMap.Rows + WaferMapInfo.DrawMapData.DrawingOffsetSize.Item1;
            WaferMapInfo.DrawMapData.WaferCols = defaultMap.Cols + WaferMapInfo.DrawMapData.DrawingOffsetSize.Item2;
            WaferMapInfo.DrawMapData.DieSize = new Size(defaultMap.DieSizeX, defaultMap.DieSizeY);
            WaferMapInfo.DrawMapData.DrawingDieSize = new Size(WaferMapDrawingInfo.DrawingMapDieSize.Width, WaferMapDrawingInfo.DrawingMapDieSize.Height);
            WaferMapInfo.DrawMapData.MaxRowCol = new Tuple<int, int>(defaultMap.MaxRows + WaferMapInfo.DrawMapData.DrawingOffsetSize.Item1, defaultMap.MaxCols + WaferMapInfo.DrawMapData.DrawingOffsetSize.Item2);

            WaferMapInfo.DrawMapData.DieGapX = defaultMap.DieGapX;
            WaferMapInfo.DrawMapData.DieGapY = defaultMap.DieGapY;
            
            return ProcessResult.Okay;
        }
      
        /// <summary>
        /// The UpdateDrawMapData
        /// </summary>
        /// <param name="drawMapData">The drawMapData<see cref="DrawMapData"/></param>
        /// <param name="mapData">The mapData<see cref="MapData"/></param>
        /// <param name="waferMapDrawingInfo">The waferMapDrawingInfo<see cref="WaferMapDrawingInfo"/></param>
        private void UpdateDrawMapData(DrawMapData drawMapData, MapData mapData, WaferMapDrawingInfo waferMapDrawingInfo)
        {
            drawMapData.Device = mapData.device;
            drawMapData.WaferRotateDegree = (WaferMapInfo.DefaultMap.NotchOrientation - mapData.NotchOrientation + 360) % 360;

            drawMapData.WaferRows = mapData.device.rows;
            drawMapData.WaferCols = mapData.device.columns;

            //drawMapData

            drawMapData.MaxRowCol = new Tuple<int, int>(WaferMapInfo.DefaultMap.MaxRows, WaferMapInfo.DefaultMap.MaxCols);
            //drawMapData.ReferenceDevices = mapData.referencedevicelist;
            drawMapData.DrawingDieSize = new Size(waferMapDrawingInfo.DrawingMapDieSize.Width, waferMapDrawingInfo.DrawingMapDieSize.Height);
        }

        /// <summary>
        /// The UpdateMapDataFromDrawMapData
        /// </summary>
        /// <param name="mapData">The mapData<see cref="MapData"/></param>
        /// <param name="drawMapData">The drawMapData<see cref="DrawMapData"/></param>
        /// <param name="waferMapInfo">The waferMapInfo<see cref="WaferMapInfo"/></param>
        /// <returns>The <see cref="MapData"/></returns>
        private MapData UpdateMapDataFromDrawMapData(MapData mapData, DrawMapData drawMapData, WaferMapInfo waferMapInfo)
        {
            if (mapData == null)
            {
                mapData = new MapData();
            }

            mapData.device = drawMapData.Device;
            mapData.NotchOrientation = 0;
            mapData.device.rows = drawMapData.WaferRows;
            mapData.device.columns = drawMapData.WaferCols;
            mapData.device.devicesizeX = drawMapData.DieSize.Width;
            mapData.device.devicesizeY = drawMapData.DieSize.Height;
            mapData.device.stripsizeX = drawMapData.StripSizeX;
            mapData.device.stripsizeY = drawMapData.StripSizeY;
            mapData.device.devicegapX = drawMapData.DieGapX;
            mapData.device.devicegapY = drawMapData.DieGapY;

            return mapData;
        }

        /// <summary>
        /// The UpdateDrawMapData
        /// </summary>
        /// <param name="drawMapData">The drawMapData<see cref="DrawMapData"/></param>
        /// <param name="defaultMap">The defaultMap<see cref="DefaultMap"/></param>
        /// <param name="waferMapDrawingInfo">The waferMapDrawingInfo<see cref="WaferMapDrawingInfo"/></param>
        private void UpdateDrawMapData(DrawMapData drawMapData, DefaultMap defaultMap, WaferMapDrawingInfo waferMapDrawingInfo)
        {
            drawMapData.Device.rows = defaultMap.Rows;
            drawMapData.Device.columns = defaultMap.Cols;
            drawMapData.Device.devicesizeX = defaultMap.DieSizeX;
            drawMapData.Device.devicesizeY = defaultMap.DieSizeY;
            drawMapData.WaferRotateDegree = 0;
            drawMapData.MaxRowCol = new Tuple<int, int>(defaultMap.MaxRows, defaultMap.MaxCols);
            drawMapData.WaferRows = defaultMap.Rows;
            drawMapData.WaferCols = defaultMap.Cols;
            drawMapData.DieSize = new Size(defaultMap.DieSizeX, defaultMap.DieSizeY);
            drawMapData.DrawingDieSize = new Size(waferMapDrawingInfo.DrawingMapDieSize.Width, waferMapDrawingInfo.DrawingMapDieSize.Height);
        }

        /// <summary>
        /// The SelectBinCode
        /// </summary>
        /// <param name="waferMapInfo">The waferMapInfo<see cref="WaferMapInfo"/></param>
        /// <returns>The <see cref="Dictionary{short, Tuple{BinCodeColor, bool, bool}}"/></returns>
        private Dictionary<short, Tuple<BinCodeColor, BitVector32, bool>> SelectBinCode(WaferMapInfo waferMapInfo, bool bCheckNullBin = true)
        {
            var bins = waferMapInfo.DrawMapData.Bins;
            HashSet<short> uniqueBinCode = new HashSet<short>();

            foreach (var rowData in waferMapInfo.BinCodeMatrix)
            {
                var rowHashSet = new HashSet<short>(rowData);
                foreach (var unique in rowHashSet)
                {
                    uniqueBinCode.Add(unique);
                }
            }

            foreach (var element in uniqueBinCode)
            {
                // also allow bin0 as pick bin (eg. : PTI map)
//                if (element != '\0')
                {
                    if ((element == WaferMapInfo.NullBinCode && bCheckNullBin)
                        || element > bins.Count)
                        continue;

                    // set bin to pick/show
                    var matchedTuple = bins[element];
                    //
                    if (matchedTuple != null)
                    {
                        /// <BinCodeColor, ispick, isshow>
                      //  matchedTuple = new Tuple<BinCodeColor, BitVector32, bool>(matchedTuple.Item1, new BitVector32(), true);//phyu
                        matchedTuple = new Tuple<BinCodeColor, BitVector32, bool>(matchedTuple.Item1, matchedTuple.Item2, true);
                    }

                    bins[element] = matchedTuple;
                }
            }

            return bins;
        }

        /// <summary>
        /// The OnMapSizeUpdate
        /// </summary>
        private void OnMapSizeUpdate()
        {
            //WaferMapInfo.ZoomedMapPerRowCol = waferMapDataHelper.CalZoomedImageData(WaferMapDrawingInfo.DrawingMapDieSize);
            WaferMapInfo.ZoomedMapPerRowCol = waferMapDataHelper.CalZoomedImageData(WaferMapInfo.DrawMapData.DrawingDieSize);
        }

        /// <summary>
        /// The InitBinCodeDrawingMatrix
        /// </summary>
        private void InitBinCodeDrawingMatrix()
        {
            WaferMapDrawingInfo.BinCodeDrawingMatrix = new List<List<short>>();
            var maxDrawingRow = WaferMapInfo.DefaultMap.MaxRows;
            var maxDrawingCol = WaferMapInfo.DefaultMap.MaxCols;

            for (int i = 0; i < maxDrawingRow; i++)
            {
                WaferMapDrawingInfo.BinCodeDrawingMatrix.Add(new List<short>());
                for (int j = 0; j < maxDrawingCol; j++)
                {
                    WaferMapDrawingInfo.BinCodeDrawingMatrix[i].Add(49);
                }
            }
        }

        /// <summary>
        /// The OnDefaultMapChanged
        /// </summary>
        /// <param name="defaultMap">The defaultMap<see cref="DefaultMap"/></param>
        /// <returns>The <see cref="ProcessResult"/></returns>
        private ProcessResult OnDefaultMapChanged(DefaultMap defaultMap)
        {
            ProcessResult result = ProcessResult.Okay;

            PickBinCodeList = UpdateBinsFlags(WaferMapInfo.DrawMapData.Bins);
            WaferMapInfo.SelectedBinCounters = CreateBinCounters(WaferMapInfo.DrawMapData);
            SelectedBinCounters = waferMapDataHelper.AssignBinCounter(WaferMapInfo);

            //var maxrow = (int)Math.Floor((WaferMapInfo.DefaultMap.WaferSize - 2 * WaferMapInfo.DefaultMap.WaferEdgeClearance + WaferMapInfo.DefaultMap.DieGapY) / (WaferMapInfo.DefaultMap.DieSizeY + WaferMapInfo.DefaultMap.DieGapY));
            //var maxcol = (int)Math.Floor((WaferMapInfo.DefaultMap.WaferSize - 2 * WaferMapInfo.DefaultMap.WaferEdgeClearance + WaferMapInfo.DefaultMap.DieGapX) / (WaferMapInfo.DefaultMap.DieSizeX + WaferMapInfo.DefaultMap.DieGapX));
            var maxcol = (int)Math.Floor((WaferMapInfo.DefaultMap.StripSizeX / WaferMapInfo.DefaultMap.StripIsland) / (WaferMapInfo.DefaultMap.DieSizeX + WaferMapInfo.DefaultMap.DieGapX));
            var maxrow = (int)Math.Floor(WaferMapInfo.DefaultMap.StripSizeY / (WaferMapInfo.DefaultMap.DieSizeY + WaferMapInfo.DefaultMap.DieGapY));

            var packageMatrixRow = defaultMap.Rows;
            var packageMatrixCol = defaultMap.Cols;

            var isMaxRowEven = maxrow % 2 == 0;
            var isMaxColEven = maxcol % 2 == 0;
            var isPackageRowEven = packageMatrixRow % 2 == 0;
            var isPackageColEven = packageMatrixCol % 2 == 0;

            var finalMatrixRow = (isMaxRowEven == isPackageRowEven) ? maxrow : maxrow - 1;
            var finalMatrixCol = (isMaxColEven == isPackageColEven) ? maxcol : maxcol - 1;
            DefaultMapMaxRowCol = new Tuple<int, int>(finalMatrixRow, finalMatrixCol);

            drawingDieSize = waferMapDataHelper.CalDrawingDieSize(WaferMapInfo, WaferMapDrawingInfo);
            WaferMapInfo.ZoomedMapPerRowCol = drawingDieSize.Height / drawingDieSize.Width == 1 ?
                new Tuple<int, int>(5, 5) :
                new Tuple<int, int>(5, 8);

            result &= UpdateDrawMapData(defaultMap);

            return result;
        }

        /// <summary>
        /// Draw map purely with map file data
        /// </summary>
        private void OnDefaultMapChangedWithoutPackage(WaferMapInfo waferMapInfo)
        {
            MapData mapData = waferMapInfo.MapData;
            //create fake DefaultMap with mapData
            DefaultMap tempDefaultMap = new DefaultMap();
            tempDefaultMap.NotchOrientation = 0;
            tempDefaultMap.DieSizeX = waferMapInfo.MapData.device.devicesizeX;
            tempDefaultMap.DieSizeY = waferMapInfo.MapData.device.devicesizeY;
            tempDefaultMap.Rows = waferMapInfo.MapData.device.rows;
            tempDefaultMap.Cols = waferMapInfo.MapData.device.columns;
            waferMapInfo.DefaultMap = tempDefaultMap;
            DefaultMapMaxRowCol = new Tuple<int, int>(mapData.device.rows, mapData.device.columns);//must assign after tempDefaultMap

            drawingDieSize = waferMapDataHelper.CalDrawingDieSize(WaferMapInfo, WaferMapDrawingInfo);
            WaferMapInfo.ZoomedMapPerRowCol = drawingDieSize.Height / drawingDieSize.Width == 1 ? new Tuple<int, int>(5, 5) : new Tuple<int, int>(5, 8);

            UpdateDrawMapData(tempDefaultMap);
            UpdateDrawMapData(waferMapInfo.DrawMapData, mapData, WaferMapDrawingInfo);
            //update WaferMapInfo.DrawMapData.MaxRowCol to tally with mapData row and col
            if (waferMapInfo.DrawMapData.WaferRotateDegree == 90 || waferMapInfo.DrawMapData.WaferRotateDegree == 270)
                waferMapInfo.DrawMapData.MaxRowCol = new Tuple<int, int>(waferMapInfo.DefaultMap.Cols, waferMapInfo.DefaultMap.Rows);
        }

        /// <summary>
        /// The CreateBinCounters
        /// </summary>
        /// <param name="drawMapData">The drawMapData<see cref="DrawMapData"/></param>
        /// <returns>The <see cref="SortedList{short, int}"/></returns>
        private SortedList<short, int> CreateBinCounters(DrawMapData drawMapData)
        {
            var binCounters = new SortedList<short, int>();
            var showbins = drawMapData.Bins.Where(x => x.Value.Item3 == true);
            foreach (var showbin in showbins)
            {
                binCounters.Add(showbin.Key, 0);
            }
            return binCounters;
        }

        private bool IsCommentLine(string strLine)
        {
            //Regex regex = new Regex("\\/;+");
            //bool  bComment = regex.IsMatch(strLine);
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
            bool  bKeyValue = regex.IsMatch(strLine);

            return bKeyValue;
        }
        /// <summary>
        /// ReadInitDataFromIniAndInitAppModules
        /// </summary>
        public void ReadInitDataFromIniAndInitAppModules()
        {
            IniFile configIni = new IniFile(IniConstData.CONFIG_INI);

            List<string> GPSectionKey = new List<string>();
            List<string> AppKey = new List<string>();
            WaferMapInfo.DrawMapData.DrawingOffsetSize = new Tuple<int, int>(configIni.GetInteger("Wafer Table", "Target Die Allowable Outside Wafer Row / Col", 0, false),
                                                                             configIni.GetInteger("Wafer Table", "Target Die Allowable Outside Wafer Row / Col", 0, false));
            for (int i = 0; i < GlobalSingleton.Instance.getGPConfig().getGPVisionPCNo(); i++)
            {
                GPSectionKey.Add(GlobalSingleton.Instance.getGPConfig().getSection(i));
                AppKey.Add(GlobalSingleton.Instance.getGPConfig().getKey(i));
            }

            // read customer Rejectcode descriptions
            List<string> CustomerRejectCodeDes = new List<string>();
            for (int n = 0; n < UltAppSetting.maxRejectCode; n++)
            {
                string keyname = String.Format("{0:00}", n);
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
                                    // valid (key = value) pair
                                    split = strRejCodeArray[m].Split('=');
                                    int nRejCode = 0;
                                    int.TryParse(split[1], out nRejCode);
                                    if (nRejCode >= UltAppSetting.maxRejectCode)
                                    {
                                        continue;
                                    }
                                    // Read from existing buffer
                                    strList = ultAppObject.dicRejectCode[nRejCode];
                                    //
                                    strList.Add(split[0]);
                                    ultAppObject.dicRejectCode[nRejCode] = strList;
                                }
                            }
                        }
                        //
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

        /// <summary>
        /// OnULTRejDataUpdate
        /// </summary>
        /// <param name="UltData"></param>
        private void OnULTRejDataUpdate(string UltData)
        {
            ReadInitDataFromIniAndInitAppModules();
        }

        #endregion Private Methods

        #region Public Methods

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

        /// <summary>
        /// The DrawBlinkDie
        /// </summary>
        /// <param name="isBlink">The isBlink<see cref="bool"/></param>
        /// <returns>The <see cref="ImageSource"/></returns>
        public ImageSource DrawBlinkDie(bool isBlink)
        {
            if (WaferMapInfo.CurrentDieRowCol == null)
                return waferMapImage;

            var dieToUpdates = new List<Tuple<int, int, Color>>();
            if (isBlink)
            {
                var drawingCurrentDieRowCol = waferMapDataHelper.MapDataNDrawingDataConverter2(WaferMapInfo, WaferMapDrawingInfo, WaferMapInfo.CurrentDieRowCol, true);
                dieToUpdates.Add(new Tuple<int, int, Color>(
                    drawingCurrentDieRowCol.Item1, drawingCurrentDieRowCol.Item2,
                    Colors.Red));
            }
            else
            {
                var bincode = WaferMapInfo.BinCodeMatrix[0][0];
                if (WaferMapInfo.CurrentDieRowCol.Item1 < 0 || WaferMapInfo.CurrentDieRowCol.Item2 < 0)
                    bincode = WaferMapInfo.BinCodeMatrix[0][0];
                else
                    bincode = WaferMapInfo.BinCodeMatrix[WaferMapInfo.CurrentDieRowCol.Item1][WaferMapInfo.CurrentDieRowCol.Item2];

                var drawingCurrentDieRowCol = waferMapDataHelper.MapDataNDrawingDataConverter2(WaferMapInfo, WaferMapDrawingInfo, WaferMapInfo.CurrentDieRowCol, true);
                dieToUpdates.Add(new Tuple<int, int, Color>(
                    drawingCurrentDieRowCol.Item1, drawingCurrentDieRowCol.Item2,
                    WaferMapInfo.DrawMapData.Bins[bincode].Item1.BinColor));
            }

            waferMapImage = waferMapDrawingHelper.UpdateDiesColor(WaferMapInfo, dieToUpdates.ToArray());
            return waferMapImage;
        }

        /// <summary>
        /// The ToggleBlink
        ///// </summary>
        ///// <param name="start">The <see cref="bool"/></param>
        //public void ToggleBlink(bool start)
        //{
        //    if (start)
        //        m_blinkDieTimer.Start();
        //    else
        //        m_blinkDieTimer.Stop();
        //}

        /// <summary>
        /// Read PackageInfoDto data and assign to WaferMapInfo based on needs.
        /// </summary>
        /// <param name="position">The position<see cref="double[]"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool ValidatePosition(double[] position)
        {
            var drawingRowCol = waferMapDataHelper.CalSelectedRowCol(position, new Tuple<int, int>(WaferMapDrawingInfo.BinCodeDrawingMatrix.Count, WaferMapDrawingInfo.BinCodeDrawingMatrix[0].Count), WaferMapInfo.DrawMapData.DrawingDieSize);
            if (drawingRowCol.Item1 < WaferMapInfo.DrawMapData.DrawingOffsetSize.Item1 || drawingRowCol.Item2 < WaferMapInfo.DrawMapData.DrawingOffsetSize.Item2)
                return false;

            if (!WaferMapInfo.IsValidDiePos(drawingRowCol.Item1 - WaferMapInfo.DrawMapData.DrawingOffsetSize.Item1,drawingRowCol.Item2 - WaferMapInfo.DrawMapData.DrawingOffsetSize.Item2))
            {
                return false;
                //MessageBoxView msgBox = new MessageBoxView("Please select valid position to edit!");
                //msgBox.ShowDialog();
                //return null;
            }

            return true;
        }

        /// <summary>
        /// The GetDrawingSelectedRowCol
        /// </summary>
        /// <param name="position">The position<see cref="double[]"/></param>
        /// <param name="mapType">The mapType<see cref="MapType"/></param>
        /// <returns>The <see cref="Tuple{int, int}"/></returns>
        public Tuple<int, int> GetDrawingSelectedRowCol(double[] position, MapType mapType)
        {
            if (mapType == MapType.MainMap)
                //return waferMapDataHelper.CalSelectedRowCol(position, new Tuple<int, int>(WaferMapInfo.DrawMapData.MaxRowCol.Item1, WaferMapInfo.DrawMapData.MaxRowCol.Item2), WaferMapDrawingInfo.DrawingMapSize);
                return waferMapDataHelper.CalSelectedRowCol(position, new Tuple<int, int>(WaferMapDrawingInfo.BinCodeDrawingMatrix.Count, WaferMapDrawingInfo.BinCodeDrawingMatrix[0].Count), WaferMapInfo.DrawMapData.DrawingDieSize);
            else
            {
                //var enlargeRatio = new Tuple<double, double>(
                //    (WaferMapDrawingInfo.DrawingZoomedMapSize.Width / WaferMapInfo.ZoomedMapPerRowCol.Item2) / WaferMapDrawingInfo.DrawingMapDieSize.Width,
                //    (WaferMapDrawingInfo.DrawingZoomedMapSize.Height / WaferMapInfo.ZoomedMapPerRowCol.Item1) / WaferMapDrawingInfo.DrawingMapDieSize.Height); //1903
                var enlargeRatio = new Tuple<double, double>(
                    (WaferMapDrawingInfo.DrawingZoomedMapSize.Width / WaferMapInfo.ZoomedMapPerRowCol.Item2) / WaferMapInfo.DrawMapData.DrawingDieSize.Width,
                    (WaferMapDrawingInfo.DrawingZoomedMapSize.Height / WaferMapInfo.ZoomedMapPerRowCol.Item1) / WaferMapInfo.DrawMapData.DrawingDieSize.Height);
                var drawingStartRowCol = waferMapDataHelper.MapDataNDrawingDataConverter2(WaferMapInfo, WaferMapDrawingInfo, WaferMapInfo.zoomedMapRectStartRowCol, true);
                //return waferMapDataHelper.CalSelectedRowCol(position, new Tuple<int, int>(WaferMapInfo.ZoomedMapPerRowCol.Item1, WaferMapInfo.ZoomedMapPerRowCol.Item2), WaferMapDrawingInfo.DrawingZoomedMapSize, WaferMapInfo.zoomedMapRectStartRowCol);
                //return waferMapDataHelper.CalSelectedRowCol(position, new Tuple<int, int>(WaferMapInfo.ZoomedMapPerRowCol.Item1, WaferMapInfo.ZoomedMapPerRowCol.Item2), WaferMapDrawingInfo.DrawingMapDieSize, drawingStartRowCol, enlargeRatio); //1903
                return waferMapDataHelper.CalSelectedRowCol(position, new Tuple<int, int>(WaferMapInfo.ZoomedMapPerRowCol.Item1, WaferMapInfo.ZoomedMapPerRowCol.Item2), WaferMapInfo.DrawMapData.DrawingDieSize, drawingStartRowCol, enlargeRatio); //1903
            }
        }

        /// <summary>
        /// The GetDrawingSelectedRowCol
        /// </summary>
        /// <param name="rowCol">The rowCol<see cref="Tuple{int, int}"/></param>
        /// <returns>The <see cref="Tuple{int, int}"/></returns>
        public Tuple<int, int> GetDrawingSelectedRowCol(Tuple<int, int> rowCol)
        {
            return waferMapDataHelper.MapDataNDrawingDataConverter2(WaferMapInfo, WaferMapDrawingInfo, rowCol, true);
        }

        /// <summary>
        /// The GetSelectedRowCol
        /// </summary>
        /// <param name="drawingRowCol">The drawingRowCol<see cref="Tuple{int, int}"/></param>
        /// <returns>The <see cref="Tuple{int, int}"/></returns>
        public Tuple<int, int> GetSelectedRowCol(Tuple<int, int> drawingRowCol)
        {
            return waferMapDataHelper.MapDataNDrawingDataConverter2(WaferMapInfo, WaferMapDrawingInfo, drawingRowCol, false);
        }

        /// <summary>
        /// The GetScaleNumbersTuple
        /// </summary>
        /// <returns>The <see cref="Tuple{List{ScaleNumber}, List{ScaleNumber}}"/></returns>
        public Tuple<List<ScaleNumber>, List<ScaleNumber>> GetScaleNumbersTuple()
        {
            return waferMapDataHelper.GenerateMapScaleAxes(WaferMapInfo, WaferMapDrawingInfo);
        }

        /// <summary>
        /// The OnEidtDie
        /// </summary>
        /// <param name="image">The image<see cref="ImageSource"/></param>
        /// <param name="mapEditMode">The mapEditMode<see cref="MapEditMode"/></param>
        /// <param name="bincode">The bincode<see cref="short"/></param>
        /// <param name="drawingRowCols">The drawingRowCols<see cref="Tuple{int,int}[]"/></param>
        /// <returns>The <see cref="Tuple{ImageSource, Tuple{int, int}, List{Tuple{int, int}}, short}"/></returns>
        public Tuple<ImageSource, Tuple<int, int>, List<Tuple<int, int>>, short> EditDie(ImageSource image, MapEditMode mapEditMode, short bincode, Tuple<int, int>[] drawingRowCols, bool bOverWriteRejectCode = true)
        {
            List<Tuple<int, int>> rowCols = new List<Tuple<int, int>>();
            for (int i = 0; i < drawingRowCols.Length; i++)
            {
                if (drawingRowCols[i].Item1 + WaferMapInfo.DrawMapData.DrawingOffsetSize.Item1 < WaferMapInfo.DrawMapData.DrawingOffsetSize.Item1 || drawingRowCols[i].Item2 + WaferMapInfo.DrawMapData.DrawingOffsetSize.Item2 < WaferMapInfo.DrawMapData.DrawingOffsetSize.Item2)
                    continue;

                if (!WaferMapInfo.IsValidDiePos(drawingRowCols[i].Item1,drawingRowCols[i].Item2))
                    return null;

                drawingRowCols[i] = new Tuple<int, int>(drawingRowCols[i].Item1, drawingRowCols[i].Item2);
                rowCols.Add(waferMapDataHelper.MapDataNDrawingDataConverter2(WaferMapInfo, WaferMapDrawingInfo, drawingRowCols[i], false));
            }

            var editStartEndRC = waferMapDataHelper.EditBatchOfDies(WaferMapInfo.BinCodeMatrix, rowCols.ToArray(), bincode, WaferMapInfo.NullBinCode, mapEditMode);
            if (editStartEndRC != null)
            {
                var editedRowCols = new Tuple<int, int>[]
                {
                    new Tuple<int, int>(editStartEndRC.Item1, editStartEndRC.Item2),
                    new Tuple<int, int>(editStartEndRC.Item3, editStartEndRC.Item4)
                };

                var updatedRowCols = waferMapDataHelper.UpdateBinCodeMatrix(WaferMapInfo, WaferMapDrawingInfo, bincode, editedRowCols, mapEditMode, bOverWriteRejectCode); 
                if (updatedRowCols.Count == 0)
                {
                    return null;
                }
                var data = WaferMapInfo.DrawMapData.Bins[bincode];
                if (data.Item3 == false)
                {
                    PickBinCodeList = SelectBinCode(WaferMapInfo);
                    WaferMapInfo.SelectedBinCounters = CreateBinCounters(WaferMapInfo.DrawMapData);
                }
                SelectedBinCounters = waferMapDataHelper.AssignBinCounter(WaferMapInfo);
                List<Tuple<int, int, Color>> dieToUpdates = new List<Tuple<int, int, Color>>();

                foreach (var updatedRowCol in updatedRowCols)
                {
                    var drawingRowCol = waferMapDataHelper.MapDataNDrawingDataConverter2(WaferMapInfo, WaferMapDrawingInfo, updatedRowCol, true);
                    dieToUpdates.Add(new Tuple<int, int, Color>(drawingRowCol.Item1, drawingRowCol.Item2, WaferMapInfo.DrawMapData.Bins[bincode].Item1.BinColor));
                }

                waferMapImage = waferMapDrawingHelper.UpdateDiesColor(WaferMapInfo, dieToUpdates.ToArray());
                return new Tuple<ImageSource, Tuple<int, int>, List<Tuple<int, int>>, short>(
                    waferMapImage,
                    editedRowCols[0],
                    updatedRowCols,
                    editStartEndRC.Item5);
            }

            return null;
        }
        /// <summary>
        /// UpdateBinCounter
        /// </summary>
        public void UpdateBinCounter()
        {
            SelectedBinCounters = waferMapDataHelper.AssignBinCounter(WaferMapInfo);
        }
        /// <summary>
        /// The EditAllDie
        /// </summary>
        /// <param name="bincode">The bincode<see cref="short"/></param>
        /// <returns>The <see cref="ImageSource"/></returns>
        public ImageSource EditAllDie(short bincode)
        {
            waferMapDataHelper.VerifyDiePos(WaferMapInfo, WaferMapDrawingInfo);
            WaferMapInfo.BinCodeMatrix = waferMapDataHelper.GenerateBinCodeMatrixWithSingleBinCode(WaferMapInfo, bincode);

            WaferMapDrawingInfo.BinCodeDrawingMatrix = waferMapDataHelper.GenerateBinCodeDrawingMatrix(WaferMapInfo, WaferMapDrawingInfo, false);
            MapSize = new Size((WaferMapDrawingInfo.BinCodeDrawingMatrix[0].Count + WaferMapInfo.DrawMapData.DrawingOffsetSize.Item1) * WaferMapInfo.DrawMapData.DrawingDieSize.Width, (WaferMapDrawingInfo.BinCodeDrawingMatrix.Count + WaferMapInfo.DrawMapData.DrawingOffsetSize.Item2) * WaferMapInfo.DrawMapData.DrawingDieSize.Height); //1903

            waferMapImage = waferMapDrawingHelper.DrawMap(WaferMapDrawingInfo.BinCodeDrawingMatrix, WaferMapInfo.ValidDiePos, WaferMapInfo.DrawMapData.Bins, WaferMapDrawingInfo.DrawingMapSize, WaferMapInfo.DrawMapData.DrawingDieSize, WaferMapInfo.DrawMapData.DrawingOffsetSize, WaferMapInfo.NullBinCode);

            SelectedBinCounters = waferMapDataHelper.AssignBinCounter(WaferMapInfo);
            return waferMapImage;
        }

        /// <summary>
        /// The FilterEditedMatrixData
        /// the content of "editRowCols" MUST be in the proper ordering. Left to right, top to bottom
        /// remove all outside wafer die group
        /// This is to allow proper formulation of message string
        /// </summary>
        /// <param name="startRowCol">The startRowCol<see cref="Tuple{int, int}"/></param>
        /// <param name="editRowCols">The editRowCols including outside wafer coordinate<see cref="List{Tuple{int,int}}"/></param>
        /// <param name="bincode">The bincode<see cref="short"/></param>
        /// <returns>The <see cref="List{string}"/></returns>
        public List<MatrixRange> FilterEditedMatrixData(Tuple<int, int> startRowCol, List<Tuple<int, int>> editRowCols, short bincode, bool bOverWriteRejectCode = true)
        {
           // return FilterEditedMatrixDataForNotOverwriteRejectCode(startRowCol,editRowCols, bincode);

            List<MatrixRange> results = new List<MatrixRange>();

            int nGroupStartRow = -1;
            int nGroupStartCol = -1;

            int nGroupEndRow = -1;
            int nGroupEndCol = -1;

            int nRow;
            int nCol;
            // editRowCol list order
            // row1,col1
            // row1,col2,
            // => change row, formulate another row group for ADVBINCODECHANGE command
            // row2,col1
            // row2,col2
            int nTotalItem = editRowCols.Count;
            int nRowCount  = editRowCols[nTotalItem-1].Item1 - editRowCols[0].Item1 + 1;
            int nColCount  = editRowCols[nTotalItem-1].Item2 - editRowCols[0].Item2 + 1;
            if (((nRowCount * nColCount) == nTotalItem) && bOverWriteRejectCode)
            {
                // formulate rectangular matrix start & end row/col
                nGroupStartRow = editRowCols[0].Item1;
                nGroupStartCol = editRowCols[0].Item2;

                nGroupEndRow = editRowCols[nTotalItem - 1].Item1;
                nGroupEndCol = editRowCols[nTotalItem - 1].Item2;
            }
            else
            {
                // formulate group by row
                for (int i = 0; i < editRowCols.Count; i++)
                {
                    // Optimize to group command by row (start, end) grouping
                    nRow = editRowCols[i].Item1;
                    nCol = editRowCols[i].Item2;
                    if ((nGroupEndRow != nRow)||
                        (!bOverWriteRejectCode && (nCol != nGroupEndCol + 1) && (nGroupEndRow == nRow)))
                    {
                        // change of row
                        if (nGroupStartRow != -1) // to skip initial condition
                        {
                            results.Add(new MatrixRange 
                                        { 
                                            startX = (short) nGroupStartCol, 
                                            startY = (short) nGroupStartRow,
                                            endX = (short) nGroupEndCol, 
                                            endY = (short) nGroupEndRow,
                                            code = bincode
                                        });
                        }
                        //new row
                        nGroupStartRow = nRow;
                        nGroupStartCol = nCol;

                        nGroupEndRow = nRow;
                        nGroupEndCol = nCol;
                    }
                    else
                    {
                        // same row, update end Row/col
                        nGroupEndRow = nRow;
                        nGroupEndCol = nCol;
                    }
                }
            }

            // last group for command string
            results.Add(new MatrixRange
            {
                startX = (short) nGroupStartCol,
                startY = (short) nGroupStartRow,
                endX = (short) nGroupEndCol,
                endY = (short) nGroupEndRow,
                code = bincode
            });

            return results;
        }


        public List<MatrixRange> FilterEditedMatrixDataForNotOverwriteRejectCode(Tuple<int, int> startRowCol, List<Tuple<int, int>> editRowCols, short bincode)
        {
            List<MatrixRange> results = new List<MatrixRange>();

            int nGroupStartRow = -1;
            int nGroupStartCol = -1;

            int nGroupEndRow = -1;
            int nGroupEndCol = -1;

            int nRow;
            int nCol;
            // editRowCol list order
            // row1,col1
            // row1,col2,
            // => change row, formulate another row group for ADVBINCODECHANGE command
            // row2,col1
            // row2,col2
            int nTotalItem = editRowCols.Count;
            int nRowCount = editRowCols[nTotalItem - 1].Item1 - editRowCols[0].Item1 + 1;
            int nColCount = editRowCols[nTotalItem - 1].Item2 - editRowCols[0].Item2 + 1;
            //if ((nRowCount * nColCount) == nTotalItem)
            //{
            //    // formulate rectangular matrix start & end row/col
            //    nGroupStartRow = editRowCols[0].Item1;
            //    nGroupStartCol = editRowCols[0].Item2;

            //    nGroupEndRow = editRowCols[nTotalItem - 1].Item1;
            //    nGroupEndCol = editRowCols[nTotalItem - 1].Item2;
            //}
            //else
            //{
                // formulate group by row
                for (int i = 0; i < editRowCols.Count; i++)
                {
                    // Optimize to group command by row (start, end) grouping
                    nRow = editRowCols[i].Item1;
                    nCol = editRowCols[i].Item2;
                    if ((nGroupEndRow != nRow) || 
                        ((nCol != nGroupEndCol + 1)&&(nGroupEndRow == nRow)))
                    {
                        // change of row
                        if (nGroupStartRow != -1) // to skip initial condition
                        {
                            results.Add(new MatrixRange
                            {
                                startX = (short)nGroupStartCol,
                                startY = (short)nGroupStartRow,
                                endX = (short)nGroupEndCol,
                                endY = (short)nGroupEndRow,
                                code = bincode
                            });
                        }
                        //new row
                        nGroupStartRow = nRow;
                        nGroupStartCol = nCol;

                        nGroupEndRow = nRow;
                        nGroupEndCol = nCol;
                    }
                    else
                    {
                        // same row, update end Row/col
                        nGroupEndRow = nRow;
                        nGroupEndCol = nCol;
                    }
                }
            //}

            // last group for command string
            results.Add(new MatrixRange
            {
                startX = (short)nGroupStartCol,
                startY = (short)nGroupStartRow,
                endX = (short)nGroupEndCol,
                endY = (short)nGroupEndRow,
                code = bincode
            });

            return results;
        }

        /// <summary>
        /// The GenerateDieCenterPositionOnMap
        /// </summary>
        /// <param name="mapSize">The mapSize<see cref="Size"/></param>
        /// <param name="dieRowCol">The dieRowCol<see cref="Tuple{int, int}"/></param>
        /// <returns>The <see cref="Point"/></returns>
        public Point GenerateDieCenterPositionOnMap(Size mapSize, Tuple<int, int> dieRowCol)
        {
            return waferMapDataHelper.CalCurrentDieMapLocation(
                WaferMapInfo,
                WaferMapDrawingInfo,
                mapSize,
                dieRowCol,
                new Tuple<int, int>(WaferMapDrawingInfo.BinCodeDrawingMatrix.Count,
                                    WaferMapDrawingInfo.BinCodeDrawingMatrix[0].Count));
        }

        /// <summary>
        /// The RevertTargetDieDrawing
        /// </summary>
        /// <param name="imageSource">The imageSource<see cref="ImageSource"/></param>
        /// <param name="index">The index<see cref="int"/></param>
        /// <returns>The <see cref="ImageSource"/></returns>
        public ImageSource RevertTargetDieDrawing(ImageSource imageSource, int index)
        {
            //Tuple<int, int, Color, string> backupDieColor = PopDieColorBackup("TargetDie" + targetdierowcol.Item3.ToString());
            //if (backupDieColor == null)
            //    return null;

            if (WaferMapInfo.TargetDies[index] != null)
                return null;

            var drawingRowCol = waferMapDataHelper.MapDataNDrawingDataConverter2(WaferMapInfo, WaferMapDrawingInfo, new Tuple<int, int>(WaferMapInfo.TargetDies[index].Item1, WaferMapInfo.TargetDies[index].Item2), true);

            if (!WaferMapInfo.IsValidDiePos(drawingRowCol.Item1,drawingRowCol.Item2))
                return null;

            var color = WaferMapInfo.DrawMapData.Bins[WaferMapDrawingInfo.BinCodeDrawingMatrix[drawingRowCol.Item1][drawingRowCol.Item2]].Item1.BinColor;

            var updateDies = new Tuple<int, int, Color>[] { new Tuple<int, int, Color>(drawingRowCol.Item1, drawingRowCol.Item2, color) };

            return waferMapDrawingHelper.UpdateDiesColor(WaferMapInfo, updateDies);
        }

        /// <summary>
        /// The DrawSelectedMoveDieIndicator
        /// </summary>
        /// <param name="imageSource">The imageSource<see cref="ImageSource"/></param>
        /// <param name="drawingRowCol">The drawingRowCol<see cref="Tuple{int,int}"/></param>
        /// <returns>The <see cref="ImageSource"/></returns>
        public ImageSource DrawSelectedMoveDieIndicator(ImageSource imageSource, Tuple<int, int> drawingRowCol)
        {
            drawingRowCol = new Tuple<int, int>(drawingRowCol.Item1 + WaferMapInfo.DrawMapData.DrawingOffsetSize.Item1, drawingRowCol.Item2 + WaferMapInfo.DrawMapData.DrawingOffsetSize.Item2);
            var rowCol = waferMapDataHelper.MapDataNDrawingDataConverter2(WaferMapInfo, WaferMapDrawingInfo, drawingRowCol, false);
            var zoomedRowCol = new Tuple<int, int>(rowCol.Item1 - WaferMapInfo.zoomedMapRectStartRowCol.Item1, rowCol.Item2 - WaferMapInfo.zoomedMapRectStartRowCol.Item2);
            Point dieCenterPoint = default(Point);

            var mapsRatio = WaferMapDrawingInfo.ZoomedRectangle.Width / WaferMapDrawingInfo.DrawingZoomedMapSize.Width;
            var dieSizeWOStroke = new Size(WaferMapDrawingInfo.DrawingZoomedMapDieSize.Width - (1 / mapsRatio), WaferMapDrawingInfo.DrawingZoomedMapDieSize.Height - (1 / mapsRatio));
            var adjustedStroke = 1 / mapsRatio;

            if (WaferMapInfo.IsValidDiePos(drawingRowCol.Item1,drawingRowCol.Item2))
            {
                dieCenterPoint = waferMapDataHelper.CalSelectedDieCenter(zoomedRowCol, dieSizeWOStroke, WaferMapInfo.ZoomedMapPerRowCol, adjustedStroke);
            }

            ImageSource img = null;

            if (dieCenterPoint != default(Point))
                img = waferMapDrawingHelper.DrawCross(imageSource, dieCenterPoint, dieSizeWOStroke.Width / 2);

            return img;
        }

        /// <summary>
        /// The GetWaferRowCol
        /// - convert drawing row/col to wafer row/col
        /// </summary>
        /// <param name="drawingRow">The drawingRow<see cref="int"/></param>
        /// <param name="drawingCol">The drawingCol<see cref="int"/></param>
        /// <returns>The <see cref="string"/></returns>
        public Tuple<int, int> GetWaferRowCol(int drawingRow, int drawingCol)
        {
            var rowCol = waferMapDataHelper.MapDataNDrawingDataConverter2(WaferMapInfo, WaferMapDrawingInfo, new Tuple<int, int>(drawingRow, drawingCol), false);

            return rowCol;
        }

        /// <summary>
        /// The DrawTargetDies
        /// </summary>
        /// <returns>The <see cref="bool"/></returns>
        public bool DrawTargetDies()
        {
            bool isOk = true;
            List<Tuple<int, int, Color>> diesToUpdate = new List<Tuple<int, int, Color>>(); ;
            for (int i = 0; i < TargetDieCount; i++)
            {
                if (WaferMapInfo.TargetDies[i].Item1 != null && WaferMapInfo.TargetDies[i].Item2 != null)
                {
                    //ResetTargetDieRowCol(targetdierowcol.Item3);
                    //if (!isNewMap)
                    //{
                    //waferMapImage = RevertTargetDieDrawing(waferMapImage) ?? waferMapImage;

                    //}
                    if ((WaferMapInfo.DrawMapData.DrawingOffsetSize.Item1 <= 0 && WaferMapInfo.TargetDies[i].Item1 < 0) && (WaferMapInfo.DrawMapData.DrawingOffsetSize.Item2 <= 0 && WaferMapInfo.TargetDies[i].Item2 < 0))
                    {
                        WaferMapInfo.TargetDies[i] = new Tuple<int,int>(0,0);
                    }
                    Tuple<int, int> rowcolColorString;
                    rowcolColorString = new Tuple<int, int>(WaferMapInfo.TargetDies[i].Item1, WaferMapInfo.TargetDies[i].Item2);
                    var drawingRowCol = waferMapDataHelper.MapDataNDrawingDataConverter2(WaferMapInfo, WaferMapDrawingInfo, rowcolColorString, true);
                    if (drawingRowCol.Item1 > WaferMapInfo.DrawMapData.MaxRowCol.Item1 || drawingRowCol.Item2 > WaferMapInfo.DrawMapData.MaxRowCol.Item2)
                    {
                        isOk = false;
                        continue;
                    }
                    var color = Colors.Yellow;//Colors.DarkBlue;
                    //waferMapImage = waferMapDrawingHelper.UpdateSingleDieColorWithColorString(new Tuple<int, int, string>(DrawingRowCol.Item1, DrawingRowCol.Item2, rowcolColorString.Item3), false, true, "TargetDie" + targetdierowcol.Item3.ToString());
                    diesToUpdate.Add(new Tuple<int, int, Color>(drawingRowCol.Item1, drawingRowCol.Item2, color));
                }

                waferMapImage = waferMapDrawingHelper.UpdateDiesColor(WaferMapInfo, diesToUpdate.ToArray());
            }

            return isOk;
        }

        /// <summary>
        /// The UndoDrawTargetDies
        /// </summary>
        /// <returns>The <see cref="ImageSource"/></returns>
        public ImageSource UndoDrawTargetDies()
        {
            for (int i = 0; i < TargetDieCount; i++)
            {
                if (WaferMapInfo.TargetDies[i].Item1 >= 0 && WaferMapInfo.TargetDies[i].Item2 >= 0)
                {
                    Tuple<int, int> rowcolColorString = new Tuple<int, int>(WaferMapInfo.TargetDies[i].Item1, WaferMapInfo.TargetDies[i].Item2);
                    var drawingRowCol = waferMapDataHelper.MapDataNDrawingDataConverter2(WaferMapInfo, WaferMapDrawingInfo, rowcolColorString, true);

                    if (WaferMapInfo.IsValidDiePos(drawingRowCol.Item1,drawingRowCol.Item2))
                    {
                        var color = PickBinCodeList[BinCodeMatrix[rowcolColorString.Item1][rowcolColorString.Item2]].Item1.BinColor;
                        waferMapImage = waferMapDrawingHelper.UpdateDiesColor(WaferMapInfo, new Tuple<int, int, Color>(drawingRowCol.Item1, drawingRowCol.Item2, color));
                    }
                }
            }

            return waferMapImage;
        }

        public bool DrawVerifyDies()
        {
            bool isOk = true;
            List<Tuple<int, int, Color>> diesToUpdate = new List<Tuple<int, int, Color>>(); ;
            foreach (Tuple<int, int> VerifyPoint in WaferMapInfo.VerifyDies)
            {
                var drawingRowCol = waferMapDataHelper.MapDataNDrawingDataConverter2(WaferMapInfo, WaferMapDrawingInfo, VerifyPoint, true);
                if (drawingRowCol.Item1 > WaferMapInfo.DrawMapData.MaxRowCol.Item1 || drawingRowCol.Item2 > WaferMapInfo.DrawMapData.MaxRowCol.Item2)
                {
                    isOk = false;
                    continue;
                }
                var color = Colors.Yellow;
                diesToUpdate.Add(new Tuple<int, int, Color>(drawingRowCol.Item1, drawingRowCol.Item2, color));
                waferMapImage = waferMapDrawingHelper.UpdateDiesColor(WaferMapInfo, diesToUpdate.ToArray());
            }

            return isOk;
        }

        public bool IsVerifyDies(Tuple<int, int> CheckRowCol)
        {
            foreach (Tuple<int, int> VerifyPoint in WaferMapInfo.VerifyDies)
            {
                if (CheckRowCol.Equals(VerifyPoint))
                {
                    return true;
                }
            }
            return false;
        }

        public void OnPackageUpdate(PackageData packageData)
        {
            DefaultMap = new DefaultMap(packageData);

            IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
           
            WaferMapInfo.VerifyDies.Clear();
            amplificationFactor = waferMapDataHelper.GetAmplificationFactor(DefaultMap);
            
        }

        /// <summary>
        /// The UpdateBinsFlags
        /// </summary>
        /// <param name="inputBins">The inputBins<see cref="Dictionary{short, Tuple{BinCodeColor, bool, bool}}"/></param>
        /// <returns>The <see cref="Dictionary{short, Tuple{BinCodeColor, bool, bool}}"/></returns>
        public Dictionary<short, Tuple<BinCodeColor, BitVector32, bool>> UpdateBinsFlags(Dictionary<short, Tuple<BinCodeColor, BitVector32, bool>> inputBins)
        {
            var bins = inputBins;

            for (short i = 0; i < bins.Count; i++)
            {
                bins[i] = new Tuple<BinCodeColor, BitVector32, bool>(
                    bins[i].Item1,
                    bins[i].Item2,
                    false);
            }

            for (int i = 0; i < WaferMapInfo.DefaultMap.PickBinCodes.Count; i++)
            {
                bins[WaferMapInfo.DefaultMap.PickBinCodes[i]] = new Tuple<BinCodeColor, BitVector32, bool>(
                    bins[WaferMapInfo.DefaultMap.PickBinCodes[i]].Item1,
                    //WaferMapInfo.DrawMapData.Bins[WaferMapInfo.DefaultMap.PickBinCodes[i]].Item2,//phyu
                    bins[WaferMapInfo.DefaultMap.PickBinCodes[i]].Item2,
                    true);
                   // WaferMapInfo.DefaultMap.BinShows[i]);
            }

            //for (int i = 0; i < WaferMapInfo.DefaultMap.PickBinCodes.Count; i++)
            //{
            //    bins[WaferMapInfo.DefaultMap.PickBinCodes[i]] = new Tuple<BinCodeColor, bool, bool>(
            //        WaferMapInfo.DrawMapData.Bins[WaferMapInfo.DefaultMap.PickBinCodes[i]].Item1,
            //        WaferMapInfo.DrawMapData.Bins[WaferMapInfo.DefaultMap.PickBinCodes[i]].Item2,
            //        false);

            //    bins[WaferMapInfo.DefaultMap.PickBinCodes[i]] = new Tuple<BinCodeColor, bool, bool>(
            //        WaferMapInfo.DrawMapData.Bins[WaferMapInfo.DefaultMap.PickBinCodes[i]].Item1,
            //        WaferMapInfo.DrawMapData.Bins[WaferMapInfo.DefaultMap.PickBinCodes[i]].Item2,
            //        WaferMapInfo.DefaultMap.BinShows[i]);

            //}

            return bins;
        }

        /// <summary>
        /// The DrawWaferMap
        /// </summary>
        /// <param name="filePath">The filePath<see cref="string"/></param>
        /// <returns>The <see cref="ImageSource"/></returns>
        public ImageSource DrawWaferMap(string filePath)
        {
            WaferMapInfo waferMapInfo = WaferMapInfo.DeepCopy();
            WaferMapDrawingInfo waferMapDrawingInfo = WaferMapDrawingInfo.DeepCopy();
            PickBinCodeList = UpdateBinsFlags(WaferMapInfo.DrawMapData.Bins);
            // default to Empty first
            WaferMapInfo.NullBinCode = WaferMapInfo.NonWaferCode;
            //
            waferMapInfo.CurrentDieRowCol = null;  // reset to null upon load new map

            UpdateDrawMapData(waferMapInfo.DefaultMap);

            if (!waferMapService.IsFileExist(filePath))
            {
                DrawWaferResult = ProcessResult.FileNotExist;
                return null;
            }

            waferMapInfo = waferMapService.GetMITWaferMapInfo(waferMapInfo, filePath);
            if (waferMapInfo == null)
            {
                DrawWaferResult = ProcessResult.InvalidData;
                return null;
            }

            int loadedCols = waferMapInfo.MapData.device.columns;
            int loadedRows = waferMapInfo.MapData.device.rows;

            int expectedCols = WaferMapInfo.DefaultMap.Cols;
            int expectedRows = WaferMapInfo.DefaultMap.Rows;

            // test row/col matching
            if (loadedCols != expectedCols
                || loadedRows != expectedRows)
            {
                MethodPool.Swap<int>(ref loadedCols, ref loadedRows);
                // test swap row/col condition, in case 90 deg
                if (loadedCols != expectedCols
                    || loadedRows != expectedRows)
                {
                    DrawWaferResult = ProcessResult.InvalidData;
                    return null;
                }
            }

            // also check refPt data is valid
            int mapCols = waferMapInfo.MapData.device.columns;
            int mapRows = waferMapInfo.MapData.device.rows;
            foreach (var refP in waferMapInfo.MapData.referencedevicelist)
            {
                if (refP.RefDieX > mapCols - 1
                    || refP.RefDieY > mapRows - 1)
                {
                    this.Log().Info(@"Map Reference Data invalid");
                    // invalid reference pt coordinate
                    DrawWaferResult = ProcessResult.InvalidData;
                    return null;
                }
            }
            //

            UpdateDrawMapData(waferMapInfo.DrawMapData, waferMapInfo.MapData, waferMapDrawingInfo);
            waferMapDataHelper.RotateDrawingData(waferMapInfo);

            if (!waferMapDataHelper.RotateMapDataNUpdateDataWithFile(waferMapInfo))
            {
                DrawWaferResult = ProcessResult.InvalidData;
                return null;
            }

            if (!waferMapService.CheckMapNotEmpty(waferMapInfo.BinCodeMatrix))
            {
                DrawWaferResult = ProcessResult.InvalidData;
                return null;
            }

            List<short> tempPickBinCodes = new List<short>();
            waferMapInfo.DrawMapData.Bins.Keys.ToList().ForEach((x) => tempPickBinCodes.Add(x));
            waferMapService.CheckPickBincodeValidity(tempPickBinCodes, waferMapInfo.BinCodeMatrix);

            PickBinCodeList = SelectBinCode(waferMapInfo);
            waferMapInfo.SelectedBinCounters = CreateBinCounters(waferMapInfo.DrawMapData);

            waferMapDataHelper.VerifyDiePos(waferMapInfo, waferMapDrawingInfo);
            waferMapDrawingInfo.BinCodeDrawingMatrix = waferMapDataHelper.GenerateBinCodeDrawingMatrix(waferMapInfo, waferMapDrawingInfo, true);
            waferMapDrawingInfo.DrawingMapSize = new Size((waferMapDrawingInfo.BinCodeDrawingMatrix[0].Count + WaferMapInfo.DrawMapData.DrawingOffsetSize.Item1) * waferMapInfo.DrawMapData.DrawingDieSize.Width, (waferMapDrawingInfo.BinCodeDrawingMatrix.Count + WaferMapInfo.DrawMapData.DrawingOffsetSize.Item2) * waferMapInfo.DrawMapData.DrawingDieSize.Height);
          
            waferMapImage = waferMapDrawingHelper.DrawMap(waferMapDrawingInfo.BinCodeDrawingMatrix, waferMapInfo.ValidDiePos, waferMapInfo.DrawMapData.Bins, waferMapDrawingInfo.DrawingMapSize, waferMapInfo.DrawMapData.DrawingDieSize, WaferMapInfo.DrawMapData.DrawingOffsetSize, waferMapInfo.NullBinCode);
           
            DrawWaferResult = ProcessResult.Okay;
            WaferMapInfo = waferMapInfo; //Only record if successful
            WaferMapDrawingInfo = waferMapDrawingInfo;
            SelectedBinCounters = waferMapDataHelper.AssignBinCounter(WaferMapInfo);

            return waferMapImage;
        }

        public ImageSource DrawWaferMapWithoutPackage(string filePath)
        {
            //reset PickBinCodeList
            for (int i = 0; i < PickBinCodeList.Count; i++)
            {
                PickBinCodeList[(short)i] = new Tuple<BinCodeColor, BitVector32, bool>(PickBinCodeList[(short)i].Item1, new BitVector32(), false);
            }

            try
            {
                if (!waferMapService.IsFileExist(filePath))
                {
                    DrawWaferResult = ProcessResult.FileNotExist;
                    return null;
                }

                var _WaferMapInfo = waferMapService.GetMITWaferMapInfo(WaferMapInfo, filePath);
                if (_WaferMapInfo == null)
                {
                    DrawWaferResult = ProcessResult.InvalidData;
                    return null;
                }
                WaferMapInfo = _WaferMapInfo;
                WaferMapInfo.MapData.device.devicesizeX = (WaferMapInfo.MapData.device.devicesizeX == 0.0 ? 1.0 : WaferMapInfo.MapData.device.devicesizeX);
                WaferMapInfo.MapData.device.devicesizeY = (WaferMapInfo.MapData.device.devicesizeY == 0.0 ? 1.0 : WaferMapInfo.MapData.device.devicesizeY);

                OnDefaultMapChangedWithoutPackage(WaferMapInfo);

                WaferMapInfo.DrawMapData.WaferRotateDegree = 0;// do not rotate for map viewer
                WaferMapInfo.DrawMapData.MaxRowCol = new Tuple<int, int>(WaferMapInfo.DefaultMap.Rows, WaferMapInfo.DefaultMap.Cols);
               
                waferMapDataHelper.RotateDrawingData(WaferMapInfo);
                WaferMapInfo.BinCodeMatrix = waferMapDataHelper.RotateBinCodeMatrix(WaferMapInfo, WaferMapInfo.BinCodeMatrix);

                if (!waferMapService.CheckMapNotEmpty(WaferMapInfo.BinCodeMatrix))
                {
                    DrawWaferResult = ProcessResult.InvalidData;
                    return null;
                }

                List<short> tempPickBinCodes = new List<short>();
                WaferMapInfo.DrawMapData.Bins.Keys.ToList().ForEach((x) => tempPickBinCodes.Add(x));
                waferMapService.CheckPickBincodeValidity(tempPickBinCodes, WaferMapInfo.BinCodeMatrix);

                //set BinCodeDataGridList
                PickBinCodeList = SelectBinCode(WaferMapInfo,false);
                WaferMapInfo.SelectedBinCounters = CreateBinCounters(WaferMapInfo.DrawMapData);
                SelectedBinCounters = waferMapDataHelper.AssignBinCounter(WaferMapInfo);

                //set MapInfoDataGridList
                MapInfoDataGridList = GenerateMapInfoDataGridList(WaferMapInfo);

                //set all die position to valid
                var validPos = new bool[WaferMapInfo.DrawMapData.WaferRows][];
                for (int row = 0; row < WaferMapInfo.DrawMapData.WaferRows; row++)
                {
                    validPos[row] = new bool[WaferMapInfo.DrawMapData.WaferCols];
                    for (int col = 0; col < WaferMapInfo.DrawMapData.WaferCols; col++)
                        validPos[row][col] = true;
                }
                WaferMapInfo.ValidDiePos = WaferMapInfo.ValidWaferArea = validPos;

                WaferMapDrawingInfo.BinCodeDrawingMatrix = waferMapDataHelper.GenerateBinCodeDrawingMatrix(WaferMapInfo, WaferMapDrawingInfo, true);
                WaferMapDrawingInfo.DrawingMapSize = new Size((WaferMapDrawingInfo.BinCodeDrawingMatrix[0].Count + WaferMapInfo.DrawMapData.DrawingOffsetSize.Item1) * WaferMapInfo.DrawMapData.DrawingDieSize.Width, (WaferMapDrawingInfo.BinCodeDrawingMatrix.Count + WaferMapInfo.DrawMapData.DrawingOffsetSize.Item2) * WaferMapInfo.DrawMapData.DrawingDieSize.Height);
               
                waferMapImage = waferMapDrawingHelper.DrawMap(WaferMapDrawingInfo.BinCodeDrawingMatrix, WaferMapInfo.ValidDiePos, WaferMapInfo.DrawMapData.Bins, WaferMapDrawingInfo.DrawingMapSize, WaferMapInfo.DrawMapData.DrawingDieSize, WaferMapInfo.DrawMapData.DrawingOffsetSize, WaferMapInfo.NullBinCode);
                DrawWaferResult = ProcessResult.Okay;

                SelectedBinCounters = waferMapDataHelper.AssignBinCounter(WaferMapInfo);

                return waferMapImage;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return null;
            }
        }

        private List<MapInfoItem> GenerateMapInfoDataGridList(WaferMapInfo waferMapInfo)
        {
            List<MapInfoItem> mapInfoItems = new List<MapInfoItem>();
            mapInfoItems.Add(new MapInfoItem("Number Of Row", waferMapInfo.DrawMapData.Device.rows.ToString()));
            mapInfoItems.Add(new MapInfoItem("Number Of Column", waferMapInfo.DrawMapData.Device.columns.ToString()));
            //melody add in after draw die with real dimention ratio.
            string diex = String.Format("{0:0.0000}",waferMapInfo.MapData.device.devicesizeX);
            string diey = String.Format("{0:0.0000}", waferMapInfo.MapData.device.devicesizeY);
            mapInfoItems.Add(new MapInfoItem("Device X", diex));
            mapInfoItems.Add(new MapInfoItem("Device Y", diey));
            mapInfoItems.Add(new MapInfoItem("Rotate Angle", waferMapInfo.MapData.NotchOrientation.ToString()));
            return mapInfoItems;
        }

        /// <summary>
        /// The UpdateWaferMapDisplayDatas
        /// </summary>
        public void UpdateWaferMapDisplayDatas()
        {
            SelectedBinCounters = waferMapDataHelper.AssignBinCounter(WaferMapInfo);

            List<BinCodeColor> tempBinCodeColors = new List<BinCodeColor>();
            WaferMapInfo.DrawMapData.Bins.Values.ToList().ForEach((x) => tempBinCodeColors.Add(x.Item1));
        }

        public ImageSource DrawWaferMap(DefaultMap defaultMap = null, bool isUseSelectedBinColor = false, params short[] bincodes)
        {
            WaferMapInfo waferMapInfo = WaferMapInfo.DeepCopy();
            waferMapInfo.MapData = null;
            WaferMapDrawingInfo waferMapDrawingInfo = WaferMapDrawingInfo.DeepCopy();

            PickBinCodeList = UpdateBinsFlags(WaferMapInfo.DrawMapData.Bins);
            WaferMapInfo.SelectedBinCounters = CreateBinCounters(WaferMapInfo.DrawMapData);

            short bincode;
            if (isUseSelectedBinColor)
            {
                if (bincodes.Length != 0)
                {
                    bincode = bincodes[0];
                }
                else
                {
                    var a = PickBinCodeList[49].Item2;
                    var pickBins = PickBinCodeList.Where(x => (x.Value.Item2[ModuleDataConstant.BIN_MASK])).ToDictionary(x => x.Key, x => x.Value);
                    var showBins = PickBinCodeList.Where(x => x.Value.Item3 == true).ToDictionary(x => x.Key, x => x.Value);
                    var pickBinsList = pickBins.ToList();
                    var showBinsList = showBins.ToList();
                    if (pickBinsList.Count > 0)
                    {
                        bincode = pickBinsList[0].Value.Item1.BinCode;
                    }
                    else
                    {
                        bincode = showBinsList[0].Value.Item1.BinCode;
                    }
                }
            }
            else
            {
                bincode = waferMapInfo.EmptyCode;
            }

            UpdateDrawMapData(waferMapInfo.DrawMapData, waferMapInfo.DefaultMap, waferMapDrawingInfo);

            waferMapDataHelper.RotateDrawingData(waferMapInfo);
            waferMapDataHelper.VerifyDiePos(waferMapInfo, waferMapDrawingInfo);

            waferMapInfo.BinCodeMatrix = waferMapDataHelper.GenerateBinCodeMatrixWithSingleBinCode(waferMapInfo, bincode);

            if (!waferMapDataHelper.RotateMapDataNUpdateDataWithFile(waferMapInfo, false))
            {
                DrawWaferResult = ProcessResult.InvalidData;
                return null;
            }

            waferMapDrawingInfo.BinCodeDrawingMatrix = waferMapDataHelper.GenerateBinCodeDrawingMatrix(waferMapInfo, waferMapDrawingInfo, false);
            waferMapDrawingInfo.DrawingMapSize = new Size((waferMapDrawingInfo.BinCodeDrawingMatrix[0].Count + WaferMapInfo.DrawMapData.DrawingOffsetSize.Item1) * waferMapInfo.DrawMapData.DrawingDieSize.Width, (waferMapDrawingInfo.BinCodeDrawingMatrix.Count + WaferMapInfo.DrawMapData.DrawingOffsetSize.Item2) * waferMapInfo.DrawMapData.DrawingDieSize.Height);
           
            waferMapImage = waferMapDrawingHelper.DrawMap(waferMapDrawingInfo.BinCodeDrawingMatrix, waferMapInfo.ValidDiePos, waferMapInfo.DrawMapData.Bins, waferMapDrawingInfo.DrawingMapSize, waferMapInfo.DrawMapData.DrawingDieSize, WaferMapInfo.DrawMapData.DrawingOffsetSize, waferMapInfo.NullBinCode);
            
            WaferMapInfo = waferMapInfo;
            WaferMapDrawingInfo = waferMapDrawingInfo;
            SelectedBinCounters = waferMapDataHelper.AssignBinCounter(waferMapInfo);

            return waferMapImage;
        }

        /// <summary>
        /// The DrawZoomedRectangle
        /// </summary>
        /// <param name="rectThickness">The rectThickness<see cref="double"/></param>
        /// <returns>The <see cref="ImageSource"/></returns>
        public ImageSource DrawZoomedRectangle(double rectThickness)
        {
            //return waferMapDrawingHelper.DrawRectangle(
            //    waferMapImage,
            //    new Rect(WaferMapDrawingInfo.ZoomedRectangle.X - rectThickness / 2,
            //    WaferMapDrawingInfo.ZoomedRectangle.Y - rectThickness / 2,
            //    (WaferMapDrawingInfo.DrawingMapDieSize.Width * WaferMapInfo.ZoomedMapPerRowCol.Item2) + rectThickness,
            //    (WaferMapDrawingInfo.DrawingMapDieSize.Height * WaferMapInfo.ZoomedMapPerRowCol.Item1) + rectThickness), (float)rectThickness); //1903

            return waferMapDrawingHelper.DrawRectangle(
                waferMapImage,
                new Rect(WaferMapDrawingInfo.ZoomedRectangle.X - rectThickness / 2,
                WaferMapDrawingInfo.ZoomedRectangle.Y - rectThickness / 2,
                (WaferMapInfo.DrawMapData.DrawingDieSize.Width * WaferMapInfo.ZoomedMapPerRowCol.Item2) + rectThickness,
                (WaferMapInfo.DrawMapData.DrawingDieSize.Height * WaferMapInfo.ZoomedMapPerRowCol.Item1) + rectThickness), (float)rectThickness);
        }

        /// <summary>
        /// The DrawZoomedMap
        /// </summary>
        /// <param name="MapImg">The MapImg<see cref="ImageSource"/></param>
        /// <returns>The <see cref="ImageSource"/></returns>
        public ImageSource DrawZoomedMap(ImageSource MapImg)
        {
            var mapsRatio = WaferMapDrawingInfo.ZoomedRectangle.Width / WaferMapDrawingInfo.DrawingZoomedMapSize.Width;
            //WaferMapDrawingInfo.DrawingZoomedMapDieSize = new Size(WaferMapDrawingInfo.DrawingMapDieSize.Width / mapsRatio, WaferMapDrawingInfo.DrawingMapDieSize.Height / mapsRatio);//1903
            WaferMapDrawingInfo.DrawingZoomedMapDieSize = new Size(WaferMapInfo.DrawMapData.DrawingDieSize.Width / mapsRatio, WaferMapInfo.DrawMapData.DrawingDieSize.Height / mapsRatio);

            return waferMapDrawingHelper.CropZoomedMap(MapImg, WaferMapDrawingInfo.ZoomedRectangle, mapsRatio);
        }

        /// <summary>
        /// The RemoveAllTemporarilyDrawingOnImage
        /// </summary>
        /// <returns>The <see cref="ImageSource"/></returns>
        public ImageSource RemoveAllTemporarilyDrawingOnImage()
        {
            return waferMapImage;
        }

        /// <summary>
        /// The UpdateMovingDie
        /// </summary>
        /// <param name="newRowCol">The newRowCol<see cref="Tuple{int, int}"/></param>
        /// <returns>The <see cref="ImageSource"/></returns>
        public ImageSource UpdateMovingDie(Tuple<int, int> newRowCol)
        {
            var dieToUpdates = new List<Tuple<int, int, Color>>();
            Color color;
            if (WaferMapInfo.CurrentDieRowCol != null)
            {

                if ((WaferMapInfo.CurrentDieRowCol.Equals(TargetDie1) 
                    || ((TargetDieCount > 1) && WaferMapInfo.CurrentDieRowCol.Equals(TargetDie2))
                    || IsVerifyDies(WaferMapInfo.CurrentDieRowCol)) && TargetDieCount > 0)
                {
                    color = Colors.Yellow; // Colors.DarkBlue;
                }
                else
                {
                    var bincode = WaferMapInfo.BinCodeMatrix[0][0];
                    if (WaferMapInfo.CurrentDieRowCol.Item1 < 0 || WaferMapInfo.CurrentDieRowCol.Item2 < 0)
                        bincode = WaferMapInfo.BinCodeMatrix[0][0];
                    else
                        bincode = WaferMapInfo.BinCodeMatrix[WaferMapInfo.CurrentDieRowCol.Item1][WaferMapInfo.CurrentDieRowCol.Item2];
                    color = WaferMapInfo.DrawMapData.Bins[bincode].Item1.BinColor;
                }
                var drawingCurrentDieRowCol = waferMapDataHelper.MapDataNDrawingDataConverter2(WaferMapInfo, WaferMapDrawingInfo, WaferMapInfo.CurrentDieRowCol, true);

                dieToUpdates.Add(new Tuple<int, int, Color>(
                    drawingCurrentDieRowCol.Item1, drawingCurrentDieRowCol.Item2,
                    color));
            }
            var drawingNewRowCol = waferMapDataHelper.MapDataNDrawingDataConverter2(WaferMapInfo, WaferMapDrawingInfo, newRowCol, true);
            dieToUpdates.Add(new Tuple<int, int, Color>(
                drawingNewRowCol.Item1, drawingNewRowCol.Item2,
                Colors.Red));

            waferMapImage = waferMapDrawingHelper.UpdateDiesColor(WaferMapInfo, dieToUpdates.ToArray());

            WaferMapInfo.CurrentDieRowCol = newRowCol;

            return waferMapImage;
        }

        /// <summary>
        /// The GetPickedBincodeFromPkgInsfo
        /// </summary>
        /// <param name="pickBinCodes">The <see cref="List{char}"/></param>
        public void UpdatePickedBinCodeColor(Dictionary<short, Color> pickBinCodes)
        {
            foreach (var pickBinCode in pickBinCodes.Keys)
            {
                var selectedPickBinCode = WaferMapInfo.DrawMapData.Bins.FirstOrDefault(x => x.Key == pickBinCode);
                if (!selectedPickBinCode.Equals(default(KeyValuePair<short, Tuple<BinCodeColor, bool>>)))
                    selectedPickBinCode.Value.Item1.BinColor = pickBinCodes[pickBinCode];
            }
        }

        /// <summary>
        /// The UpdateSelectedBinCounters
        /// </summary>
        /// <param name="pickModes">The pickModes<see cref="List{bool}"/></param>
        /// <param name="pickBinCodes">The pickBinCodes<see cref="List{short}"/></param>
        public void UpdateSelectedBinCounters(List<bool> pickModes, List<short> pickBinCodes)
        {
            if (pickModes.Any() && pickBinCodes.Any() && pickModes.Count() == pickBinCodes.Count())
            {
                SortedList<short, int> selectedBinCounters = new SortedList<short, int>();

                List<short> pickBinList = new List<short>();
                for (int i = 0; i < pickModes.Count(); i++)
                {
                    if (pickModes[i])
                        selectedBinCounters.Add(pickBinCodes[i], 0);
                }
                WaferMapInfo.SelectedBinCounters = selectedBinCounters;
            }
        }

        /// <summary>
        /// The GenerateToolTipContent
        /// </summary>
        /// <param name="position">The position<see cref="double[]"/></param>
        /// <param name="mapType">The mapType<see cref="MapType"/></param>
        /// <returns>The <see cref="string"/></returns>
        public string GenerateToolTipContent(double[] position, MapType mapType)
        {
            var drawingRowCol = GetDrawingSelectedRowCol(position, mapType);
            drawingRowCol = new Tuple<int, int>(drawingRowCol.Item1 - WaferMapInfo.DrawMapData.DrawingOffsetSize.Item1, drawingRowCol.Item2 - WaferMapInfo.DrawMapData.DrawingOffsetSize.Item2);
            var RowCol = waferMapDataHelper.MapDataNDrawingDataConverter2(WaferMapInfo, WaferMapDrawingInfo, drawingRowCol, false);

            if (RowCol.Item1 >= 0 && RowCol.Item2 >= 0 && GlobalSingleton.Instance.getRealTimeWaferMap().isUltReject(WaferMapInfo.BinCodeMatrix[RowCol.Item1][RowCol.Item2]))
            {
                bool groupByLot = ultIni.GetBool("ULT", "Ult Map Group By Lot", "Yes");

                string ultPath;

                if (groupByLot)
                {
                    ultPath = String.Format("{0}{1}\\{2}.fbu", IniConstData.ULT_MAP_PATH, RunTimeData.GetLotNumber(), RunTimeData.GetWaferId());
                }
                else
                {
                    ultPath = String.Format("{0}{1}.fbu", IniConstData.ULT_MAP_PATH, RunTimeData.GetWaferId());
                }

                ULTMapInfo uLTMapInfo;
                uLTMapInfo = ULTFbMapService.GetULTMITWaferMapData(ultPath);
                //
                int rotateDeg = WaferMapInfo.DrawMapData.WaferRotateDegree;
                //
                if (uLTMapInfo == null)
                {
                    return "Row: " + RowCol.Item1 + " Col: " + RowCol.Item2 + "\nBinCode: " + WaferMapInfo.BinCodeMatrix[RowCol.Item1][RowCol.Item2];
                }
                else
                {
                    // Translate row/col according to rotate degree
                    int mapRow = RowCol.Item1;
                    int mapCol = RowCol.Item2;
                    int ultRow = mapRow;
                    int ultCol = mapCol;
                    if (rotateDeg == 180)
                    {
                        ultRow = uLTMapInfo.MaxRows - mapRow - 1;
                        ultCol = uLTMapInfo.MaxCols - mapCol - 1;
                    }
                    else if (rotateDeg == 90)
                    {
                        // add formula
                        ultRow = uLTMapInfo.MaxRows - mapCol - 1;
                        ultCol = mapRow;
                    }
                    else if (rotateDeg == 270)
                    {
                        // add formula
                        ultRow = mapCol;
                        ultCol = uLTMapInfo.MaxCols - mapRow - 1;
                    }

                    ULTBinInfo ultInfo = new ULTBinInfo();

                    if ((ultRow > -1 && ultRow < uLTMapInfo.ULTBins.Count)
                        && ultCol > -1 && ultCol < uLTMapInfo.ULTBins[0].Count)
                    {
                        ultInfo = uLTMapInfo.ULTBins[ultRow][ultCol];
                    }

                    if (ultInfo.RejectCodeInt == 0)
                    {
                        return "Row: " + RowCol.Item1 + " Col: " + RowCol.Item2 + "\nBinCode: " + WaferMapInfo.BinCodeMatrix[RowCol.Item1][RowCol.Item2];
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
                                                AppModules[shKey].ApplicationDescription, RowCol.Item1, RowCol.Item2, ultInfo.BinCodeInt,
                                                ultInfo.RejectCodeInt, strRejDescription, ultInfo.ReelNumberInt, ultInfo.PocketNumberInt);
                        temp = temp.Replace(",", Environment.NewLine);
                        return temp.Replace(":", "\t:");
                    }
                }
            }
            else if (RowCol.Item1 >= 0 && RowCol.Item2 >= 0)
            {
                return "Row: " + RowCol.Item1 + " Col: " + RowCol.Item2 + "\nBinCode: " + WaferMapInfo.BinCodeMatrix[RowCol.Item1][RowCol.Item2];
            }
            else
            {
                return "Row: " + RowCol.Item1 + " Col: " + RowCol.Item2;
            }
        }

        /// <summary>
        /// The SaveMap
        /// </summary>
        /// <param name="filePath">The filePath<see cref="string"/></param>
        /// <returns>The <see cref="ProcessResult"/></returns>
        public ProcessResult SaveMap(string filePath)
        {
            bool isPackageSave = false;

            ProcessResult result = ProcessResult.Okay;

            if (filePath != null)
            {
                if (WaferMapInfo.MapData == null)
                    isPackageSave = true;

                var bincodematrix = waferMapDataHelper.AntiRotateBinCodeMatrix(WaferMapInfo, WaferMapInfo.BinCodeMatrix, isPackageSave);

                WaferMapInfo.MapData = UpdateMapDataFromDrawMapData(WaferMapInfo.MapData, WaferMapInfo.DrawMapData, WaferMapInfo);
                if (isPackageSave)
                {
                    WaferMapInfo.MapData.device.bintype = 2;
                }
                if (!waferMapInfoHelper.WriteMITWaferMapFile(filePath, WaferMapInfo, bincodematrix))
                    result &= ProcessResult.InvalidData;
            }
            else
                result &= ProcessResult.InvalidData;

            if (isPackageSave)
                WaferMapInfo.MapData = null;
            return result;
        }
        public int GetNotchOrientation()
        {
            if (WaferMapInfo == null)
            {
                return 0;
            }
            return WaferMapInfo.MapData.NotchOrientation;
        }

        #endregion Public Methods

        #region Events & Delegates

        public event BinsChangedEventHandler BinsChanged;

        public event BinCountersChangedEventHandler BinCountersChanged;

        public event MapFileInfoChangedEventHandler MapFileInfoChanged;

        #endregion Events & Delegates
    }

    public enum ProcessResult
    {
        Okay = 0,
        FileNotExist = 2,
        InvalidData = 4,
        Oversize = 8,
        Exception = 1024
    }

    public enum MapType
    {
        MainMap,
        ZoomedMap
    }
}