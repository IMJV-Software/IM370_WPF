using MitLib.InfrastructureModules.Data;
using MitLib.Modules.Reports.Data;
using System.Collections.Generic;
using System.IO;
using MitLib.Infrastructure.IniFile;
using MitLib.Utility.IniFiles;
using MitLib.Infrastructure.Behavior;

namespace MitLib.Modules.Reports.Models
{
    public class GpVisionData
    {
        private string m_vecKeyCode = "";
        private string[] m_vecCodeKeyName;
        private string[] m_vecFileCodeKeyName;
        private FileInfo Fileinfo;
        private string VisionShareFilePath = "";
        private string VisionShareFolderFile = "";

        public GpVisionData()
        {
            InitResultKeyName();
        }

        private void InitResultKeyName()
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

        //Lot & Wafer Report Use
        public List<int> GetVisionResultMap()
        {
            List<int> resultmap = new List<int>();

            resultmap.Add((int)GP_RESULT.PASS_DIE);
            resultmap.Add((int)GP_RESULT.NULL_DIE);
            resultmap.Add((int)GP_RESULT.A_DEFECT);
            resultmap.Add((int)GP_RESULT.B_DEFECT);
            resultmap.Add((int)GP_RESULT.C_DEFECT);
            resultmap.Add((int)GP_RESULT.D_DEFECT);
            resultmap.Add((int)GP_RESULT.E_DEFECT);
            resultmap.Add((int)GP_RESULT.F_DEFECT);
            resultmap.Add((int)GP_RESULT.G_DEFECT);
            resultmap.Add((int)GP_RESULT.H_DEFECT);
            resultmap.Add((int)GP_RESULT.I_DEFECT);
            resultmap.Add((int)GP_RESULT.J_DEFECT);
            resultmap.Add((int)GP_RESULT.K_DEFECT);
            resultmap.Add((int)GP_RESULT.L_DEFECT);
            resultmap.Add((int)GP_RESULT.M_DEFECT);
            resultmap.Add((int)GP_RESULT.O_DEFECT);
            resultmap.Add((int)GP_RESULT.Q_DEFECT);
            resultmap.Add((int)GP_RESULT.R_DEFECT);
            resultmap.Add((int)GP_RESULT.S_DEFECT);
            resultmap.Add((int)GP_RESULT.T_DEFECT);
            resultmap.Add((int)GP_RESULT.U_DEFECT);
            resultmap.Add((int)GP_RESULT.V_DEFECT);
            resultmap.Add((int)GP_RESULT.W_DEFECT);
            resultmap.Add((int)GP_RESULT.X_DEFECT);
            resultmap.Add((int)GP_RESULT.Y_DEFECT);
            resultmap.Add((int)GP_RESULT.Z_DEFECT);
            resultmap.Add((int)GP_RESULT.a_DEFECT);
            resultmap.Add((int)GP_RESULT.b_DEFECT);
            resultmap.Add((int)GP_RESULT.c_DEFECT);
            resultmap.Add((int)GP_RESULT.d_DEFECT);
            resultmap.Add((int)GP_RESULT.e_DEFECT);
                   
            return resultmap;
        }

        //Lot Report Use
        public long[] GetVisionResultCnt(LotWaferVisionStatsDto lotvisionstats)
        {
            long[] visresultcnt = new long[(int)GP_RESULT.MAX_GP_RESULT];

            visresultcnt[(int)GP_RESULT.PASS_DIE] = lotvisionstats.PASS_DIE;
            visresultcnt[(int)GP_RESULT.NULL_DIE] = lotvisionstats.NULL_DIE;
            visresultcnt[(int)GP_RESULT.A_DEFECT] = lotvisionstats.A_DEFECT;
            visresultcnt[(int)GP_RESULT.B_DEFECT] = lotvisionstats.B_DEFECT;
            visresultcnt[(int)GP_RESULT.C_DEFECT] = lotvisionstats.C_DEFECT;
            visresultcnt[(int)GP_RESULT.D_DEFECT] = lotvisionstats.D_DEFECT;
            visresultcnt[(int)GP_RESULT.E_DEFECT] = lotvisionstats.E_DEFECT;
            visresultcnt[(int)GP_RESULT.F_DEFECT] = lotvisionstats.F_DEFECT;
            visresultcnt[(int)GP_RESULT.G_DEFECT] = lotvisionstats.G_DEFECT;
            visresultcnt[(int)GP_RESULT.H_DEFECT] = lotvisionstats.H_DEFECT;
            visresultcnt[(int)GP_RESULT.I_DEFECT] = lotvisionstats.I_DEFECT;
            visresultcnt[(int)GP_RESULT.J_DEFECT] = lotvisionstats.J_DEFECT;
            visresultcnt[(int)GP_RESULT.K_DEFECT] = lotvisionstats.K_DEFECT;
            visresultcnt[(int)GP_RESULT.L_DEFECT] = lotvisionstats.L_DEFECT;
            visresultcnt[(int)GP_RESULT.M_DEFECT] = lotvisionstats.M_DEFECT;
            visresultcnt[(int)GP_RESULT.O_DEFECT] = lotvisionstats.O_DEFECT;
            visresultcnt[(int)GP_RESULT.Q_DEFECT] = lotvisionstats.Q_DEFECT;
            visresultcnt[(int)GP_RESULT.R_DEFECT] = lotvisionstats.R_DEFECT;
            visresultcnt[(int)GP_RESULT.S_DEFECT] = lotvisionstats.S_DEFECT;
            visresultcnt[(int)GP_RESULT.T_DEFECT] = lotvisionstats.T_DEFECT;
            visresultcnt[(int)GP_RESULT.U_DEFECT] = lotvisionstats.U_DEFECT;
            visresultcnt[(int)GP_RESULT.V_DEFECT] = lotvisionstats.V_DEFECT;
            visresultcnt[(int)GP_RESULT.W_DEFECT] = lotvisionstats.W_DEFECT;
            visresultcnt[(int)GP_RESULT.X_DEFECT] = lotvisionstats.X_DEFECT;
            visresultcnt[(int)GP_RESULT.Y_DEFECT] = lotvisionstats.Y_DEFECT;
            visresultcnt[(int)GP_RESULT.Z_DEFECT] = lotvisionstats.Z_DEFECT;
            visresultcnt[(int)GP_RESULT.a_DEFECT] = lotvisionstats.a_DEFECT;
            visresultcnt[(int)GP_RESULT.b_DEFECT] = lotvisionstats.b_DEFECT;
            visresultcnt[(int)GP_RESULT.c_DEFECT] = lotvisionstats.c_DEFECT;
            visresultcnt[(int)GP_RESULT.d_DEFECT] = lotvisionstats.d_DEFECT;
            visresultcnt[(int)GP_RESULT.e_DEFECT] = lotvisionstats.e_DEFECT;

            return visresultcnt;
        }

        //Wafer Report Use
        public long[] GetWaferVisionResultCnt(LotWaferVisionStatsDto wafervisionstats)
        {
            long[] visresultcnt = new long[(int)GP_RESULT.MAX_GP_RESULT];

            visresultcnt[(int)GP_RESULT.PASS_DIE] = wafervisionstats.PASS_DIE;
            visresultcnt[(int)GP_RESULT.NULL_DIE] = wafervisionstats.NULL_DIE;
            visresultcnt[(int)GP_RESULT.A_DEFECT] = wafervisionstats.A_DEFECT;
            visresultcnt[(int)GP_RESULT.B_DEFECT] = wafervisionstats.B_DEFECT;
            visresultcnt[(int)GP_RESULT.C_DEFECT] = wafervisionstats.C_DEFECT;
            visresultcnt[(int)GP_RESULT.D_DEFECT] = wafervisionstats.D_DEFECT;
            visresultcnt[(int)GP_RESULT.E_DEFECT] = wafervisionstats.E_DEFECT;
            visresultcnt[(int)GP_RESULT.F_DEFECT] = wafervisionstats.F_DEFECT;
            visresultcnt[(int)GP_RESULT.G_DEFECT] = wafervisionstats.G_DEFECT;
            visresultcnt[(int)GP_RESULT.H_DEFECT] = wafervisionstats.H_DEFECT;
            visresultcnt[(int)GP_RESULT.I_DEFECT] = wafervisionstats.I_DEFECT;
            visresultcnt[(int)GP_RESULT.J_DEFECT] = wafervisionstats.J_DEFECT;
            visresultcnt[(int)GP_RESULT.K_DEFECT] = wafervisionstats.K_DEFECT;
            visresultcnt[(int)GP_RESULT.L_DEFECT] = wafervisionstats.L_DEFECT;
            visresultcnt[(int)GP_RESULT.M_DEFECT] = wafervisionstats.M_DEFECT;
            visresultcnt[(int)GP_RESULT.O_DEFECT] = wafervisionstats.O_DEFECT;
            visresultcnt[(int)GP_RESULT.Q_DEFECT] = wafervisionstats.Q_DEFECT;
            visresultcnt[(int)GP_RESULT.R_DEFECT] = wafervisionstats.R_DEFECT;
            visresultcnt[(int)GP_RESULT.S_DEFECT] = wafervisionstats.S_DEFECT;
            visresultcnt[(int)GP_RESULT.T_DEFECT] = wafervisionstats.T_DEFECT;
            visresultcnt[(int)GP_RESULT.U_DEFECT] = wafervisionstats.U_DEFECT;
            visresultcnt[(int)GP_RESULT.V_DEFECT] = wafervisionstats.V_DEFECT;
            visresultcnt[(int)GP_RESULT.W_DEFECT] = wafervisionstats.W_DEFECT;
            visresultcnt[(int)GP_RESULT.X_DEFECT] = wafervisionstats.X_DEFECT;
            visresultcnt[(int)GP_RESULT.Y_DEFECT] = wafervisionstats.Y_DEFECT;
            visresultcnt[(int)GP_RESULT.Z_DEFECT] = wafervisionstats.Z_DEFECT;
            visresultcnt[(int)GP_RESULT.a_DEFECT] = wafervisionstats.a_DEFECT;
            visresultcnt[(int)GP_RESULT.b_DEFECT] = wafervisionstats.b_DEFECT;
            visresultcnt[(int)GP_RESULT.c_DEFECT] = wafervisionstats.c_DEFECT;
            visresultcnt[(int)GP_RESULT.d_DEFECT] = wafervisionstats.d_DEFECT;
            visresultcnt[(int)GP_RESULT.e_DEFECT] = wafervisionstats.e_DEFECT;

            return visresultcnt;
        }

        //Wafer Report Use
        public string GetVinCodeKeyName(int index)
        {
            if (m_vecCodeKeyName != null)
            {
                return m_vecCodeKeyName[index];
            }
            else
            {
                return "";
            }
        }

    }
}