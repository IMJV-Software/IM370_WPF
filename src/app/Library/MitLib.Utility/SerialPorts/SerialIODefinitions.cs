namespace MitLib.Utility.SerialPorts
{
    public class SerialIODefinitions
    {
        // ========================================================================
        // Serial I/O definitions
        // The standard serial I/O definitions can be found in WINBASE.H (i.e.
        // CBR_xxxx, PCF_xxx, EV_xxx, CE_xxx, etc).
        // ========================================================================

        public const int SEVENDATABITS = 7;    // No equivalents in WINBASE.H
        public const int EIGHTDATABITS = 8;
        public const int PCF_NOFLOWCTL = 0;

        public const byte ASCII_NUL = 0x00; // Some common control codes
        public const byte ASCII_SOH = 0x01;
        public const byte ASCII_STX = 0x02;
        public const byte ASCII_ETX = 0x03;
        public const byte ASCII_EOT = 0x04;
        public const byte ASCII_ENQ = 0x0D;
        public const byte ASCII_ACK = 0x0E;
        public const byte ASCII_XON = 0x11;
        public const byte ASCII_XOFF = 0x13;
        public const byte ASCII_NAK = 0x15;
        public const byte ASCII_CAN = 0x18;
        public const byte ASCII_SEPARATOR = 0x09;

        public const int SP_INBUFSIZE = 4096;// Default to 4K input and output buffer
        public const int SP_OUTBUFSIZE = 4096;

        public const int SP_WRITETIMEOUT = 1000; // Default to a 1 second write timeout
    }
}