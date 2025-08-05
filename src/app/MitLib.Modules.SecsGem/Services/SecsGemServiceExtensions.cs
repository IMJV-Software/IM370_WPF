// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemServiceExtensions.cs" company="">
//
// </copyright>
// <summary>
//
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.SecsGem.Services
{
    using MitLib.Modules.SecsGem.Data;
    using MitLib.Modules.SecsGem.Interfaces;
    using MitLib.Modules.SecsGem.Models;
    using System.Globalization;
    using System.Linq;

    /// <summary>
    /// The SecsGemServiceExtensions are there to add functionality to the SecsGemService without
    /// having to modify the service directly. All methods use the public methods to send messages.
    /// </summary>
    public static class SecsGemServiceExtensions
    {
        #region Public Methods and Operators

        /// <summary>
        /// Send Ack Remote command
        /// </summary>
        /// <param name="service">
        /// </param>
        /// <param name="remoteCommand">
        /// </param>
        /// <param name="returnValue">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendAcknowledgeRemoteCommand(this ISecsGemService service, string remoteCommand, int returnValue)
        {
            return service.SendNonNullMessage(SecsGemCommand.CMD_H2S_ACKNOWLEDGE_REMOTE_CMD, remoteCommand, returnValue);
        }

        /// <summary>
        /// Send Add recipe
        /// </summary>
        /// <param name="service">
        /// </param>
        /// <param name="recipeName">
        /// </param>
        /// <param name="mustRefreshRecipe">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendAddRecipe(this ISecsGemService service, string recipeName, bool mustRefreshRecipe)
        {
            return service.SendNonNullMessage(SecsGemCommand.CMD_H2S_ADD_RECIPE, recipeName, mustRefreshRecipe ? "1" : "0");
        }

        /// <summary>
        /// Send Clear all alarm
        /// </summary>
        /// <param name="service">
        /// The service.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendClearAllAlarms(this ISecsGemService service)
        {
            return service.SendMessage(SecsGemCommand.CMD_H2S_CLEAR_ALL_ALARM);
        }

        /// <summary>
        /// Send delete recipe
        /// </summary>
        /// <param name="service">
        /// </param>
        /// <param name="recipeName">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendDeleteRecipe(this ISecsGemService service, string recipeName)
        {
            return service.SendNonNullMessage(SecsGemCommand.CMD_H2S_DELETE_RECIPE, recipeName);
        }

        /// <summary>
        /// GoRemote,CMD_H2S_SGCOMMAND_DISABLELINK
        /// </summary>
        /// <param name="service">
        /// The service.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendDisableLink(this ISecsGemService service)
        {
            return service.SendMessage(SecsGemCommand.CMD_H2S_SGCOMMAND_DISABLELINK);
        }

        /// <summary>
        /// Display terminal message
        /// </summary>
        /// <param name="service">
        /// The service.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendDisplayTerminalMsgDialog(this ISecsGemService service)
        {
            return service.SendMessage(SecsGemCommand.CMD_H2S_DISPLAY_TERMINAL_MSG_DLG);
        }

        /// <summary>
        /// Send Download data
        /// </summary>
        /// <param name="service">
        /// </param>
        /// <param name="strName">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendDownloadData(this ISecsGemService service, string strName)
        {
            return service.SendNonNullMessage(SecsGemCommand.CMD_H2S_DOWNLOAD_DATA, strName);
        }

        /// <summary>
        /// Send Download recipe from host
        /// </summary>
        /// <param name="service">
        /// </param>
        /// <param name="recipeName">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendDownloadRecipe(this ISecsGemService service, string recipeName)
        {
            return service.SendNonNullMessage(SecsGemCommand.CMD_H2S_DOWNLOAD_RECIPE, recipeName);
        }

        /// <summary>
        /// Send Download stripmap
        /// </summary>
        /// <param name="service">
        /// </param>
        /// <param name="stripMapId">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendDownloadStripMap(this ISecsGemService service, string stripMapId)
        {
            return service.SendNonNullMessage(SecsGemCommand.CMD_H2S_DOWNLOAD_STRIPMAP, stripMapId);
        }

        /// <summary>
        /// Send Download wafermap
        /// </summary>
        /// <param name="service">
        /// </param>
        /// <param name="wafermap">
        /// wafermap file name with file path
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendDownloadWaferMap(this ISecsGemService service, SecsGemWaferMap wafermap)
        {
            if (string.IsNullOrEmpty(wafermap.sWaferMapID))
            {
                return false;
            }

            wafermap.strFNLoc = CheckForEmpty(wafermap.strFNLoc);
            wafermap.strRotAngle = CheckForEmpty(wafermap.strRotAngle);
            wafermap.strOrgLoc = CheckForEmpty(wafermap.strOrgLoc);
            wafermap.strBinCodeEq = CheckForEmpty(wafermap.strBinCodeEq);
            wafermap.strNullBinCodeEq = CheckForEmpty(wafermap.strNullBinCodeEq);

            return service.SendMessage(
                SecsGemCommand.CMD_H2S_WAFER_MAP_DOWNLOAD,
                wafermap.sWaferMapID,
                wafermap.strType,
                wafermap.strFormat,
                wafermap.strFNLoc,
                wafermap.strRotAngle,
                wafermap.strOrgLoc,
                wafermap.strBinCodeEq,
                wafermap.strNullBinCodeEq);
        }

        /// <summary>
        /// Enable Link,CMD_H2S_SGCOMMAND_ENABLELINK
        /// </summary>
        /// <param name="service">
        /// The service.
        /// </param>
        /// <returns>
        /// bool
        /// </returns>
        public static bool SendEnableLink(this ISecsGemService service)
        {
            return service.SendMessage(SecsGemCommand.CMD_H2S_SGCOMMAND_ENABLELINK);
        }

        /// <summary>
        /// Go Local
        /// </summary>
        /// <param name="service">
        /// The service.
        /// </param>
        /// <returns>
        /// bool
        /// </returns>
        public static bool SendGoLocal(this ISecsGemService service)
        {
            return service.SendMessage(SecsGemCommand.CMD_H2S_SGCOMMAND_GOLOCAL);
        }

        /// <summary>
        /// Go Offline
        /// </summary>
        /// <param name="service">
        /// The service.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendGoOffline(this ISecsGemService service)
        {
            return service.SendMessage(SecsGemCommand.CMD_H2S_SGCOMMAND_GOOFFLINE);
        }

        /// <summary>
        /// Go Online
        /// </summary>
        /// <param name="service">
        /// The service.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendGoOnline(this ISecsGemService service)
        {
            return service.SendMessage(SecsGemCommand.CMD_H2S_SGCOMMAND_GOONLINE);
        }

        /// <summary>
        /// The send go remote.
        /// </summary>
        /// <param name="service">
        /// The service.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendGoRemote(this ISecsGemService service)
        {
            return service.SendMessage(SecsGemCommand.CMD_H2S_SGCOMMAND_GOREMOTE);
        }

        /// <summary>
        /// Send message to secsgem
        /// </summary>
        /// <param name="service">
        /// </param>
        /// <param name="strData">
        /// </param>
        /// <param name="args">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendMessage(this ISecsGemService service, string strData, params object[] args)
        {
            if (!service.IsConnected())
            {
                return false;
            }

            foreach (var arg in args)
            {
                strData = strData + "," + arg;
            }

            return service.SendData(strData);
        }

        /// <summary>
        /// The send non null message.
        /// </summary>
        /// <param name="service">
        /// The service.
        /// </param>
        /// <param name="key">
        /// The key.
        /// </param>
        /// <param name="args">
        /// The args.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendNonNullMessage(this ISecsGemService service, string key, params object[] args)
        {
            if (string.IsNullOrEmpty(key))
            {
                return false;
            }

            return args.All(arg => arg != null) && service.SendMessage(key, args);
        }

        /// <summary>
        /// Send recipe verification and result
        /// </summary>
        /// <param name="service">
        /// </param>
        /// <param name="strResultData">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendRecipeVerification(this ISecsGemService service, string strResultData)
        {
            return service.SendNonNullMessage(SecsGemCommand.CMD_H2S_RECIPE_VERIFICATION, strResultData);
        }

        /// <summary>
        /// Send update recipe list
        /// </summary>
        /// <param name="service">
        /// The service.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendUpdateRecipeList(this ISecsGemService service)
        {
            return service.SendMessage(SecsGemCommand.CMD_H2S_UPDATE_RECIPE_LIST);
        }

        /// <summary>
        /// Send Upload data
        /// </summary>
        /// <param name="service">
        /// </param>
        /// <param name="strName">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendUploadData(this ISecsGemService service, string strName)
        {
            return service.SendNonNullMessage(SecsGemCommand.CMD_H2S_UPLOAD_DATA, strName);
        }

        /// <summary>
        /// Send Upload recipe
        /// </summary>
        /// <param name="service">
        /// </param>
        /// <param name="recipeName">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendUploadRecipe(this ISecsGemService service, string recipeName)
        {
            return service.SendNonNullMessage(SecsGemCommand.CMD_H2S_UPLOAD_RECIPE, recipeName);
        }

        /// <summary>
        /// Send Upload wafermap
        /// </summary>
        /// <param name="service">
        /// </param>
        /// <param name="waferMapFile">
        /// wafermap file name with file path
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendUploadWaferMap(this ISecsGemService service, string waferMapFile)
        {
            return service.SendNonNullMessage(SecsGemCommand.CMD_H2S_UPLOAD_WAFERMAP, waferMapFile);
        }

        /// <summary>
        /// Send SVID value in int
        /// </summary>
        /// <param name="service">
        /// </param>
        /// <param name="variableId">
        /// </param>
        /// <param name="format">
        /// </param>
        /// <param name="value">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendVariableValue(this ISecsGemService service, int variableId, int format, int value)
        {
            return service.SendVariableValue(variableId, format, value.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Send SVID value in long
        /// </summary>
        /// <param name="service">
        /// </param>
        /// <param name="variableId">
        /// </param>
        /// <param name="format">
        /// </param>
        /// <param name="value">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendVariableValue(this ISecsGemService service, int variableId, int format, long value)
        {
            return service.SendVariableValue(variableId, format, value.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Send SVID value in double
        /// </summary>
        /// <param name="service">
        /// </param>
        /// <param name="variableId">
        /// </param>
        /// <param name="format">
        /// </param>
        /// <param name="value">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendVariableValue(this ISecsGemService service, int variableId, int format, double value)
        {
            return service.SendVariableValue(variableId, format, value.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Send SVID value in string
        /// </summary>
        /// <param name="service">
        /// </param>
        /// <param name="variableId">
        /// </param>
        /// <param name="format">
        /// </param>
        /// <param name="strValue">
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool SendVariableValue(this ISecsGemService service, int variableId, int format, string strValue)
        {
            if (variableId == 0)
            {
                return false;
            }

            return service.SendMessage(
                SecsGemCommand.CMD_H2S_SET_VARIABLE_VALUE,
                variableId.ToString(CultureInfo.InvariantCulture),
                format.ToString(CultureInfo.InvariantCulture),
                strValue);
        }

        #endregion Public Methods and Operators

        #region Methods

        /// <summary>
        /// The check for empty.
        /// </summary>
        /// <param name="value">
        /// The value.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        private static string CheckForEmpty(string value)
        {
            return string.IsNullOrEmpty(value) ? "0" : value;
        }

        #endregion Methods
    }
}