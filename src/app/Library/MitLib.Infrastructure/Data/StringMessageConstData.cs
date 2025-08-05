// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StringMessageConstData.cs" company="">
//
// </copyright>
// <summary>
//   The String Message Const Data.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    /// <summary>
    ///     The String Message const data.
    /// </summary>
    public class StringMessageConstData
    {
        #region Constants

        /// <summary>
        ///     The run mode staus header.
        /// </summary>
        public const string MC_RUNMODE = "RUNMODE";

        /// <summary>
        ///     The message disply box header staus header.
        /// </summary>
        public const string MC_MESSAGE_DISPLAY = "POSTMSG";

        /// <summary>
        ///     The Reply message disply box header staus header.
        /// </summary>
        public const string MC_MESSAGE_DISPLAY_REPLY = "POSTMSGREPLY";

        /// <summary>
        ///     The send post message to Handler.
        /// </summary>
        public const string MC_MESSAGE_POST_WIN_MSG = "POSTWINMSG";

        public const string MC_IN_WAFER_UPDATE = "IN_WAFERUPDATE";

        public const string MC_WAFER_ISLAND_UPDATE = "WAFERISLANDUPDATE";

        public const string MC_WAFER_UPDATE_WITH_RESULT = "WAFERUPDATEWITHRESULT";

        public const string MC_IN_WAFER_DIE_MOVE = "IN_WAFERDIEMOVE";

        public const string MC_RJT_WAFER_UPDATE = "RJT_WAFERUPDATE";

        public const string MC_RJT_WAFER_DIE_MOVE = "RJT_WAFERDIEMOVE";

        /// <summary>
        ///     The Maintenance mode header.
        /// </summary>
        public const string MC_MAINTENANCEMODE = "MAINTENANCEMODE";

        /// <summary>
        ///     The Maintenance mode reset.
        /// </summary>
        public const string MC_MAINTENANCEMODE_RESET = "MAINTENANCEMODE_RESET";

        /// <summary>
        ///     The Maintenance Mode Job Done staus header.
        /// </summary>
        public const string MAINTENANCEMODE_JOBDONE = "MAINTENANCEMODE_JOBDONE";

        /// <summary>
        ///     The Maintenance mode header.
        /// </summary>
        public const string MC_TASKMODE = "TASKMODE";

        /// <summary>
        ///     The Maintenance mode reset.
        /// </summary>
        public const string MC_TASKMODE_RESET = "TASKMODE_RESET";

        /// <summary>
        ///     The Set System Warning.
        /// </summary>
        public const string SET_SYSTEM_WARNING = "SET_SYSTEM_WARNING";

        /// <summary>
        ///     The Trigger output at maingtenance mode.
        /// </summary>
        public const string MC_MESSAGE_OUTPUT_TRIGGER = "OUTPUTTRIGGER";

        /// <summary>
        ///     The send message for wafer setup header.
        /// </summary>
        public const string MC_MESSAGE_SETUP_WAFER_MOVEDIE = "SETUPWAFERMOVEDIE";

        /// <summary>
        ///     The Reply message Operator Operation staus header.
        /// </summary>
        public const string MC_MESSAGE_OPERATOR_PROCESS = "OPEARTORPROCESS";

        public const string MC_WAFER_DIE_BINCODE_CHANGE = "DIEBINCODECHANGE";

        /// <summary>
        ///     The message for wafer Advance Map Edit.
        /// </summary>
        public const string MC_ADV_BINCODE_CHANGE = "ADVBINCODECHANGE";

        /// <summary>
        ///     The send message for wafer setup header.
        /// </summary>
        public const string MC_MESSAGE_SETUPMODULE = "SETUPMODULE";

        #endregion Constants
    }
}