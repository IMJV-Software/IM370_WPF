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

    [Export]
    public class BinCodeColorViewModel : ViewModelBase, IActiveAware
    {
        #region Fields

        private const string BINCODE_SECTION_NAME = "Bin Code Color Code";
        private const string ULT_BINCODE_SECTION_NAME = "Reject Code Color Code";

        /// <summary>
        /// machineService
        /// </summary>
        private readonly IMachineService machineService;

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator m_eventAggregator { get; set; }

        //List<MyBincode> mapbincodelist = new List<MyBincode>();
        private List<MyBincode> ultbincodelist = new List<MyBincode>();

        private List<MyBincode> m_mapbincodelist = new List<MyBincode>();

        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
        private IniFile ultIni = new IniFile(IniConstData.ULT_INI);
        private IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);
        private IniFile mitviewerbinIni = new IniFile(IniConstData.MITVIEWER_BINCODE_INI);

        private bool Ismapdirty = false;
        private bool Isultdirty = false;

        /// <summary>
        /// Config ini file
        /// </summary>
        private IniFile machineIni = new IniFile(IniConstData.MACHINE_INI);

        private bool m_IsBinCodeListRequested;

        /// <summary>
        /// Config ini file
        /// </summary>
        public bool IsTextChanged { set; get; }

        #endregion Fields

        [ImportingConstructor]
        public BinCodeColorViewModel(IMachineService _machineService, IEventAggregator _eventAggregator)
        {
            this.machineService = _machineService;
            this.EventAggregator = _eventAggregator;

            AssignEvent();

            this.cmdUndo = new DelegateCommand(this.OnUndo);
            this.cmdSave = new DelegateCommand(this.OnSave);
            this.cmdLoadedCommand = new DelegateCommand(this.onLoaded);
            this.cmdUnLoadedCommand = new DelegateCommand(this.onUnloaded);

            UpdateMapBinCodeListData(true);// for map bin code
            UpdateMapBinCodeListData(false);// for ult bin code
        }

        #region Active Page Properties and function

        private bool m_active;

        public event EventHandler IsActiveChanged;

        public bool IsActive
        {
            get { return m_active; }
            set
            {
                m_active = value;
                // if (value)
                // {
                //    onLoaded();
                // }
                // else
                // {
                //     onUnloaded();
                // }
            }
        }

        #endregion Active Page Properties and function

        #region Public Properties

        /// <summary>
        ///     Gets the header info.
        /// </summary>
        public string HeaderInfo
        {
            get
            {
                return "Bin Code Color";
            }
        }

        /// <summary>
        /// Gets or sets the View Event Log command.
        /// </summary>
        public ICommand cmdUndo { get; set; }

        /// <summary>
        /// Gets or sets the Save command.
        /// </summary>
        public ICommand cmdSave { get; set; }

        /// <summary>
        /// Gets or sets the Loaded Command.
        /// </summary>
        public ICommand cmdLoadedCommand { get; set; }

        /// <summary>
        /// Gets or sets the Loaded Command.
        /// </summary>
        public ICommand cmdUnLoadedCommand { get; set; }

        public List<BinCodeColor> BinCodeMap
        {
            get { return GetValue(() => BinCodeMap); }
            set
            {
                this.SetValue(() => this.BinCodeMap, value);
            }
        }

        /// <summary>
        /// AutoRejectCodeList
        /// </summary>
        public ObservableCollection<MyBincode> MapBinCodeList
        {
            get
            {
                return this.GetValue(() => this.MapBinCodeList);
            }

            set
            {
                this.SetValue(() => this.MapBinCodeList, value);
            }
        }

        /// <summary>
        /// ULTBinCodeList
        /// </summary>
        public ObservableCollection<MyBincode> ULTBinCodeList
        {
            get
            {
                return this.GetValue(() => this.ULTBinCodeList);
            }

            set
            {
                this.SetValue(() => this.ULTBinCodeList, value);
            }
        }

        public IEventAggregator EventAggregator
        {
            get { return m_eventAggregator; }
            set { m_eventAggregator = value; }
        }

        public List<MyBincode> mapbincodelist
        {
            get { return m_mapbincodelist; }
            set
            {
                string[] ignorestring = { "BinCode", "BinCodeString" };
  
                m_mapbincodelist = value;
                List<Tuple<short, Color>> ColorList = InitializeUpdateBinCode();
                m_eventAggregator.GetEvent<BinCodeColorUpdateEvent>().Publish(ColorList);
            }
        }

        #endregion Public Properties

        #region Private Methods

        private void AssignEvent()
        {
            this.m_eventAggregator.GetEvent<MachineControlMessageReceivedEvent>().Subscribe(this.OnMachineControlMessageReceived, ThreadOption.UIThread);

           // m_eventAggregator.GetEvent<BinCodeColorUpdateRequestEvent>().Subscribe(UpdateMapBinCodeListData, ThreadOption.PublisherThread);
        }

        #endregion Private Methods

        #region Public Methods
        /// <summary>
        /// Undo command function
        /// </summary>
        public void OnUndo()
        {
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView("Do you really want to undo the changes?", "Virtual Home: Confirm");
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }
            onLoaded();
        }

        /// <summary>
        /// Save command function
        /// </summary>
        public void OnSave()
        {
            if (!Ismapdirty && !Isultdirty)
            {
                MessageBoxView msgBox = new MessageBoxView("Bin code color is not Changed! No New Color to Save!");
                msgBox.Title = "Bin code Setting";
                msgBox.ShowDialog();
                return;
            }
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView("Do you really want to save changes?", "Virtual Home: Confirm");
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
            if (Ismapdirty)
            {
                Ismapdirty = false;
                SaveBinCodeData(true);
                UpdateMapBinCodeListData(true);// for map bin code
            }
            if (Isultdirty)
            {
                Isultdirty = false;
                SaveBinCodeData(false);
                UpdateMapBinCodeListData(false);// for ult bin code
            }
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;

            this.machineService.SendCommand(CommandString.CMD_INITPARAMETERS);
            //Thread.Sleep(500);
            //List<Tuple<short, Color>> ColorList = InitializeUpdateBinCode();
            //m_eventAggregator.GetEvent<BinCodeColorUpdateEvent>().Publish(ColorList);
            MessageBoxView msgBox1 = new MessageBoxView("Save Data is completed!");
            msgBox1.Title = "Bin code Setting";
            msgBox1.ShowDialog();
        }

        public List<Tuple<short, Color>> InitializeUpdateBinCode()
        {
            List<Tuple<short, Color>> tupleList = new List<Tuple<short, Color>>();

            foreach (var tempListItem in mapbincodelist)
            {
                Tuple<short, Color> tempTuple = new Tuple<short, Color>(Convert.ToInt16(tempListItem.BinCodeString), tempListItem.BinColor);
                tupleList.Add(tempTuple);
            }

            return tupleList;
        }
        /// <summary>
        /// UpdateInitialBinColor
        /// </summary>
        public void UpdateInitialBinColor()
        {
            foreach (MyBincode bincode in mapbincodelist)
            {
                Color mediacolor = System.Windows.Media.Color.FromArgb(bincode.BinColor.A, bincode.BinColor.R, bincode.BinColor.G, bincode.BinColor.B);

                foreach (BinCodeColor bincolor in BinCodeMap)
                {
                    if (bincolor.BinCode == bincode.BinCode)
                    {
                        bincolor.BinColor = bincode.BinColor;
                    }
                }
               
            }
            int n = 0;
            List<Color> ColorList = new List<Color>();
            foreach (BinCodeColor bincolor in BinCodeMap)
            {
                Color mediacolor = Color.FromArgb(bincolor.BinColor.A, bincolor.BinColor.R, bincolor.BinColor.G, bincolor.BinColor.B);

                DrawingInfo.UpdateBinColor(n, mediacolor);
                ColorList.Add(mediacolor);
                n++;
            }

            m_eventAggregator.GetEvent<BinCodeColorUpdateRequestEvent>().Publish(ColorList);
        }
        /// <summary>
        /// SaveBinCodeData
        /// </summary>
        public void SaveBinCodeData(bool bMapbincode)
        {
            string sectionname = "";
            List<MyBincode> binlist = new List<MyBincode>();
            if (bMapbincode)
            {
                sectionname = BINCODE_SECTION_NAME;
                binlist = mapbincodelist;
            }
            else
            {
                sectionname = ULT_BINCODE_SECTION_NAME;
                binlist = ultbincodelist;
            }
            foreach (MyBincode bincode in binlist)
            {
                string csKeyName = String.Format("Bin {0} Color", bincode.BinCode);
                Color mediacolor = System.Windows.Media.Color.FromArgb(bincode.BinColor.A, bincode.BinColor.R, bincode.BinColor.G, bincode.BinColor.B);
                string colorCode = DrawingInfo.ConvertColorToInt32(mediacolor).ToString();
                if (bMapbincode)
                {
                    configIni.IniWriteValue(sectionname, csKeyName, colorCode);
                    if (ConfigData.IsMapViewerEnable)
                    {
                        mitviewerbinIni.IniWriteValue(sectionname, csKeyName, colorCode);
                    }
                    foreach (BinCodeColor bincolor in BinCodeMap)
                    {
                        if (bincolor.BinCode == bincode.BinCode)
                        {
                            bincolor.BinColor = bincode.BinColor;
                        }
                    }
                }
                else
                {
                    ultIni.IniWriteValue(sectionname, csKeyName, colorCode);
                }
            }
            if (bMapbincode)
            {
                int n = 0;
                foreach (BinCodeColor bincolor in BinCodeMap)
                {
                    Color mediacolor = Color.FromArgb(bincolor.BinColor.A, bincolor.BinColor.R, bincolor.BinColor.G, bincolor.BinColor.B);

                    DrawingInfo.UpdateBinColor(n, mediacolor);
                    n++;
                }
            }
        }

        /// <summary>
        /// UpdateMapBinCodeListData
        /// </summary>
        /// <param name="bMapbincode">true: for map bin code,false: ult bin code</param>
        public void UpdateMapBinCodeListData(bool bMapbincode)
        {
            m_IsBinCodeListRequested = true;
            int nNumOfBin = 0;
            string sectionname = "";
            if (bMapbincode)
            {
                sectionname = BINCODE_SECTION_NAME;
                nNumOfBin = configIni.GetInteger(sectionname, "Num Of Bin", 1256,true);
                if (nNumOfBin < 1256)
                {
                    nNumOfBin = 1256;
                    configIni.IniWriteValue(sectionname, "Num Of Bin", nNumOfBin.ToString());
                }
                if (ConfigData.IsMapViewerEnable)
                {
                    mitviewerbinIni.IniWriteValue(sectionname, "Num Of Bin", nNumOfBin.ToString());
                }
            }
            else
            {
                sectionname = ULT_BINCODE_SECTION_NAME;
                nNumOfBin = ultIni.GetInteger(sectionname, "Num Of Bin", 36);
            }

            List<MyBincode> bincodelist = new List<MyBincode>();
            for (int i = 0; i < nNumOfBin; i++)
            {
                MyBincode bincode = new MyBincode();
                bincode.BinCode = i;
                string csKeyName = String.Format("Bin {0} Color", i);
                int colorCode = 0;
                if (bMapbincode)
                {
                    int icolorCode = configIni.GetInteger(sectionname, csKeyName, -47872);

                    // change bin color data positive to negative for display.
                    colorCode = icolorCode > 0 ? From0BGR(icolorCode) : icolorCode;
                    if (colorCode == 0)// should not have color code 0.
                    {
                        colorCode = -1;
                    }
                    if (ConfigData.IsMapViewerEnable)
                    {
                        mitviewerbinIni.IniWriteValue(sectionname, csKeyName, colorCode.ToString());
                    }
                }
                else
                {
                    colorCode = ultIni.GetInteger(sectionname, csKeyName, -47872);
                }
                bincode.BinColor = DrawingInfo.ConvertInt32ToColor(colorCode);
                bincodelist.Add(bincode);
            }

            ObservableCollection<MyBincode> datalist = new ObservableCollection<MyBincode>();
            if (bMapbincode)
            {
               ReadBinMapSettingFromBininiFile();
                //foreach (BinCodeColor bincolor in BinCodeMap)
                //{
                //    int index = bincodelist.FindIndex(x => x.BinCode == (int)bincolor.BinCode);
                //    if (index >= 0)
                //    {
                //        bincodelist[index].BinColor = bincolor.BinColor;
                //    }
                //}
                mapbincodelist = bincodelist;

                bincodelist.ToList().ForEach(datalist.Add);

                foreach (MyBincode bincode in datalist)
                {
                    bincode.PropertyChanged += MapBinCodePropertyChanged;
                }
                MapBinCodeList = datalist;
                UpdateInitialBinColor();
            }
            else
            {
                ultbincodelist = bincodelist;

                bincodelist.ToList().ForEach(datalist.Add);

                foreach (MyBincode bincode in datalist)
                {
                    bincode.PropertyChanged += ULTBinCodePropertyChanged;
                }
                ULTBinCodeList = datalist;
            }
        }
        /// <summary>
        /// From0BGR
        /// Change positive value to negaive color value
        /// </summary>
        /// <param name="bgrColor"></param>
        /// <returns></returns>
        private int From0BGR(int bgrColor)
        {
            // Get the color bytes
            var bytes = BitConverter.GetBytes(bgrColor);

            // Return the color from the byte array
            var color = System.Drawing.Color.FromArgb(bytes[0], bytes[1], bytes[2]);
            int rgb = BitConverter.ToInt32(new byte[] { color.B, color.G, color.R, color.A }, 0);
            return rgb;
        }
        /// <summary>
        /// MapBinCodePropertyChanged
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void MapBinCodePropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            MyBincode obj = (MyBincode)sender;
            int index = mapbincodelist.FindIndex(x => x.BinCode == obj.BinCode);
            if (index >= 0)
            {
                ColorDialog dialog = new ColorDialog();

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    Color mediacolor = Color.FromArgb(dialog.Color.A, dialog.Color.R, dialog.Color.G, dialog.Color.B);

                    mapbincodelist[index].BinColor = mediacolor;
                    Ismapdirty = true;
                }
                UpdateDisplayBincode(mapbincodelist, true);
            }
        }

        /// <summary>
        /// MapBinCodePropertyChanged
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void ULTBinCodePropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            MyBincode obj = (MyBincode)sender;
            int index = ultbincodelist.FindIndex(x => x.BinCode == obj.BinCode);
            if (index >= 0)
            {
                ColorDialog dialog = new ColorDialog();

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    Color mediacolor = Color.FromArgb(dialog.Color.A, dialog.Color.R, dialog.Color.G, dialog.Color.B);

                    ultbincodelist[index].BinColor = mediacolor;
                    Isultdirty = true;
                }
                UpdateDisplayBincode(ultbincodelist, false);
            }
        }

        /// <summary>
        /// UpdateDisplayBincode
        /// </summary>
        /// <param name="bincodelist"></param>
        /// <param name="bmapbincode"></param>
        public void UpdateDisplayBincode(List<MyBincode> bincodelist, bool bmapbincode)
        {
            if (bmapbincode)
            {
                MapBinCodeList = new ObservableCollection<MyBincode>(bincodelist);
            }
            else
            {
                ULTBinCodeList = new ObservableCollection<MyBincode>(bincodelist);
            }
        }

        /// <summary>
        /// Get Current Trace Data Status
        /// </summary>
        public void onLoaded()
        {
            Ismapdirty = false;
            Isultdirty = false;
           // UpdateMapBinCodeListData(true);// for map bin code
           // UpdateMapBinCodeListData(false);// for ult bin code
        }

        public void onUnloaded()
        {
        }

        /// <summary>
        /// ReadBinMapSetting
        /// </summary>
        public void ReadBinMapSettingFromBininiFile()
        {
            BinCodeMap = new List<BinCodeColor>();

            string binconversion = runtimeIni.GetString("Package Info", "Bin Conversion", "");
            var PickBinCodeList = BinCodeConversion.GetPickBinCodeList(binconversion);
            if (PickBinCodeList.Count <= 0)
            {
                for (int i = 0; i < DefaultMap.MaxBinProxy; i++)
                {
                    int data = 49 + i;
                    PickBinCodeList.Add((short)data);
                }
            }
            else if (PickBinCodeList.Count < DefaultMap.MaxBinProxy)
            {
                for (int i = PickBinCodeList.Count ; i < DefaultMap.MaxBinProxy; i++)
                {
                    int data = 60 + i;
                    PickBinCodeList.Add((short)data);
                }
            }

            for (int i = 0; i < DefaultMap.MaxBinProxy; i++)
            {
                Color bincolor = DrawingInfo.ColorPool[i];

                short BinCode = PickBinCodeList[i];
                BinCodeColor bincodedata = new BinCodeColor(bincolor, BinCode, 0);
                BinCodeMap.Add(bincodedata);
            }

        }
        private void OnMachineControlMessageReceived(int wp)
        {
            if (wp == (int)MessageConstantData.CONTROL_MSG_ENUM.CTRL_ALL_RUNS_RDY)
            {
                UpdateInitialBinColor();
                UpdateMapBinCodeListData(true);// for map bin code
            }
        }

        #endregion Public Methods
    }

    /// <summary>
    /// MyBincode
    /// </summary>
    public class MyBincode : ViewModelBase
    {
        private Color color;

        public MyBincode()
        {
            BinCode = 0;
            BinCodeString = "0";
            BinColor = Colors.Gray;
            CMDCommand = new DelegateCommand(this.OnClicked);
        }

        public MyBincode(MyBincode copyFrom)
        {
            BinCode = copyFrom.BinCode;
            BinColor = copyFrom.BinColor;
            CMDCommand = copyFrom.CMDCommand;
        }

        public int BinCode
        {
            get { return GetValue(() => BinCode); }
            set
            {
                SetValue(() => BinCode, value);

                BinCodeString = value.ToString();
            }
        }

        public string BinCodeString
        {
            get { return GetValue(() => BinCodeString); }
            set { SetValue(() => BinCodeString, value); }
        }

        /*public SolidColorBrush BinColor
        {
            get { return GetValue(() => BinColor); }
            set { SetValue(() => BinColor, value); }
        }*/

        public Color BinColor
        {
            get { return color; }
            set
            {
                color = value;
                BinBackground = new SolidColorBrush(color);
            }
        }

        public Brush BinBackground { get; set; }

        public ICommand CMDCommand
        {
            get { return GetValue(() => CMDCommand); }
            set { SetValue(() => CMDCommand, value); }
        }

        public bool IsClicked
        {
            get { return GetValue(() => IsClicked); }
            set { SetValue(() => IsClicked, value); }
        }

        private void OnClicked()
        {
            if (IsClicked)
            {
                IsClicked = false;
            }
            else
            {
                IsClicked = true;
            }
        }
    }
}