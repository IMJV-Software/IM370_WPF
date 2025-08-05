namespace MitLib.Modules.Wafer.ViewModels
{
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using Microsoft.Practices.Prism.Commands;
    using MitLib.Infrastructure;
    using MitLib.Utility.IniFiles;
    using MitLib.Modules.Wafer.Data;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Views;
    using MitLib.Components.MiTControl;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Models;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Behavior;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.InfrastructureModules.Data;
    using InfrastructureModules.DataConstant;
    using MitLib.InfrastructureModules.Events;
    using MitLib.InfrastructureModules.DataRunId;
    using System;
    using System.IO;
    using System.Linq;
    using System.Windows.Input;
    using System.Windows.Media;
    using System.Windows.Forms;
    using System.ComponentModel;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using GlobalSingleton;
    using MitLib.Utility;

    [Export]
    public class RealTimeULTBinCodeViewModel : ViewModelBase, IActiveAware
    {
        private readonly IRegionManager regionManager;
        private IEventAggregator eventAggregator { get; set; }
        private readonly ILanguageSevice languageService;
        private readonly IMachineService machineService;
        private IniFile ultIni = new IniFile(IniConstData.ULT_INI);

        private bool m_active;
        public event EventHandler IsActiveChanged;
        private string m_vecKeyCode = "";
        private string[] m_vecCodeKeyName;
        private string[] m_vecFileCodeKeyName;
        private string[] ultRejBinCodeName;
        private FileInfo Fileinfo;
        private string VisionShareFilePath = "";
        private string VisionShareFolderFile = "";

        public ICommand cmdLoadedCommand { get; set; }
        public ICommand cmdUndo { get; set; }
        public ICommand cmdSave { get; set; }

        public string HeaderInfo
        {
            get { return SubSecurityLevelPage.RealTime_ULTBinCode; }
        }

        public bool IsActive
        {
            get { return m_active; }
            set { m_active = value; }
        }

        public bool IsDirty
        {
            get { return GetValue(() => IsDirty); }
            set { SetValue(() => IsDirty, value); }
        }

        public ObservableCollection<ULTBinCodeInfo> ULTBinCodeList
        {
            get { return GetValue(() => ULTBinCodeList); }
            set { SetValue(() => ULTBinCodeList, value); }
        }

        public string LGRealTimeULTBinCode
        {
            get { return GetValue(() => LGRealTimeULTBinCode); }
            set { SetValue(() => LGRealTimeULTBinCode, value); }
        }

        public string LGULTBinCodeSetting
        {
            get { return GetValue(() => LGULTBinCodeSetting); }
            set { SetValue(() => LGULTBinCodeSetting, value); }
        }

        public string LGSave
        {
            get { return GetValue(() => LGSave); }
            set { SetValue(() => LGSave, value); }
        }

        public string LGUndo
        {
            get { return GetValue(() => LGUndo); }
            set { SetValue(() => LGUndo, value); }
        }

        public string[] DefectName
        {
            get { return m_vecCodeKeyName; }
            set { SetValue(() => DefectName, value); }
        }

        enum RejCodeNameType
        { 
            DISPLAY_TYPE,
            SAVING_TYPE,
        }

        [ImportingConstructor]
        public RealTimeULTBinCodeViewModel(IRegionManager _regionManager, IEventAggregator _eventAggregator, ILanguageSevice _languageService, IMachineService _machineService)
        {
            this.regionManager = _regionManager;
            this.eventAggregator = _eventAggregator;
            this.languageService = _languageService;
            this.machineService = _machineService;

            cmdLoadedCommand = new DelegateCommand(this.OnLoaded);
            cmdUndo = new DelegateCommand(this.OnUndoCommand);
            cmdSave = new DelegateCommand(this.OnSaveCommand);

            IsDirty         = false;

            InitResultKeyName();
            UpdateLanguageMenu();
        }

        private void OnLoaded()
        {
            if (m_active)
            {
                RefreshBinCodeInfo();
                IsDirty = false;
            }
        }

        private void RefreshBinCodeInfo()
        {
            ULTBinCodeList = new ObservableCollection<ULTBinCodeInfo>();
            EnumMapper<GP_RESULT> realTimeEnumList = new EnumMapper<GP_RESULT>();

            ultRejBinCodeName = new string[2];

            for (int i = 0; i < (int)GP_RESULT.MAX_GP_RESULT; i++)
            {
                ultRejBinCodeName[(int)RejCodeNameType.SAVING_TYPE]     = realTimeEnumList.StringValue(i);
                ultRejBinCodeName[(int)RejCodeNameType.DISPLAY_TYPE]    = DefectName[i];

                int binCode = ultIni.GetInteger("Realtime Wafer Map", ultRejBinCodeName[(int)RejCodeNameType.SAVING_TYPE], 0, true);

                if (MethodPool.IsWithinTol(binCode, 0, 1255))
                {
                    ULTBinCodeList.Add(new ULTBinCodeInfo(ultRejBinCodeName[(int)RejCodeNameType.DISPLAY_TYPE], ultRejBinCodeName[(int)RejCodeNameType.SAVING_TYPE], binCode, BinCodeInfoPropertyChanged));
                }
            }

            //this.ULTBinCodeList = new ObservableCollection<ULTBinCodeInfo>(ULTBinCodeList.OrderBy(x => x.RejBinCodeName));
        }

        private void BinCodeInfoPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            IsDirty = true;
        }

        private void OnUndoCommand()
        {
            ConfirmMessageBoxView confirmMsgBox = new ConfirmMessageBoxView("Confirm to undo changes?");
            confirmMsgBox.ShowDialog();
            if (confirmMsgBox.DialogResult == false)
            {
                return;
            }

            this.ULTBinCodeList = new ObservableCollection<ULTBinCodeInfo>();
            RefreshBinCodeInfo();
            IsDirty = false;
        }

        private void OnSaveCommand()
        {
            ConfirmMessageBoxView confirmMsgBox = new ConfirmMessageBoxView("Confirm to save changes?");
            confirmMsgBox.ShowDialog();
            if (confirmMsgBox.DialogResult == false)
            {
                return;
            }

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

            IsDirty = false;

            UpdateUltIni();
            RefreshBinCodeInfo();

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
            this.machineService.SendCommand(CommandString.CMD_INITPARAMETERS);

            MessageBoxView msgBox = new MessageBoxView("Save Data is completed!");
            msgBox.ShowDialog();

        }

        private void UpdateUltIni()
        {
            if (ULTBinCodeList == null)
            {
                return;
            }

            foreach (ULTBinCodeInfo ultBinCodeInfo in ULTBinCodeList)
            {
                string binCode = String.Format("{0}", ultBinCodeInfo.BinCode);
                ultIni.IniWriteValue("Realtime Wafer Map", ultBinCodeInfo.SavingRejBinCodeName, binCode);
            }
        }

        public void InitResultKeyName()
        {
            m_vecCodeKeyName = new string[(int)GP_RESULT.MAX_GP_RESULT];
            m_vecFileCodeKeyName = new string[(int)GP_RESULT.MAX_GP_RESULT];

            IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
            VisionShareFilePath = configIni.GetString(IniConstData.GP_VISION_SECTION_NAME, "Vision Share Folder Path", IniConstData.VisionShareFilePath_INI);

            VisionShareFolderFile = VisionShareFilePath + "VisionDefectName.txt";
            Fileinfo = new FileInfo(VisionShareFolderFile);

            if (!File.Exists(VisionShareFolderFile))
            {
                m_vecCodeKeyName[(int)GP_RESULT.PASS_DIE] = "Pass Die";
                m_vecCodeKeyName[(int)GP_RESULT.NULL_DIE] = "Null Die";
                m_vecCodeKeyName[(int)GP_RESULT.A_DEFECT] = "Defect A";
                m_vecCodeKeyName[(int)GP_RESULT.B_DEFECT] = "Defect B";
                m_vecCodeKeyName[(int)GP_RESULT.C_DEFECT] = "Defect C";
                m_vecCodeKeyName[(int)GP_RESULT.D_DEFECT] = "Defect D";
                m_vecCodeKeyName[(int)GP_RESULT.E_DEFECT] = "Defect E";
                m_vecCodeKeyName[(int)GP_RESULT.F_DEFECT] = "Defect F";
                m_vecCodeKeyName[(int)GP_RESULT.G_DEFECT] = "Defect G";
                m_vecCodeKeyName[(int)GP_RESULT.H_DEFECT] = "Defect H";
                m_vecCodeKeyName[(int)GP_RESULT.I_DEFECT] = "Defect I";
                m_vecCodeKeyName[(int)GP_RESULT.J_DEFECT] = "Defect J";
                m_vecCodeKeyName[(int)GP_RESULT.K_DEFECT] = "Defect K";
                m_vecCodeKeyName[(int)GP_RESULT.L_DEFECT] = "Defect L";
                m_vecCodeKeyName[(int)GP_RESULT.M_DEFECT] = "Defect M";
                m_vecCodeKeyName[(int)GP_RESULT.O_DEFECT] = "Defect O";
                m_vecCodeKeyName[(int)GP_RESULT.Q_DEFECT] = "Defect Q";
                m_vecCodeKeyName[(int)GP_RESULT.R_DEFECT] = "Defect R";
                m_vecCodeKeyName[(int)GP_RESULT.S_DEFECT] = "Defect S";
                m_vecCodeKeyName[(int)GP_RESULT.T_DEFECT] = "Defect T";
                m_vecCodeKeyName[(int)GP_RESULT.U_DEFECT] = "Defect U";
                m_vecCodeKeyName[(int)GP_RESULT.V_DEFECT] = "Defect V";
                m_vecCodeKeyName[(int)GP_RESULT.W_DEFECT] = "Defect W";
                m_vecCodeKeyName[(int)GP_RESULT.X_DEFECT] = "Defect X";
                m_vecCodeKeyName[(int)GP_RESULT.Y_DEFECT] = "Defect Y";
                m_vecCodeKeyName[(int)GP_RESULT.Z_DEFECT] = "Defect Z";
                m_vecCodeKeyName[(int)GP_RESULT.a_DEFECT] = "Defect_a";
                m_vecCodeKeyName[(int)GP_RESULT.b_DEFECT] = "Defect_b";
                m_vecCodeKeyName[(int)GP_RESULT.c_DEFECT] = "Defect_c";
                m_vecCodeKeyName[(int)GP_RESULT.d_DEFECT] = "Defect_d";
                m_vecCodeKeyName[(int)GP_RESULT.e_DEFECT] = "Defect_e";
            }
            else
            {
                string m_stext = System.IO.File.ReadAllText(VisionShareFolderFile);
                string m_stextdetail = m_stext.Replace("\n", "");
                string[] m_stextline = m_stextdetail.Split('\r');

                for (int i = 0; i < m_stextline.Length; i++)
                {
                    m_vecKeyCode = m_stextline[i].Substring(0, 1);

                    switch (m_vecKeyCode)
                    {
                        case "P":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.PASS_DIE] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "N":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.NULL_DIE] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;


                        case "A":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.A_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "B":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.B_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "C":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.C_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "D":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.D_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "E":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.E_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "F":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.F_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "G":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.G_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "H":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.H_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "I":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.I_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "J":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.J_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "K":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.K_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "L":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.L_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "M":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.M_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "O":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.O_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "Q":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.Q_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "R":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.R_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "S":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.S_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "T":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.T_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "U":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.U_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "V":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.V_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "W":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.W_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "X":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.X_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "Y":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.Y_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "Z":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.Z_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "a":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.a_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "b":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.b_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "c":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.c_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "d":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.d_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;

                        case "e":
                            {
                                m_vecFileCodeKeyName[(int)GP_RESULT.e_DEFECT] = m_stextline[i].Substring(2, m_stextline[i].Length - 2);
                            }
                            break;
                    }
                }
            }

            for (int j = 0; j < (int)GP_RESULT.MAX_GP_RESULT; j++)
            {
                m_vecCodeKeyName[j] = m_vecFileCodeKeyName[j];
            }

            DefectName = m_vecCodeKeyName;
        }

        public void UpdateLanguageMenu()
        {
            LGRealTimeULTBinCode = languageService.GetSetupLanguageName("Real Time ULT Bin Code");
            LGULTBinCodeSetting = languageService.GetSetupLanguageName("ULT Bin Code Setting");
            LGSave = languageService.GetCommonLanguageName("Save");
            LGUndo = languageService.GetCommonLanguageName("Undo");
        }
    }

    public class ULTBinCodeInfo : ViewModelBase
    {
        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
        private IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);
        private Color color;

        public string DisplayRejBinCodeName
        {
            get { return GetValue(() => DisplayRejBinCodeName); }
            set { SetValue(() => DisplayRejBinCodeName, value); }
        }

        public string SavingRejBinCodeName
        {
            get { return GetValue(() => SavingRejBinCodeName); }
            set { SetValue(() => SavingRejBinCodeName, value); }
        }

        public int BinCode
        {
            get { return GetValue(() => BinCode); }
            set { SetValue(() => BinCode, value); }
        }

        public int ColorCode
        {
            get { return GetValue(() => ColorCode); }
            set { SetValue(() => ColorCode, value); }
        }

        public Color Color
        {
            get { return color; }
            set
            {
                color = value;
                BinBackground = new SolidColorBrush(color);
            }
        }

        public Brush BinBackground
        {
            get { return GetValue(() => BinBackground); }
            set { SetValue(() => BinBackground, value); }
        }

        public bool IsNotOpenLot
        {
            get { return GetValue(() => IsNotOpenLot); }
            set { SetValue(() => IsNotOpenLot, value); }
        }

        public ULTBinCodeInfo(string displayrejBinCodeName, string savingrejBinCodeName, int rejBinCode, PropertyChangedEventHandler BinCodeInfoPropertyChanged)
        {
            this.DisplayRejBinCodeName = displayrejBinCodeName;
            this.SavingRejBinCodeName = savingrejBinCodeName;
            this.BinCode = rejBinCode;
            this.ColorCode = GetBinCodeColorCode(BinCode);
            this.Color = DrawingInfo.ConvertInt32ToColor(ColorCode);

            PropertyChanged += BinCodeInfoPropertyChanged;
        }

        private int GetBinCodeColorCode(int rejCode)
        {
            string configKey = String.Format("Bin {0} Color", rejCode);
            int colorCode = configIni.GetInteger("Bin Code Color Code", configKey, -47872);

            colorCode = colorCode > 0 ? From0BGR(colorCode) : colorCode;
            if (colorCode == 0)
            {
                colorCode = -1;
            }
            return colorCode;
        }

        private int From0BGR(int bgrColor)
        {
            // Get the color bytes
            var bytes = BitConverter.GetBytes(bgrColor);

            // Return the color from the byte array
            var color = System.Drawing.Color.FromArgb(bytes[0], bytes[1], bytes[2]);
            int rgb = BitConverter.ToInt32(new byte[] { color.B, color.G, color.R, color.A }, 0);
            return rgb;
        }

        public void BinCodeTextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            IsNotOpenLot = (runtimeIni.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "LotOpened", "TRUE") == "FALSE") ? true : false;

            if (!IsNotOpenLot)
            {
                MessageBoxView msgBox = new MessageBoxView("BinCode value should not change during Open Lot!");
                msgBox.ShowDialog();
                return;
            }

            IntegerTextBox ctrl = sender as IntegerTextBox;

            int binCodeValue;
            int.TryParse(ctrl.Text, out binCodeValue);

            if (binCodeValue > 1255)
            {
                ctrl.Text = String.Format("{0}", BinCode);

                MessageBoxView msgBox = new MessageBoxView("BinCode value should not be greater than 1255.Please verify!");
                msgBox.ShowDialog();
                return;
            }

            BinCode = binCodeValue;
            ColorCode = GetBinCodeColorCode(BinCode);
            Color = DrawingInfo.ConvertInt32ToColor(ColorCode);
        }
    }
}
