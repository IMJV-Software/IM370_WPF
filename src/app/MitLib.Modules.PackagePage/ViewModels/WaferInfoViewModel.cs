namespace MitLib.Modules.PackagePage.ViewModels
{
    using Infrastructure.IniFile;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.PackageDatas;
    using MitLib.Infrastructure.PackageHandlers;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.DataConversion;
    using MitLib.InfrastructureModules.Events;
    using Properties;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel;
    using System.ComponentModel.Composition;
    using System.Linq;
    using System.Windows.Input;
    using Utility.IniFiles;
    using System.Collections.Specialized;
    using System.Diagnostics;
    using MitLib.Utility.Views;
    using System.Windows.Media;
    using MitLib.Utility;
    using MitLib.Infrastructure.Models;
    using MitLib.Infrastructure.Behavior;
    using MitLib.Infrastructure.Enums.WaferMap;
    using MitLib.Infrastructure.Logging;
    using System.IO;
    using MitLib.InfrastructureModules.DataRunId;
    using MitLib.InfrastructureModules.Data;

    [Export]
    public class WaferInfoViewModel : ViewModelBase, IHeaderInfoProvider<string>
    {
        private readonly IPackageHandler packageHandler;
        private readonly IEventAggregator eventAggregator;
        private readonly IMachineService machineService;
        private readonly IRegionManager regionManager;

        private RunModeEnum m_runMode;
        private PackageData selectedPackage;
        private PackageData pkgB4Update = new PackageData();
        private WaferSizeMetric _waferTypes = new WaferSizeMetric();
        List<Tuple<short, Color>> _colorlist = new List<Tuple<short, Color>>();
        public List<MyPickBinCode> PickBinCodelist = new List<MyPickBinCode>();
        private BitVector32 _isPickBin = new BitVector32();
        private GUILogData guilog = new GUILogData("Saving Device Parameters", "Package Name");
        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
        private RunId run = new RunId();

        public ICommand cmdUndo { get; set; }
        public ICommand cmdSave { get; set; }
        public ICommand cmdExit { get; set; }
        public ICommand cmdCreateDefaultMap { get; set; }
        public ICommand cmdShowASCIIChart { get; set; }
        public ICommand cmdShowWaferOrientationChart { get; set; }

        private double m_wafersize;

        public string GroupHeader
        {
            get { return this.GetValue(() => this.GroupHeader); }
            set { this.SetValue(() => this.GroupHeader, value); }
        }

        public string HeaderInfo
        {
            get
            {
                return Resources.THWaferInfo;
            }
        }

        public int ErrorCounter
        {
            get { return GetValue(() => ErrorCounter); }
            set
            {
                SetValue(() => ErrorCounter, value);
                IsDataValid = ErrorCounter == 0;
            }
        }

        public bool IsDataValid
        {
            get { return GetValue(() => IsDataValid); }
            set { SetValue(() => IsDataValid, value); }
        }

        public List<string> WaferSizeList
        {
            get { return this.GetValue(() => this.WaferSizeList); }
            set { this.SetValue(() => this.WaferSizeList, value); }
        }

        public string WaferSize
        {
            get { return this.GetValue(() => this.WaferSize); }
            set { this.SetValue(() => this.WaferSize, value); }
        }

        public double WaferEdgeClearence
        {
            get { return this.GetValue(() => this.WaferEdgeClearence); }
            set { this.SetValue(() => this.WaferEdgeClearence, value, false); }
        }

        public int NumOfWaferRow
        {
            get { return this.GetValue(() => this.NumOfWaferRow); }
            set { this.SetValue(() => this.NumOfWaferRow, value, false); }
        }

        public int NumOfWaferCol
        {
            get { return this.GetValue(() => this.NumOfWaferCol); }
            set { this.SetValue(() => this.NumOfWaferCol, value, false); }
        }

        public double StripSizeX
        {
            get { return this.GetValue(() => this.StripSizeX); }
            set { this.SetValue(() => this.StripSizeX, value, false); }
        }

        public double StripSizeY
        {
            get { return this.GetValue(() => this.StripSizeY); }
            set { this.SetValue(() => this.StripSizeY, value, false); }
        }

        public double DieSizeX
        {
            get { return this.GetValue(() => this.DieSizeX); }
            set { this.SetValue(() => this.DieSizeX, value, false); }
        }

        public double DieSizeY
        {
            get { return this.GetValue(() => this.DieSizeY); }
            set { this.SetValue(() => this.DieSizeY, value, false); }
        }

        public double DieGapX
        {
            get { return this.GetValue(() => this.DieGapX); }
            set { this.SetValue(() => this.DieGapX, value, false); }
        }

        public double DieGapY
        {
            get { return this.GetValue(() => this.DieGapY); }
            set { this.SetValue(() => this.DieGapY, value, false); }
        }

        public int NumOfIsland
        {
            get { return this.GetValue(() => this.NumOfIsland); }
            set { this.SetValue(() => this.NumOfIsland, value, false); }
        }

        public ObservableCollection<MyPickBinCode> BinCodeList
        {
            get { return this.GetValue(() => this.BinCodeList); }
            set { this.SetValue(() => this.BinCodeList, value); }
        }

        [ImportingConstructor]
        public WaferInfoViewModel(IRegionManager _regionManager, IEventAggregator _eventAggregator, IMachineService _machineService,
            IPackageHandler _packageHandler)
        {
            packageHandler = _packageHandler;
            this.eventAggregator = _eventAggregator;
            this.machineService = _machineService;
            this.regionManager = _regionManager;

            eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            eventAggregator.GetEvent<SelectedPackageEditRequestEvent>().Subscribe(OnSelectedPackageEditRequest, ThreadOption.UIThread);
            eventAggregator.GetEvent<BinCodeColorUpdateEvent>().Subscribe(UpdateBinCodeColorFromExternal, ThreadOption.PublisherThread);
            eventAggregator.GetEvent<DataLogLoadedPackageDisplayEvent>().Subscribe(OnDataLogLoadedPackageDisplay, ThreadOption.UIThread);
            eventAggregator.GetEvent<UpdateStripInfoEvent>().Subscribe(AutoUpdateStripInfo, ThreadOption.UIThread);

            this.cmdUndo = new DelegateCommand(this.OnUndoCommand);
            this.cmdSave = new DelegateCommand<object>(this.OnSaveCommand);
            this.cmdExit = new DelegateCommand(this.OnExitCommand);
            cmdCreateDefaultMap = new DelegateCommand(OnCreateDefaultMapCommand);
            cmdShowASCIIChart = new DelegateCommand(OnShowASCIIChart);
            cmdShowWaferOrientationChart = new DelegateCommand(OnShowWaferOrientationChart);

            IsDataValid = true;
        }

        private void OnRunModeStatus(RunModeEnum runmode)
        {
            m_runMode = runmode;
        }

        private void OnSelectedPackageEditRequest(object selectedPackageObj)
        {
            var selectedpackage = selectedPackageObj as PackageData;
            selectedPackage = selectedpackage;
            pkgB4Update = selectedPackage.DeepCopy();

            UpdateWaferInfo(selectedpackage);
            GroupHeader = HeaderInfo + "[ " + selectedpackage.Name + "]";
        }

        private void UpdateWaferInfo(PackageData pkgdata)
        {
            StripSizeX = pkgdata.PackageInfo.StripSizeX;
            StripSizeY = pkgdata.PackageInfo.StripSizeY;
            WaferEdgeClearence = pkgdata.PackageInfo.WaferEdgeClearance;
            NumOfWaferRow = (int)pkgdata.PackageInfo.NumofWaferRow;
            NumOfWaferCol = (int)pkgdata.PackageInfo.NumofWaferCol;
            DieSizeX = pkgdata.PackageInfo.DieSizeX;
            DieSizeY = pkgdata.PackageInfo.DieSizeY;
            DieGapX = pkgdata.PackageInfo.DieGapX;
            DieGapY = pkgdata.PackageInfo.DieGapY;
            NumOfIsland = pkgdata.PackageInfo.NumOfIsland;

            UpdateBinConversion(pkgdata);
        }

        private void UpdateBinConversion(PackageData packageData)
        {
            var pickModeList = BinCodeConversion.GetPickModeList(packageData.PackageInfo.PickBin);
            var pickBinCodeList = BinCodeConversion.GetPickBinCodeList(packageData.PackageInfo.BinConversion);

            List<MyPickBinCode> pickbinlist = new List<MyPickBinCode>();

            for (int i = 0; i < packageData.BinCodeShowCount && i < pickBinCodeList.Count; i++)
            {
                SolidColorBrush _bincolor = new SolidColorBrush(Colors.Gray);

                if (_colorlist != null)
                {
                    int index = _colorlist.FindIndex(x => x.Item1 == pickBinCodeList[i]);
                    if (index >= 0)
                    {
                        _bincolor = new SolidColorBrush(_colorlist[index].Item2);
                    }
                }
                pickbinlist.Add(new MyPickBinCode
                {
                    BinCodeName = String.Format("Bin {0}", i),
                    IsPickBin = pickModeList[i],
                    BinCode = pickBinCodeList[i],
                    BinColor = _bincolor
                });
            }

            short defaultbin = 60;
            if (pickbinlist.Count < packageData.BinCodeShowCount)
            {
                for (int i = pickbinlist.Count; i < packageData.BinCodeShowCount; i++)
                {
                    SolidColorBrush _bincolor = new SolidColorBrush(Colors.Gray);

                    if (_colorlist != null)
                    {
                        defaultbin = (short)(defaultbin + i);
                        var _bincode = GetDefaultBincode(pickBinCodeList, defaultbin);
                        int index = _colorlist.FindIndex(x => x.Item1 == _bincode);
                        if (index >= 0)
                        {
                            _bincolor = new SolidColorBrush(_colorlist[index].Item2);
                        }
                    }
                    pickbinlist.Add(new MyPickBinCode
                    {
                        BinCodeName = String.Format("Bin {0}", i),
                        IsPickBin = new BitVector32(),
                        BinCode = (short)(60 + i),
                        BinColor = _bincolor
                    });
                }
            }
            foreach (MyPickBinCode bincode in pickbinlist)
            {
                bincode.PropertyChanged += PickBinDataPropertyChanged;
            }
            PickBinCodelist = pickbinlist;
            BinCodeList = new ObservableCollection<MyPickBinCode>(pickbinlist);
        }

        private short GetDefaultBincode(List<short> Binlist, short data)
        {
            short defaultbincode = data;
            bool bgetdata = false;
            do
            {
                int index1 = Binlist.FindIndex(x => x == defaultbincode);
                if (index1 < 0)
                {
                    bgetdata = true;
                }
                else
                {
                    defaultbincode++;
                }
            } while (!bgetdata);

            return defaultbincode;
        }

        private void PickBinDataPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            
        }

        private void UpdateBinCodeColorFromExternal(List<Tuple<short, Color>> ColorList)
        {
            _colorlist = ColorList;
        }

        private void OnDataLogLoadedPackageDisplay(object loadedPackageObj)
        {
            OnSelectedPackageEditRequest(loadedPackageObj);
        }

        private void OnUndoCommand()
        {
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView("Confirm to undo changes?");
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }

            UpdateWaferInfo(selectedPackage);
        }

        private void OnSaveCommand(object bCheck)
        {
            bool m_bChecking = true;

            if (Convert.ToInt32(bCheck) == 0)
                m_bChecking = false; 

            if (m_bChecking == true)
            {
                if (RunTimeData.IsLotOpened())
                {
                    if (selectedPackage.Name == ((PackageData)packageHandler.GetPackageData()).Name)
                    {
                        MessageBoxView msgBox = new MessageBoxView("Can not modify current loaded package.");
                        msgBox.ShowDialog();
                        return;
                    }
                }
            }

            if (!IfSettingsValid(m_bChecking))
                return;

            if (m_bChecking == true)
            {
                ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView("Confirm to save changes?");
                confirmmessagebox.ShowDialog();
                if (confirmmessagebox.DialogResult == false)
                    return;
            }

            Mouse.OverrideCursor = Cursors.Wait;
            {
                OnSavePackage();

                bool writeRuntimeIni = (selectedPackage.Name == ((PackageData)packageHandler.GetPackageData()).Name);

                if (writeRuntimeIni)
                {
                    this.eventAggregator.GetEvent<WritePackageInfoEvent>().Publish(selectedPackage.Name);
                    this.eventAggregator.GetEvent<SaveCalculatedMotorPositionEvent>().Publish(new Tuple<string, int>(selectedPackage.Name, (int)ModdulesDotH.Modules.MODULE_GANTRY_TABLE));
                    this.eventAggregator.GetEvent<SaveCalculatedMotorPositionEvent>().Publish(new Tuple<string, int>(selectedPackage.Name, (int)ModdulesDotH.Modules.MODULE_CONVEYOR));
                    // trigger CRun::InitParameters()
                    this.eventAggregator.GetEvent<InitParametersEvent>().Publish(0);
                }
            }

            Mouse.OverrideCursor = Cursors.Arrow;
        }

        private bool IfSettingsValid(bool bCheck)
        {
            Tuple<int, int> maxRC = CalculateMaxRowCol();
            int maxRow = maxRC.Item1;
            int maxCol = maxRC.Item2;

            bool isValid = (NumOfWaferRow <= maxRow && NumOfWaferCol <= maxCol);

            if (!isValid)
            {
                MessageBoxView msgBox = new MessageBoxView(String.Format("The Max Row is {0}, Max Column is {1}. The value set is exceeded.\nPlease verify before save.", maxRow, maxCol));
                msgBox.ShowDialog();

                if (!bCheck)
                    this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_GANTRY_TABLE), (int)MessageEnum.ABORT_GET_MAP_FILE);

                return isValid;
            }

            isValid = IsAllBinCodeUnique();
            if (!isValid)
            {
                MessageBoxView mb = new MessageBoxView("Cannot save duplicate bin code. Please reset.");
                mb.ShowDialog();
                OnUndoCommand();
                return isValid;
            }
            
            return isValid;
        }

        private Tuple<int, int> CalculateMaxRowCol()
        {
            int maxRow, maxCol;

            double effectWaferDiameterX = StripSizeX / NumOfIsland;
            double effectWaferDiameterY = StripSizeY;

            maxRow = Convert.ToInt32(Math.Floor((effectWaferDiameterY) / (DieSizeY + DieGapY)));
            maxCol = Convert.ToInt32(Math.Floor((effectWaferDiameterX) / (DieSizeX + DieGapX)));
            return new Tuple<int, int>(maxRow, maxCol);
        }

        private bool IsAllBinCodeUnique()
        {
            List<short> bincodeAdded = new List<short>();

            foreach (var item in BinCodeList)
            {
                if (bincodeAdded.Contains(item.BinCode))
                {
                    return false;
                }

                bincodeAdded.Add(item.BinCode);
            }

            return true;
        }

        private void OnSavePackage()
        {
            if (!UpdatePkg())
                return;

            // log changes
            guilog.LogDifferences(pkgB4Update.PackageInfo, selectedPackage.PackageInfo);

            this.Log().InfoFormat("Successful to Save Package Data [{0}] at Wafer Info Page!", selectedPackage.Name);

            if (selectedPackage.Name == ((PackageData)packageHandler.GetPackageData()).Name)
                eventAggregator.GetEvent<UpdateULTWaferMapWithRunningPackage>().Publish(selectedPackage.PackageInfo);
        }

        private bool UpdatePkg()
        {
            try
            {
                Mouse.OverrideCursor = Cursors.Wait;

                GetPkgDataFromUI(selectedPackage.PackageInfo);
                if (!packageHandler.UpdatePackage(selectedPackage))
                {
                    string msg = String.Format("Fail to save package data {0}!", selectedPackage.Name);
                    MessageBoxView messagebox = new MessageBoxView(msg);
                    messagebox.ShowDialog();
                    return false;
                }

                return true;
            }
            finally
            {
                Mouse.OverrideCursor = Cursors.Arrow;
            }
        }

        private PackageInfo GetPkgDataFromUI(PackageInfo pkgInfo)
        {
            pkgInfo.StripSizeX = StripSizeX;
            pkgInfo.StripSizeY = StripSizeY; ;
            pkgInfo.WaferEdgeClearance = WaferEdgeClearence;
            pkgInfo.NumofWaferRow = NumOfWaferRow;
            pkgInfo.NumofWaferCol = NumOfWaferCol;
            pkgInfo.DieSizeX = DieSizeX;
            pkgInfo.DieSizeY = DieSizeY;
            pkgInfo.DieGapX = DieGapX;
            pkgInfo.DieGapY = DieGapY;
            pkgInfo.NumOfIsland = NumOfIsland;
           
            var PickBinCodeList = SavePickBins();
            var PickModeList = SavePickBinStatus();

            pkgInfo.BinConversion = BinCodeConversion.GetBinConversion(PickBinCodeList);
            pkgInfo.PickBin = BinCodeConversion.GetPickMode(PickModeList);
  
            return pkgInfo;
        }

        private List<short> SavePickBins()
        {
            List<short> pickBins = new List<short>();

            foreach (MyPickBinCode bincode in BinCodeList)
            {
                pickBins.Add(bincode.BinCode);
            }
            return pickBins;
        }

        private List<BitVector32> SavePickBinStatus()
        {
            List<BitVector32> pickModes = new List<BitVector32>();

            foreach (MyPickBinCode bincode in BinCodeList)
            {
                pickModes.Add(bincode.IsPickBin);
            }
            return pickModes;
        }

        private void OnExitCommand()
        {
            UpdateWaferInfo(selectedPackage);
            this.regionManager.RequestNavigate(RegionNames.PackageMainViewRegion, new Uri("PackageMgmtView", UriKind.Relative));
        }

        private void OnCreateDefaultMapCommand()
        {
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView("Do you want to create a default Wafer Map?");
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
                return;

            CreateDefaultMap();
        }

        private void CreateDefaultMap()
        {
            Tuple<int, int> maxRC = CalculateMaxRowCol();
            int maxRow = maxRC.Item1;
            int maxCol = maxRC.Item2;

            bool bRowOverSize = !MethodPool.IsWithinTol(NumOfWaferRow, 0, maxRow);
            bool bColOverSize = !MethodPool.IsWithinTol(NumOfWaferCol, 0, maxCol);
            string sMsg = String.Empty;
            ConfirmMessageBoxView msgBox;

            if (bColOverSize || bRowOverSize)
            {
                string sOversizeMsg = String.Empty;
                if (bRowOverSize && bColOverSize)
                    sOversizeMsg = String.Format("Row {0} Col {1}", NumOfWaferRow, NumOfWaferCol);
                else if (bColOverSize)
                    sOversizeMsg = String.Format("Col {0}", NumOfWaferCol);
                else if (bRowOverSize)
                    sOversizeMsg = String.Format("Row {0}", NumOfWaferRow);
                sMsg = String.Format("Calculated Max Row {0} Col {1}.\n{2} is oversize.\nDo you want to use calculated Max Row and Col?", maxRow, maxCol, sOversizeMsg);

                msgBox = new ConfirmMessageBoxView(sMsg);
                msgBox.ShowDialog();
                if (msgBox.DialogResult == false)//disable to generate oversize default wafermap
                {
                    return;
                }
                else
                {
                    // override with calculated
                    NumOfWaferRow = maxRow;
                    NumOfWaferCol = maxCol;
                }
            }
            else if (NumOfWaferRow != maxRow || NumOfWaferCol != maxCol) // different from calculated
            {
                // overwrite with calculated setting
                sMsg = String.Format("Calculated Max Row: {0} Col: {1}.\nDo you want to use calculated Max Row and Col?", maxRow, maxCol);
                msgBox = new ConfirmMessageBoxView(sMsg);
                msgBox.ShowDialog();
                if (msgBox.DialogResult == true)
                {
                    NumOfWaferRow = maxRow;
                    NumOfWaferCol = maxCol;
                }
            }
            else
            {
                // same as calculated setting. do nothing..
            }

            if (UpdatePkg())
            {
                var bincodedata = BinCodeList.FirstOrDefault(x => (x.IsPickedBin));
                var bincode = bincodedata.BinCode;

                eventAggregator.GetEvent<PkgDataCreateDefaultMapEvent>().Publish(new Tuple<short, string>(bincode, "Input"));

                if (selectedPackage.Name == ((PackageData)packageHandler.GetPackageData()).Name)
                {
                    eventAggregator.GetEvent<WritePackageInfoEvent>().Publish(selectedPackage.Name);
                    this.eventAggregator.GetEvent<InitParametersEvent>().Publish(0);

                }
            }
        }

        private void OnShowASCIIChart()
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

        private void OnShowWaferOrientationChart()
        {
            string pathToHtmlFile = "\"D:\\Machine\\Graphics\\Wafer Orientation.htm\"";
            var proc = Process.Start(@"hh.exe ", pathToHtmlFile);
        }

        private void AutoUpdateStripInfo(int Info)
        {
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

            string VisionShareFilePath = configIni.GetString(IniConstData.GP_VISION_SECTION_NAME, "Vision Share Folder Path", IniConstData.VisionShareFilePath_INI);
            string VisionShareFolderFile = VisionShareFilePath + "Strip Info.txt";
            FileInfo Fileinfo = new FileInfo(VisionShareFolderFile);

            if (!File.Exists(VisionShareFolderFile))
            {
                MessageBoxView msgBox = new MessageBoxView("Strip Info File Not Able to Read.");
                msgBox.ShowDialog();

                this.machineService.SendMessageToHandler(run.Id(RunClasses.RUN_CLASS_GANTRY_TABLE), (int)MessageEnum.ABORT_GET_MAP_FILE);
                Mouse.OverrideCursor = Cursors.Arrow;

                return;
            }

            string m_stext = System.IO.File.ReadAllText(VisionShareFolderFile);
            string m_stextdetail = m_stext.Replace("\n", "");
            string[] m_stextline = m_stextdetail.Split('\r');

            StripSizeX              = Convert.ToDouble(m_stextline[1].Split('=').Last());
            StripSizeY              = Convert.ToDouble(m_stextline[2].Split('=').Last());
            NumOfWaferRow           = Convert.ToInt32(m_stextline[3].Split('=').Last());
            NumOfWaferCol           = Convert.ToInt32(m_stextline[4].Split('=').Last());
            DieSizeX                = Convert.ToDouble(m_stextline[5].Split('=').Last());
            DieSizeY                = Convert.ToDouble(m_stextline[6].Split('=').Last());
            DieGapX                 = Convert.ToDouble(m_stextline[7].Split('=').Last());
            DieGapY                 = Convert.ToDouble(m_stextline[8].Split('=').Last());
            NumOfIsland             = Convert.ToInt32(m_stextline[9].Split('=').Last());

            OnSaveCommand(Info);

            this.eventAggregator.GetEvent<AutoCreateStripMapEvent>().Publish(Info);

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
        }
    }

    public class MyPickBinCode : ViewModelBase
    {
        private BitVector32 _isPickBin = new BitVector32();

        public string BinCodeName
        {
            get { return GetValue(() => BinCodeName); }
            set { SetValue(() => BinCodeName, value); }
        }

        public short BinCode
        {
            get { return GetValue(() => BinCode); }
            set { SetValue(() => BinCode, value, false); }
        }

        public SolidColorBrush BinColor
        {
            get { return GetValue(() => BinColor); }
            set { SetValue(() => BinColor, value, false); }
        }

        public bool IsPickedBin
        {
            get
            {
                return _isPickBin[0x1];
            }
            set
            {
                _isPickBin[0x1] = value;
            }
        }

        public BitVector32 IsPickBin
        {
            get
            {
                return _isPickBin;
            }
            set
            {

                _isPickBin = value;
            }
        }

        public MyPickBinCode()
        {
            BinCodeName = "";
            BinCode = 0;
            IsPickedBin = false;
        }

        public MyPickBinCode(MyPickBinCode copyFrom)
        {
            BinCodeName = copyFrom.BinCodeName;
            IsPickBin = copyFrom.IsPickBin;
            BinCode = copyFrom.BinCode;
            BinColor = copyFrom.BinColor;
        }        
    }
}
