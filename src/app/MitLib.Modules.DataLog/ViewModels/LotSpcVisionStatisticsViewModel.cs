namespace MitLib.Modules.DataLog.ViewModels
{
    using InfrastructureModules.Data;
    using InfrastructureModules.Events;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.SharedMem.Data;
    using MitLib.Modules.DataLog.Properties;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using Microsoft.Practices.Prism;
    using MitLib.Infrastructure.Models;
    using MitLib.Modules.Reports.Services;
    using MitLib.Modules.Reports.Data;
    using System.Windows.Input;
    using MitLib.Infrastructure.Views;
    using System.Collections.ObjectModel;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Utility.IniFiles;
    using System.IO;
    using MitLib.Infrastructure.Behavior;
    using nsPnPStnConfig;
    using MitLib.Infrastructure.PnPStnConfig;

    [Export]
    public class LotSpcVisionStatisticsViewModel : ViewModelBase, IHeaderInfoProvider<string>, IActiveAware
    {
        private List<LotWaferVisionStatsDto> VisionDataList;
        private readonly IMachineDataService<LotWaferVisionStatsDto> LotWaferVisionStatsService;

        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
        private PnPStnConfiguration pnpconfig = new PnPStnConfiguration();
        public event System.EventHandler IsActiveChanged;

        private bool _isActive;
        private string m_vecKeyCode = "";
        private string[] m_vecCodeKeyName;
        private string[] m_vecFileCodeKeyName;
        private FileInfo Fileinfo;
        private string VisionShareFilePath = "";
        private string VisionShareFolderFile = "";

        public ICommand cmdRefresh { get; set; }

        public string HeaderInfo
        {
            get
            {
                return Resources.SubTHVisionStatistics;
            }
        }

        public bool IsActive
        {
            get { return _isActive; }
            set
            {
                _isActive = value;
            }
        }

        public string[] DefectName
        {
            get { return m_vecCodeKeyName; }
            set { SetValue(() => DefectName, value); }
        }

        public long PassDieCount
        {
            get { return GetValue(() => PassDieCount); }
            set { SetValue(() => PassDieCount, value); }
        }

        public long NullDieCount
        {
            get { return GetValue(() => NullDieCount); }
            set { SetValue(() => NullDieCount, value); }
        }

        public long DefectACount
        {
            get { return GetValue(() => DefectACount); }
            set { SetValue(() => DefectACount, value); }
        }

        public long DefectBCount
        {
            get { return GetValue(() => DefectBCount); }
            set { SetValue(() => DefectBCount, value); }
        }

        public long DefectCCount
        {
            get { return GetValue(() => DefectCCount); }
            set { SetValue(() => DefectCCount, value); }
        }

        public long DefectDCount
        {
            get { return GetValue(() => DefectDCount); }
            set { SetValue(() => DefectDCount, value); }
        }

        public long DefectECount
        {
            get { return GetValue(() => DefectECount); }
            set { SetValue(() => DefectECount, value); }
        }

        public long DefectFCount
        {
            get { return GetValue(() => DefectFCount); }
            set { SetValue(() => DefectFCount, value); }
        }

        public long DefectGCount
        {
            get { return GetValue(() => DefectGCount); }
            set { SetValue(() => DefectGCount, value); }
        }

        public long DefectHCount
        {
            get { return GetValue(() => DefectHCount); }
            set { SetValue(() => DefectHCount, value); }
        }

        public long DefectICount
        {
            get { return GetValue(() => DefectICount); }
            set { SetValue(() => DefectICount, value); }
        }

        public long DefectJCount
        {
            get { return GetValue(() => DefectJCount); }
            set { SetValue(() => DefectJCount, value); }
        }

        public long DefectKCount
        {
            get { return GetValue(() => DefectKCount); }
            set { SetValue(() => DefectKCount, value); }
        }

        public long DefectLCount
        {
            get { return GetValue(() => DefectLCount); }
            set { SetValue(() => DefectLCount, value); }
        }

        public long DefectMCount
        {
            get { return GetValue(() => DefectMCount); }
            set { SetValue(() => DefectMCount, value); }
        }

        public long DefectOCount
        {
            get { return GetValue(() => DefectOCount); }
            set { SetValue(() => DefectOCount, value); }
        }

        public long DefectQCount
        {
            get { return GetValue(() => DefectQCount); }
            set { SetValue(() => DefectQCount, value); }
        }

        public long DefectRCount
        {
            get { return GetValue(() => DefectRCount); }
            set { SetValue(() => DefectRCount, value); }
        }

        public long DefectSCount
        {
            get { return GetValue(() => DefectSCount); }
            set { SetValue(() => DefectSCount, value); }
        }

        public long DefectTCount
        {
            get { return GetValue(() => DefectTCount); }
            set { SetValue(() => DefectTCount, value); }
        }

        public long DefectUCount
        {
            get { return GetValue(() => DefectUCount); }
            set { SetValue(() => DefectUCount, value); }
        }

        public long DefectVCount
        {
            get { return GetValue(() => DefectVCount); }
            set { SetValue(() => DefectVCount, value); }
        }

        public long DefectWCount
        {
            get { return GetValue(() => DefectWCount); }
            set { SetValue(() => DefectWCount, value); }
        }

        public long DefectXCount
        {
            get { return GetValue(() => DefectXCount); }
            set { SetValue(() => DefectXCount, value); }
        }

        public long DefectYCount
        {
            get { return GetValue(() => DefectYCount); }
            set { SetValue(() => DefectYCount, value); }
        }

        public long DefectZCount
        {
            get { return GetValue(() => DefectZCount); }
            set { SetValue(() => DefectZCount, value); }
        }

        public long DefectaCount
        {
            get { return GetValue(() => DefectaCount); }
            set { SetValue(() => DefectaCount, value); }
        }

        public long DefectbCount
        {
            get { return GetValue(() => DefectbCount); }
            set { SetValue(() => DefectbCount, value); }
        }

        public long DefectcCount
        {
            get { return GetValue(() => DefectcCount); }
            set { SetValue(() => DefectcCount, value); }
        }

        public long DefectdCount
        {
            get { return GetValue(() => DefectdCount); }
            set { SetValue(() => DefectdCount, value); }
        }

        public long DefecteCount
        {
            get { return GetValue(() => DefecteCount); }
            set { SetValue(() => DefecteCount, value); }
        }

        [ImportingConstructor]
        public LotSpcVisionStatisticsViewModel(IEventAggregator eventAggregator, IMachineDataService<LotWaferVisionStatsDto> _LotWaferVisionStatsService)
        {
            this.LotWaferVisionStatsService = _LotWaferVisionStatsService;

            eventAggregator.GetEvent<MMFLotSPCStatusEvent>().Subscribe(this.OnLotSPCStatusUpdate, ThreadOption.UIThread, false, x => this.IsActive);

            this.cmdRefresh = new DelegateCommand(this.OnRefresh);
           
            InitResultKeyName();
        }

        private void OnRefresh()
        {
           InitResultKeyName();
           DefectName = m_vecCodeKeyName;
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
        }

        private void OnLotSPCStatusUpdate(LotSPCStatus lotspcdata)
        {
            int[] arrCounters;
            arrCounters        = lotspcdata.GetIntDataRange((int)nsLotSPC.eSpcLng.IW_CNT1, (int)GP_RESULT.MAX_GP_RESULT);

            PassDieCount        = arrCounters[(int)GP_RESULT.PASS_DIE];
            NullDieCount        = arrCounters[(int)GP_RESULT.NULL_DIE];
            DefectACount        = arrCounters[(int)GP_RESULT.A_DEFECT];
            DefectBCount        = arrCounters[(int)GP_RESULT.B_DEFECT];
            DefectCCount        = arrCounters[(int)GP_RESULT.C_DEFECT];
            DefectDCount        = arrCounters[(int)GP_RESULT.D_DEFECT];
            DefectECount        = arrCounters[(int)GP_RESULT.E_DEFECT];
            DefectFCount        = arrCounters[(int)GP_RESULT.F_DEFECT];
            DefectGCount        = arrCounters[(int)GP_RESULT.G_DEFECT];
            DefectHCount        = arrCounters[(int)GP_RESULT.H_DEFECT]; 
            DefectICount        = arrCounters[(int)GP_RESULT.I_DEFECT];
            DefectJCount        = arrCounters[(int)GP_RESULT.J_DEFECT];
            DefectKCount        = arrCounters[(int)GP_RESULT.K_DEFECT];
            DefectLCount        = arrCounters[(int)GP_RESULT.L_DEFECT];
            DefectMCount        = arrCounters[(int)GP_RESULT.M_DEFECT];
            DefectOCount        = arrCounters[(int)GP_RESULT.O_DEFECT];
            DefectQCount        = arrCounters[(int)GP_RESULT.Q_DEFECT];
            DefectRCount        = arrCounters[(int)GP_RESULT.R_DEFECT];
            DefectSCount        = arrCounters[(int)GP_RESULT.S_DEFECT];
            DefectTCount        = arrCounters[(int)GP_RESULT.T_DEFECT];
            DefectUCount        = arrCounters[(int)GP_RESULT.U_DEFECT];
            DefectVCount        = arrCounters[(int)GP_RESULT.V_DEFECT];
            DefectWCount        = arrCounters[(int)GP_RESULT.W_DEFECT];
            DefectXCount        = arrCounters[(int)GP_RESULT.X_DEFECT];
            DefectYCount        = arrCounters[(int)GP_RESULT.Y_DEFECT];
            DefectZCount        = arrCounters[(int)GP_RESULT.Z_DEFECT];
            DefectaCount        = arrCounters[(int)GP_RESULT.a_DEFECT];
            DefectbCount        = arrCounters[(int)GP_RESULT.b_DEFECT];
            DefectcCount        = arrCounters[(int)GP_RESULT.c_DEFECT];
            DefectdCount        = arrCounters[(int)GP_RESULT.d_DEFECT];
            DefecteCount        = arrCounters[(int)GP_RESULT.e_DEFECT];
        }
    }
}