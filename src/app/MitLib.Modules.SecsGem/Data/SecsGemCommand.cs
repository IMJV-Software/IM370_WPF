// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemCommand.cs" company="">
//
// </copyright>
// <summary>
//   The secs gem command.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.SecsGem.Data
{
    /// <summary>
    ///     The secs gem command.
    /// </summary>
    public class SecsGemCommand
    {
        #region Constants

        /// <summary>
        ///     Handler To Secsgrem
        /// </summary>
        public const string CMD_H2S_ACKNOWLEDGE_REMOTE_CMD = "#H2S_ACK_REMOTE_COMMAND";

        /// <summary>
        ///     The cm d_ h 2 s_ ad d_ recipe.
        /// </summary>
        public const string CMD_H2S_ADD_RECIPE = "#H2S_ADD_RECIPE";

        /// <summary>
        ///     The cm d_ h 2 s_ clea r_ al l_ alarm.
        /// </summary>
        public const string CMD_H2S_CLEAR_ALL_ALARM = "#H2S_CLEAR_ALL_ALARM";

        /// <summary>
        ///     The cm d_ h 2 s_ clos e_ s g_ appln.
        /// </summary>
        public const string CMD_H2S_CLOSE_SG_APPLN = "#H2S_CLOSE_SG_APPLN";

        /// <summary>
        ///     The cm d_ h 2 s_ curren t_ machin e_ state.
        /// </summary>
        public const string CMD_H2S_CURRENT_MACHINE_STATE = "#H2S_CURRENT_MACHINE_STATE";

        /// <summary>
        ///     The cm d_ h 2 s_ curren t_ mainmode.
        /// </summary>
        public const string CMD_H2S_CURRENT_MAINMODE = "#H2S_CURRENT_MAINMODE";

        /// <summary>
        ///     The cm d_ h 2 s_ curren t_ userlevel.
        /// </summary>
        public const string CMD_H2S_CURRENT_USERLEVEL = "#H2S_CURRENT_USERLEVEL";

        /// <summary>
        ///     The cm d_ h 2 s_ delet e_ al l_ recipe.
        /// </summary>
        public const string CMD_H2S_DELETE_ALL_RECIPE = "#H2S_DELETE_ALL_RECIPE";

        /// <summary>
        ///     The cm d_ h 2 s_ delet e_ recipe.
        /// </summary>
        public const string CMD_H2S_DELETE_RECIPE = "#H2S_DELETE_RECIPE";

        /// <summary>
        ///     The cm d_ h 2 s_ displa y_ termina l_ ms g_ dlg.
        /// </summary>
        public const string CMD_H2S_DISPLAY_TERMINAL_MSG_DLG = "#H2S_DISPLAY_TERMINAL_MSG_DLG";

        /// <summary>
        ///     The cm d_ h 2 s_ downloa d_ data.
        /// </summary>
        public const string CMD_H2S_DOWNLOAD_DATA = "#H2S_DOWNLOAD_DATA";

        /// <summary>
        ///     The cm d_ h 2 s_ downloa d_ recipe.
        /// </summary>
        public const string CMD_H2S_DOWNLOAD_RECIPE = "#H2S_DOWNLOAD_RECIPE";

        /// <summary>
        ///     The cm d_ h 2 s_ downloa d_ stripmap.
        /// </summary>
        public const string CMD_H2S_DOWNLOAD_STRIPMAP = "#H2S_DOWNLOAD_STRIPMAP";

        /// <summary>
        ///     The cm d_ h 2 s_ edi t_ recipe.
        /// </summary>
        public const string CMD_H2S_EDIT_RECIPE = "#H2S_EDIT_RECIPE";

        /// <summary>
        ///     The cm d_ h 2 s_ ep t_ state.
        /// </summary>
        public const string CMD_H2S_EPT_STATE = "#H2S_EPT_STATE";

        /// <summary>
        ///     The cm d_ h 2 s_ machin e_ state.
        /// </summary>
        public const string CMD_H2S_MACHINE_STATE = "#H2S_MACHINE_STATE";

        /// <summary>
        ///     The cm d_ h 2 s_ mainmode.
        /// </summary>
        public const string CMD_H2S_MAINMODE = "#H2S_MAINMODE";

        /// <summary>
        ///     The cm d_ h 2 s_ recip e_ verification.
        /// </summary>
        public const string CMD_H2S_RECIPE_VERIFICATION = "#H2S_RECIPE_VERIFICATION";

        /// <summary>
        ///     The cm d_ h 2 s_ rese t_ data.
        /// </summary>
        public const string CMD_H2S_RESET_DATA = "#H2S_RESET_DATA";

        /// <summary>
        ///     The cm d_ h 2 s_ sen d_ alarm.
        /// </summary>
        public const string CMD_H2S_SEND_ALARM = "#H2S_SEND_ALARM";

        /// <summary>
        ///     The cm d_ h 2 s_ sen d_ event.
        /// </summary>
        public const string CMD_H2S_SEND_EVENT = "#H2S_SEND_EVENT";

        /// <summary>
        ///     The cm d_ h 2 s_ se t_ variabl e_ value.
        /// </summary>
        public const string CMD_H2S_SET_VARIABLE_VALUE = "#H2S_SET_VARIABLE_VALUE";

        /// <summary>
        ///     The cm d_ h 2 s_ sgcomman d_ disablelink.
        /// </summary>
        public const string CMD_H2S_SGCOMMAND_DISABLELINK = "#H2S_SGCOMMAND_DISABLELINK";

        /// <summary>
        ///     The cm d_ h 2 s_ sgcomman d_ enablelink.
        /// </summary>
        public const string CMD_H2S_SGCOMMAND_ENABLELINK = "#H2S_SGCOMMAND_ENABLELINK";

        /// <summary>
        ///     The cm d_ h 2 s_ sgcomman d_ golocal.
        /// </summary>
        public const string CMD_H2S_SGCOMMAND_GOLOCAL = "#H2S_SGCOMMAND_GOLOCAL";

        /// <summary>
        ///     The cm d_ h 2 s_ sgcomman d_ gooffline.
        /// </summary>
        public const string CMD_H2S_SGCOMMAND_GOOFFLINE = "#H2S_SGCOMMAND_GOOFFLINE";

        /// <summary>
        ///     The cm d_ h 2 s_ sgcomman d_ goonline.
        /// </summary>
        public const string CMD_H2S_SGCOMMAND_GOONLINE = "#H2S_SGCOMMAND_GOONLINE";

        /// <summary>
        ///     The cm d_ h 2 s_ sgcomman d_ goremote.
        /// </summary>
        public const string CMD_H2S_SGCOMMAND_GOREMOTE = "#H2S_SGCOMMAND_GOREMOTE";

        /// <summary>
        ///     The cm d_ h 2 s_ updat e_ recip e_ list.
        /// </summary>
        public const string CMD_H2S_UPDATE_RECIPE_LIST = "#H2S_UPDATE_RECIPE_LIST";

        /// <summary>
        ///     The cm d_ h 2 s_ uploa d_ data.
        /// </summary>
        public const string CMD_H2S_UPLOAD_DATA = "#H2S_UPLOAD_DATA";

        /// <summary>
        ///     The cm d_ h 2 s_ uploa d_ recipe.
        /// </summary>
        public const string CMD_H2S_UPLOAD_RECIPE = "#H2S_UPLOAD_RECIPE";

        /// <summary>
        ///     The cm d_ h 2 s_ uploa d_ wafermap.
        /// </summary>
        public const string CMD_H2S_UPLOAD_WAFERMAP = "#H2S_UPLOAD_WAFERMAP";

        /// <summary>
        ///     The cm d_ h 2 s_ userlevel.
        /// </summary>
        public const string CMD_H2S_USERLEVEL = "#H2S_USERLEVEL";

        /// <summary>
        ///     The cm d_ h 2 s_ wafe r_ ma p_ download.
        /// </summary>
        public const string CMD_H2S_WAFER_MAP_DOWNLOAD = "#H2S_WAFER_MAP_DOWNLOAD";

        /// <summary>
        ///     Secsgem to Handler
        /// </summary>
        public const string CMD_S2H_ADDED_RECIPE = "#S2H_RECIPE_ADDED";

        /// <summary>
        ///     The cm d_ s 2 h_ al l_ recip e_ deleted.
        /// </summary>
        public const string CMD_S2H_ALL_RECIPE_DELETED = "#S2H_ALL_RECIPE_DELETED";

        /// <summary>
        ///     The cm d_ s 2 h_ controlstate.
        /// </summary>
        public const string CMD_S2H_CONTROLSTATE = "#S2H_CONTROL_STATE";

        /// <summary>
        ///     The cm d_ s 2 h_ datase t_ downloaded.
        /// </summary>
        public const string CMD_S2H_DATASET_DOWNLOADED = "#S2H_DATASET_DOWNLOADED";

        /// <summary>
        ///     The cm d_ s 2 h_ datase t_ uploaded.
        /// </summary>
        public const string CMD_S2H_DATASET_UPLOADED = "#S2H_DATASET_UPLOADED";

        /// <summary>
        ///     The cm d_ s 2 h_ e 10 state.
        /// </summary>
        public const string CMD_S2H_E10STATE = "#S2H_E10STATE";

        /// <summary>
        ///     The cm d_ s 2 h_ e c_ changed.
        /// </summary>
        public const string CMD_S2H_EC_CHANGED = "#S2H_EC_CHANGED";

        /// <summary>
        ///     The cm d_ s 2 h_ linkstate.
        /// </summary>
        public const string CMD_S2H_LINKSTATE = "#S2H_LINK_STATE";

        /// <summary>
        ///     The cm d_ s 2 h_ recip e_ deleted.
        /// </summary>
        public const string CMD_S2H_RECIPE_DELETED = "#S2H_RECIPE_DELETED";

        /// <summary>
        ///     The cm d_ s 2 h_ recip e_ downloaded.
        /// </summary>
        public const string CMD_S2H_RECIPE_DOWNLOADED = "#S2H_RECIPE_DOWNLOADED";

        /// <summary>
        ///     The cm d_ s 2 h_ recip e_ edited.
        /// </summary>
        public const string CMD_S2H_RECIPE_EDITED = "#S2H_RECIPE_EDITED";

        /// <summary>
        ///     The cm d_ s 2 h_ recip e_ uploaded.
        /// </summary>
        public const string CMD_S2H_RECIPE_UPLOADED = "#S2H_RECIPE_UPLOADED";

        /// <summary>
        ///     The cm d_ s 2 h_ remot e_ cm d_ received.
        /// </summary>
        public const string CMD_S2H_REMOTE_CMD_RECEIVED = "#S2H_REMOTE_CMD_RECEIVED";

        /// <summary>
        ///     The cm d_ s 2 h_ s g_ application.
        /// </summary>
        public const string CMD_S2H_SG_APPLICATION = "#S2H_SG_APPLN";

        /// <summary>
        ///     The cm d_ s 2 h_ spoolstate.
        /// </summary>
        public const string CMD_S2H_SPOOLSTATE = "#S2H_SPOOL_STATE";

        /// <summary>
        ///     The cm d_ s 2 h_ stripma p_ downloaded.
        /// </summary>
        public const string CMD_S2H_STRIPMAP_DOWNLOADED = "#S2H_STRIPMAP_DOWNLOADED";

        /// <summary>
        ///     The cm d_ s 2 h_ update d_ recip e_ list.
        /// </summary>
        public const string CMD_S2H_UPDATED_RECIPE_LIST = "#S2H_UPDATED_RECIPE_LIST";

        /// <summary>
        ///     The cm d_ s 2 h_ waferma p_ downloaded.
        /// </summary>
        public const string CMD_S2H_WAFERMAP_DOWNLOADED = "#S2H_WAFERMAP_DOWNLOADED";

        /// <summary>
        ///     The cm d_ s 2 h_ waferma p_ uploaded.
        /// </summary>
        public const string CMD_S2H_WAFERMAP_UPLOADED = "#S2H_WAFERMAP_UPLOADED";

        /// <summary>
        ///     The cm d_ s 2 h_ general message.
        /// </summary>
        public const string CMD_GENERAL_MSG_RECEIVED = "#S2H_GENERAL_MSG_RECEIVED";

        #endregion Constants
    }
}