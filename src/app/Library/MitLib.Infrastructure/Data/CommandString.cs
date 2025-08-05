namespace MitLib.Infrastructure.Data
{
    public class CommandString
    {
        public const string CMD_INITPARAMETERS = "INITPARAMETERS";
        public const string CMD_START = "START";
        public const string CMD_STOP = "STOP";
        public const string CMD_RESET = "RESET";
        public const string CMD_RESTART = "RESTART";
        public const string CMD_PURGE = "PURGE";
        public const string CMD_OPENLOT = "OPENLOT";
        public const string CMD_CLOSELOT = "CLOSELOT";
        public const string CMD_JOG = "JOG";
        public const string CMD_MOTOR = "MOTOR";
        public const string CMD_CLOSEAPP = "CLOSEAPP";

        public const string CMD_COM = "COM";
        public const string CMD_TCP = "TCP";

        // COM command param list
        public const string CMD_COM_OPEN = "OPEN";

        public const string CMD_COM_SEND = "SEND";
        public const string CMD_COM_CLOSE = "CLOSE";

        // TCP command param list
        public const string CMD_TCP_CONNECT = "CONNECT";

        public const string CMD_TCP_DISCONNECT = "DISCONNECT";
        public const string CMD_TCP_SEND = "SEND";

        //Wait Host Reply
        public const string CMD_NETWORK_WAIT_HOST = "WAITHOST";
        public const string CMD_NETWORK_WAIT_HOST_ERROR = "WAITHOSTERROR";
    }
}