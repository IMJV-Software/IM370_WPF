// --------------------------------------------------------------------------------------------------------------------
// <copyright file="UltFBWaferMap.cs" company="MIT">
//
// </copyright>
// <summary>
//   The UltFBWaferMap.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.WaferMap.Data
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using MitLib.InfrastructureModules.DataConstant;
    using MitLib.Modules.WaferMap.Data;
    using System.IO;
    using System.Xml;
    using MitLib.Infrastructure.Views;
    using MitLib.Modules.WaferMap.Interfaces;
    using System.ComponentModel.Composition;
    using MitLib.Modules.WaferMap.ULTFlatBuffers;
     
 //   [Export]
    public class UltMitMap//:IWaferMap
    {
        #region Fields
        private ultMitFbMap fbmap = new ultMitFbMap();
        private ultLotInfo m_stLotinfo = new ultLotInfo();
        private ultWaferInfo m_stWaferinfo = new ultWaferInfo();
        private List<short> ultMapData = new List<short>();
        private List<ultUnitInfo> ultUnitData = new List<ultUnitInfo>();
        #endregion
        #region Constructors and Destructors
          
     //   [ImportingConstructor]
        public UltMitMap()
        {
        }
        #endregion
        #region public function
       
        /// <summary>
        /// Read ult fbm map file
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public bool GetUltMap(string fbfilename)
        {
  
            if ((fbfilename == null) || (fbfilename == ""))
            {
                return false;
            }
            if (!File.Exists(fbfilename))
            {
                return false;
            }
            bool bret = fbmap.ReadUltFBMap(fbfilename);
            if (bret)
            {
                m_stLotinfo = fbmap.GetUltLotInfo();
                m_stWaferinfo = fbmap.GetUltWaferInfo();
                ultMapData = fbmap.GetUltMapData();
                ultUnitData = fbmap.GetUltUnitData();
            }

            return bret;
        }
        /// <summary>
        /// ConvertToMITUltMap
        /// </summary>
        /// <param name="fbfilename"></param>
        /// <param name="bInput"></param>
        /// <returns></returns>
        public string ConvertToMITUltMap(string fbfilename, bool bInput)//.Map file 
        {
            string cfilename = "FAILED";

            String filepath = "";
            if ((fbfilename == null) || (fbfilename == ""))
            {
                return cfilename;
            }
            string file = Path.GetFileNameWithoutExtension(fbfilename) + ".map";
            filepath = Path.GetDirectoryName(fbfilename);
            string ultfilename = filepath + "\\" + file;


            bool bret = GetUltMap(fbfilename);
            if (bret)
            {
               cfilename = CreateMITUltMapFile(ultfilename, bInput);
            }

            return cfilename;
        }
        /// <summary>
        /// WriteMapDataToMITMapFile
        /// </summary>
        /// <param name="strFileName"></param>
        /// <param name="mapdata"></param>
        /// <returns></returns>
        public  string CreateMITUltMapFile(string strFileName, bool bInput)
        {
            string strRet = "FAILED";

            double ipwafersize = 0;
            double opwafersize = 0;

            double diesizex = 0.0;
            double diesizey = 0.0;

            int iprows = 0;
            int ipcols = 0;

            int oprows = 0;
            int opcols = 0;

            int rows = 0;
            int cols = 0;

            string waferid = "";

            ipwafersize = m_stWaferinfo.fInputWaferSize;
            opwafersize = m_stWaferinfo.fOutputWaferSize;

            diesizex = m_stWaferinfo.ptDieSize.fX;
            diesizey = m_stWaferinfo.ptDieSize.fY;

            iprows = m_stWaferinfo.ptInputMaxRowCol.shY;
            ipcols = m_stWaferinfo.ptInputMaxRowCol.shX;

            oprows = m_stWaferinfo.ptOutputMaxRowCol.shY;
            opcols = m_stWaferinfo.ptOutputMaxRowCol.shX;

            if (bInput)
            {
                rows = iprows;
                cols = ipcols;
                waferid = m_stWaferinfo.strInputWaferId;
            }
            else
            {
                rows = oprows;
                cols = opcols;
                waferid = m_stWaferinfo.strOutputWaferId;
            }
            // write to ult wafer map

            if (strFileName == "")
            {
                return strRet;
            }

            FileStream stream = File.Create(strFileName);
            if (stream == null)
            {
                return strRet;
            }
            stream.Close();

            int MapIdType = 2;
            short binFormat = 1;
            //Write to Map file
            StreamWriter file = new StreamWriter(strFileName);

            file.WriteLine(string.Format("Map Data Text File Name = {0}", strFileName));
            file.WriteLine("");
            file.WriteLine(string.Format("WAFER_FAB         = {0}", waferid));
            file.WriteLine(string.Format("FAB_CODE          =  "));
            file.WriteLine(string.Format("INT_CODE          =  "));
            file.WriteLine(string.Format("LOT_NUM           = {0}", m_stLotinfo.strLotNum));
            file.WriteLine(string.Format("DEVICE            =  "));
            file.WriteLine(string.Format("DEVICE_ID         =  {0}", m_stLotinfo.strPkgName));
            file.WriteLine(string.Format("LAYOUT            =  "));
            file.WriteLine(string.Format("SCRIB_ID          =  "));
            file.WriteLine(string.Format("SCRIB_LOT         =  "));
            file.WriteLine(string.Format("WAFER_NUM         =  {0}", waferid));
            file.WriteLine(string.Format("MAP_IDTYPE        = {0}", MapIdType));

            file.WriteLine(string.Format("REFCHIP_NO        = 0 "));
         
            file.WriteLine(string.Format("REFCHIP_XYLOC     = 0,0"));
            file.WriteLine(string.Format("REFCHIP_DIR       = 0"));
            file.WriteLine(string.Format("ROT_ANGLE         = {0}", m_stWaferinfo.shNotch));
            file.WriteLine(string.Format("MAX ROW/COL       = {0},{1}", rows,cols));
            file.WriteLine(string.Format("START_XYLOC       = 0,0"));
            file.WriteLine(string.Format("PRDIE_COUNT       = 0"));
            file.WriteLine(string.Format("DUTMS             = 0"));
            file.WriteLine(string.Format("X_SIZE            = {0}", diesizex));
            file.WriteLine(string.Format("Y_SIZE            = {0}", diesizey));
            file.WriteLine(string.Format("BINCODE_FORMAT    = {0}",binFormat));
            file.WriteLine(string.Format(""));

            file.WriteLine(string.Format("Bin Configuration File:"));
            file.WriteLine(string.Format("----------------------"));
            String BinCode = "0";
          
            file.WriteLine(string.Format("BINCODE_EQU = {0}", BinCode));
            file.WriteLine(string.Format("NULLBINCODE = "));

            file.WriteLine("");
            file.WriteLine("WAFER_DATA:");
            file.WriteLine("----------");


            short[] sdata = ultMapData.ToArray();
            if (sdata.Length != (rows * cols))
            {
                return strRet;
            }
            for (int i = 0; i < rows; i++)
            {
                string strTemp = "";
                for (int j = 0; j < cols; j++)
                {
                    if (binFormat == 2)
                    {
                        if (j < (cols - 1))
                        {
                            strTemp = strTemp + string.Format("{0:x2}", sdata[(int)(i * cols) + j]) + " ";
                        }
                        else if (j == (cols - 1))
                        {
                            strTemp = strTemp + string.Format("{0:x2}", sdata[(int)(i * cols) + j]);
                        }
                    }
                    else
                    {
                        if (j < (cols - 1))
                        {
                            strTemp = strTemp + string.Format("{0}", (char)sdata[(int)(i * cols) + j]) + "";
                        }
                        else if (j == (cols - 1))
                        {
                            strTemp = strTemp + string.Format("{0}", (char)sdata[(int)(i * cols) + j]);
                        }

                    }
                }
                file.WriteLine(string.Format("{0}| {1}", strTemp, i));
            }

            String astr = "";
   
            for (int i = 0; i < cols; i++)
            {
                if (i == 0)
                {
                    if (binFormat == 1)
                    {
                        astr = "0";
                    }
                    else if (binFormat == 2)
                    {
                        astr = "00";
                    }
                    else
                    {
                        astr = "000";
                    }
                }
                else if (i == 5)
                {
                    if (binFormat == 1)
                    {
                        astr = string.Format("{0}5", astr);
                    }
                    else if (binFormat == 2)
                    {
                        astr = string.Format("{0} 05", astr);
                    }
                    else
                    {
                        astr = string.Format("{0} 005", astr);
                    }
                }
                else if (i % 5 == 0)
                {
                    if (binFormat == 1)
                    {
                        astr = astr + "+";
                    }
                    else if (binFormat == 2)
                    {
                        astr = astr + " ++";
                    }
                    else
                    {
                        astr = astr + " +++";
                    }
                }
                else
                {
                    if (binFormat == 1)
                    {
                        astr = astr + "-";
                    }
                    else if (binFormat == 2)
                    {
                        astr = astr + " --";
                    }
                    else
                    {
                        astr = astr + " ---";
                    }
                }
            }
            file.WriteLine(string.Format("{0}", astr));

            file.WriteLine(string.Format("Unit Data:"));
            file.WriteLine(string.Format("----------"));
            if(bInput)
            {
                 file.WriteLine(string.Format("Unit No,InputWaferId,InputRow,InputCol,OutputWaferId, OutputRow,OutputCol,PnPArm, BinCode, RejectCode:"));
            }
            else
            {
                file.WriteLine(string.Format("Unit No,OutputWaferId,OutputRow,OutputCol,InputWaferId, InputRow,InputCol,PnPArm, BinCode, RejectCode:"));
            }
               
            int m = 0;
            foreach(ultUnitInfo unit in ultUnitData)
            {
                m++;
                if(bInput)
                {
                     file.WriteLine(string.Format("[{0}]: {1},{2},{3},{4},{5},{6},{7},{8},{9}", m, m_stWaferinfo.strInputWaferId,unit.ptInputCoor.shY, unit.ptInputCoor.shX,m_stWaferinfo.strOutputWaferId, unit.ptOutputCoor.shY, unit.ptOutputCoor.shX, unit.shPnP, unit.shBinCode, unit.shRejectCode));
                }
                else
                {
                    file.WriteLine(string.Format("[{0}]: {1},{2},{3},{4},{5},{6},{7},{8},{9}", m, m_stWaferinfo.strOutputWaferId, unit.ptOutputCoor.shY, unit.ptOutputCoor.shX, m_stWaferinfo.strInputWaferId, unit.ptInputCoor.shY, unit.ptInputCoor.shX, unit.shPnP, unit.shBinCode, unit.shRejectCode));
                }
            }

            file.Flush();
            file.Close();

            return strFileName;
        }
        #endregion
    }
}
