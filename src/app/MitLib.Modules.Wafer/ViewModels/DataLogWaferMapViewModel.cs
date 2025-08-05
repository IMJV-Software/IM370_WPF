namespace MitLib.Modules.Wafer.ViewModels
{
    using Helpers;
    using Infrastructure.IniFile;
    using Infrastructure.Interfaces;
    using Interfaces;
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Enums;
    using MitLib.Infrastructure.Enums.WaferMap;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.PackageDatas;
    using MitLib.Infrastructure.SharedMem.Data;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.Data;
    using MitLib.InfrastructureModules.Events;
    using MitLib.Modules.Wafer.Data;
    using MitLib.Modules.Wafer.MapManager;
    using MitLib.Modules.WaferMap.Interfaces;
    using MitLib.Utility;
    using MitLib.Utility.DisplayControl;
    using MitLib.Utility.IniFiles;
    using MITUserAccounts;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.IO;
    using System.Linq;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Forms;
    using System.Windows.Input;
    using System.Windows.Media;
    using WaferMap.Conversion;
    using System.Windows.Threading;
    using System.Collections.Specialized;
    using MitLib.Modules.UserAccount.Interfaces;
    using System.Threading;
    using MitLib.Infrastructure.Models;
    using MitLib.InfrastructureModules.DataConstant;
    using MitLib.InfrastructureModules.DataRunId;

    [Export]
    public class DataLogWaferMapViewModel : ViewModelBase, IActiveAware
    {
        private readonly IEventAggregator eventAggregator;
        private readonly IWaferFactoryService waferConversionService;
        private readonly IMachineDataService<ClusterWaferDto> clusterwaferervice;
        private readonly IUserAccountService m_UserAccountService;
        private readonly IWaferMapService mapService;
        private readonly IMachineService machineService;

        private IWaferMapManager waferMapManager;
        private RunModeEnum m_runMode;
        private List<SubSecurityLevelDto> m_subSecurityList = new List<SubSecurityLevelDto>();
        public event EventHandler IsActiveChanged;
        private PackageData loadedPackage;
        private WaferMapVMBase m_vmCommon = new WaferMapVMBase();
        IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);
        private LoadFileInfo[] loadFileWithResult;
        private RunId run = new RunId();

        private bool m_isActive;
        private int m_visibleRow, m_visibleCol;
        private bool m_bUserLvlAboveOperator;
        private string PackageLoadedName = "";
        private double[] m_orgScale = new double[2];

        public ICommand CmdZoomIn { get; set; }
        public ICommand CmdZoomOut { get; set; }
        public ICommand CmdZoomReset { get; set; }

        public bool IsActive
        {
            get { return m_isActive; }
            set { m_isActive = value; }
        }

        public string HeaderInfo
        {
            get { return "Strip Map"; }
        }

        public bool IsFrozen
        {
            get { return GetValue(() => IsFrozen); }
            set { SetValue(() => IsFrozen, value); }
        }

        public ImageSource MapSource
        {
            get { return GetValue(() => MapSource); }
            set { SetValue(() => MapSource, value); }
        }

        public bool IsAutoScroll
        {
            get { return GetValue(() => IsAutoScroll); }
            set { SetValue(() => IsAutoScroll, value); }
        }

        public double ScrollOffsetH
        {
            get { return GetValue(() => ScrollOffsetH); }
            set { SetValue(() => ScrollOffsetH, value); }
        }

        public double ScrollOffsetV
        {
            get { return GetValue(() => ScrollOffsetV); }
            set { SetValue(() => ScrollOffsetV, value); }
        }

        public double ExtentH
        {
            get { return GetValue(() => ExtentH); }
            set { SetValue(() => ExtentH, value); }
        }

        public double ExtentW
        {
            get { return GetValue(() => ExtentW); }
            set { SetValue(() => ExtentW, value); }
        }

        public ImageSource ZoomedMapSource
        {
            get { return GetValue(() => ZoomedMapSource); }
            set { SetValue(() => ZoomedMapSource, value); }
        }

        public bool IsEnableExtraZoom
        {
            get { return GetValue(() => IsEnableExtraZoom); }
            set
            {
                SetValue(() => IsEnableExtraZoom, value);
                if (value == false)
                {
                    MapSource = waferMapManager.RemoveAllTemporarilyDrawingOnImage();
                    IsFrozen = value;
                }
            }
        }

        public bool IsMapFileLoaded
        {
            get { return GetValue(() => IsMapFileLoaded); }
            set { SetValue(() => IsMapFileLoaded, value); }
        }

        public bool IsMapFileWithResultLoaded
        {
            get { return GetValue(() => IsMapFileWithResultLoaded); }
            set { SetValue(() => IsMapFileWithResultLoaded, value); }
        }

        public bool isaccessright
        {
            get { return GetValue(() => isaccessright); }
            set { SetValue(() => isaccessright, value); }
        }

        public bool IsUserLeverAboveOperator
        {
            get { return m_bUserLvlAboveOperator; }
            set
            {
                m_bUserLvlAboveOperator = value;
                IsRuntimeOptionalFeature = value;

                SetValue(() => IsUserLeverAboveOperator, value);
            }
        }

        public bool IsRuntimeOptionalFeature
        {
            get { return GetValue(() => IsRuntimeOptionalFeature); }
            set { SetValue(() => IsRuntimeOptionalFeature, value); }
        }

        public string WaferID
        {
            get { return GetValue(() => WaferID); }
            set { SetValue(() => WaferID, value); }
        }

        public string WaferMapName
        {
            get { return GetValue(() => WaferMapName); }
            set
            {
                if (value == string.Empty)
                {
                    SetValue(() => WaferMapName, value);
                    return;
                }
                SetValue(() => WaferMapName, "Lot Num: " + value);
            }
        }

        public string WaferMapDieSize
        {
            get { return GetValue(() => WaferMapDieSize); }
            set
            {
                if (value == string.Empty)
                {
                    SetValue(() => WaferMapDieSize, value);
                    return;
                }
                var split = value.Split(',');
                SetValue(() => WaferMapDieSize, "DieSize X: " + split[0] + " DieSize Y: " + split[1]);
            }
        }

        public ObservableCollection<ScaleNumber> HorizontalScaleNumber
        {
            get { return GetValue(() => HorizontalScaleNumber); }
            set { SetValue(() => HorizontalScaleNumber, value); }
        }

        public ObservableCollection<ScaleNumber> VerticalScaleNumber
        {
            get { return GetValue(() => VerticalScaleNumber); }
            set { SetValue(() => VerticalScaleNumber, value); }
        }

        public double ImgScaleX
        {
            get { return GetValue(() => ImgScaleX); }
            set
            {
                SetValue(() => ImgScaleX, value);
                m_visibleCol = (int)Math.Floor(m_orgScale[0] / ImgScaleX * waferMapManager.BinCodeMatrix[0].Count);
            }
        }

        public double ImgScaleY
        {
            get { return GetValue(() => ImgScaleY); }
            set
            {
                SetValue(() => ImgScaleY, value);
                m_visibleRow = (int)Math.Floor(m_orgScale[1] / ImgScaleY * waferMapManager.BinCodeMatrix.Count);
            }
        }

        public bool IsEnableZoomIn
        {
            get { return GetValue(() => IsEnableZoomIn); }
            set { SetValue(() => IsEnableZoomIn, value); }
        }

        public bool IsEnableZoomOut
        {
            get { return GetValue(() => IsEnableZoomOut); }
            set { SetValue(() => IsEnableZoomOut, value); }
        }

        public bool IsWaferMapTypeEnable
        {
            get { return GetValue(() => IsWaferMapTypeEnable); }
            set { SetValue(() => IsWaferMapTypeEnable, value); }
        }

        public ObservableCollection<string> WaferMapTypeList
        {
            get { return GetValue(() => WaferMapTypeList); }
            set { SetValue(() => WaferMapTypeList, value); }
        }

        public int WaferMapTypeIndex
        {
            get { return GetValue(() => WaferMapTypeIndex); }
            set
            {
                SetValue(() => WaferMapTypeIndex, value);

                if (!IsMapFileLoaded)
                    CreateMap(value);
                else if (IsMapFileWithResultLoaded)
                    OnAutoLoadWaferMap(new Tuple<LoadFileInfo, int, bool>(loadFileWithResult[value], value + 1, true));
                else
                    OnAutoLoadWaferMap(new Tuple<LoadFileInfo, int, bool>(loadFileWithResult[value], value + 1, false));
            }
        }

        public ObservableCollection<BinCodeDatas> BinCodeDataGridList
        {
            get { return GetValue(() => BinCodeDataGridList); }
            set { SetValue(() => BinCodeDataGridList, value); }
        }

        public ObservableCollection<BinCounterDatas> InitialBinCounterData
        {
            get { return GetValue(() => InitialBinCounterData); }
            set { SetValue(() => InitialBinCounterData, value); }
        }

        public double[] MousePosition
        {
            get { return GetValue(() => MousePosition); }
            set
            {
                if (value == null)
                    return;

                SetValue(() => MousePosition, value);

                UpdateToolTipLocBool();
                ToolTipPosition = MousePosition;
                IsEnabledToolTip = waferMapManager.ValidatePosition(MousePosition);
               
                if (IsEnabledToolTip)
                {
                    ToolTipContent = waferMapManager.GenerateToolTipContent(MousePosition, MapType.MainMap);
                }
            }
        }

        public bool[] ToolTipBool
        {
            get { return GetValue(() => ToolTipBool); }
            set { SetValue(() => ToolTipBool, value); }
        }

        public Rect MapImageTargetRectangle
        {
            get { return GetValue(() => MapImageTargetRectangle); }
            set { SetValue(() => MapImageTargetRectangle, value); }
        }

        public double ToolTipOffset
        {
            get { return GetValue(() => ToolTipOffset); }
            set { SetValue(() => ToolTipOffset, value); }
        }

        public double[] ToolTipPosition
        {
            get { return GetValue(() => ToolTipPosition); }
            set
            {
                if (value == null)
                    return;

                MapImageTargetRectangle = new Rect(value[0], value[1], 1, 1);

                if (ToolTipBool[1] || ToolTipBool[3])
                    ToolTipOffset = (double)(-170.0 / ViewportW * MapSize.Width / (ImgScaleX / m_orgScale[0]));
                else
                    ToolTipOffset = (double)(-30.0 / ViewportW * MapSize.Width / (ImgScaleX / m_orgScale[0]));

            }
        }

        public bool IsEnabledToolTip
        {
            get { return GetValue(() => IsEnabledToolTip); }
            set { SetValue(() => IsEnabledToolTip, value); }
        }

        public string ToolTipContent
        {
            get { return GetValue(() => ToolTipContent); }
            set { SetValue(() => ToolTipContent, value); }
        }

        public double ScrollableH
        {
            get { return GetValue(() => ScrollableH); }
            set { SetValue(() => ScrollableH, value); }
        }

        public double ScrollableW
        {
            get { return GetValue(() => ScrollableW); }
            set { SetValue(() => ScrollableW, value); }
        }

        public double ScrollPositionV
        {
            get { return GetValue(() => ScrollPositionV); }
            set
            {
                SetValue(() => ScrollPositionV, value);
                ScrollOffsetV = ScrollPositionV;
            }
        }

        public double ScrollPositionH
        {
            get { return GetValue(() => ScrollPositionH); }
            set
            {
                SetValue(() => ScrollPositionH, value);
                ScrollOffsetH = ScrollPositionH;
            }
        }

        public Size MapSize
        {
            get { return GetValue(() => MapSize); }
            set
            {
                Size orgSize = MapSize;
                SetValue(() => MapSize, value);
                if (MapSize != orgSize)
                {
                    resetZoomedData();
                    SetMapImgScale();
                }
            }
        }

        public Rect ZoomedRect
        {
            get { return GetValue(() => ZoomedRect); }
            set { SetValue(() => ZoomedRect, value); }
        }

        public ObservableCollection<int> SelectedColList
        {
            get { return GetValue(() => SelectedColList); }
            set { SetValue(() => SelectedColList, value); }
        }

        public ObservableCollection<int> SelectedRowList
        {
            get { return GetValue(() => SelectedRowList); }
            set { SetValue(() => SelectedRowList, value); }
        }

        public double ViewportH
        {
            get { return GetValue(() => ViewportH); }
            set
            {
                double orgH = ViewportH;
                SetValue(() => ViewportH, value);
                if (ViewportH != orgH)
                    SetMapImgScale();
            }
        }

        public double ViewportW
        {
            get { return GetValue(() => ViewportW); }
            set
            {
                double orgW = ViewportW;
                SetValue(() => ViewportW, value);
                if (ViewportW != orgW)
                    SetMapImgScale();
            }
        }

        public double MapPanelWidth
        {
            get { return GetValue(() => MapPanelWidth); }
            set
            {
                SetValue(() => MapPanelWidth, value);

                if (MapPanelHeight != 0 && MapPanelWidth != 0)
                {
                    SquareMapSize = Math.Min(MapPanelHeight, MapPanelWidth);
                }
            }
        }

        public double MapPanelHeight
        {
            get { return GetValue(() => MapPanelHeight); }
            set
            {
                SetValue(() => MapPanelHeight, value);

                if (MapPanelHeight != 0 && MapPanelWidth != 0)
                {
                    SquareMapSize = Math.Min(MapPanelHeight, MapPanelWidth);
                }
            }
        }

        public double SquareMapSize
        {
            get { return GetValue(() => SquareMapSize); }
            set { SetValue(() => SquareMapSize, value); }
        }

        public double MapPanelParentGridWidth
        {
            get { return GetValue(() => MapPanelParentGridWidth); }
            set
            {
                SetValue(() => MapPanelParentGridWidth, value);

                if (MapPanelParentGridWidth != 0 && MapPanelParentGridHeight != 0)
                {
                    SquareMapPanelParentGridSize = Math.Min(MapPanelParentGridHeight, MapPanelParentGridWidth);
                }
            }
        }

        public double MapPanelParentGridHeight
        {
            get { return GetValue(() => MapPanelParentGridHeight); }
            set
            {
                SetValue(() => MapPanelParentGridHeight, value);

                if (MapPanelParentGridHeight != 0 && MapPanelParentGridWidth != 0)
                {
                    SquareMapPanelParentGridSize = Math.Min(MapPanelParentGridHeight, MapPanelParentGridWidth);
                }
            }
        }

        public double SquareMapPanelParentGridSize
        {
            get { return GetValue(() => SquareMapPanelParentGridSize); }
            set { SetValue(() => SquareMapPanelParentGridSize, value); }
        }

        public bool IsEnableComboBox
        {
            get { return GetValue(() => IsEnableComboBox); }
            set { SetValue(() => IsEnableComboBox, value); }
        }

        [ImportingConstructor]
        public DataLogWaferMapViewModel(IEventAggregator _eventAggregator, 
            IWaferFactoryService waferconversionservice,
            IMachineDataService<ClusterWaferDto> _clusterwaferervice, 
            IUserAccountService _userAccountService,
            IWaferMapService _mapService, IMachineService _machineService)
        {
            eventAggregator = _eventAggregator;
            waferConversionService = waferconversionservice;
            clusterwaferervice = _clusterwaferervice;
            m_UserAccountService = _userAccountService;
            mapService = _mapService;
            machineService = _machineService;

            waferMapManager = new WaferMapManager(_eventAggregator);

            eventAggregator.GetEvent<WaferMapBinUpdateEvent>().Subscribe(OnUpdatePickedDieColor, ThreadOption.UIThread);
            eventAggregator.GetEvent<WaferMapDieMoveDisplayEvent>().Subscribe(OnDieMoveDisplay, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineWaferMapLoadedEvent>().Subscribe(OnAutoLoadWaferMap, ThreadOption.PublisherThread);
            eventAggregator.GetEvent<BinCodeColorUpdateEvent>().Subscribe(UpdateBinCodeColorFromExternal, ThreadOption.PublisherThread);
            eventAggregator.GetEvent<PackageLoadedEvent>().Subscribe(OnPackageLoaded, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachinePurgeCompletedEvent>().Subscribe(OnPurgeCompleted, ThreadOption.UIThread);
            eventAggregator.GetEvent<EndLotCompletedEvent>().Subscribe(OnEndLotCompleted, ThreadOption.UIThread);
            eventAggregator.GetEvent<AutoCreateStripMapEvent>().Subscribe(AutoCreateStripMap, ThreadOption.UIThread);
            eventAggregator.GetEvent<MapIslandUpdateEvent>().Subscribe(OnUpdateWaferMapTypeIndex, ThreadOption.UIThread);
            eventAggregator.GetEvent<MapUpdateWithResultEvent>().Subscribe(WaferMapWithResult, ThreadOption.UIThread);
            eventAggregator.GetEvent<MapControlComboBoxEvent>().Subscribe(ComboBoxControl, ThreadOption.UIThread);

            CmdZoomIn = new DelegateCommand(OnZoomIn);
            CmdZoomOut = new DelegateCommand(OnZoomOut);
            CmdZoomReset = new DelegateCommand(OnZoomReset);

            waferMapManager.BinsChanged += this.OnBinsChanged;
            waferMapManager.BinCountersChanged += this.OnBinCountersChanged;

            InitMachineIdleUI();

            isaccessright = true;
            IsWaferMapTypeEnable = false;
            IsEnableComboBox = true;
        }

        private void OnUpdatePickedDieColor(Tuple<int, int, short> rowColBinCode)
        {
            if (IsFrozen)
            {
                IsFrozen = false;
            }
            var rowCol = new Tuple<int, int>(rowColBinCode.Item1, rowColBinCode.Item2);
            var bincode = rowColBinCode.Item3;
            var drawingRowCol = waferMapManager.GetDrawingSelectedRowCol(rowCol);
            var results = waferMapManager.EditDie(MapSource, MapEditMode.SingleSet, bincode, new Tuple<int, int>[] { drawingRowCol });

            if (results != null)
            {
                MapSource = results.Item1;
                this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_GANTRY_TABLE), (int)MessageEnum.UPDATE_SINGLE_BIN_COMPLETE);
            }
        }

        private void OnDieMoveDisplay(Tuple<int, int> rowcol)
        {
            if (IsFrozen)
            {
                IsFrozen = false;
            }

            MapSource = waferMapManager.UpdateMovingDie(rowcol);

            if (IsAutoScroll)
                AutoScrollPickedDieToCenter(rowcol.Item1, rowcol.Item2);

            ZoomedMapSource = null;
        }

        private void AutoScrollPickedDieToCenter(int row, int col)
        {
            var m_mapCol = waferMapManager.BinCodeMatrix[0].Count;
            var m_mapRow = waferMapManager.BinCodeMatrix.Count;
            int restR, restC;

            row++; col++;

            restR = m_mapRow - row;
            restC = m_mapCol - col;

            if (col < m_visibleCol)//0~visibleCol
                ScrollOffsetH = 0;
            else if (restC > m_visibleCol)//middle  visibleCol < col < m_mapCol-m_visibleCol
                ScrollOffsetH = ((float)(col - m_visibleCol / 2) / (float)m_mapCol) * ExtentW;
            else//end m_mapCol-m_visibleCol < col < m_mapCol
                ScrollOffsetH = ScrollableW;

            if (row < m_visibleRow)
                ScrollOffsetV = 0;
            else if (restR > m_visibleRow)
                ScrollOffsetV = ((float)(row - m_visibleRow / 2) / (float)m_mapRow) * ExtentH;
            else
                ScrollOffsetV = ScrollableH;
        }

        private void OnRunModeStatus(RunModeEnum runmode)
        {
            m_runMode = runmode;
            IsMapFileLoaded = (runmode == RunModeEnum.MCIDLE) ? false : IsMapFileLoaded;

            switch (runmode)
            {
                case RunModeEnum.MCINITIALIZING:
                case RunModeEnum.MCRUNNING:
                    {
                        if (IsFrozen)
                        {
                            IsFrozen = false;
                        }

                        IsEnableExtraZoom = false;
                    }
                    break;

                case RunModeEnum.MCSTOPRUN:
                    {
                        
                    }
                    break;

                default:
                    {
                        ZoomedMapSource = null;
                    }
                    break;
            }
        }

        private void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;
            m_subSecurityList = Datalist.Item2;
            int i = m_subSecurityList.FindIndex(x => x.SubPageName == SubSecurityLevelPage.Wafer_Map);
            if (i < 0) return;

            isaccessright = ((int)user.m_nAccountType < (int)m_subSecurityList[i].SecurityLevel) ? false : true;
            IsUserLeverAboveOperator = (user.m_nAccountType > (int)User.USER_TYPE.USER_OPERATOR) ? true : false;
        }

        private void OnAutoLoadWaferMap(Tuple<LoadFileInfo, int, bool> loadInfo)
        {
            string strWaferID, strFileName;

            if (loadInfo.Item3 == false)
            {
                loadFileWithResult[loadInfo.Item2 - 1] = loadInfo.Item1;

                strFileName = loadInfo.Item1.FileName;
                strWaferID = Path.GetFileNameWithoutExtension(loadInfo.Item1.FileName);
            }
            else
            {
                strFileName = GetFbmProcessFileName(InterProcessData.IPC_FBM_INPUT_CONVERTED, loadInfo.Item2);
                strWaferID = Path.GetFileNameWithoutExtension(GetFbmProcessFileName(InterProcessData.IPC_FBM_INPUT_CONVERTED, loadInfo.Item2));
            }

            var tempMapSource = waferMapManager.DrawWaferMap(strFileName);

            waferMapManager.BinCountersChanged += this.OnInitialBinCountersChanged;

            if (tempMapSource == null)
            {
                IsMapFileLoaded = false;
                MessageBoxView messagebox = new MessageBoxView("Load Strip Map failed.\nPlease verify if:" +
                    "\n1.The map file is with correct extension. " +
                    "\n2.Package Row or Column is oversize. " +
                    "\n3.Map size is not consistent with package setting." +
                    "\n4.Map Reference Pt Data is valid");
                messagebox.ShowDialog();
                return;
            }

            if (tempMapSource != null)
            {
                MapSource = tempMapSource;
                WaferID = strWaferID;
            }

            WaferMapName = waferMapManager.WaferDevice.lotid;
            WaferMapDieSize = waferMapManager.WaferDevice.devicesizeX.ToString("N4") + ',' + waferMapManager.WaferDevice.devicesizeY.ToString("N4");
            loadInfo.Item1.LoadResult = IsMapFileLoaded = tempMapSource != null ? true : false;
        }

        private string GetFbmProcessFileName(string filepath, int nIsland)
        {
            string filename = "";
            if (File.Exists(filepath))
            {
                using (StreamReader fp = new StreamReader(filepath, true))
                {
                    filename = fp.ReadToEnd();
                    fp.Close();

                    string m_stextdetail = filename.Replace("\n", "");
                    string[] m_stextline = m_stextdetail.Split('\r');

                    return m_stextline[nIsland - 1];
                }
            }

            return filename;
        }

        private void OnInitialBinCountersChanged(SortedList<short, int> binCounters)
        {
            ObservableCollection<BinCodeDatas> bccs = BinCodeDataGridList;
            ObservableCollection<BinCounterDatas> binCounterData = new ObservableCollection<BinCounterDatas>();

            foreach (var bcc in bccs)
            {
                bcc.InitialBinCounter = binCounters[short.Parse(bcc.BinCode)];
                binCounterData.Add(new BinCounterDatas()
                {
                    InitialBinCounter = bcc.InitialBinCounter,
                    BinCode = bcc.BinCode
                });
            }

            InitialBinCounterData = binCounterData;
            waferMapManager.BinCountersChanged -= this.OnInitialBinCountersChanged;
        }

        private void UpdateBinCodeColorFromExternal(List<Tuple<short, Color>> ColorList)
        {
            if (waferMapManager.PickBinCodeList == null)
            {
                var pickBinCodes = new Dictionary<short, Tuple<BinCodeColor, BitVector32, bool>>();

                foreach (var color in ColorList)
                {
                    pickBinCodes.Add(color.Item1, new Tuple<BinCodeColor, BitVector32, bool>(new BinCodeColor(color.Item2, color.Item1, 0), new BitVector32(), false));
                }

                waferMapManager.PickBinCodeList = waferMapManager.UpdateBinsFlags(pickBinCodes);
                return;
            }
            //just update color for existing running bincode, counter data
            var pickBinCodes1 = new Dictionary<short, Tuple<BinCodeColor, BitVector32, bool>>();

            foreach (var bincode in waferMapManager.PickBinCodeList)
            {
                var bincolor = ColorList[bincode.Key];
                var bindata = new BinCodeColor(bincolor.Item2, bincode.Key, 0);
                pickBinCodes1.Add(bincode.Key, new Tuple<BinCodeColor, BitVector32, bool>(bindata, bincode.Value.Item2, bincode.Value.Item3));
            }

            waferMapManager.PickBinCodeList = pickBinCodes1;
            waferMapManager.UpdateBinCounter();
        }

        private void OnPackageLoaded(object loadedPackageObj)
        {
            var _loadedPackage = loadedPackageObj as PackageData;
            loadedPackage = GetLoadedPackageData(_loadedPackage) as PackageData;

            if (PackageLoadedName != loadedPackage.Name)
            {
                IsMapFileLoaded = false;
            }

            if (!RunTimeData.IsLotOpened())
            {
                IsMapFileLoaded = false;
            }

            PackageLoadedName = loadedPackage.Name;
            OnSelectPackage(loadedPackage);
        }

        private object GetLoadedPackageData(PackageData packagedata)
        {
            PackageData loadPackageData = packagedata;
            return (object)loadPackageData;
        }

        private void OnSelectPackage(object packageObj)
        {
            var loadedPackage = packageObj as PackageData;
            PackageLoadedName = loadedPackage.Name;

            loadFileWithResult = new LoadFileInfo[loadedPackage.PackageInfo.NumOfIsland];

            IsWaferMapTypeEnable = loadedPackage.PackageInfo.NumOfIsland > 0 ? true : false;
            UpdateWaferMaptype(loadedPackage.PackageInfo.NumOfIsland);

            if (!IsMapFileLoaded)
            {
                waferMapManager.OnPackageUpdate(loadedPackage);
            }

            if (!IsMapFileLoaded)
            {
                MapSource = waferMapManager.DrawWaferMap() ?? MapSource;

                UpdateScaleAxes(waferMapManager.GetScaleNumbersTuple());

                WaferMapName = string.Empty;
                WaferMapDieSize = string.Empty;
            }
        }

        public void UpdateWaferMaptype(int island)
        {
            if (island <= 0)
                return;

            List<string> maplist = new List<string>();

            for (int i = 0; i < island; i++)
            {
                maplist.Add("Island " + (i + 1));
            }

            WaferMapTypeList = new ObservableCollection<string>(maplist);
            WaferMapTypeIndex = 0;
        }

        private void CreateMap(int nModule)
        {
            if (loadedPackage == null)
            {
                return;
            }

            if (loadedPackage.PackageInfo.PackageName == null)
            {
                return;
            }

            waferMapManager.OnPackageUpdate(loadedPackage);

            MapSource = waferMapManager.DrawWaferMap();
            UpdateScaleAxes(waferMapManager.GetScaleNumbersTuple());
            WaferMapName = string.Empty;
            WaferMapDieSize = string.Empty;
        }

        private void UpdateScaleAxes(Tuple<List<ScaleNumber>, List<ScaleNumber>> scaleNumberLists)
        {
            HorizontalScaleNumber = new ObservableCollection<ScaleNumber>(scaleNumberLists.Item1);
            VerticalScaleNumber = new ObservableCollection<ScaleNumber>(scaleNumberLists.Item2);
        }

        private void OnPurgeCompleted(string str)
        {
            IsMapFileLoaded = false;
        }

        private void OnEndLotCompleted(bool bSoftLotEnd)
        {
            IsMapFileLoaded = bSoftLotEnd ? IsMapFileLoaded : false;
        }

        private void OnZoomIn()
        {
            MapScaleTransform(true);
        }

        private void OnZoomOut()
        {
            MapScaleTransform(false);
        }

        private void MapScaleTransform(bool zoomin)
        {
            if (zoomin)
            {
                ImgScaleX += m_orgScale[0];
                ImgScaleY += m_orgScale[1];
                IsEnableZoomIn = waferMapManager.IsWithinZoomScale(ImgScaleX, ImgScaleY, m_orgScale, true);
                
                if (!IsEnableZoomOut)
                    IsEnableZoomOut = true;
            }
            else
            {
                ImgScaleX -= m_orgScale[0];
                ImgScaleY -= m_orgScale[1];
                IsEnableZoomOut = waferMapManager.IsWithinZoomScale(ImgScaleX, ImgScaleY, m_orgScale, false);
                
                if (!IsEnableZoomIn)
                    IsEnableZoomIn = true;
            }
        }

        private void OnZoomReset()
        {
            ResetMapScale();
        }

        private void ResetMapScale()
        {
            ImgScaleX = m_orgScale[0];
            ImgScaleY = m_orgScale[1];

            IsEnableZoomIn = true;
            IsEnableZoomOut = false;
        }

        private void OnBinsChanged()
        {
            var showBins = waferMapManager.PickBinCodeList.Where(x => x.Value.Item3 == true);
            ObservableCollection<BinCodeDatas> bccs = new ObservableCollection<BinCodeDatas>();
            foreach (var showBin in showBins)
            {
                bccs.Add(new BinCodeDatas()
                {
                    BinColor = new SolidColorBrush(showBin.Value.Item1.BinColor),
                    BinCode = ((int)(showBin.Key)).ToString(),
                    BinCounter = 0,
                    IsPick = showBin.Value.Item1.IsPick//nowhere to assign value to. diff?? showBin.value.item3?
                });
            }

            BinCodeDataGridList = bccs;
            UpdateInitialBinCounter();
        }

        private void UpdateInitialBinCounter()
        {
            ObservableCollection<BinCodeDatas> bccs = BinCodeDataGridList;

            if (InitialBinCounterData == null)
                return;

            if (InitialBinCounterData.Count == 0)
                return;

            foreach (var bcc in bccs)
            {
                foreach (var bincounter in InitialBinCounterData)
                {
                    if (bcc.BinCode == bincounter.BinCode)
                        bcc.InitialBinCounter = bincounter.InitialBinCounter;
                }
            }
        }

        private void OnBinCountersChanged(SortedList<short, int> binCounters)
        {
            ObservableCollection<BinCodeDatas> bccs = BinCodeDataGridList;

            foreach (var bcc in bccs)
            {
                bcc.BinCounter = binCounters[short.Parse(bcc.BinCode)];
            }
        }

        private void InitMachineIdleUI()
        {
            IsAutoScroll = true;
            IsEnableZoomIn = true;
            IsEnableZoomOut = false;
        }

        private void UpdateToolTipLocBool()
        {
            Point mapCenter = GetCurrentZoomMapCenter(m_orgScale);

            //TopLeft, TopRight, BottomLeft, BottomRight
            bool[] tooltiploc = new bool[4];

            if (MousePosition[0] < mapCenter.X && MousePosition[1] < mapCenter.Y) //TopLeft
                tooltiploc[0] = true;
            else if (MousePosition[0] > mapCenter.X && MousePosition[1] < mapCenter.Y) //TopRight
                tooltiploc[1] = true;
            else if (MousePosition[0] < mapCenter.X && MousePosition[1] > mapCenter.Y) //BottomLeft
                tooltiploc[2] = true;
            else if (MousePosition[0] > mapCenter.X && MousePosition[1] > mapCenter.Y) //BottomRight
                tooltiploc[3] = true;

            ToolTipBool = tooltiploc;
        }

        private Point GetCurrentZoomMapCenter(double[] zoomScale)
        {
            double centerPointY, startPointY, endPointY, centerPointX, startPointX, endPointX;
            double StartMapViewCenterY = MapSize.Height * (zoomScale[1] / ImgScaleY) / 2;
            double EndMapViewCenterY = MapSize.Height - MapSize.Height * (zoomScale[1] / ImgScaleY) / 2;
            double StartMapViewCenterX = MapSize.Width * (zoomScale[0] / ImgScaleX) / 2;
            double EndMapViewCenterX = MapSize.Width - MapSize.Width * (zoomScale[0] / ImgScaleX) / 2;
            Point mapCenter;

            if (ScrollableH != 0 && ScrollableW != 0)
            {
                centerPointY = StartMapViewCenterY + ScrollPositionV / ScrollableH * (EndMapViewCenterY - StartMapViewCenterY);
                endPointY = centerPointY + MapSize.Height * (zoomScale[1] / ImgScaleY) / 2;
                startPointY = centerPointY - MapSize.Height * (zoomScale[1] / ImgScaleY) / 2;

                centerPointX = StartMapViewCenterX + ScrollPositionH / ScrollableW * (EndMapViewCenterX - StartMapViewCenterX);
                endPointX = centerPointX + MapSize.Width * (zoomScale[0] / ImgScaleX) / 2;
                startPointX = centerPointX - MapSize.Width * (zoomScale[0] / ImgScaleX) / 2;
                return mapCenter = new Point(centerPointX, centerPointY);
            }
            else
                return mapCenter = new Point(EndMapViewCenterX, EndMapViewCenterY);
        }

        private void resetZoomedData()
        {
            ZoomedRect = new Rect();

            if (SelectedRowList != null)
                SelectedRowList.Clear();

            if (SelectedColList != null)
                SelectedColList.Clear();

            IsFrozen = false;
            IsEnableExtraZoom = false;
            ZoomedMapSource = null;
        }

        private void SetMapImgScale()
        {
            if (ViewportH != 0 && ViewportW != 0 && MapSize.Width != 0 && MapSize.Height != 0)
            {
                m_orgScale[0] = ViewportW / MapSize.Width;
                m_orgScale[1] = ViewportH / MapSize.Height;
                ImgScaleX = m_orgScale[0];
                ImgScaleY = m_orgScale[1];
                IsEnableZoomIn = true;
                IsEnableZoomOut = false;
            }
        }

        private void AutoCreateStripMap(int Info)
        {
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

            int NumberIsland = loadedPackage.PackageInfo.NumOfIsland;

            for (int i = 1; i <= NumberIsland; i++)
            {
                CreateMap(Info);
                MapSource = waferMapManager.EditAllDie(waferMapManager.NullBinCode);

                int lProcessedStripCount = runtimeIni.GetInteger(IniConstData.CONVEYOR_AWA_SECTION_NAME, "Processed Strip Count", 0);
                string BarcodeID = runtimeIni.GetString(IniConstData.BARCODE_SECTION_NAME, IniConstData.BARCODE_ID, "");
                string Path = MapDataConstant.USER_WAFER_MAP_PATH;
                string filePath = Path + "\\" + BarcodeID + "_" + lProcessedStripCount + "_" + i + ".fbm";

                waferMapManager.SaveMap(filePath);

                this.eventAggregator.GetEvent<AutoLoadStripMapEvent>().Publish(i);

                Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
            }
        }

        private void OnUpdateWaferMapTypeIndex(int nIsland)
        {
            WaferMapTypeIndex = nIsland;

            this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_GANTRY_TABLE), (int)MessageEnum.UPDATE_MAP_ISLAND_COMPLETE);
        }

        private void WaferMapWithResult(bool bMapWithResult)
        {
            IsMapFileWithResultLoaded = bMapWithResult;

            if (bMapWithResult == false)
                IsMapFileLoaded = bMapWithResult;
        }

        private void ComboBoxControl(bool bEnable)
        {
            IsEnableComboBox = bEnable;
        }
    }
}
