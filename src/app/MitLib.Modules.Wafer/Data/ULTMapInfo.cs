using MitLib.Infrastructure.Data;
using System.Collections.Generic;

namespace MitLib.Modules.Wafer.Data
{
    public class ULTMapInfo
    {
        public ULTMapInfo()
        {
            RefDies = new List<DieInfo>();
            ULTBins = new List<List<ULTBinInfo>>();
            DimensionUnit = DimensionUnit.Micrometer;
            PickDegree = 0;
        }

        public ULTMapInfo(WaferInfoFbDTO mitMapFbDTO)
        {
        }

        public string WaferId { get; set; }
        public string LotId { get; set; }
        public string DeviceName { get; set; }
        public int MaxRows { get; set; }
        public int MaxCols { get; set; }
        public short BinCodeFormat { get; set; }
        public DimensionUnit DimensionUnit { get; set; }
        public double DeviceWidth { get; set; }
        public double DeviceHeight { get; set; }
        public int Notch { get; set; }
        public short MapIdType { get; set; }
        public int RefDieDirection { get; set; }
        public int RefDieNum { get; set; }
        public List<DieInfo> RefDies { get; set; }
        public DieInfo StartingDie { get; set; }
        public List<List<ULTBinInfo>> ULTBins { get; set; }
        public int PickDegree { get; set; }
        public double DieGapX { get; set; }
        public double DieGapY { get; set; }
        public string WaferFab { get; set; }
        public string FabCode { get; set; }
        public string IntCode { get; set; }
        public string Device { get; set; }
        public string DesignId { get; set; }
        public string Layout { get; set; }
        public string ScribLot { get; set; }
        public XYData RefDie { get; set; }
        public short RefChipDir { get; set; }
        public double WaferSize { get; set; }
        public double EdgeClearance { get; set; }
        public XYData StartLoc { get; set; }

        public const int MaxRefDieNum = 4;
    }

    public enum DimensionUnit
    {
        Millimeter = 0,
        Micrometer
    }

    public class DieInfo
    {
        public DieInfo(int row, int col)
        {
            this.Row = row;
            this.Col = col;
        }

        public int Row { get; set; }
        public int Col { get; set; }
    }

    public class ULTBinInfo : ViewModelBase
    {
        public ULTBinInfo()
        {
            PCNo = "";
            AppCode = "";
            BinCode = "";
            RejectCode = "";
            ReelNumber = "";
            PocketNumber = "";
        }

        public ULTBinInfo(UltBinFbDTO ultBinFbDTO)
        {
            PCNoInt = ultBinFbDTO.Rejcode.Pc;
            AppCodeInt = ultBinFbDTO.Rejcode.App;
            BinCodeInt = ultBinFbDTO.Bincode;
            RejectCodeInt = ultBinFbDTO.Rejcode.Code;
            ReelNumberInt = ultBinFbDTO.Reel;
            PocketNumberInt = ultBinFbDTO.Pocket;
        }

        public string BinCode
        {
            get { return GetValue(() => this.BinCode); }
            set
            {
                if (SetValue(() => this.BinCode, value))
                {
                    if (value != "")
                        BinCodeInt = short.Parse(value);
                }
            }
        }

        public short BinCodeInt { get; set; }

        public string PCNo
        {
            get { return GetValue(() => this.PCNo); }
            set
            {
                if (SetValue(() => this.PCNo, value))
                {
                    if (value != "")
                        PCNoInt = short.Parse(value);
                }
            }
        }

        public short PCNoInt { get; set; }

        public string AppCode
        {
            get { return GetValue(() => this.AppCode); }
            set
            {
                if (SetValue(() => this.AppCode, value))
                {
                    if (value != "")
                        AppCodeInt = short.Parse(value);
                }
            }
        }

        public short AppCodeInt { get; set; }

        //public string ModuleName { get; set; }
        public string RejectCode
        {
            get { return GetValue(() => this.RejectCode); }
            set
            {
                if (SetValue(() => this.RejectCode, value))
                {
                    if (value != "")
                        RejectCodeInt = short.Parse(value);
                }
            }
        }

        public short RejectCodeInt { get; set; }

        //public string RejectCodeDescription { get; set; }
        public string ReelNumber
        {
            get { return GetValue(() => this.ReelNumber); }
            set
            {
                if (SetValue(() => this.ReelNumber, value))
                {
                    if (value != "")
                        ReelNumberInt = short.Parse(value);
                }
            }
        }

        public short ReelNumberInt { get; set; }

        public string PocketNumber
        {
            get { return GetValue(() => this.PocketNumber); }
            set
            {
                if (SetValue(() => this.PocketNumber, value))
                {
                    if (value != "")
                        PocketNumberInt = short.Parse(value);
                }
            }
        }

        public int PocketNumberInt { get; set; }
    }
}