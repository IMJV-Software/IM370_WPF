namespace MitLib.Modules.Wafer.ViewModels
{
    using Helpers;
    using Interfaces;
    using MapManager;
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.PackageDatas;
    using MitLib.Infrastructure.Utilities;
    using MitLib.Infrastructure.Views;
    using MitLib.Modules.Wafer.Data;
    using MitLib.Modules.Wafer.Views;
    using MitLib.Modules.WaferMap.Interfaces;
    using MitLib.Utility.IniFiles;
    using MitLib.Utility.Views;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Input;
    using System.Windows.Media;
    using System.Collections.Specialized;
    using MitLib.InfrastructureModules.DataConstant;
    using MitLib.Infrastructure.Logging;

    [Export]
    public class WaferMapViewModel : ViewModelBase, IActiveAware
    {
        private IWaferMapManager waferMapManager;

        private short[] defaultShowBins = new short[10] { 48, 49, 50, 51, 52, 53, 54, 55, 56, 57 };

        /// <summary>
        /// Region Manager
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
        private IEventAggregator eventAggregator;

        /// <summary>
        /// Zoom SCale
        /// </summary>
        private double[] m_orgScale = new double[2];

        /// <summary>
        /// Map data manager
        /// </summary>
        private WaferMapDataHelper waferMapDataHelper = new WaferMapDataHelper();

        /// <summary>
        /// Wafer map common function class
        /// </summary>
        private WaferMapVMBase m_vmCommon = new WaferMapVMBase();

        private bool m_isActive;

        /// <summary>
        /// Zero based die info
        /// </summary>
        private bool m_bZeroBasedDieInfo;

        /// <summary>
        /// Bin code color ini reader
        /// </summary>
       // private IniFile bincodeColorIni = new IniFile(BINCODECOLOR_INI);

        private string loadedFileName = string.Empty;



        public Stopwatch stopw;
        private void StartTime()
        {
            stopw = System.Diagnostics.Stopwatch.StartNew();

        }
        private void StopTime(string waferid)
        {
            string str = "";
            stopw.Stop();

            str = string.Format("Wafer map [{0}] load interval Time:{1}", waferid, stopw.ElapsedMilliseconds);
            this.Log().Debug(str);
        }


 

        #region Constructor & Destructor

        [ImportingConstructor]
        public WaferMapViewModel(IRegionManager _regionManager, IEventAggregator _eventAggregator, IWaferMapService _service, IWaferFactoryService _waferconversionservice/*, IMachineDataService<PackageInfoDto> pkgservice*/)
        {
            waferMapManager = new WaferMapManager(_eventAggregator);

            regionManager = _regionManager;
            mapService = _service;
            waferConversionService = _waferconversionservice;
            eventAggregator = _eventAggregator;

            waferMapDataHelper.PropertyChangedEx += MapDataMgr_PropertyChanged;
            waferMapManager.BinsChanged += WaferMapManager_BinsChanged;
            waferMapManager.BinCountersChanged += WaferMapManager_BinCountersChanged;
            waferMapManager.MapFileInfoChanged += WaferMapManager_MapFileInfoChanged;

            eventAggregator.GetEvent<ULTRejectCodeDataUpdateEvent>().Subscribe(OnULTDataMapUpdate, ThreadOption.UIThread);

            eventAggregator.GetEvent<SelectedPackageEditRequestEvent>().Subscribe(OnSelectedPackageEditRequest, ThreadOption.UIThread);
            eventAggregator.GetEvent<BinCodeColorUpdateEvent>().Subscribe(UpdateBinCodeColorFromExternal, ThreadOption.UIThread);

            ReadConfig();
            InitializeUI();
        }

        #endregion Constructor & Destructor

        #region Public Properties

        /// <summary>
        /// Page Active boolean
        /// </summary>
        public bool IsActive
        {
            get { return m_isActive; }
            set
            {
                m_isActive = value;
                if (m_isActive)
                {
                    //m_mapDataMgr.OversizeNotification(); //Jannex
                }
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

        /// <summary>
        /// Map click command
        /// </summary>
        public ICommand cmdMouseClick { get; set; }

        /// <summary>
        /// Gets or sets the create empty map command.
        /// </summary>
        //public ICommand cmdEmptyMap { get; set; }

        /// <summary>
        /// Gets or sets the load map command.
        /// </summary>
        public ICommand cmdLoadMap { get; set; }

        /// <summary>
        /// Zoom in button command
        /// </summary>
        public ICommand CmdZoomIn { get; set; }

        /// <summary>
        /// Zoom out button command
        /// </summary>
        public ICommand CmdZoomOut { get; set; }

        /// <summary>
        /// Exit button command
        /// </summary>
        public ICommand cmdExit { get; set; }

        /// <summary>
        /// Show ascii chart command
        /// </summary>
        public ICommand cmdShowASCIIChart { get; set; }

        /// <summary>
        /// print to map command
        /// </summary>
        public ICommand cmdPrintToMap { get; set; }

        /// <summary>
        /// Print to flatbuffer command
        /// </summary>
        public ICommand cmdPrintToFbm { get; set; }

        /// <summary>
        /// Convert to custom map command
        /// </summary>
        public ICommand cmbConvertToCust { get; set; }

        /// <summary>
        /// Get and set IsASCII
        /// </summary>
        public bool IsASCII
        {
            get { return GetValue(() => IsASCII); }
            set { SetValue(() => IsASCII, value); }
        }

        /// <summary>
        /// Get and set IsDecimal
        /// </summary>
        public bool IsDecimal
        {
            get { return GetValue(() => IsDecimal); }
            set
            {
                SetValue(() => IsDecimal, value);
                if (BinCodeMap != null)
                {
                    foreach (BinCodeColor bincode in BinCodeMap)
                    {
                        bincode.IsDecimal = value;
                    }
                }
            }
        }

        /// <summary>
        /// Wafer ID
        /// </summary>
        public string WaferID
        {
            get { return GetValue(() => WaferID); }
            set { SetValue(() => WaferID, value); }
        }

        /// <summary>
        /// Mouse position on map
        /// </summary>
        public double[] MousePosition
        {
            get { return GetValue(() => MousePosition); }
            set
            {
                if (value == null)
                    return;
                SetValue(() => MousePosition, value);
                ToolTipContent = waferMapManager.GenerateToolTipContent(MousePosition, MapType.MainMap);
            }
        }

        /// <summary>
        /// Tool tip content on map
        /// </summary>
        public string ToolTipContent
        {
            get { return GetValue(() => ToolTipContent); }
            set { SetValue(() => ToolTipContent, value); }
        }

        /// <summary>
        /// Map source
        /// </summary>
        public ImageSource MapSource
        {
            get { return GetValue(() => MapSource); }
            set
            {
                SetValue(() => MapSource, value);
                loadedFileName = (MapSource == null) ? string.Empty : loadedFileName;
            }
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
                    //m_mapDataMgr.SetActualDieSize(MapSize); //Jannex
                    SetMapImgScale();
                }
            }
        }

        /// <summary>
        /// Notch orientation for image placement
        /// </summary>
        public int NotchOrientation
        {
            get { return GetValue(() => NotchOrientation); }
            set { SetValue(() => NotchOrientation, value); }
        }

        /// <summary>
        /// Map panel parent grid height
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
        /// Map panel parent grid width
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
        /// Map panel actual width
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
        /// Map panel actual height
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
        /// Square map size
        /// </summary>
        public double SquareMapSize
        {
            get { return GetValue(() => SquareMapSize); }
            set { SetValue(() => SquareMapSize, value); }
        }

        /// <summary>
        /// Image scale X
        /// </summary>
        public double ImgScaleX
        {
            get { return GetValue(() => ImgScaleX); }
            set { SetValue(() => ImgScaleX, value); }
        }

        /// <summary>
        /// Image scale Y
        /// </summary>
        public double ImgScaleY
        {
            get { return GetValue(() => ImgScaleY); }
            set { SetValue(() => ImgScaleY, value); }
        }

        /// <summary>
        /// Map Info Grid Data
        /// </summary>
        public ObservableCollection<MapInfoItem> MapInfoGridData
        {
            get { return (GetValue(() => MapInfoGridData)); }
            set { SetValue(() => MapInfoGridData, value); }
        }

        /// <summary>
        /// Bin code color
        /// </summary>
        public ObservableCollection<BinCodeColor> BinCodeMap
        {
            get { return GetValue(() => BinCodeMap); }
            set
            {
                ObservableCollection<BinCodeColor> orgValue = BinCodeMap;
                SetValue(() => BinCodeMap, value);
            }
        }

        public ObservableCollection<BinCodeDatas> BinCodeDataGridList
        {
            get { return GetValue(() => BinCodeDataGridList); }
            set { SetValue(() => BinCodeDataGridList, value); }
        }

        /// <summary>
        /// Horizontal scale number display
        /// </summary>
        public ObservableCollection<ScaleNumber> HorizontalScaleNumber
        {
            get { return GetValue(() => HorizontalScaleNumber); }
            set { SetValue(() => HorizontalScaleNumber, value); }
        }

        /// <summary>
        /// Vertical scale number display
        /// </summary>
        public ObservableCollection<ScaleNumber> VerticalScaleNumber
        {
            get { return GetValue(() => VerticalScaleNumber); }
            set { SetValue(() => VerticalScaleNumber, value); }
        }

        /// <summary>
        /// Selected row for bincode color
        /// </summary>
        public DataGridRow SelectedRow
        {
            get { return GetValue(() => SelectedRow); }
            set
            {
                SetValue(() => SelectedRow, value);
                if (SelectedRow != null)
                {
                    BinCodeColor item = (BinCodeColor)SelectedRow.DataContext;
                    OnMouseClick(item);
                }
            }
        }

        #endregion Public Properties

        #region Private Methods

        /// <summary>
        /// The WaferMapManager_MapFileInfoChanged
        /// </summary>
        /// <param name="mapInfoItems">The mapInfoItems<see cref="List{MapInfoItem}"/></param>
        private void WaferMapManager_MapFileInfoChanged(List<MapInfoItem> mapInfoItems)
        {
            MapInfoGridData = new ObservableCollection<MapInfoItem>(mapInfoItems);
        }

        /// <summary>
        /// The WaferMapManager_BinCountersChanged
        /// </summary>
        /// <param name="binCounters">The binCounters<see cref="SortedList{short, int}"/></param>
        private void WaferMapManager_BinCountersChanged(SortedList<short, int> binCounters)
        {
            foreach (var binCounter in binCounters)
            {
                BinCodeDataGridList.Where(x => x.BinCode == binCounter.Key.ToString()).ToList().ForEach(x => x.BinCounter = binCounter.Value);
            }
        }

        /// <summary>
        /// The WaferMapManager_BinsChanged
        /// </summary>
        private void WaferMapManager_BinsChanged()
        {
            List<KeyValuePair<short, Tuple<BinCodeColor, BitVector32, bool>>> showBins = waferMapManager.PickBinCodeList.Where(x => x.Value.Item3 == true).ToList();

            if (showBins.Count() == 0)
            {
                foreach (short defaultShowBin in defaultShowBins)
                {
                    var pickBin = waferMapManager.PickBinCodeList.First(x => x.Key == defaultShowBin);
                    showBins.Add(new KeyValuePair<short, Tuple<BinCodeColor, BitVector32, bool>>(pickBin.Key, new Tuple<BinCodeColor, BitVector32, bool>(pickBin.Value.Item1, pickBin.Value.Item2, true)));
                }
            }
            var binCodeMap = new List<BinCodeDatas>();
            foreach (var showBin in showBins)
            {
                //binCodeMap.Add(new BinCodeColor(showBin.Value.Item1.BinColor, showBin.Key, showBin.Value.Item1.BinCounter));
                binCodeMap.Add(
                    new BinCodeDatas()
                    {
                        BinColor = new SolidColorBrush(showBin.Value.Item1.BinColor),
                        BinCode = showBin.Key.ToString(),
                        BinCounter = 0,
                        IsPick = new BitVector32(ModuleDataConstant.BIN_MASK)
                    });
            };

            BinCodeDataGridList = new ObservableCollection<BinCodeDatas>(binCodeMap);
        }

        /// <summary>
        /// The UpdateBinCodeColorFromExternal
        /// </summary>
        /// <param name="ColorList">The ColorList<see cref="List{Tuple{short, Color}}"/></param>
        private void UpdateBinCodeColorFromExternal(List<Tuple<short, Color>> ColorList)
        {
            var pickBinCodes = new Dictionary<short, Tuple<BinCodeColor, BitVector32, bool>>();
            //bool isShow = false;
            //short[] showBins = short[]{ }
            foreach (var color in ColorList)
            {
                pickBinCodes.Add(color.Item1, new Tuple<BinCodeColor, BitVector32, bool>(new BinCodeColor(color.Item2, color.Item1, 0), new BitVector32(), false));
            }

            waferMapManager.PickBinCodeList = waferMapManager.UpdateBinsFlags(pickBinCodes);
            if (MapSource != null)
                MapSource = waferMapManager.DrawWaferMapWithoutPackage(loadedFileName);
        }

        /// <summary>
        /// convert mit map (.fbm) to customer map format command
        /// </summary>
        private void OnConvertToCustomMapCommand()
        {
            string filename = "";
            string msg;
            var myDialog = new Microsoft.Win32.OpenFileDialog();
            myDialog.Filter = "Wafer Map Files(*.fbm)|*.fbm|All Files(*.*)|*.*";
            myDialog.CheckFileExists = true;
            myDialog.Multiselect = false;
            myDialog.RestoreDirectory = true;
            myDialog.InitialDirectory = MitLib.Infrastructure.Properties.Settings.Default.WaferMapFolder;
            if (myDialog.ShowDialog() != true)
            {
                msg = String.Format("Please select the MIT wafer map file to convert to customer map!");
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            string mitfilename = myDialog.FileName;
            MitLib.Infrastructure.Properties.Settings.Default.WaferMapFolder = Path.GetDirectoryName(mitfilename);

            if (!waferConversionService.IsFbmFile(mitfilename))
            {
                msg = String.Format("[{0}] is not mit fbm map file!", mitfilename);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            if (waferConversionService.ConvertToCustomerMapData("", mitfilename))
            {
                filename = waferConversionService.WaferMapObj.OutputFilename;


                string strdata = waferConversionService.ValidateMapFileCorrect(filename);
                if (!String.IsNullOrEmpty(strdata))
                {
                    // error
                    msg = strdata;
                }
                else
                {
                    msg = String.Format("Map file [{0}] conversion is successful!", filename);
                }
            }
            else
                msg = String.Format("Map file conversion FAILED!", filename);

            MessageBoxView messagebox1 = new MessageBoxView(msg);
            messagebox1.ShowDialog();
        }

        /// <summary>
        /// Print to flatbuffer map command
        /// </summary>
        private void OnPrintToFbmCommand()
        {
            string msg;
            var myDialog = new Microsoft.Win32.OpenFileDialog();
            myDialog.Filter = "Wafer Map Files(*.map)|*.map|All Files(*.*)|*.*";
            myDialog.CheckFileExists = true;
            myDialog.Multiselect = false;
            myDialog.RestoreDirectory = true;
            myDialog.InitialDirectory = MitLib.Infrastructure.Properties.Settings.Default.WaferMapFolder;
            if (myDialog.ShowDialog() != true)
            {
                msg = String.Format("Please select the MIT wafer map file(.map) to convert to (.fbm)!");
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            string mitfilename = myDialog.FileName;
            string ext = Path.GetExtension(myDialog.FileName);
            MitLib.Infrastructure.Properties.Settings.Default.WaferMapFolder = Path.GetDirectoryName(mitfilename);

            if (!waferConversionService.IsMapFile(mitfilename))
            {
                msg = String.Format("[{0}] is not mit map format file!", mitfilename);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            if (!waferConversionService.ConvertLegacyToFbm(mitfilename))
            {
                msg = String.Format("Fail to convert map Map file [{0}] to fbm file!", mitfilename);
            }
            else
            {
                string outputFile = mitfilename.Replace(".map", ".fbm");
                msg = String.Format("Fbm file [{0}] conversion is successful!", outputFile);
            }
            MessageBoxView messagebox1 = new MessageBoxView(msg);
            messagebox1.ShowDialog();
        }

        /// <summary>
        /// Print to map command
        /// </summary>
        private void OnPrintToMapCommand()
        {
            string msg;
            var myDialog = new Microsoft.Win32.OpenFileDialog();
            myDialog.Filter = "Wafer Map Files(*.fbm)|*.fbm|All Files(*.*)|*.*";
            myDialog.CheckFileExists = true;
            myDialog.Multiselect = false;
            myDialog.RestoreDirectory = true;
            myDialog.InitialDirectory = MitLib.Infrastructure.Properties.Settings.Default.WaferMapFolder;
            if (myDialog.ShowDialog() != true)
            {
                msg = String.Format("Please select the MIT wafer map file(.fbm) to convert to (.map)!");
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            string mitfilename = myDialog.FileName;
            string ext = Path.GetExtension(myDialog.FileName);
            MitLib.Infrastructure.Properties.Settings.Default.WaferMapFolder = Path.GetDirectoryName(mitfilename);

            if (!waferConversionService.IsFbmFile(mitfilename))
            {
                msg = String.Format("[{0}] is not mit fbm map file!", mitfilename);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            int binType = (IsASCII) ? 1 : 2;

            if (!waferConversionService.ConvertFbmToLegacy(mitfilename, (short)binType))
            {
                msg = String.Format("Fail to convert fbm Map file [{0}] to map file!", mitfilename);
            }
            else
            {
                string outputFile = mitfilename.Replace(".fbm", ".map");
                msg = String.Format("Map file [{0}] conversion is successful!", outputFile);
            }
            MessageBoxView messagebox1 = new MessageBoxView(msg);
            messagebox1.ShowDialog();
        }

        /// <summary>
        /// Click Map command
        /// </summary>
        private void OnClickMapCommand()
        {
            UpdateSelectedDie();
        }

        /// <summary>
        /// Zoom out command
        /// </summary>
        private void OnZoomOutComman()
        {
            OnMapScaleTransform(false);
        }

        /// <summary>
        /// Zoom in Command
        /// </summary>
        private void OnZoomInCommand()
        {
            OnMapScaleTransform(true);
        }

        /// <summary>
        /// Show ASCII conversion chart command
        /// </summary>
        private void OnShowASCIIConversionChartCommand()
        {
            Process anotherApps = Process.GetCurrentProcess();

            if (anotherApps != null)
            {
                if (anotherApps.MainWindowTitle != "Conversion Chart")
                {
                    ASCIIDataWindow asciidlg = new ASCIIDataWindow();
                    asciidlg.Show();
                }
            }
        }

        /// <summary>
        /// Empty Map Command
        /// </summary>
        //private void OnEmptyMapCommand()
        //{
        //    string msg;
        //    msg = string.Format("Confirm to empty map view?");
        //    ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(msg);
        //    confirmmessagebox.ShowDialog();
        //    if (confirmmessagebox.DialogResult == false)
        //    {
        //        return;
        //    }
        //}

        /// <summary>
        /// Load Map Command
        /// </summary>
        private void OnLoadMapCommand()
        {
            string filename = "";
            string msg;
            var myDialog = new Microsoft.Win32.OpenFileDialog();
            myDialog.Filter = "FB Map Files(*.fbm)|*.fbm|Wafer Map Files(*.map)|*.map|All Files(*.*)|*.*";
            myDialog.FilterIndex = 3;
            myDialog.CheckFileExists = true;
            myDialog.Multiselect = false;
            myDialog.RestoreDirectory = true;
            myDialog.InitialDirectory = MitLib.Infrastructure.Properties.Settings.Default.WaferMapFolder;
            if (myDialog.ShowDialog() != true)
            {
                msg = String.Format("Please select the wafer map file to load!");
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            StartTime();// start load wafer

            filename = myDialog.FileName;
            MitLib.Infrastructure.Properties.Settings.Default.WaferMapFolder = Path.GetDirectoryName(filename);
            string mitmapfile = filename;

            if (waferConversionService.IsMapFile(filename))
            {
                ;
            }
            else if (waferConversionService.IsFbmFile(filename))
            {
                ;
            }
            else
            {
                // cater for NEPES master file decoding
                if (!String.IsNullOrEmpty(waferConversionService.GetMasterMapExtension()))
                {
                    string masterFile = waferConversionService.ValidateMasterMapFile(myDialog.FileName);
                    if (String.IsNullOrEmpty(masterFile)) // master file
                    {
                        // process master file
                        string masterFilename = Path.GetFileNameWithoutExtension(myDialog.FileName);
                        string[] token = masterFilename.Split(new char[] { '(' });
                        string lotname = token[0];
                        // this will generate individual .fbm file
                        if (!waferConversionService.ConvertMasterMapFile(lotname))
                        {
                            // convert master map
                            msg = String.Format("Unknown Master Map File!\n[{0}]", filename);
                            MessageBoxView messagebox = new MessageBoxView(msg);
                            messagebox.ShowDialog();
                            return;
                        }

                        MessageBoxView msgBox = new MessageBoxView(
                            String.Format("Master Map File Decode Complete\nPlease load individual fbm map file from\n{0}",
                                                waferConversionService.WaferMapObj.OutputFolder));
                        msgBox.ShowDialog();
                        return;
                    }

                    // check whether belong to single file format
                    string strErr = waferConversionService.ValidateMapFileCorrect(myDialog.FileName);
                    if (!String.IsNullOrEmpty(strErr))
                    {
                        // not belong to single file format (LB Semi .tnr)
                        // invalid master file
                        MessageBoxView messagebox = new MessageBoxView(masterFile);
                        messagebox.ShowDialog();
                        return;
                    }

                    // continue to convert using single file format
                }

                // standard decoding single map file
                string strdata = waferConversionService.ValidateMapFileCorrect(myDialog.FileName);
                if (!String.IsNullOrEmpty(strdata))
                {
                    // error
                    msg = strdata;
                    MessageBoxView messagebox = new MessageBoxView(msg);
                    messagebox.ShowDialog();
                    return;
                }

                ///<summary>
                /// Loading Map from Datalog
                /// Reset this Notch Orientation Value to -1 to ensure not affected on Display Rotate Degree
                ///</summary>
                if (waferConversionService.WaferMapObj.PkgMapData != null)
                    waferConversionService.WaferMapObj.PkgMapData.NotchOrientation = -1;

                if (!waferConversionService.ConvertToMitMapData(filename))
                {
                    msg = String.Format("Unknown Map File!\n[{0}]", filename);
                    MessageBoxView messagebox = new MessageBoxView(msg);
                    messagebox.ShowDialog();
                    return;
                }

                mitmapfile = waferConversionService.WaferMapObj.OutputFilename;
            }

            WaferID = Path.GetFileNameWithoutExtension(filename);
            MapSource = waferMapManager.DrawWaferMapWithoutPackage(mitmapfile);
            loadedFileName = filename;
            NotchOrientation = waferMapManager.GetNotchOrientation();
            UpdateScaleAxes(waferMapManager.GetScaleNumbersTuple());
            StopTime(WaferID);
        }

        /// <summary>
        /// click Exit command
        /// </summary>
        private void OnExitCommand()
        {
            regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("HelpMainView", UriKind.Relative));
        }

        /// <summary>
        /// The MapDataMgr_PropertyChanged
        /// </summary>
        /// <param name="sender">The <see cref="object"/></param>
        /// <param name="e">The <see cref="PropertyChangedEventArgsEx{object}"/></param>
        private void MapDataMgr_PropertyChanged(object sender, PropertyChangedEventArgsEx<object> e)
        {
        }

        /// <summary>
        /// Package selected edit request event
        /// </summary>
        /// <param name="selectedPackageObj"></param>
        private void OnSelectedPackageEditRequest(object selectedPackageObj)
        {
            var selectedPacakge = selectedPackageObj as PackageData;
            //m_mapDataMgr.DrawMapWithPkg(new DefaultMap(selectedPacakge.PackageInfo), false); //Jannex
            NotchOrientation = 0;
            DrawMapScaleAxes();
        }

        /// <summary>
        /// Initialize UI
        /// </summary>
        private void InitializeUI()
        {
            //cmdEmptyMap = new DelegateCommand(OnEmptyMapCommand);
            CmdZoomIn = new DelegateCommand(OnZoomInCommand);
            CmdZoomOut = new DelegateCommand(OnZoomOutComman);
            cmdMouseClick = new DelegateCommand(OnClickMapCommand);
            cmdLoadMap = new DelegateCommand(OnLoadMapCommand);
            cmdExit = new DelegateCommand(OnExitCommand);
            cmdShowASCIIChart = new DelegateCommand(OnShowASCIIConversionChartCommand);
            cmdPrintToMap = new DelegateCommand(OnPrintToMapCommand);
            cmdPrintToFbm = new DelegateCommand(OnPrintToFbmCommand);
            cmbConvertToCust = new DelegateCommand(OnConvertToCustomMapCommand);

            IsASCII = false;
            IsDecimal = true;
            IsEnableZoomIn = true;
            IsEnableZoomOut = false;
        }

        /// <summary>
        /// The OnMapScaleTransform
        /// </summary>
        /// <param name="zoomin">The <see cref="bool"/></param>
        private void OnMapScaleTransform(bool zoomin)
        {
            if (zoomin)
            {
                if (Math.Round(ImgScaleX, 2) < Math.Round(m_orgScale[0] * 10, 2) && Math.Round(ImgScaleY, 2) < Math.Round(m_orgScale[1] * 10.2))
                {
                    ImgScaleX += m_orgScale[0];
                    ImgScaleY += m_orgScale[1];
                    IsEnableZoomOut = true;
                }
                else
                    IsEnableZoomIn = false;
            }
            else
            {
                if (Math.Round(ImgScaleX, 2) > Math.Round(m_orgScale[0], 2) && Math.Round(ImgScaleY, 2) > Math.Round(m_orgScale[1], 2))
                {
                    ImgScaleX -= m_orgScale[0];
                    ImgScaleY -= m_orgScale[1];
                    IsEnableZoomIn = true;
                }
                else
                    IsEnableZoomOut = false;
            }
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
        /// <summary>
        /// The ReadConfig
        /// </summary>
        private void ReadConfig()
        {
            IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
            m_bZeroBasedDieInfo = configIni.GetBool("Wafer Map", "Zero Based Die Info", "TRUE", true);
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

        private void UpdateScaleAxes(Tuple<List<ScaleNumber>, List<ScaleNumber>> scaleNumberLists)
        {
            HorizontalScaleNumber = new ObservableCollection<ScaleNumber>(scaleNumberLists.Item1);
            VerticalScaleNumber = new ObservableCollection<ScaleNumber>(scaleNumberLists.Item2);
        }
        /// <summary>
        /// Get thae map data from file
        /// </summary>
        /// <param name="filename"></param>
        private void GetMapData(string filename)
        {
            WaferMapInfo waferMapInfo = null;
            if (!mapService.IsFileExist(filename))
            {
                string msg;
                msg = String.Format("MIT Wafer Map file [{0}] is not exist!", filename);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }
            //waferMapInfo = mapService.GetMITWaferMapInfo(waferMapInfo, filename, waferConversionService);

            //waferMapData = mapService.GetMITWaferMapData(filename);

            //if (waferMapData == null)
            //    return;

            ////DEC 21 Map Viewer display data without rotation
            //waferMapDataHelper.RotateMapDataNUpdateDataWithFile(waferMapData, false);
            ////m_mapDataMgr.DrawMapWithMapFileData(); //Jannex
            //DrawMapScaleAxes();

            MapSource = waferMapManager.DrawWaferMapWithoutPackage(filename);
            loadedFileName = filename;
        }

        /// <summary>
        /// The DrawMapScaleAxes
        /// </summary>
        private void DrawMapScaleAxes()
        {
        }

        /// <summary>
        /// The UpdateSelectedDie
        /// </summary>
        private void UpdateSelectedDie()
        {
        }

        /// <summary>
        /// check bin code exist
        /// </summary>
        /// <param name="bincode"></param>
        /// <returns></returns>
        private bool IsExistingBincode(short bincode)
        {
            foreach (BinCodeColor data in BinCodeMap)
            {
                if (data.BinCode == bincode)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="UltData"></param>
        private void OnULTDataMapUpdate(string UltData)
        {
        }

        /// <summary>
        /// The OnMouseClick
        /// </summary>
        /// <param name="value">The <see cref="BinCodeColor"/></param>
        private void OnMouseClick(BinCodeColor value)
        {
            string str = String.Format("{0}", (int)value.BinCode);
            Color mediacolor = System.Windows.Media.Color.FromArgb(value.BinColor.A, value.BinColor.R, value.BinColor.G, value.BinColor.B);
            int colorCodeWithAlpha = BitConverter.ToInt32(new byte[] { mediacolor.B, mediacolor.G, mediacolor.R, mediacolor.A }, 0);

            PromptChangeBinCodeWindow dialog = new PromptChangeBinCodeWindow(str, colorCodeWithAlpha);

            dialog.ShowDialog();

            if (dialog.DialogResult == true)
            {
                value.BinColor = DrawingInfo.ConvertInt32ToColor(dialog.BinColor);
                int i = 0;
                foreach (BinCodeColor bincode in BinCodeMap)
                {
                    if (bincode.BinCode == value.BinCode)
                    {
                        bincode.BinColor = value.BinColor;

                        string strbincolor = String.Format("BinColor{0}", i);
                       // bincodeColorIni.IniWriteValue("Bin Color", strbincolor, strdata);
                        break;
                    }
                    i++;
                }

                string cBincode = dialog.BinCode;
                short shBincode = Convert.ToInt16(cBincode);

                bool bRet = IsExistingBincode(shBincode);
                if (bRet)
                {
                    //MessageBoxView msgbox = new MessageBoxView("Bincode is already exist! Please key in new one.");
                    //msgbox.ShowDialog();
                    return;
                }

                i = 0;
                foreach (BinCodeColor bincode in BinCodeMap)
                {
                    if (bincode.BinCode == value.BinCode)
                    {
                        bincode.BinCode = shBincode;
                        bincode.IsDecimal = IsDecimal;
                        string strbincode = String.Format("BinCode{0}", i);
                      //  bincodeColorIni.IniWriteValue("Bin Code", strbincode, cBincode);
                        break;
                    }
                    i++;
                }
                value.BinCode = shBincode;
            }
        }

        #endregion Private Methods

        #region Events & Delegates

        public event EventHandler IsActiveChanged;

        #endregion Events & Delegates
    }
}

///// <summary>
///// The OnSelectPackage
///// </summary>
///// <param name="pkg">The <see cref="PackageInfoDto"/></param>
//private void OnSelectPackage(PackageInfoDto pkg)
//{
//    m_mapDataMgr.DrawMapWithPkg(new DefaultMap(pkg), false);
//    NotchOrientation = (int)pkg.WaferNotchFlatOrientation;
//    DrawMapScaleAxes();
//}