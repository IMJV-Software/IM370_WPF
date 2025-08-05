namespace MitLib.Modules.Wafer.Data
{
    public class WaferInfoFbDTO
    {
        public XYData DieSize { get; set; }

        public short Notch { get; set; }

        public XYData TargetDie { get; set; }

        public string WaferId { get; set; }

        public double WaferSize { get; set; }

        public XYData MaxRowCol { get; set; }

        public XYData DieGap { get; set; }

        public double EdgeClearance { get; set; }

        public short PickDegree { get; set; }

        public short DegRotated { get; set; }

        public XYData RefDie { get; set; }

        public short RefChipDir { get; set; }

        public string WaferFab { get; set; }

        public string FabCode { get; set; }

        public string IntCode { get; set; }

        public string Device { get; set; }

        public string DesignId { get; set; }

        public string Layout { get; set; }

        public string ScribLot { get; set; }

        public short MapId { get; set; }

        public XYData StartLoc { get; set; }

        public short NullBin { get; set; }

        public int BincodeFormat { get; set; }
    }

    public class XYData
    {
        public double X { get; set; }
        public double Y { get; set; }
    }

    public class LotInfoFbDTO
    {
        public string Machine { get; set; }

        public string LotNum { get; set; }

        public string PackageName { get; set; }

        public string RecipeName { get; set; }

        public string Shift { get; set; }

        public string Operator { get; set; }

        
    }
}