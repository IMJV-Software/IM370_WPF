// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ULTWaferMapViewModel.cs" company="MIT">
//
// </copyright>
// <summary>
//   The ULT Wafer  map view model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Wafer.ViewModels
{
    using Interfaces;
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Views;
    using MitLib.Modules.Wafer.Data;
    using MitLib.Modules.Wafer.MapManager;
    using MitLib.Modules.WaferMap.Interfaces;
    using MitLib.UserInterface.CustomGroupedComponents.Wafer.UIObjectDataClasses;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel;
    using System.ComponentModel.Composition;
    using System.IO;
    using System.Linq;
    using System.Windows;
    using System.Windows.Forms;
    using System.Windows.Input;
    using System.Windows.Media;
    using MITUserAccounts;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure;

    /// <summary>
    /// Defines the <see cref="ULTWaferMapViewModel" />
    /// </summary>
    [Export]
    public class ULTWaferMapViewModel : ViewModelBase, IActiveAware
    {
        #region Constructor & Destructor

        [ImportingConstructor]
        public ULTWaferMapViewModel(IEventAggregator _eventAggregator, /*IULTWaferMapService _ultservice, IWaferMapService _service,*/ IWaferFactoryService waferconversionservice/*, IMachineDataService<PackageInfoDto> pkgservice*/, IRegionManager regionmanagerservice)
        {
            eventAggregator = _eventAggregator;
            //ultService = _ultservice;
            //waferMapService = _service;
            waferConversionService = waferconversionservice;
            regionManagerService = regionmanagerservice;

            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            eventAggregator.GetEvent<ULTRejectCodeDataUpdateEvent>().Subscribe(OnULTDataMapUpdate, ThreadOption.UIThread);

            CmdZoomIn = new DelegateCommand(OnZoomInCommand);
            CmdZoomOut = new DelegateCommand(OnZoomOutCommand);
            CmdZoomReset = new DelegateCommand(OnZoomResetCommand);
            //cmdMouseClick = new DelegateCommand(OnClickMapCommand);
            cmdLoadMap = new DelegateCommand(OnLoadMapCommand);
            CmdSaveSettings = new DelegateCommand(OnSaveSettingsCommand);
            cmdConvertFbuToUlt = new DelegateCommand(OnConvertFbuToUlt);

            InitMachineIdleUI();

            InitializeRejectMapSettingTable();
            UpdateRejectMapSummaryTable();
            InitializeTotalCountList();
            uLTWaferMapManager.SaveIniData();

            IsPickDegree = true;
            IsEnablePickDegree = true;

            isaccessright = true;
        }

        #endregion Constructor & Destructor

        #region Private Fields

        string mitmapfile = "";
        /// <summary>
        /// Wafer Factory Service
        /// </summary>
        private readonly IWaferFactoryService waferConversionService;

        /// <summary>
        /// Event Aggregator
        /// </summary>
        private readonly IEventAggregator eventAggregator;

        /// <summary>
        /// The region manager service.
        /// </summary>
        private readonly IRegionManager regionManagerService;

        /// <summary>
        /// Zoom Scale
        /// </summary>
        private double[] m_orgScale = new double[2];

        private IULTWaferMapManager uLTWaferMapManager = new ULTWaferMapManager();

        private bool m_isActive;

        private string currentLoadedFileName;

        #endregion Private Fields

        #region Constants

        private enum ITEMS
        {
            WAFER_TABLE_FAIL,
            FLIPPER_BACKSIDE_FAIL,
            PNP_LUP_FAIL,
            PNP_5S_FAIL,
            TNR_INTAPE_FAIL,
            POST_SEAL_1_FAIL,
            POST_SEAL_2_FAIL,
            GOOD_INTO_TAPE,
            UNPICKED_DIE,
            TOTAL_DIE,
            ULT_MAX_GRID_ROW,
            ULT_MAX_GRID_COL = 2
        };

        //private string[] ItemNames = { "Wafer Table Fail",
        //                        "Flipper Backside Fail",
        //                        "PnP LUP Fail",
        //                        "PnP 5S Fail",
        //                        "TnR In Tape Fail ",
        //                        "Post Seal 1 Fail",
        //                        "Post Seal 2 Fail",
        //                        "Good Dies In Tape",
        //                        "Remain Good Dies",
        //                        "Total Dies"};
        //private int[] ItemValues = new int[(int)ITEMS.ULT_MAX_GRID_ROW];

        #endregion Constants

        #region Public Properties

        /// <summary>
        ///     Gets the header info.
        /// </summary>
        public string HeaderInfo
        {
            get { return "ULT      Map"; }//remain the space to display all TabItem Header in one line
        }

        public bool IsActive
        {
            get { return m_isActive; }
            set
            {
                m_isActive = value;
                //if (m_isActive)
                //{
                //    m_mapDataMgr.OversizeNotification();
                //}
                eventAggregator.GetEvent<SecsGemStatePageVisibleEvent>().Publish(!value);
            }
        }

        /// <summary>
        /// Zoom in button enabled
        /// </summary>
        public bool IsEnableZoomIn
        {
            get { return GetValue(() => IsEnableZoomIn); }
            set { SetValue(() => IsEnableZoomIn, value); }
        }

        /// <summary>
        /// Zoom out button enabled
        /// </summary>
        public bool IsEnableZoomOut
        {
            get { return GetValue(() => IsEnableZoomOut); }
            set { SetValue(() => IsEnableZoomOut, value); }
        }

        public bool IsPickDegree
        {
            get { return GetValue(() => IsPickDegree); }
            set { SetValue(() => IsPickDegree, value);
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
            IsEnablePickDegree = false;
            DrawMapFile();
            IsEnablePickDegree = true;
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
            }
        }

        public bool IsEnablePickDegree
        {
            get { return GetValue(() => IsEnablePickDegree); }
            set { SetValue(() => IsEnablePickDegree, value); }
        }
        /// <summary>
        /// Map mouse click command
        /// </summary>
        //public ICommand cmdMouseClick { get; set; }
        /// <summary>
        /// Gets or sets the load map command.
        /// </summary>
        public ICommand cmdLoadMap { get; set; }

        /// <summary>
        /// Zoom in button command
        /// </summary>
        public ICommand CmdZoomIn { get; set; }

        /// <summary>
        /// Zoom Out button command
        /// </summary>
        public ICommand CmdZoomOut { get; set; }

        /// <summary>
        /// Zoom reset command
        /// </summary>
        public ICommand CmdZoomReset { get; set; }

        /// <summary>
        /// Zoom reset command
        /// </summary>
        public ICommand CmdSaveSettings { get; set; }

        /// <summary>
        /// Convert fbu to ult command
        /// </summary>
        public ICommand cmdConvertFbuToUlt { get; set; }


        /// <summary>
        /// Wafer ID
        /// </summary>
        public string WaferID
        {
            get { return GetValue(() => WaferID); }
            set { SetValue(() => WaferID, value); }
        }

        /// <summary>
        /// ULT Map package name
        /// </summary>
        public string PackageName
        {
            get { return GetValue(() => PackageName); }
            set { SetValue(() => PackageName, value); }
        }

        /// <summary>
        /// ULT Map lot number
        /// </summary>
        public string LotNumber
        {
            get { return GetValue(() => LotNumber); }
            set { SetValue(() => LotNumber, value); }
        }

        public int Notch
        {
            get { return GetValue(() => Notch); }
            set { SetValue(() => Notch, value); }
        }

        public int PickDegree
        {
            get { return GetValue(() => PickDegree); }
            set { SetValue(() => PickDegree, value); }
        }
        /// <summary>
        /// Mouse Position on Map
        /// </summary>
        public double[] MousePosition
        {
            get { return GetValue(() => MousePosition); }
            set
            {
                if (value == null)
                    return;
                SetValue(() => MousePosition, value);
                //DieBinInfo binInfo = m_mapDataMgr.GetDieInfoNDrawSubMap(value);

                //if (IsEnableExtraZoom && !IsFrozen)
                //{
                //    ZoomedRect = m_mapDataMgr.Cal5x5Rectangle(MousePosition, ZoomedImageWidth, ZoomedImageHeight, ZoomedImageSize);
                //    m_mapDataMgr.DrawZoomedImg(ZoomedRect);
                //}

                //ToolTipContent = m_vmCommon.SetDieInfoToDisplay(binInfo, m_bZeroBasedDieInfo, IsASCII);
                //if (ultwaferMapData != null && ultwaferMapData.ULTBinCodeMatrix.Count != 0 && binInfo != null)
                //{
                //    string ultdata = ultwaferMapData.ULTBinCodeMatrix[binInfo.Row][binInfo.Col];
                //    ToolTipContent = ToolTipContent + ultdata;
                //}
                UpdateToolTipLocBool();
                ToolTipPosition = MousePosition;

                IsEnabledToolTip = uLTWaferMapManager.ValidatePosition(MousePosition);
                if (IsEnabledToolTip)
                {
                    ToolTipContent = uLTWaferMapManager.GenerateToolTipContent(MousePosition);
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

        public double ToolTipOffset
        {
            get { return GetValue(() => ToolTipOffset); }
            set { SetValue(() => ToolTipOffset, value); }
        }

        public bool[] ToolTipBool
        {
            get { return GetValue(() => ToolTipBool); }
            set { SetValue(() => ToolTipBool, value); }
        }

        /// <summary>
        /// Tool tip content
        /// </summary>
        public string ToolTipContent
        {
            get { return GetValue(() => ToolTipContent); }
            set { SetValue(() => ToolTipContent, value); }
        }

        /// <summary>
        /// Map shown
        /// </summary>
        public ImageSource MapSource
        {
            get { return GetValue(() => MapSource); }
            set { SetValue(() => MapSource, value); }
        }

        /// <summary>
        /// Map size
        /// </summary>
        public Size MapSize
        {
            get { return GetValue(() => MapSize); }
            set
            {
                Size orgSize = MapSize;
                SetValue(() => MapSize, value);
                if (MapSize != orgSize)
                {
                    //resetZoomedData();
                    //m_mapDataMgr.SetActualDieSize(MapSize);
                    //m_mapDataMgr.UpdateZoomedImageData();
                    SetMapImgScale();
                }
            }
        }

        /// <summary>
        /// Map panel parent grid actual height
        /// </summary>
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

        /// <summary>
        /// Map panel parent grid actual width
        /// </summary>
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

        /// <summary>
        /// Map Panel width
        /// </summary>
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

        /// <summary>
        /// Map panel height
        /// </summary>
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

        /// <summary>
        /// Map size in square dimension
        /// </summary>
        public double SquareMapSize
        {
            get { return GetValue(() => SquareMapSize); }
            set { SetValue(() => SquareMapSize, value); }
        }

        /// <summary>
        /// Image scale after zoomed X
        /// </summary>
        public double ImgScaleX
        {
            get { return GetValue(() => ImgScaleX); }
            set { SetValue(() => ImgScaleX, value); }
        }

        /// <summary>
        /// Image scale after zoomed Y
        /// </summary>
        public double ImgScaleY
        {
            get { return GetValue(() => ImgScaleY); }
            set { SetValue(() => ImgScaleY, value); }
        }

        /// <summary>
        /// Draw map horizontal map scale
        /// </summary>
        public ObservableCollection<ScaleNumber> HorizontalScaleNumber
        {
            get { return GetValue(() => HorizontalScaleNumber); }
            set { SetValue(() => HorizontalScaleNumber, value); }
        }

        /// <summary>
        /// Draw map vertical map scale
        /// </summary>
        public ObservableCollection<ScaleNumber> VerticalScaleNumber
        {
            get { return GetValue(() => VerticalScaleNumber); }
            set { SetValue(() => VerticalScaleNumber, value); }
        }

        /// <summary>
        /// Map rotation degree
        /// </summary>
        public int mapRotateDegree
        {
            get { return GetValue(() => mapRotateDegree); }
            set { SetValue(() => mapRotateDegree, value); }
        }

        /// <summary>
        /// Extra Zoomed Enabled
        /// </summary>
        public bool IsEnableExtraZoom
        {
            get { return GetValue(() => IsEnableExtraZoom); }
            set { SetValue(() => IsEnableExtraZoom, value); }
        }

        public ULTRejectCodesTableData ULTRejectCodesSettingTableData
        {
            get { return GetValue(() => ULTRejectCodesSettingTableData); }
            set { SetValue(() => ULTRejectCodesSettingTableData, value); }
        }

        public ULTRejectCodesTableData ULTRejectCodesSummaryTableData
        {
            get { return GetValue(() => ULTRejectCodesSummaryTableData); }
            set { SetValue(() => ULTRejectCodesSummaryTableData, value); }
        }

        public bool IsEnabledToolTip
        {
            get { return GetValue(() => IsEnabledToolTip); }
            set { SetValue(() => IsEnabledToolTip, value); }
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

        public bool isExpanderExpanded
        {
            get { return GetValue(() => isExpanderExpanded); }
            set { SetValue(() => isExpanderExpanded, value); }
        }

        public ObservableCollection<TotalCountItem> TotalCountItems
        {
            get { return GetValue(() => TotalCountItems); }
            set
            {
                SetValue(() => TotalCountItems, value);
            }
        }

        #endregion Public Properties

        #region Private Methods

        //Commands
        /// <summary>
        /// Zoom out command
        /// </summary>
        private void OnZoomOutCommand()
        {
            OnMapScaleTransform(false);
        }

        /// <summary>
        /// Zoom in command
        /// </summary>
        private void OnZoomInCommand()
        {
            OnMapScaleTransform(true);
        }

        /// <summary>
        /// Zoom Reset command
        /// </summary>
        private void OnZoomResetCommand()
        {
            ResetMapScale();
        }

        /// <summary>
        /// Load map command
        /// </summary>
        private void OnLoadMapCommand()
        {
            string filename = "";
            string msg;
            var myDialog = new Microsoft.Win32.OpenFileDialog();
            myDialog.Filter = "Wafer Map Files(*.map;*.ult;*.fbu)|*.map;*.ult;*.fbu|All Files(*.*)|*.*";
            myDialog.CheckFileExists = true;
            myDialog.Multiselect = false;
            myDialog.RestoreDirectory = true;
            myDialog.InitialDirectory = MitLib.Infrastructure.Properties.Settings.Default.WaferUltMapFolder;
            if (myDialog.ShowDialog() != true)
            {
                msg = String.Format("Please select the wafer map file to load!");
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            filename = myDialog.FileName;
            MitLib.Infrastructure.Properties.Settings.Default.WaferUltMapFolder = Path.GetDirectoryName(filename);
            mitmapfile = filename;

            if (!(waferConversionService.IsMapFile(filename) || waferConversionService.IsUltMapFile(filename) || waferConversionService.IsFbuMapFile(filename)))
            {
                msg = String.Format("Wrong Map File Type! Only the .fbu map file type is accepteed.\n", filename);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }
            DrawMapFile();
        }

        /// <summary>
        /// Function to call convert fbu to ult page
        /// </summary>
        private void OnConvertFbuToUlt()
        {
            this.regionManagerService.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("ULTMapBatchConversionView", UriKind.Relative));
        }

        private void DrawMapFile()
        {
            uLTWaferMapManager.SetPickDegreeEnable(IsPickDegree);
            MapSource = uLTWaferMapManager.DrawULTMap(mitmapfile);
            if (MapSource == null)
            {
                mitmapfile = "";
                return;
            }
            currentLoadedFileName = mitmapfile;
            UpdateRejectMapSettingTable();
            UpdateRejectMapSummaryTable();
            UpdateTotalCountList();
            UpdateScaleAxes(uLTWaferMapManager.GetScaleNumbersTuple());

            LotNumber = uLTWaferMapManager.LotId;
            PackageName = uLTWaferMapManager.DeviceName;
            WaferID = Path.GetFileNameWithoutExtension(mitmapfile);
            mapRotateDegree = uLTWaferMapManager.GetUltMapRotateDegree();
            Notch = uLTWaferMapManager.Notch;
            PickDegree = uLTWaferMapManager.PickDegree;
        }

        /// <summary>
        /// Load map command
        /// </summary>
        private void OnSaveSettingsCommand()
        {
            for (int i = 0; i < ULTRejectCodesSettingTableData.TreeListData.subDynamicGrids.Length; i++)
            {
                uLTWaferMapManager.AppModules[(short)i].MainColor = ((SolidColorBrush)ULTRejectCodesSettingTableData.TreeListData.subDynamicGrids[i].ItemSource[0]).Color;
                uLTWaferMapManager.AppModules[(short)i].IsShow = (bool)ULTRejectCodesSettingTableData.TreeListData.subDynamicGrids[i].ItemSource[8];

                for (short j = 0; j < ULTRejectCodesSettingTableData.TreeListData.subDynamicGrids[i].subDynamicGrids.Length; j++)
                {
                    uLTWaferMapManager.AppModules[(short)i].RejectCodes[j].Color = ((SolidColorBrush)ULTRejectCodesSettingTableData.TreeListData.subDynamicGrids[i].subDynamicGrids[j].ItemSource[0]).Color;
                    uLTWaferMapManager.AppModules[(short)i].RejectCodes[j].IsShow = (bool)ULTRejectCodesSettingTableData.TreeListData.subDynamicGrids[i].subDynamicGrids[j].ItemSource[8];
                }
            }

            UpdateRejectMapSummaryTable();
            uLTWaferMapManager.SaveIniData();

            if (!String.IsNullOrEmpty(currentLoadedFileName))
                MapSource = uLTWaferMapManager.DrawULTMap(currentLoadedFileName);
            isExpanderExpanded = false;
        }

        /// <summary>
        /// OnULTDataMapUpdate
        /// </summary>
        /// <param name="UltData"></param>
        private void OnULTDataMapUpdate(string UltData)
        {
            uLTWaferMapManager.ReadInitDataFromIniAndInitAppModules();
            InitializeRejectMapSettingTable();
            UpdateRejectMapSummaryTable();
            InitializeTotalCountList();
            uLTWaferMapManager.SaveIniData();
        }
        //Events

        //Others
        /// <summary>
        /// Initialize UI
        /// </summary>
        private void InitMachineIdleUI()
        {
            IsEnableZoomIn = true;
            IsEnableZoomOut = false;
            //IsAbleToEditMap = false;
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
                IsEnableZoomIn = uLTWaferMapManager.IsWithinZoomScale(ImgScaleX, ImgScaleY, m_orgScale, true);
                if (!IsEnableZoomOut)
                    IsEnableZoomOut = true;
            }
            else
            {
                ImgScaleX -= m_orgScale[0];
                ImgScaleY -= m_orgScale[1];
                IsEnableZoomOut = uLTWaferMapManager.IsWithinZoomScale(ImgScaleX, ImgScaleY, m_orgScale, false);
                if (!IsEnableZoomIn)
                    IsEnableZoomIn = true;
            }
        }

        /// <summary>
        /// Set Map Img Scale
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

        /// <summary>
        /// Reset map scale
        /// </summary>
        private void ResetMapScale()
        {
            ImgScaleX = m_orgScale[0];
            ImgScaleY = m_orgScale[1];

            IsEnableZoomIn = true;
            IsEnableZoomOut = false;
        }

        private void InitializeRejectMapSettingTable()
        {
            var ultRejectCodesTableData = new ULTRejectCodesTableData(uLTWaferMapManager.MaxVisionCount, UltAppSetting.maxRejectCode);
            for (short i = 0; i < uLTWaferMapManager.MaxVisionCount; i++)
            {
                ultRejectCodesTableData.TreeListData.subDynamicGrids[i].ItemSource = new ObservableCollection<object>()
                {
                    new SolidColorBrush(uLTWaferMapManager.AppModules[i].MainColor), 
                    uLTWaferMapManager.AppModules[i].PCNo, 
                    uLTWaferMapManager.AppModules[i].AppNo, 
                    uLTWaferMapManager.AppModules[i].ApplicationDescription, 
                    0,
                    null, 
                    null,
                    uLTWaferMapManager.AppModules[i].TotalCount, 
                    uLTWaferMapManager.AppModules[i].IsShow
                };

                if (String.IsNullOrEmpty(uLTWaferMapManager.AppModules[i].ApplicationDescription))
                {
                    ultRejectCodesTableData.TreeListData.subDynamicGrids[i].IsEmpty = true;
                }

                MouseButtonEventHandler mouseButtonEventHandler = new MouseButtonEventHandler(RejectMapSettingTable_OnMouseDown);
                ultRejectCodesTableData.TreeListData.subDynamicGrids[i].EventHandlers[0].Add("MouseDown", mouseButtonEventHandler);

                for (short j = 0; j < UltAppSetting.maxRejectCode; j++)
                {
                    ultRejectCodesTableData.TreeListData.subDynamicGrids[i].subDynamicGrids[j].ItemSource = new ObservableCollection<object>()
                    {
                        new SolidColorBrush(uLTWaferMapManager.AppModules[i].RejectCodes[j].Color), 
                        uLTWaferMapManager.AppModules[i].PCNo, 
                        uLTWaferMapManager.AppModules[i].AppNo, 
                        uLTWaferMapManager.AppModules[i].RejectCodes[j].Description,
                        j,
                        null, 
                        null,
                        uLTWaferMapManager.AppModules[i].RejectCodes[j].RejectCount, 
                        uLTWaferMapManager.AppModules[i].RejectCodes[j].IsShow
                    };

                    if (String.IsNullOrEmpty(uLTWaferMapManager.AppModules[i].RejectCodes[j].Description))
                    {
                        ultRejectCodesTableData.TreeListData.subDynamicGrids[i].subDynamicGrids[j].IsEmpty = true;
                    }

                    ultRejectCodesTableData.TreeListData.subDynamicGrids[i].subDynamicGrids[j].EventHandlers[0].Add("MouseDown", mouseButtonEventHandler);
                }
            }


            ULTRejectCodesSettingTableData = ultRejectCodesTableData;
        }

        private void UpdateRejectMapSettingTable()
        {
            var ultRejectCodesTableData = ULTRejectCodesSettingTableData;
            for (short i = 0; i < uLTWaferMapManager.MaxVisionCount; i++)
            {
                ultRejectCodesTableData.TreeListData.subDynamicGrids[i].ItemSource[7] = uLTWaferMapManager.AppModules[i].TotalCount.ToString();

                for (short j = 0; j < UltAppSetting.maxRejectCode; j++)
                {
                    ultRejectCodesTableData.TreeListData.subDynamicGrids[i].subDynamicGrids[j].ItemSource[7] = uLTWaferMapManager.AppModules[i].RejectCodes[j].RejectCount.ToString();
                }
            }
        }

        private void RejectMapSettingTable_OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            var rectangle = sender as System.Windows.Shapes.Rectangle;
            ColorDialogWindow colorDialogWindow = new ColorDialogWindow();
            if (colorDialogWindow.ShowDialog() == DialogResult.OK)
            {
                rectangle.Fill = new SolidColorBrush(colorDialogWindow.Color);
            }
        }

        private void RejectMapSettingTable_Sub_OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            var rectangle = sender as System.Windows.Shapes.Rectangle;
            ColorDialogWindow colorDialogWindow = new ColorDialogWindow();
            if (colorDialogWindow.ShowDialog() == DialogResult.OK)
            {
                rectangle.Fill = new SolidColorBrush(colorDialogWindow.Color);
            }
        }

        private void ULTRejectCodesSummaryTableData_PropertyChanged(object sender, DynamicGridDataChangedEventArgs e)
        {
            MapSource = uLTWaferMapManager.EditAllRelatedDie(e.ParentKey, e.ParentShow, e.ChildPCNo, e.ChildAppNo, e.Show);
        }

        private void ULTRejectCodesSummaryTableData_Sub_PropertyChanged(object sender, DynamicGridDataChangedEventArgs e)
        {
            MapSource = uLTWaferMapManager.EditAllRelatedDie(e.ParentKey, e.ParentShow, e.ChildPCNo, e.ChildAppNo, e.Show);
        }

        private void UpdateRejectMapSummaryTable()
        {
            var ultRejectCodesSummaryTableData = new ULTRejectCodesTableData(uLTWaferMapManager.MaxVisionCount, UltAppSetting.maxRejectCode);
            for (short i = 0; i < uLTWaferMapManager.MaxVisionCount; i++)
            {
                ultRejectCodesSummaryTableData.TreeListData.subDynamicGrids[i].ItemSource = new ObservableCollection<object>()
                {
                    new SolidColorBrush(uLTWaferMapManager.AppModules[i].MainColor), 
                    uLTWaferMapManager.AppModules[i].PCNo, 
                    uLTWaferMapManager.AppModules[i].AppNo, 
                    uLTWaferMapManager.AppModules[i].ApplicationDescription, 
                    0,
                    null, 
                    null,
                    uLTWaferMapManager.AppModules[i].TotalCount, 
                    true
                };

                if (!uLTWaferMapManager.AppModules[i].IsShow)
                {
                    ultRejectCodesSummaryTableData.TreeListData.subDynamicGrids[i].IsEmpty = true;
                }

                ultRejectCodesSummaryTableData.TreeListData.subDynamicGrids[i].IsExpand = true;

                for (short j = 0; j < UltAppSetting.maxRejectCode; j++)
                {
                    ultRejectCodesSummaryTableData.TreeListData.subDynamicGrids[i].subDynamicGrids[j].ItemSource = new ObservableCollection<object>()
                    {
                        new SolidColorBrush(uLTWaferMapManager.AppModules[i].RejectCodes[j].Color), 
                        uLTWaferMapManager.AppModules[i].PCNo, 
                        uLTWaferMapManager.AppModules[i].AppNo, 
                        uLTWaferMapManager.AppModules[i].RejectCodes[j].Description, 
                        j,
                        null, 
                        null,
                        uLTWaferMapManager.AppModules[i].RejectCodes[j].RejectCount, 
                        false
                    };

                    if (!uLTWaferMapManager.AppModules[i].RejectCodes[j].IsShow)
                    {
                        ultRejectCodesSummaryTableData.TreeListData.subDynamicGrids[i].subDynamicGrids[j].IsEmpty = true;
                    }
                }
            }

            ultRejectCodesSummaryTableData.PropertyChanged += ULTRejectCodesSummaryTableData_PropertyChanged;
            ultRejectCodesSummaryTableData.SubPropertyChanged += ULTRejectCodesSummaryTableData_Sub_PropertyChanged;
            ULTRejectCodesSummaryTableData = ultRejectCodesSummaryTableData;
        }

        private void InitializeTotalCountList()
        {
            var totalCountItems = new ObservableCollection<TotalCountItem>();

            totalCountItems.Add(new TotalCountItem()
            {
                Name = "Total Good Die",
                Count = 0
            });

            var totalRejectCount = 0;
            foreach (var appModule in uLTWaferMapManager.AppModules.Values)
            {
                totalRejectCount += appModule.TotalCount;
            }

            totalCountItems.Add(new TotalCountItem()
            {
                Name = "Total Reject Die",
                Count = 0
            });

            TotalCountItems = totalCountItems;
        }

        private void UpdateTotalCountList()
        {
            var totalCountItems = new ObservableCollection<TotalCountItem>();

            totalCountItems.Add(new TotalCountItem()
            {
                Name = "Total Good Die",
                Count = uLTWaferMapManager.GoodandNullModules["Good"].TotalCount
            });

            var totalRejectCount = 0;
            foreach (var appModule in uLTWaferMapManager.AppModules.Values)
            {
                totalRejectCount += appModule.TotalCount;
            }

            totalCountItems.Add(new TotalCountItem()
            {
                Name = "Total Reject Die",
                Count = totalRejectCount
            });

            TotalCountItems = totalCountItems;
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

        private void UpdateScaleAxes(Tuple<List<ScaleNumber>, List<ScaleNumber>> scaleNumberLists)
        {
            HorizontalScaleNumber = new ObservableCollection<ScaleNumber>(scaleNumberLists.Item1);
            VerticalScaleNumber = new ObservableCollection<ScaleNumber>(scaleNumberLists.Item2);
        }

        #endregion Private Methods

        #region Events & Delegates

        public event EventHandler IsActiveChanged;

        #endregion Events & Delegates

        #region === User Access Right ===
        /// Gets or sets the User access right
        /// </summary>
        public bool isaccessright
        {
            get { return GetValue(() => isaccessright); }
            set
            {
                SetValue(() => isaccessright, value);
            }
        }

        /// <summary>
        /// User Log In change trigger event
        /// </summary>
        /// <param name="sublist"></param>
        public void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;
            List<SubSecurityLevelDto> SubSecurityList = new List<SubSecurityLevelDto>();
            SubSecurityList = Datalist.Item2;

            int i = SubSecurityList.FindIndex(x => x.SubPageName == SubSecurityLevelPage.ULT_Map);
            if (i < 0) return;

            if ((int)user.m_nAccountType < (int)SubSecurityList[i].SecurityLevel)
            {
                isaccessright = false;
            }
            else
            {
                isaccessright = true;
            }
        }
        #endregion
    }

    public class CheckBoxIte : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private bool m_checked = false;
        private int m_count = 0;
        public string Name { get; set; }

        public int Count
        {
            get { return m_count; }
            set
            {
                m_count = value;
                NotifyPropertyChanged("Count");
            }
        }

        public bool Checked
        {
            get { return m_checked; }
            set
            {
                m_checked = value;
                NotifyPropertyChanged("Checked");
            }
        }

        public bool IsDisplayCheckedBox { get; set; }

        private void NotifyPropertyChanged(String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }

    public class TotalCountItem
    {
        public string Name { get; set; }
        public int Count { get; set; }
    }

    public class ColorDialogWindow : Window
    {
        public Color Color;

        public ColorDialogWindow()
        {
            this.Width = 1;
            this.Height = 1;
            this.Topmost = true;
            this.WindowStyle = WindowStyle.None;
        }

        public new DialogResult ShowDialog()
        {
            try
            {
                Show();
                ColorDialog colorDialog = new ColorDialog();
                if (colorDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    Color = Color.FromArgb(colorDialog.Color.A, colorDialog.Color.R, colorDialog.Color.G, colorDialog.Color.B);
                    return System.Windows.Forms.DialogResult.OK;
                }
                return System.Windows.Forms.DialogResult.No;
            }
            finally
            {
                Close();
            }
        }
    }
}
