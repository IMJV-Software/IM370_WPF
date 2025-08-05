namespace MitLib.Infrastructure.Data
{
    public class RemoteCommandString
    {
        public const string RMD_START = "START";
        public const string RMD_STOP = "STOP";
        public const string RMD_RESET = "RESET";
        public const string RMD_RESTART = "RESTART";
        public const string RMD_PURGE = "PURGE";
        public const string RMD_LOTSTART = "LOTSTART";
        public const string RMD_LOTEND = "LOTEND";
        public const string RMD_PPSELECT = "PPSELECT";
        public const string RMD_ENDLOT = "ENDLOT";

        // based on Pti chracterisation
        public const string RMD_CARRIERACK = "CARRIERACK";
        public const string RMD_WAFERACK = "WAFERACK";
        public const string RMD_QUERY_RECIPE = "QUERY_RECIPE";
        public const string RMD_CARRIER_SCANACK = "CARRIER_SCANACK";
    }
}