namespace MitLib.Modules.Wafer.ViewModels
{
    using Helpers;
    using Interfaces;
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Enums.WaferMap;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.PackageDatas;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.DataConversion;
    using MitLib.Modules.Wafer.Data;
    using MitLib.Modules.Wafer.MapManager;
    using MitLib.Modules.WaferMap.Interfaces;
    using MitLib.Utility;
    using MitLib.Utility.DisplayControl;
    using MitLib.Utility.IniFiles;
    using Properties;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Linq;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Input;
    using System.Windows.Media;
    using WaferMap.Conversion;
    using System.Collections.Specialized;
    using System.IO;
    using MitLib.Modules.UserAccount.Interfaces;
    using MitLib.Modules.WaferMap.Data;

    [Export]
    public class RecipeWaferMapViewModel : WaferMapVMBase, IActiveAware
    {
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

                CreateMap(value);
            }
        }

        #region Fields & Constant

        #region Private Fields
        private readonly IUserAccountService m_UserAccountService;

        /// <summary>
        /// Region manager
        /// </summary>
        private readonly IRegionManager regionManager;

        /// <summary>
        /// Wafer Conversion Service
        /// </summary>
        private readonly IWaferFactoryService waferConversionService;

        /// <summary>
        /// Map Service
        /// </summary>
        private readonly IWaferMapService mapService;

        /// <summary>
        /// Event Aggregator
        /// </summary>
        private readonly IEventAggregator eventAggregator;

        /// <summary>
        /// Map scale
        /// </summary>
        private double[] m_orgScale = new double[2];

        ///// <summary>
        ///// Map data helper
        ///// </summary>
        //private WaferMapDataHelper m_mapDataHelper = new WaferMapDataHelper();
        ///// <summary>
        ///// Map info helper
        ///// </summary>
        //private WaferMapInfoHelper m_mapInfoHelper = new WaferMapInfoHelper();

        private IWaferMapManager waferMapManager;

        /// <summary>
        /// Wafer map common function class
        /// </summary>
        private WaferMapVMBase m_vmCommon = new WaferMapVMBase();

        private bool m_isActive;
        ///// <summary>
        ///// Zero based die info
        ///// </summary>
        //private bool m_bZeroBasedDieInfo;
        /// <summary>
        /// default map
        /// </summary>
        //private DefaultMap m_defaultMap;
        ///// <summary>
        ///// Bin Color tuple
        ///// </summary>
        //private List<Tuple<string, SolidColorBrush>> BinCodeColorTuple;
        ///// <summary>
        ///// Selected Die
        ///// </summary>
        //private DieBinInfo m_selectedDieToMove;

        private BinCodeColor selectedBinCodeColor;

        private bool isMap2ndClick = false;

        private List<Tuple<int, int>> startEndRowCols;

        /// <summary>
        /// loadedPkg
        /// </summary>
        private PackageData loadedPkg;

        #endregion Private Fields

        #endregion Fields & Constant

        [ImportingConstructor]
        public RecipeWaferMapViewModel(IRegionManager _regionManager, IEventAggregator _eventAggregator,
            IWaferMapService _service,
            IUserAccountService _userAccountService,
            IWaferFactoryService waferconversionservice)
        {
            waferMapManager = new WaferMapManager(_eventAggregator);

            eventAggregator = _eventAggregator;
            m_UserAccountService = _userAccountService;
            mapService = _service;
            waferConversionService = waferconversionservice;
            regionManager = _regionManager;

            waferMapManager.BinsChanged += this.OnBinsChanged;
            waferMapManager.BinCountersChanged += this.OnBinCountersChanged;

            IsPackageManagement = true;
            IsAbleToEditMap = true;
            AssignEvent(true);
            InitializeUI();
            UpdateWaferMaptype();

            IsWaferMapTypeEnable = true;
        }

        #region Public Properties

        public bool IsActive
        {
            get { return m_isActive; }
            set
            {
                m_isActive = value;
                if (!m_isActive)
                {
                    MapEditMode = MapEditMode.None;
                }
                //if (m_isActive)
                //{
                //    IsASCII = true;
                //    IsDecimal = false;
                //    SelectedMapOrigin = 0;
                //    m_mapDataHelper.OversizeNotification();
                //}
                //else
                //{
                //    RemoveEvents();
                //}
            }
        }

        public bool IsRuntimeOptionalFeature
        {
            get { return GetValue(() => IsRuntimeOptionalFeature); }
            set { SetValue(() => IsRuntimeOptionalFeature, value); }
        }

        public bool IsAdvancedMapping
        {
            get { return GetValue(() => IsAdvancedMapping); }
            set { SetValue(() => IsAdvancedMapping, value); }
        }

        public bool IsEnabledAdvanceMapping
        {
            get { return GetValue(() => IsEnabledAdvanceMapping); }
            set
            {
                SetValue(() => IsEnabledAdvanceMapping, value);
                if (!IsEnabledAdvanceMapping)
                {
                    ResetMapEditMode(); //07Nov18 Advanced Mappping Algo Changes, Reset all set button when advancedmapping is disable
                }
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

        public string HeaderInfo
        {
            get { return Resources.TabHeaderWaferInfo; }
        }

        /// <summary>
        /// Get and set MapOriginList
        /// </summary>
        public ObservableCollection<int> MapOriginList
        {
            get { return GetValue(() => MapOriginList); }
            set { SetValue(() => MapOriginList, value); }
        }

        /// <summary>
        /// Get and set SelectedMapOrigin
        /// </summary>
        public int SelectedMapOrigin
        {
            get { return GetValue(() => SelectedMapOrigin); }
            set { SetValue(() => SelectedMapOrigin, value); }
        }

        public string WaferID
        {
            get { return GetValue(() => WaferID); }
            set { SetValue(() => WaferID, value); }
        }

        public string WaferTableStatus
        {
            get { return GetValue(() => WaferTableStatus); }
            set { SetValue(() => WaferTableStatus, value); }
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
                //IsEnabledToolTip = m_mapDataHelper.VerifyToolTip(MousePosition);
                IsEnabledToolTip = waferMapManager.ValidatePosition(MousePosition);

                if (IsEnableExtraZoom && !IsFrozen)
                {
                    //ZoomedRect = m_mapDataHelper.Cal5x5Rectangle(MousePosition, ZoomedImageWidth, ZoomedImageHeight, ZoomedImageSize);
                    //m_mapDataHelper.DrawZoomedImg(ZoomedRect);
                    waferMapManager.ZoomedRectangleCenter = MousePosition;
                    ZoomedMapSource = waferMapManager.DrawZoomedMap(MapSource);
                }

                //DieBinInfo binInfo = m_mapDataHelper.GetDieInfoNDrawSubMap(value);
                //ToolTipContent = m_vmCommon.SetDieInfoToDisplay(binInfo, m_bZeroBasedDieInfo, IsASCII);
                if (IsEnabledToolTip)
                {
                    ToolTipContent = waferMapManager.GenerateToolTipContent(MousePosition, MapType.MainMap);
                }
            }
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

        public Rect MapImageTargetRectangle
        {
            get { return GetValue(() => MapImageTargetRectangle); }
            set { SetValue(() => MapImageTargetRectangle, value); }
        }

        public bool[] ToolTipBool
        {
            get { return GetValue(() => ToolTipBool); }
            set { SetValue(() => ToolTipBool, value); }
        }

        public double ToolTipOffset
        {
            get { return GetValue(() => ToolTipOffset); }
            set { SetValue(() => ToolTipOffset, value); }
        }

        public string ToolTipContent
        {
            get { return GetValue(() => ToolTipContent); }
            set { SetValue(() => ToolTipContent, value); }
        }

        public bool IsEnabledToolTip
        {
            get { return GetValue(() => IsEnabledToolTip); }
            set { SetValue(() => IsEnabledToolTip, value); }
        }

        public ImageSource MapSource
        {
            get { return GetValue(() => MapSource); }
            set { SetValue(() => MapSource, value); }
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
                    //m_mapDataHelper.SetActualDieSize(MapSize);
                    //m_mapDataHelper.UpdateZoomedImageData();
                    //waferMapManager.MapSize = MapSize;
                    SetMapImgScale();
                }
            }
        }

        public int NotchOrientation
        {
            get { return GetValue(() => NotchOrientation); }
            set { SetValue(() => NotchOrientation, value); }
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
                    SquareMapSize = Math.Min(MapPanelHeight, MapPanelWidth);
            }
        }

        public double MapPanelHeight
        {
            get { return GetValue(() => MapPanelHeight); }
            set
            {
                SetValue(() => MapPanelHeight, value);

                if (MapPanelHeight != 0 && MapPanelWidth != 0)
                    SquareMapSize = Math.Min(MapPanelHeight, MapPanelWidth);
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

        public double ImgScaleX
        {
            get { return GetValue(() => ImgScaleX); }
            set { SetValue(() => ImgScaleX, value); }
        }

        public double ImgScaleY
        {
            get { return GetValue(() => ImgScaleY); }
            set { SetValue(() => ImgScaleY, value); }
        }
        public ICommand CmdLoadPage { get; set; }

        public ICommand CmdUnloadPage { get; set; }
        /// <summary>
        /// Gets or sets the Exit command.
        /// </summary>
        public ICommand cmdExit { get; set; }

        /// <summary>
        /// Gets or sets the create full map command.
        /// </summary>
        public ICommand cmdFullMap { get; set; }

        public ICommand cmdClickMap { get; set; }

        /// <summary>
        /// Gets or sets the create empty map command.
        /// </summary>
        public ICommand cmdEmptyMap { get; set; }

        public ICommand cmdGroupSet { get; set; }

        public ICommand cmdLastUnitSet { get; set; }

        public ICommand cmdSingleUnitSet { get; set; }

        /// <summary>
        /// Gets or sets the load map command.
        /// </summary>
        public ICommand cmdLoadMap { get; set; }

        /// <summary>
        /// Gets or sets the save map command.
        /// </summary>
        public ICommand cmdSaveMap { get; set; }

        public ICommand CmdZoomIn { get; set; }

        public ICommand CmdZoomReset { get; set; }

        public ICommand CmdZoomOut { get; set; }

        public ObservableCollection<BinCodeDatas> BinCodeDataGridList
        {
            get { return GetValue(() => BinCodeDataGridList); }
            set { SetValue(() => BinCodeDataGridList, value, false); }
        }

        public DataGridRow SelectedRow
        {
            get { return GetValue(() => SelectedRow); }
            set
            {
                if (value != null)
                {
                    //BinCodeColor item = (BinCodeColor)value.DataContext;
                    BinCodeDatas selectedObject = (BinCodeDatas)value.DataContext;
                    selectedBinCodeColor = new BinCodeColor(selectedObject.BinColor.Color, short.Parse(selectedObject.BinCode), selectedObject.BinCounter);
                    //m_mapDataHelper.SelectedBinColor = item;
                    //if (IsChangeBinCodeColor)
                    //{
                    //    var bincodeMap = BinCodeMap;
                    //    m_vmCommon.UpdateBincodeColor(item, ref m_mapDataHelper, bincodeMap);
                    //}
                }
                SetValue(() => SelectedRow, value);
            }
        }

        public GroupSetMode GroupSetText
        {
            get { return GetValue(() => GroupSetText); }
            set { SetValue(() => GroupSetText, value); }
        }

        public LastUnitSetMode LastUnitSetText
        {
            get { return GetValue(() => LastUnitSetText); }
            set { SetValue(() => LastUnitSetText, value); }
        }

        public SingleUnitSetMode SingleUnitSetText
        {
            get { return GetValue(() => SingleUnitSetText); }
            set { SetValue(() => SingleUnitSetText, value); }
        }

        public bool EnableSingle
        {
            get { return GetValue(() => EnableSingle); }
            set { SetValue(() => EnableSingle, value); }
        }

        public bool EnableGroup
        {
            get { return GetValue(() => EnableGroup); }
            set { SetValue(() => EnableGroup, value); }
        }

        public bool EnableLastUnit
        {
            get { return GetValue(() => EnableLastUnit); }
            set { SetValue(() => EnableLastUnit, value); }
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

        public bool IsRuntimeFeature
        {
            get { return GetValue(() => IsRuntimeFeature); }
            set { SetValue(() => IsRuntimeFeature, value); }
        }

        public bool IsPackageManagement //12Nov18 Hide Save / Load Button in Datalog Wafer Map
        {
            get { return GetValue(() => IsPackageManagement); }
            set { SetValue(() => IsPackageManagement, value);
            IsVisibleExtraZoom = !value;
            }
        }
        public bool IsVisibleExtraZoom
        {
            get { return GetValue(() => IsVisibleExtraZoom); }
            set
            {
                SetValue(() => IsVisibleExtraZoom, value);
            }
        }
        public bool IsEnableExtraZoom
        {
            get { return GetValue(() => IsEnableExtraZoom); }
            set { SetValue(() => IsEnableExtraZoom, value); }
        }

        public Rect ZoomedRect
        {
            get { return GetValue(() => ZoomedRect); }
            set { SetValue(() => ZoomedRect, value); }
        }

        public ImageSource ZoomedMapSource
        {
            get { return GetValue(() => ZoomedMapSource); }
            set { SetValue(() => ZoomedMapSource, value); }
        }

        public double[] ZoomedMousePosition
        {
            get { return GetValue(() => ZoomedMousePosition); }
            set
            {
                if (value == null)
                    return;
                SetValue(() => ZoomedMousePosition, value);
                ZoomedToolTipPosition = ZoomedMousePosition;
                if (IsFrozen && ZoomedMapSource != null)
                {
                    //m_selectedDieToMove = m_mapDataHelper.GetDieInfoInfromZoomedMap(value, SelectedRowList, SelectedColList, ZoomedImageSize);
                    //ToolTipContent = m_vmCommon.SetDieInfoToDisplay(m_selectedDieToMove, m_bZeroBasedDieInfo, IsASCII);
                }
            }
        }

        public double[] ZoomedToolTipPosition
        {
            get { return GetValue(() => ZoomedToolTipPosition); }
            set
            {
                if (value == null)
                    return;
                ZoomedImageTargetRectangle = new Rect(value[0], value[1], 1, 1);
                double tooltipX, tooltipY;
                tooltipY = 0;
                tooltipX = -170;
                double[] tooltipnewpos = { tooltipX, tooltipY };
                SetValue(() => ZoomedToolTipPosition, tooltipnewpos);
            }
        }

        public Rect ZoomedImageTargetRectangle
        {
            get { return GetValue(() => ZoomedImageTargetRectangle); }
            set { SetValue(() => ZoomedImageTargetRectangle, value); }
        }

        public double ZoomedImageWidth
        {
            get { return GetValue(() => ZoomedImageWidth); }
            set
            {
                SetValue(() => ZoomedImageWidth, value);
            }
        }

        public double ZoomedImageHeight
        {
            get { return GetValue(() => ZoomedImageHeight); }
            set
            {
                SetValue(() => ZoomedImageHeight, value);
            }
        }

        public Size ZoomedImageSize
        {
            get { return GetValue(() => ZoomedImageSize); }
            set
            {
                SetValue(() => ZoomedImageSize, value);
            }
        }

        public bool IsAbleToEditMap
        {
            get { return GetValue(() => IsAbleToEditMap); }
            set { SetValue(() => IsAbleToEditMap, value); }
        }

        public bool IsFrozen
        {
            get { return GetValue(() => IsFrozen); }
            set { SetValue(() => IsFrozen, value); }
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
            set { SetValue(() => ScrollPositionV, value); }
        }

        public double ScrollPositionH
        {
            get { return GetValue(() => ScrollPositionH); }
            set { SetValue(() => ScrollPositionH, value); }
        }

        //public int mapRotateDegree
        //{
        //    get { return GetValue(() => mapRotateDegree); }
        //    set { SetValue(() => mapRotateDegree, value); }
        //}

        public bool IsIdleMode
        {
            get { return GetValue(() => IsIdleMode); }
            set
            {
                SetValue(() => IsIdleMode, value);
            }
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

        public MapEditMode MapEditMode
        {
            get { return GetValue(() => MapEditMode); }
            set { SetValue(() => MapEditMode, value); }
        }

        public bool IsDataLogModule
        {
            get { return GetValue(() => IsDataLogModule); }
            set { SetValue(() => IsDataLogModule, value); }
        }

        public bool IsWaferMapTypeEnable
        {
            get { return GetValue(() => IsWaferMapTypeEnable); }
            set { SetValue(() => IsWaferMapTypeEnable, value); }
        }

        #endregion Public Properties

        #region Private Methods

        private void AssignEvent(bool isUnsubscribable)
        {
            if (isUnsubscribable)
            {
                eventAggregator.GetEvent<InitializationDoneEvent>().Subscribe(OnInitializationDone, ThreadOption.UIThread);
                eventAggregator.GetEvent<BinCodeColorUpdateEvent>().Subscribe(UpdateBinCodeColorFromExternal, ThreadOption.PublisherThread);
                eventAggregator.GetEvent<SelectedPackageEditRequestEvent>().Subscribe(OnSelectedPackageEditRequest, ThreadOption.UIThread);
                eventAggregator.GetEvent<PkgDataCreateDefaultMapEvent>().Subscribe(CreateDefaultMap, ThreadOption.UIThread);
            }
        }

        /// <summary>
        /// Remove events from aggregator
        /// </summary>
        private void RemoveEvents()
        {
            eventAggregator.GetEvent<BinCodeColorUpdateEvent>().Unsubscribe(UpdateBinCodeColorFromExternal);
        }

        private void OnSelectedPackageEditRequest(object selectedPackageObj)
        {
            loadedPkg = selectedPackageObj as PackageData;

            CreateMap(WaferMapTypeIndex);
            
            MapSource = waferMapManager.DrawWaferMap();
            UpdateScaleAxes(waferMapManager.GetScaleNumbersTuple());
            WaferMapName = string.Empty;
            WaferMapDieSize = string.Empty;
            IsEnableZoomIn = true;
        }

        /// <summary>
        /// The OnMapScaleTransform
        /// </summary>
        /// <param name="zoomin">The <see cref="bool"/></param>
        private void OnMapScaleTransform(bool zoomin)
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

        ///// <summary>
        ///// The ReadConfig
        ///// </summary>
        //private void ReadConfig()
        //{
        //    IniFile confinifile = new IniFile(IniConstData.GUIWPF_INI);
        //    m_bZeroBasedDieInfo = confinifile.GetBoolW("Wafer Map", "Zero Based Die Info", "TRUE");
        //}
        /// <summary>
        /// Initialize UI
        /// </summary>
        private void InitializeUI()
        {
            cmdFullMap = new DelegateCommand(OnFullMap);
            cmdEmptyMap = new DelegateCommand(OnEmptyMap);
            cmdGroupSet = new DelegateCommand(OnGroupSet);
            cmdLastUnitSet = new DelegateCommand(OnLastUnitSet);
            cmdSingleUnitSet = new DelegateCommand(OnSingleUnitSet);
            cmdLoadMap = new DelegateCommand(OnLoadMap);
            cmdSaveMap = new DelegateCommand(OnSaveMap);
            CmdZoomIn = new DelegateCommand(OnZoomIn);
            CmdZoomReset = new DelegateCommand(OnZoomReset);
            CmdZoomOut = new DelegateCommand(OnZoomOut);
            cmdClickMap = new DelegateCommand(OnClickMap);
            cmdExit = new DelegateCommand(OnExit);
            CmdLoadPage = new DelegateCommand(OnLoadPage);
            CmdUnloadPage = new DelegateCommand(OnUnloadPage);

            //Init UI
            EnableSingle = EnableLastUnit = EnableGroup = true;
            //IsASCII = true;
            //IsDecimal = false;
            UpdateMapOriginCombo();
            IsEnableZoomIn = true;
            IsEnableZoomOut = false;
            IsRuntimeOptionalFeature = true;
            IsAdvancedMapping = true;
            IsRuntimeFeature = false;
            IsIdleMode = true;
        }

        public void UpdateWaferMaptype()
        {
            List<string> maplist = new List<string>();

            maplist.Add("Input");
            maplist.Add("Reject");
            maplist.Add("Output");
            
            WaferMapTypeList = new ObservableCollection<string>(maplist);
            WaferMapTypeIndex = 0;
        }

        /// <summary>
        /// Set map scaling ratio based on the original image size and UI component size.
        /// </summary>
        private void SetMapImgScale()
        {
            if (ViewportH != 0 && ViewportW != 0 && MapSize.Width != 0 && MapSize.Height != 0)
            {
                m_orgScale[0] = ViewportW / MapSize.Width;
                m_orgScale[1] = ViewportH / MapSize.Height;
                ImgScaleX = m_orgScale[0];
                ImgScaleY = m_orgScale[1];
            }
        }

        private void UpdateScaleAxes(Tuple<List<ScaleNumber>, List<ScaleNumber>> scaleNumberLists)
        {
            HorizontalScaleNumber = new ObservableCollection<ScaleNumber>(scaleNumberLists.Item1);
            VerticalScaleNumber = new ObservableCollection<ScaleNumber>(scaleNumberLists.Item2);
        }

        /// <summary>
        /// The SetMapEditMode
        /// </summary>
        private void SetMapEditMode()
        {
            if (SingleUnitSetText == SingleUnitSetMode.Set)
                MapEditMode = MapEditMode.SingleSet;
            //else if (SingleUnitSetText == SingleUnitSetMode.Reset)
            //    m_mapDataHelper.EditMode = MapEditMode.SingleReset;
            else if (GroupSetText == GroupSetMode.Set)
                MapEditMode = MapEditMode.GroupSet;
            //else if (GroupSetText == GroupSetMode.Reset)
            //    m_mapDataHelper.EditMode = MapEditMode.GroupReset;
            else if (LastUnitSetText == LastUnitSetMode.Set)
                MapEditMode = MapEditMode.LastUnitSet;
            //else if (LastUnitSetText == LastUnitSetMode.Reset)
            //    m_mapDataHelper.EditMode = MapEditMode.LastUnitReset;
            else
                MapEditMode = MapEditMode.None;
        }

        /// <summary>
        /// The SetEditEnable
        /// </summary>
        /// <param name="isEditEnable">The <see cref="bool"/></param>
        private void SetEditEnable(bool isEditEnable = true)
        {
            if (isEditEnable && IsEnabledAdvanceMapping)
            {
                EnableGroup = (SingleUnitSetText == SingleUnitSetMode.Disable && LastUnitSetText == LastUnitSetMode.Disable) ? true : false;
                EnableSingle = (GroupSetText == GroupSetMode.Disable && LastUnitSetText == LastUnitSetMode.Disable) ? true : false;
                EnableLastUnit = (GroupSetText == GroupSetMode.Disable && SingleUnitSetText == SingleUnitSetMode.Disable) ? true : false;
            }
            else
                EnableGroup = EnableSingle = EnableLastUnit = false;
        }

        /// <summary>
        /// Rest Map Edit mode
        /// </summary>
        private void ResetMapEditMode()
        {
            SingleUnitSetText = SingleUnitSetMode.Disable;
            GroupSetText = GroupSetMode.Disable;
            LastUnitSetText = LastUnitSetMode.Disable;

            SetMapEditMode();
        }

        private void ClickToEditMap(MapEditMode mapEditMode, Tuple<int, int>[] drawingRowCols)
        {
            bool bOverwriterejectcode = false;
            if (selectedBinCodeColor == null)
            {
                Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                MessageBoxView messageBox = new MessageBoxView("No BinCode is Selected! Please Select Bin Code From the Table!");
                messageBox.ShowDialog();
                return;
            }
            var ispick = waferMapManager.PickBinCodeList[selectedBinCodeColor.BinCode].Item2;

            if ((ispick[0x01] == true) || (ispick[0x02] == true))
            {
                //Note: Do not delete!!!!! if need, putback for user account checking
                //if (!m_UserAccountService.IsUserAccountLoginOK())
                //{
                //    string msg = "Did not have authorization to select Pick Bin to edit map!\n Please select other bin to edit!";
                //    MessageBoxView msgbox = new MessageBoxView(msg);
                //    msgbox.ShowDialog();
                //    return;
                //}
                //else
                //{
                    bOverwriterejectcode = true;
                //}
            }

            IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
            Tuple<int, int> nRowColOffset = new Tuple<int, int>(configIni.GetInteger("Wafer Table", "Target Die Allowable Outside Wafer Row / Col", 0, false),
                                                                configIni.GetInteger("Wafer Table", "Target Die Allowable Outside Wafer Row / Col", 0, false));

            for (int i = 0; i < drawingRowCols.Length; ++i)
            {
                drawingRowCols[i] = new Tuple<int, int>(drawingRowCols[i].Item1 - nRowColOffset.Item1, drawingRowCols[i].Item2 - nRowColOffset.Item2);
            }

            var results = waferMapManager.EditDie(MapSource, mapEditMode, selectedBinCodeColor.BinCode, drawingRowCols, bOverwriterejectcode);
            if (results != null)
            {
                MapSource = results.Item1;
            }
            else
            {
                string strmsg = "";
                if (!bOverwriterejectcode)
                {
                    Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                    strmsg = String.Format("Cannot overwrite the Reject bin at wafer map with selected reject bincode!/n Can overwrite with selected pick bincode!");
                    MessageBoxView messageBox = new MessageBoxView(strmsg);
                    messageBox.ShowDialog();
                }
            }
        }

        private void OnClickMap()
        {
            if (IsEnabledAdvanceMapping)
            {
                switch (MapEditMode)
                {
                    case MapEditMode.SingleSet:
                        {
                            if (!waferMapManager.ValidatePosition(MousePosition))
                            {
                                MessageBoxView msgBox = new MessageBoxView("Please select valid position to edit!");
                                msgBox.ShowDialog();
                                return;
                            }

                            using (new WaitCursor())
                            {
                                Tuple<int, int> drawingRowCol = waferMapManager.GetDrawingSelectedRowCol(MousePosition, MapType.MainMap);
                                ClickToEditMap(MapEditMode, new Tuple<int, int>[] { drawingRowCol });
                            }
                        }
                        break;

                    case MapEditMode.GroupSet:
                        {
                            if (!waferMapManager.ValidatePosition(MousePosition))
                            {
                                MessageBoxView msgBox = new MessageBoxView("Please select valid position to edit!");
                                msgBox.ShowDialog();
                                isMap2ndClick = false;
                                return;
                            }

                            if (!isMap2ndClick)
                            {
                                startEndRowCols = new List<Tuple<int, int>>();
                                startEndRowCols.Add(waferMapManager.GetDrawingSelectedRowCol(MousePosition, MapType.MainMap));
                                Tuple<int, int> drawingRowCol = waferMapManager.GetDrawingSelectedRowCol(MousePosition, MapType.MainMap);
                                ClickToEditMap(MapEditMode.SingleSet, new Tuple<int, int>[] { drawingRowCol });
                                isMap2ndClick = true;
                                break;
                            }

                            startEndRowCols.Add(waferMapManager.GetDrawingSelectedRowCol(MousePosition, MapType.MainMap));
                            using (new WaitCursor())
                            {
                                ClickToEditMap(MapEditMode, startEndRowCols.ToArray());
                            }

                            isMap2ndClick = false;
                        }
                        break;

                    case MapEditMode.LastUnitSet:
                        {
                            if (!waferMapManager.ValidatePosition(MousePosition))
                            {
                                MessageBoxView msgBox = new MessageBoxView("Please select valid position to edit!");
                                msgBox.ShowDialog();
                                return;
                            }

                            startEndRowCols = new List<Tuple<int, int>>();
                            startEndRowCols.Add(waferMapManager.GetDrawingSelectedRowCol(MousePosition, MapType.MainMap));
                            //startEndRowCols.Add(new Tuple<int, int>(waferMapManager.MaxRowCol.Item1 - 1, waferMapManager.MaxRowCol.Item2 - 1));
                            using (new WaitCursor())
                            {
                                ClickToEditMap(MapEditMode, startEndRowCols.ToArray());
                            }
                        }
                        break;
                }
            }
            else
            {
                if (IsEnableExtraZoom)
                {
                    bool isSwitchState = ClickToFreezeMagnifier();

                    if (IsFrozen && isSwitchState)
                    {
                        Tuple<int, int> drawingRowCol = waferMapManager.GetDrawingSelectedRowCol(MousePosition, MapType.MainMap);
                        waferMapManager.ZoomedRectangleStartRowCol = drawingRowCol;
                        //waferMapManager.UpdateZoomedRectangleData(MousePosition);
                        waferMapManager.ZoomedRectangleCenter = MousePosition;
                        MapSource = waferMapManager.DrawZoomedRectangle(5 / ViewportW * MapSize.Width);
                        ZoomedMapSource = waferMapManager.DrawZoomedMap(MapSource);
                        //ZoomedRect = m_mapDataMgr.Cal5x5Rectangle(MousePosition, ZoomedImageWidth, ZoomedImageHeight, ZoomedImageSize);
                        //m_mapDataMgr.CalSelectedRowColumnList(MousePosition);
                        //float thickness = (float)(5 / ViewportW * MapSize.Width);
                        //m_mapDataMgr.Draw5x5Rectangle(ZoomedRect, thickness);
                        //m_mapDataMgr.DrawZoomedImg(ZoomedRect);
                    }
                    else if (!IsFrozen && isSwitchState)
                    {
                        //m_mapDataMgr.Draw5x5Rectangle(new Rect ( 0.0, MapSource.Height, 0.0, 0.0 ), 1);
                        //m_mapDataMgr.RemoveAllTemporarilyDrawingOnImage();

                        //waferMapManager.UpdateZoomedRectangleData(MousePosition);
                        waferMapManager.ZoomedRectangleCenter = MousePosition;
                        MapSource = waferMapManager.RemoveAllTemporarilyDrawingOnImage();
                        ZoomedMapSource = waferMapManager.DrawZoomedMap(MapSource);
                        //ZoomedRect = m_mapDataMgr.Cal5x5Rectangle(MousePosition, ZoomedImageWidth, ZoomedImageHeight, ZoomedImageSize);
                        //m_mapDataMgr.DrawZoomedImg(ZoomedRect);
                    }
                }
            }
        }

        /// <summary>
        /// The ClickToFreezeMagnifier
        /// </summary>
        private bool ClickToFreezeMagnifier()
        {
            ///freeze magnifier.
            //if (!IsFrozen && IsExpandMap)
            //    IsFrozen = true;

            if (IsEnableExtraZoom)
            {
                if (!IsFrozen)
                {
                    IsFrozen = true;
                    return true;
                }
                else
                {
                    IsFrozen = false;
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// The OnZoomOut
        /// </summary>
        private void OnZoomOut()
        {
            OnMapScaleTransform(false);
        }

        /// <summary>
        /// The OnZoomIn
        /// </summary>
        private void OnZoomIn()
        {
            OnMapScaleTransform(true);
        }

        private void OnZoomReset()
        {
            ResetMapScale();
        }

        /// <summary>
        /// The OnFullMap
        /// </summary>
        private void OnFullMap()
        {
            if (selectedBinCodeColor == null)
                return;

            MapSource = waferMapManager.EditAllDie(selectedBinCodeColor.BinCode);
        }

        /// <summary>
        /// The OnEmptyMap
        /// </summary>
        private void OnEmptyMap()
        {
            string msg;
            msg = String.Format("Confirm to empty map view?");
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(msg);
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }

            MapSource = waferMapManager.EditAllDie(waferMapManager.NullBinCode);
        }

        /// <summary>
        /// The OnLoadMap
        /// </summary>
        private void OnLoadMap()
        {
            string msg = "";
            string mitmapfile = "";
            string filename = m_vmCommon.IsLoadMap();
            ImageSource tempMapSource = null;
            if (filename != null)
            {
                if (waferConversionService.IsMapFile(filename))
                {
                    mitmapfile = filename;
                }
                else if (waferConversionService.IsFbmFile(filename))
                {
                    mitmapfile = filename;
                }
                else
                {
                    // customer format
                    // convert customer format
                    string strdata = waferConversionService.ValidateMapFileCorrect(filename);
                    if (!String.IsNullOrEmpty(strdata))
                    {
                        // error
                        msg = strdata;
                        MessageBoxView messagebox = new MessageBoxView(msg);
                        messagebox.ShowDialog();
                        return;
                    }

                    if (!waferConversionService.ConvertToMitMapData(filename))
                    {
                        msg = String.Format("Unkown Map File!\n[{0}]", filename);
                        MessageBoxView messagebox = new MessageBoxView(msg);
                        messagebox.ShowDialog();
                        return;
                    }

                    mitmapfile = waferConversionService.WaferMapObj.OutputFilename;
                }

                var mapData = MitMap.ReadMITWaferMap(filename);
                if (mapData == null)
                {
                    MessageBoxView messagebox = new MessageBoxView("Load Wafer Map failed.\n" + filename);
                    messagebox.ShowDialog();

                    return;
                }

                tempMapSource = waferMapManager.DrawWaferMap(mitmapfile);

                if (tempMapSource == null)
                {
                    string waferMsgData = GetMapDataErrorInfo(mapData);
                    MessageBoxView messagebox = new MessageBoxView(waferMsgData);
                    messagebox.ShowDialog();
                    return;
                }

                // load the map to display
                WaferID = Path.GetFileNameWithoutExtension(filename);
                MapSource = tempMapSource;
                WaferMapName = waferMapManager.WaferDevice.lotid;
                WaferMapDieSize = waferMapManager.WaferDevice.devicesizeX.ToString("N4") + ',' + waferMapManager.WaferDevice.devicesizeY.ToString("N4");
                UpdateScaleAxes(waferMapManager.GetScaleNumbersTuple());
            }
        }

        private string GetMapDataErrorInfo(MapData mapData)
        {
            int numOfRow, numOfCol;
            string waferMsgData = "Load ";


            waferMsgData += "Input Wafer";
            numOfRow = loadedPkg.PackageInfo.NumofWaferRow;
            numOfCol = loadedPkg.PackageInfo.NumofWaferCol;
            
            waferMsgData += " Map failed.\n\nPlease verify if:";
            if (mapData.shortarraymap.Count == 0)
            {
                waferMsgData += "\nMap Reference data not valid.\n\nChoose the valid Map Data.";
            }
            else
            {
                int i = 1;
                waferMsgData += "\nMap Data is not consistent with package setting.\n   ";
                if (mapData.device.rows != numOfRow)
                {
                    waferMsgData += String.Format("\n {0}. Wafer Row does not match", i++) +
                                    String.Format("\n      (Package Setting - {0}, Map - {1}) \n   ", numOfRow, mapData.device.rows);
                }

                if (mapData.device.columns != numOfCol)
                {
                    waferMsgData += String.Format("\n {0}. Wafer Column does not match", i++) +
                                    String.Format("\n      (Package Setting - {0}, Map - {1}) \n   ", numOfCol, mapData.device.columns);
                }
            }
            return waferMsgData;
        }

        private void OnSaveMap()
        {
            string filePath = m_vmCommon.IsSaveMap();
            if (filePath != null)
            {
                waferMapManager.SaveMap(filePath);
            }
        }

        private void CreateMap(int nModule)
        {
            if (loadedPkg == null)
            {
                return;
            }
            if (loadedPkg.PackageInfo.PackageName == null)
            {
                return;
            }

            waferMapManager.OnPackageUpdate(loadedPkg);
            NotchOrientation = 0;
            
            MapSource = waferMapManager.DrawWaferMap();
            UpdateScaleAxes(waferMapManager.GetScaleNumbersTuple());
            WaferMapName = string.Empty;
            WaferMapDieSize = string.Empty;
        }

        private void CreateDefaultMap(Tuple<short, string> MapData)
        {
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;

            string filePath = m_vmCommon.IsSaveMap();
            if (filePath == null)
                return;

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

            waferMapManager.OnPackageUpdate(loadedPkg);
            NotchOrientation = 0;
          
            var tempMapSource = waferMapManager.DrawWaferMap(null, true, new short[] { MapData.Item1 });

            waferMapManager.SaveMap(filePath);
            MapSource = tempMapSource;
            WaferMapName = string.Empty;
            WaferMapDieSize = string.Empty;
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
        }

        /// <summary>
        /// The OnLastUnitSet
        /// </summary>
        private void OnLastUnitSet()
        {
            if (GroupSetText == GroupSetMode.Disable && SingleUnitSetText == SingleUnitSetMode.Disable)
            {
                //LastUnitSetText = LastUnitSetText.Next();
                LastUnitSetText = MethodPool.Dictionary2ValuesToggle<LastUnitSetMode>(LastUnitSetMode.Disable, LastUnitSetMode.Set, LastUnitSetText);
                SetMapEditMode();
                SetEditEnable();
            }
        }

        /// <summary>
        /// The OnGroupSet
        /// </summary>
        private void OnGroupSet()
        {
            if (LastUnitSetText == LastUnitSetMode.Disable && SingleUnitSetText == SingleUnitSetMode.Disable)
            {
                //GroupSetText = GroupSetText.Next();
                GroupSetText = MethodPool.Dictionary2ValuesToggle<GroupSetMode>(GroupSetMode.Disable, GroupSetMode.Set, GroupSetText);
                SetMapEditMode();
                SetEditEnable();
            }
        }

        /// <summary>
        /// The OnSingleUnitSet
        /// </summary>
        private void OnSingleUnitSet()
        {
            if (GroupSetText == GroupSetMode.Disable && LastUnitSetText == LastUnitSetMode.Disable)
            {
                //SingleUnitSetText = SingleUnitSetText.Next();
                SingleUnitSetText = MethodPool.Dictionary2ValuesToggle<SingleUnitSetMode>(SingleUnitSetMode.Disable, SingleUnitSetMode.Set, SingleUnitSetText);
                SetMapEditMode();
                SetEditEnable();
            }
        }

        /// <summary>
        /// click Exit command
        /// </summary>
        private void OnExit()
        {
            regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("RecipesView", UriKind.Relative));
        }

        /// <summary>
        /// UpdateMapOriginCombo
        /// </summary>
        private void UpdateMapOriginCombo()
        {
            MapOriginList = new ObservableCollection<int> { 0 };
            if (MapOriginList.Count > 0)
            {
                SelectedMapOrigin = MapOriginList[0];
            }
        }

        /// <summary>
        /// Reset Extra zoomed data
        /// </summary>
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

        /// <summary>
        /// Update tool tip location indicating bool
        /// </summary>
        private void UpdateToolTipLocBool()
        {
            double centerPointY, startPointY, endPointY, centerPointX, startPointX, endPointX;
            double StartMapViewCenterY = MapSize.Height * (m_orgScale[1] / ImgScaleY) / 2;
            double EndMapViewCenterY = MapSize.Height - MapSize.Height * (m_orgScale[1] / ImgScaleY) / 2;
            double StartMapViewCenterX = MapSize.Width * (m_orgScale[0] / ImgScaleX) / 2;
            double EndMapViewCenterX = MapSize.Width - MapSize.Width * (m_orgScale[0] / ImgScaleX) / 2;
            Point mapCenter;
            if (ScrollableH != 0 && ScrollableW != 0)
            {
                centerPointY = StartMapViewCenterY + ScrollPositionV / ScrollableH * (EndMapViewCenterY - StartMapViewCenterY);
                endPointY = centerPointY + MapSize.Height * (m_orgScale[1] / ImgScaleY) / 2;
                startPointY = centerPointY - MapSize.Height * (m_orgScale[1] / ImgScaleY) / 2;

                centerPointX = StartMapViewCenterX + ScrollPositionH / ScrollableW * (EndMapViewCenterX - StartMapViewCenterX);
                endPointX = centerPointX + MapSize.Width * (m_orgScale[0] / ImgScaleX) / 2;
                startPointX = centerPointX - MapSize.Width * (m_orgScale[0] / ImgScaleX) / 2;
                mapCenter = new Point(centerPointX, centerPointY);
            }
            else
                mapCenter = new Point(EndMapViewCenterX, EndMapViewCenterY);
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

        private void UpdateBinCodeColorFromExternal(List<Tuple<short, Color>> ColorList)
        {
            var pickBinCodes = new Dictionary<short, Tuple<BinCodeColor, BitVector32, bool>>();

            foreach (var color in ColorList)
            {
                pickBinCodes.Add(color.Item1, new Tuple<BinCodeColor, BitVector32, bool>(new BinCodeColor(color.Item2, color.Item1, 0), new BitVector32(), false));
            }

            waferMapManager.PickBinCodeList = waferMapManager.UpdateBinsFlags(pickBinCodes);
        }

        /// <summary>
        /// Reset map zoom scale
        /// </summary>
        private void ResetMapScale()
        {
            ImgScaleX = m_orgScale[0];
            ImgScaleY = m_orgScale[1];

            IsEnableZoomIn = true;
            IsEnableZoomOut = false;
        }

        private void OnInitializationDone(bool input)
        {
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
                    IsPick = showBin.Value.Item1.IsPick
                });
            }

            BinCodeDataGridList = bccs;
        }

        private void OnBinCountersChanged(SortedList<short, int> binCounters)
        {
            ObservableCollection<BinCodeDatas> bccs = BinCodeDataGridList;

            foreach (var bcc in bccs)
            {
                bcc.BinCounter = binCounters[short.Parse(bcc.BinCode)];
            }
        }
        private void OnUnloadPage()
        {
        }

        private void OnLoadPage()
        {
             if (IsActive)
            {
                IsDataLogModule = false;
                ResetMapEditMode();
            }
        }
        #endregion Private Methods

        #region Events & Delegates

        public event EventHandler IsActiveChanged;

        #endregion Events & Delegates
    }
}