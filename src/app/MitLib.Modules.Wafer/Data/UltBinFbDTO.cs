namespace MitLib.Modules.Wafer.Data
{
    public class UltBinFbDTO
    {
        public int Pocket { get; set; }
        public short Reel { get; set; }
        public short Bincode { get; set; }
        public UltFbRejectCode Rejcode { get; set; }
        public bool Valid { get; set; }
    }

    public class UltFbRejectCode
    {
        public byte Pc { get; set; }
        public byte App { get; set; }
        public byte Code { get; set; }
    }
}