using System.Collections.Generic;
using GlobalSingleton;
using MitLib.Utility.IniFiles;
using MitLib.Infrastructure.IniFile;

namespace MitLib.Modules.Wafer.Data
{
    /// <summary>
    /// This is a temporarily look up table for ULT Vision Inspection App No Searching
    /// Final Decision on searching Sequence is not yet decided.
    /// </summary>
    public static class ULTAppsTables
    {
        public static readonly Dictionary<int, Dictionary<int, string>> ULT_GPPCInspectionNames = new Dictionary<int, Dictionary<int, string>>()
        {
            {0, new Dictionary <int, string>{   {0, "XYTheta Inspection App No"},
                                                {1, "Flipper BackSide Inspection App No"},
                                                {2, "Flipper Nir Inspection App No"},
                                                {3, "Aligner Inspection App No"},
                                                {4, "LookUp Inspection App No"},
                                                {5, "1st 2S Inspection App No"},
                                                {6, "2nd 2S Inspection App No"}, }},

            {1, new Dictionary <int, string>{   {0, "1st 2S IR Inspection App No"},
                                                {1, "2nd 2S IR Inspection App No"},
                                                {2, "Out-Of-Pocket Inspection App No"},
                                                {3, "InTape Unit Inspection App No"},
                                                {4, "Post Seal Inspection App No"},
                                                {5, "2nd Post Seal Inspection App No"},
                                                {6, "TnR2 Out-Of-Pocket Inspection App No"},
                                                {7, "TnR2 InTape Unit Inspection App No"},
                                                {8, "TnR2 Post Seal Inspection App No"},
                                                {9, "TnR2 2nd Post Seal Inspection App No"}, }},
        };

        static ULTAppsTables()
        {
            //int nNumOfPC = GlobalSingleton.Instance.getGPConfig().getGPVisionPCNo();
            IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
            int nGPVisionPCNo = configIni.GetInteger("GP Vision", "Vision PC No", 2);

            if (nGPVisionPCNo == 1) // Single PC
            {
                ULT_GPPCInspectionNames = new Dictionary<int, Dictionary<int, string>>()
                {
                    { 0, new Dictionary <int, string>{  {0, "XYTheta Inspection App No"},
                                                        {1, "Flipper BackSide Inspection App No"},
                                                        {2, "Flipper Nir Inspection App No"},
                                                        {3, "Aligner Inspection App No"},
                                                        {4, "LookUp Inspection App No"},
                                                        {5, "1st 2S Inspection App No"},
                                                        {6, "2nd 2S Inspection App No"}, 

                                                        {7, "1st 2S IR Inspection App No"},
                                                        {8, "2nd 2S IR Inspection App No"},
                                                        {9, "Out-Of-Pocket Inspection App No"},
                                                        {10, "InTape Unit Inspection App No"},
                                                        {11, "Post Seal Inspection App No"},
                                                        {12, "2nd Post Seal Inspection App No"},
                                                        {13, "TnR2 Out-Of-Pocket Inspection App No"},
                                                        {14, "TnR2 InTape Unit Inspection App No"},
                                                        {15, "TnR2 Post Seal Inspection App No"},
                                                        {16, "TnR2 2nd Post Seal Inspection App No"} }
                    }
                };
            }
        }
    }

    /// <summary>
    /// This is an object used to store GP Application setting information from Ult.ini
    /// </summary>
    public class UltAppSetting
    {
        public short PCNo = 1;
        public short AppNo = 1;

        public const short maxRejectCode = 100;
        public const int defaultColor = -16777216;

        public string mainAppName = "";
        //[App 9 Color]
        //Main Color=-16777216
        public int mainAppColor = -16777216;

        //[App 5 Show]
        //App Show=YES
        public bool mainAppShow = false;

        //[App 1 Reject Code]
        //NoDevice=38
        //BadPkgLocate=22
        //BadPatternLocate=20
        public Dictionary<int, List<string>> dicRejectCode = new Dictionary<int, List<string>>();

        //[App 1 Color]
        //Reject Code 0 Color=-989556
        //Reject Code 1 Color=-16777216
        //Reject Code 2 Color=-5192482
        public Dictionary<int, int> dicColor = new Dictionary<int, int>();

        //[App 13 Show]
        //Reject Code 0 Show=NO
        //Reject Code 1 Show=NO
        //Reject Code 2 Show=NO
        public Dictionary<int, bool> dicShow = new Dictionary<int, bool>();
    }
}