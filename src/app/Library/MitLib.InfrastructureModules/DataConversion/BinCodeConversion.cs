// --------------------------------------------------------------------------------------------------------------------
// <copyright file="BinCodeConversion.cs" company="MIT">
//
// </copyright>
// <summary>
//   The Ini File.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.InfrastructureModules.DataConversion
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Collections.Specialized;

    public static class BinCodeConversion
    {
        /// <summary>
        /// legacy PickMode value
        /// </summary>
        static readonly string[] _legacyPickMode = new string[] { "Yes", "No" };

        /// <summary>
        /// Get Bin Conversion
        /// </summary>
        /// <param name="PickBinCodeList"></param>
        /// <returns></returns>
        public static string GetBinConversion(List<short> PickBinCodeList)
        {
            //generate BinConversion
            if (PickBinCodeList.Count > 0)
            {
                string strConv = "Info?";
                foreach (var item in PickBinCodeList)
                {
                    strConv += item.ToString() + "/";
                }
                // remove last slash
                strConv = strConv.TrimEnd('/');
                //
                return strConv;
            }
            return "";
        }

        /// <summary>
        /// formulate string for PickBinList 
        /// <input>PickMode List</input>
        /// <output>INFO?Yes/No/...</output>
        /// </summary>
        /// <param name="PickModeList"></param>
        /// <returns>INFO?Yes/No/...</returns>
        public static string GetPickMode(List<BitVector32> PickModeList)
        {
            //generate PickBin
            if (PickModeList.Count > 0)
            {
                string strMode = "Info?";

                foreach (var item in PickModeList)
                {
//                    strMode += (item ? "3" : "0") + "/";
                    int value = item.Data;
                    strMode += value.ToString() + "/";
                }
                // remove last slash
                strMode = strMode.TrimEnd('/');
                //
                return strMode;
            }
            return "";
        }

        //public static string GetBinShow(List<bool> BinShowList)
        //{
        //    //generate PickBin
        //    if (BinShowList.Count > 0)
        //    {
        //        string strMode = "Info?";
        //        for (int i = 0; i < BinShowList.Count; i++)
        //        {
        //            if (i != 0)
        //                strMode += "/";
        //            strMode += (BinShowList[i]) ? "Yes" : "No";
        //        }
        //        return strMode;
        //    }
        //    return "";
        //}
        /// <summary>
        /// Get Pick Mode List
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static List<BitVector32> GetPickModeList(string PickBin)
        {
            //generate List<bool> for bin code pick mode
            List<BitVector32> PickModeList = new List<BitVector32>();
            if (PickBin != null)
            {
                string[] pickInfo = PickBin.Split('?');
                if (pickInfo != null && pickInfo.Length > 1)
                {
                    string[] pickBins = pickInfo[1].Split('/');
                    foreach (var item in pickBins)
                    {
                        if (_legacyPickMode.Contains(item))
                        {
                            // legacy decoding
                            //PickModeList.Add((item == "Yes") ? true : false);
                            PickModeList.Add(new BitVector32((item == "Yes") ? 3 : 0));
                        }
                        else
                        {
                            // new pattern Info?0/1/2/3/0/0/0
                            //PickModeList.Add((item != "0") ? true : false);
                            int num = int.Parse(item);
                            PickModeList.Add(new BitVector32(num));
                        }                        
                    }
                }
            }
            
            return PickModeList;
        }

        /// <summary>
        /// GetPickBinCodeList
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static List<short> GetPickBinCodeList(string BinConversion)
        {
            //generate List<short> for pick bin code
            List<short> PickBinCodeList = new List<short>();
            if (BinConversion != null)
            {
                string[] strBins = BinConversion.Split('?');
                if (strBins != null && strBins.Length > 1)
                {
                    PickBinCodeList = strBins[1].Split('/').Select(s => short.Parse(s)).ToList();
                }
            }
            return PickBinCodeList;
        }

        //public static List<bool> GetBinShowList(string BinShow)
        //{
        //    //generate List<bool> for bin code pick mode
        //    List<bool> BinShowList = new List<bool>();
        //    if (BinShow != null)
        //    {
        //        string[] binShowInfo = BinShow.Split('?');
        //        if (binShowInfo != null && binShowInfo.Length > 1)
        //        {
        //            string[] pickBins = binShowInfo[1].Split('/');
        //            for (int i = 0; i < pickBins.Length; i++)
        //            {
        //                if (pickBins[i] == "Yes")
        //                    BinShowList.Add(true);
        //                else
        //                    BinShowList.Add(false);
        //            }
        //        }
        //    }
        //    return BinShowList;
        //}
        //public static List<char> GetPickBinCodeList(string BinConversion)
        //{
        //    //generate List<char> for pick bin code
        //    List<char> PickBinCodeList = new List<char>();
        //    if (BinConversion != null)
        //    {
        //        string[] strBins = BinConversion.Split('?');
        //        if (strBins != null && strBins.Length > 1)
        //        {
        //            PickBinCodeList = new List<char>();
        //            int[] bins = strBins[1].Split('/').Select(s => int.Parse(s)).ToArray();
        //            for (int i = 0; i < bins.Length; i++)
        //                PickBinCodeList.Add((char)bins[i]);
        //        }
        //    }
        //    return PickBinCodeList;
        //}
    }
}