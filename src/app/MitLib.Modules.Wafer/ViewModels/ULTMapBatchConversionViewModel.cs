// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ULTMapBatchConversionViewModel.cs" company="MIT">
//
// </copyright>
// <summary>
//   The ULT Map Batch Conversion View Model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------


namespace MitLib.Modules.Wafer.ViewModels
{
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.DataConversion;
    using MitLib.Modules.Wafer.Data;
    using MitLib.Utility;
    using MitLib.Utility.IniFiles;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel;
    using System.ComponentModel.Composition;
    using System.Linq;
    using System.Threading;
    using System.Windows.Forms;
    using System.Windows.Input;
    using System.Windows.Media;
    using MitLib.Infrastructure.Models;
    using Microsoft.Practices.Prism.Regions;
    using System.IO;
    using MitLib.Modules.Wafer.Service;
    using MitLib.Modules.WaferMap.Interfaces;
    using MitLib.Infrastructure;

    /// <summary>
    /// ULTMapBatchConversionViewModel
    /// </summary>
    [Export]
    public class ULTMapBatchConversionViewModel : ViewModelBase, IActiveAware
    {
        #region Fields

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        /// <summary>
        /// the region manager
        /// </summary>
        private readonly IRegionManager regionManager;

        /// <summary>
        /// the wafer factory service
        /// </summary>
        private readonly IWaferFactoryService waferConversionService;

        /// <summary>
        /// the language service
        /// </summary>
        private readonly ILanguageSevice languageService;

        /// <summary>
        /// the ult fbmap service
        /// </summary>
        private ULTFbMapService ultFBMapService = new ULTFbMapService();

        /// <summary>
        /// the ult default ult path
        /// </summary>
        public const string DEFAULT_ULT_PATH = @"D:\Machine\Ult-MapData";

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ULTMapBatchConversionViewModel"/> class.
        /// </summary>

        [ImportingConstructor]
        public ULTMapBatchConversionViewModel(IEventAggregator _eventAggregator, IRegionManager _regionManager, IWaferFactoryService _waferFactoryService, ILanguageSevice _languageService)
        {
            this.eventAggregator = _eventAggregator;
            this.regionManager = _regionManager;
            this.waferConversionService = _waferFactoryService;
            this.languageService = _languageService;

            this.cmdLoadedCommand = new DelegateCommand(this.OnLoaded);
            this.cmdSetSourceDir = new DelegateCommand(this.OnSelectSourceDirectory);
            this.cmdSetDestiDir = new DelegateCommand(this.OnSetDestinationDirectory);
            this.cmdBatchSet = new DelegateCommand(this.OnBatchSet);
            this.cmdConvert = new DelegateCommand(this.OnConvert);
            this.cmdExit = new DelegateCommand(this.OnExit);

            this.UpdateLanguageMenu();
        }

        #endregion Constructors and Destructors

        #region Active Page Properties and function

        private bool m_active;

        public event EventHandler IsActiveChanged;

        public bool IsActive
        {
            get { return m_active; }
            set { m_active = value; }
        }

        #endregion Active Page Properties and function

        #region Public Properties

        /// <summary>
        /// Gets or sets the Loaded command.
        /// </summary>
        public ICommand cmdLoadedCommand { get; set; }

        /// <summary>
        /// Gets or sets the source directory command.
        /// </summary>
        public ICommand cmdSetSourceDir { get; set; }

        /// <summary>
        /// Gets or sets the destination directory command.
        /// </summary>
        public ICommand cmdSetDestiDir { get; set; }

        /// <summary>
        /// Gets or sets the batch set command.
        /// </summary>
        public ICommand cmdBatchSet { get; set; }

        /// <summary>
        /// Gets or sets the Convert command.
        /// </summary>
        public ICommand cmdConvert { get; set; }

        /// <summary>
        /// Gets or sets the Exit command.
        /// </summary>
        public ICommand cmdExit { get; set; }

        /// <summary>
        /// SourceDirectoryName
        /// </summary>
        public string SourceDirectoryName
        {
            get { return this.GetValue(() => this.SourceDirectoryName); }
            set { this.SetValue(() => this.SourceDirectoryName, value); }
        }

        /// <summary>
        /// DestiDirectoryName
        /// </summary>
        public string DestiDirectoryName
        {
            get { return this.GetValue(() => this.DestiDirectoryName); }
            set { this.SetValue(() => this.DestiDirectoryName, value); }
        }

        /// <summary>
        /// IsSelectAll
        /// </summary>
        public bool IsSelectAll
        {
            get { return GetValue(() => IsSelectAll); }
            set { SetValue(() => IsSelectAll, value); }
        }

        /// <summary>
        /// LotBatchList
        /// </summary>
        public ObservableCollection<ULTMapBatchInfo> LotBatchList
        {
            get { return this.GetValue(() => this.LotBatchList); }
            set { this.SetValue(() => this.LotBatchList, value); }
        }

        #endregion

        #region Public Functions
        /// <summary>
        /// Function to load page
        /// </summary>
        private void OnLoaded()
        {
            if (IsActive)
            {
                SourceDirectoryName = DestiDirectoryName = DEFAULT_ULT_PATH;
                IsSelectAll = false;
                UpdateLotBatchList();
            }
        }

        /// <summary>
        /// Function to select Source Directory and Refresh lot files names
        /// </summary>
        private void OnSelectSourceDirectory()
        {
            using (var folderBrowseDlg = new FolderBrowserDialog())
            {
                if (folderBrowseDlg.ShowDialog() != DialogResult.OK)
                {
                    string msg = "Please select the source directory for conversion data!";
                    MessageBoxView messagebox = new MessageBoxView(msg);
                    messagebox.ShowDialog();
                    return;
                }
                SourceDirectoryName = folderBrowseDlg.SelectedPath;
            }

            IsSelectAll = false;
            UpdateLotBatchList();
        }

        /// <summary>
        /// Function to Set Destination Directory
        /// </summary>
        private void OnSetDestinationDirectory()
        {
            using (var folderBrowseDlg = new FolderBrowserDialog())
            {
                if (folderBrowseDlg.ShowDialog() != DialogResult.OK)
                {
                    string msg = "Please select the destinated directory for convertion data!";
                    MessageBoxView messagebox = new MessageBoxView(msg);
                    messagebox.ShowDialog();
                    return;
                }
                DestiDirectoryName = folderBrowseDlg.SelectedPath;
            }
        }

        /// <summary>
        /// Function to auto select all
        /// </summary>
        private void OnBatchSet()
        {
            LotBatchList.ToList().ForEach(x => x.IsSelected = IsSelectAll);
        }

        /// <summary>
        /// Function to convert data
        /// </summary>
        private void OnConvert()
        {
            List<ULTMapBatchInfo> SelectedLotBatchList = LotBatchList.Where(x => x.IsSelected).ToList();
            if (SelectedLotBatchList == null || (SelectedLotBatchList.Count() == 0))
            {
                MessageBoxView msgBox = new MessageBoxView("Please select ONE specific file to convert!");
                msgBox.ShowDialog();
                return;
            }

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

            bool bSuccess = ConvertSelectedBatchData(SelectedLotBatchList);

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;

            string msg;
            if (!bSuccess)
            {
                msg = String.Format("Invalid data to convert!");
            }
            else
            {
                msg = String.Format("Converted data [{0}] is successful!", DestiDirectoryName);
            }

            MessageBoxView messagebox = new MessageBoxView(msg);
            messagebox.ShowDialog();
        }

        /// <summary>
        /// Function to exit
        /// </summary>
        private void OnExit()
        {
            this.eventAggregator.GetEvent<NavigateToDatalogViewEvent>().Publish("ULTWaferMapView");
        }

        /// <summary>
        /// UpdateLotBatchList
        /// </summary>
        private void UpdateLotBatchList()
        {
            //Use try catch for user authorization issues
            try
            {
                List<string> lotBatchList = new List<string>(Directory.EnumerateDirectories(SourceDirectoryName));
                LotBatchList = new ObservableCollection<ULTMapBatchInfo>();
                foreach (var lotbatch in lotBatchList)
                {
                    //Filter folder including (*.fbu) file only
                    var strfbubatch = System.IO.Directory.GetFiles(lotbatch, "*.fbu", SearchOption.TopDirectoryOnly);
                    if (strfbubatch.Count() != 0)
                    {
                        string strlotnumber = Path.GetFileName(lotbatch);
                        LotBatchList.Add(new ULTMapBatchInfo(strlotnumber));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBoxView msgBox = new MessageBoxView(ex.Message);
                msgBox.ShowDialog();
            }
        }

        /// <summary>
        /// ConvertSelectedBatchData
        /// </summary>
        /// <param name="SelectedLotBatchList"></param>
        /// <returns></returns>
        private bool ConvertSelectedBatchData(List<ULTMapBatchInfo> SelectedLotBatchList)
        {
            bool bValid = false;
            foreach (var lotbatch in SelectedLotBatchList)
            {
                string strlotbatchdir = String.Format("{0}\\{1}", SourceDirectoryName, lotbatch.LotNumber);

                if (!Directory.Exists(strlotbatchdir))
                {
                    return false;
                }

                //Get all (*.fbu) files
                string[] fbuFileList = System.IO.Directory.GetFiles(strlotbatchdir, "*.fbu", SearchOption.TopDirectoryOnly);
                foreach (var fbufile in fbuFileList)
                {
                    string strfilename = Path.GetFileName(fbufile);
                    string strfbuname = Path.GetFileNameWithoutExtension(fbufile);
                    string strfbufiledir = String.Format("{0}\\{1}", strlotbatchdir, strfilename);

                    if (DataConversionFbuToUlt(strfbufiledir, lotbatch.LotNumber, strfbuname))
                    {
                        bValid = true;
                    }
                }
            }
            return bValid;
        }

        /// <summary>
        /// Function to cvonert data from (.fbu) to (.ult)
        /// </summary>
        /// <param name="fbuFileDir"></param>
        /// <param name="lotNumber"></param>
        /// <returns></returns>
        private bool DataConversionFbuToUlt(string strfbudir, string strlotnumber, string strfbuname)
        {
            ULTMapInfo ultInfoDto = ultFBMapService.GetULTMITWaferMapData(strfbudir);
            if (ultInfoDto == null)
            {
                return false;
            }

            string strdestifile = GetDestinatedUltFile(strlotnumber, strfbuname);
            FileStream stream = File.Create(strdestifile);
            if (stream == null)
            {
                return false;
            }
            stream.Close();

            StreamWriter file = new StreamWriter(strdestifile, false);

            string txtLine = "";
            txtLine = String.Format("WAFER_FAB    = {0}", ultInfoDto.WaferFab);
            file.WriteLine(txtLine);

            txtLine = String.Format("FAB_CODE     = {0}", ultInfoDto.FabCode);
            file.WriteLine(txtLine);

            txtLine = String.Format("INT_CODE     = {0}", ultInfoDto.IntCode);
            file.WriteLine(txtLine);

            txtLine = String.Format("LOT_NUM      = {0}", ultInfoDto.LotId);
            file.WriteLine(txtLine);

            txtLine = String.Format("DEVICE       = {0}", ultInfoDto.DeviceName);
            file.WriteLine(txtLine);

            txtLine = String.Format("DESIGN_ID    = {0}", ultInfoDto.DesignId);
            file.WriteLine(txtLine);

            txtLine = String.Format("LAYOUT       = {0}", ultInfoDto.Layout);
            file.WriteLine(txtLine);

            txtLine = String.Format("SCRIB_ID     = {0}", "");
            file.WriteLine(txtLine);

            txtLine = String.Format("SCRIB_LOT    = {0}", ultInfoDto.ScribLot);
            file.WriteLine(txtLine);

            txtLine = String.Format("WAFER_NUM    = {0}", ultInfoDto.WaferId);
            file.WriteLine(txtLine);

            txtLine = String.Format("MAP_IDTYPE   = {0}", ultInfoDto.MapIdType);
            file.WriteLine(txtLine);

            txtLine = String.Format("REFCHIP_NO   = {0}", ultInfoDto.RefDieNum);
            file.WriteLine(txtLine);

            if (ultInfoDto.RefDie != null)
            {
                txtLine = String.Format("REFCHIP_XYLOC= {0},{1}", ultInfoDto.RefDie.X, ultInfoDto.RefDie.Y);
            }
            else
            {
                txtLine = String.Format("REFCHIP_XYLOC= {0},{1}", 0, 0);
            }

            file.WriteLine(txtLine);

            txtLine = String.Format("REFCHIP_DIR  = {0}", ultInfoDto.RefChipDir);
            file.WriteLine(txtLine);

            txtLine = String.Format("ROT_ANGLE    = {0}", ultInfoDto.Notch);
            file.WriteLine(txtLine);

            txtLine = String.Format("PICK_ANGLE    = {0}", ultInfoDto.PickDegree);
            file.WriteLine(txtLine);

            txtLine = String.Format("MAX ROW/COL  = {0},{1}", ultInfoDto.MaxRows, ultInfoDto.MaxCols);
            file.WriteLine(txtLine);

            if (ultInfoDto.StartLoc != null)
            {
                txtLine = String.Format("START_XYLOC  = {0},{1}", ultInfoDto.StartLoc.X, ultInfoDto.StartLoc.Y);
            }
            else
            {
                txtLine = String.Format("START_XYLOC  = {0},{1}", 0, 0);
            }
            file.WriteLine(txtLine);

            txtLine = String.Format("X_SIZE       = {0:0.000000}", ultInfoDto.DeviceWidth);
            file.WriteLine(txtLine);

            txtLine = String.Format("Y_SIZE       = {0:0.000000}", ultInfoDto.DeviceHeight);
            file.WriteLine(txtLine);

            txtLine = String.Format("X_GAP        = {0:0.000000}", ultInfoDto.DieGapX);
            file.WriteLine(txtLine);

            txtLine = String.Format("Y_GAP        = {0:0.000000}", ultInfoDto.DieGapY);
            file.WriteLine(txtLine);

            txtLine = String.Format("EDGE_CLEARANCE= {0}", ultInfoDto.EdgeClearance);
            file.WriteLine(txtLine);

            txtLine = String.Format("WAFER_SIZE   = {0}", ultInfoDto.WaferSize);
            file.WriteLine(txtLine);

            file.WriteLine();

            file.WriteLine("INTAPE_DATA:");
            file.WriteLine("----------");

            for (int nRow = 0; nRow < ultInfoDto.MaxRows; nRow++)
            {
                string rowdata = "";
                string lastrowdata = "";
                for (int nCol = 0; nCol < ultInfoDto.MaxCols; nCol++)
                {
                    // 12 characters Format
                    // PC + RejCode + Reel + Pocket
                    // Puuurrrppppp
                    // P = PC(1) ,uuu = App (1) + rejCode(2), rrr = reel #(3), ppppp = pocket(5)

                    // uuu
                    // Reject code format
                    // 000
                    //  ^^^^^^-- Rej Code : 00,01,02,...,99
                    // ^--AppNumber : 1,2..9,A,B

                    //Intape Data
                    /* 000000000000 000000000000 |0
                       000000000000 000000000000 |1
                      ---000----+---001----+ */

                    int pcNo = ultInfoDto.ULTBins[nRow][nCol].PCNoInt;
                    int appNo = ultInfoDto.ULTBins[nRow][nCol].AppCodeInt;
                    int rejCode = ultInfoDto.ULTBins[nRow][nCol].RejectCodeInt;
                    int reelNo = ultInfoDto.ULTBins[nRow][nCol].ReelNumberInt;
                    int pocketNo = ultInfoDto.ULTBins[nRow][nCol].PocketNumberInt;

                    rowdata += String.Format("{0:D1}{1:X}{2:D2}{3:D3}{4:D5} ", pcNo, appNo, rejCode, reelNo, pocketNo);
                    if (nCol + 1 == ultInfoDto.MaxCols)
                    {
                        rowdata += String.Format("| {0}", nRow);
                    }

                    if (nRow + 1 == ultInfoDto.MaxRows)
                    {
                        lastrowdata += String.Format("---{0:D3}----+", nCol);
                    }

                }

                file.WriteLine(rowdata);

                if (!String.IsNullOrEmpty(lastrowdata))
                {
                    file.WriteLine(lastrowdata);
                }
            }

            file.Flush();
            file.Close();

            return true;
        }

        /// <summary>
        /// GetDestinatedUltFile
        /// </summary>
        /// <param name="strfbudir"></param>
        /// <param name="strlotnumber"></param>
        /// <returns></returns>
        private string GetDestinatedUltFile(string strlotnumber, string strfbuname)
        {
            string strdestidir = String.Format("{0}\\{1}", DestiDirectoryName, strlotnumber);
            if (!Directory.Exists(strdestidir))
            {
                Directory.CreateDirectory(strdestidir);
            }

            string strdestiult = String.Format("{0}\\{1}.ult", strdestidir, strfbuname);

            return strdestiult;
        }

        #endregion

        #region public LanguageProperties and Methods

        /// <summary>
        /// LGULTMapBatchConversion
        /// </summary>
        public string LGULTMapBatchConversion
        {
            get { return GetValue(() => LGULTMapBatchConversion); }
            set { SetValue(() => LGULTMapBatchConversion, value); }
        }

        /// <summary>
        /// LGConvertData
        /// </summary>
        public string LGConvertData
        {
            get { return GetValue(() => LGConvertData); }
            set { SetValue(() => LGConvertData, value); }
        }

        /// <summary>
        /// LGConvert
        /// </summary>
        public string LGConvert
        {
            get { return GetValue(() => LGConvert); }
            set { SetValue(() => LGConvert, value); }
        }

        /// <summary>
        /// LGExit
        /// </summary>
        public string LGExit
        {
            get { return GetValue(() => LGExit); }
            set { SetValue(() => LGExit, value); }
        }

        /// <summary>
        /// UpdateLanguageMenu
        /// </summary>
        public void UpdateLanguageMenu()
        {
            LGULTMapBatchConversion = languageService.GetDatalogLanguageName("ULT Map Batch Conversion");
            LGConvertData = languageService.GetDatalogLanguageName("Data Conversion");
            LGConvert = languageService.GetDatalogLanguageName("Convert");
            LGExit = languageService.GetCommonLanguageName("Exit");
        }

        #endregion

        public class ULTMapBatchInfo : ViewModelBase
        {
            /// <summary>
            /// LotNumber
            /// </summary>
            public string LotNumber
            {
                get { return this.GetValue(() => this.LotNumber); }
                set { this.SetValue(() => this.LotNumber, value); }
            }

            /// <summary>
            /// IsSelected
            /// </summary>
            public bool IsSelected
            {
                get { return GetValue(() => IsSelected); }
                set { SetValue(() => IsSelected, value); }
            }

            /// <summary>
            /// ULTMapBatchInfo
            /// </summary>
            /// <param name="strlotNumber"></param>
            /// <param name="bselect"></param>
            public ULTMapBatchInfo(string strlotnumber, bool bselect = false)
            {
                this.LotNumber = strlotnumber;
                this.IsSelected = bselect;
            }
        }
    }
}
