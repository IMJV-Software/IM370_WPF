// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ILanguageSevice.cs" company="">
//
// </copyright>
// <summary>
//   The ILanguageSevice interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System.Collections.Generic;
namespace MitLib.Infrastructure.Interfaces
{
    /// <summary>
    /// The MachineService interface.
    /// </summary>
    public interface ILanguageSevice
    {
        #region Public Methods and Operators
        /// <summary>
        /// Get language name list
        /// </summary>
        /// <returns></returns>
        List<string> GetEnableLanguageList();
        /// <summary>
        /// Get language name
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        string GetLanguageName(int index);
        /// <summary>
        /// Get Language Index
        /// </summary>
        /// <param name="languagename"></param>
        /// <returns></returns>
        int GetLanguageIndex(string languagename);
        /// <summary>
        /// current selected language id
        /// </summary>
        /// <returns></returns>
        int GetCurrentLaguageID();
        /// <summary>
        /// GetCurrentLaguageName
        /// </summary>
        /// <returns></returns>
        string GetCurrentLaguageName();
        /// <summary>
        /// IsLanguageEnable
        /// </summary>
        /// <returns></returns>
        bool IsLanguageEnable();
        /// <summary>
        /// SaveSelectedLanguage
        /// </summary>
        /// <param name="languagename"></param>
        void SaveSelectedLanguage(string languagename);
        /// <summary>
        /// GetAlarmsLanguageName
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        string GetAlarmsLanguageName(string msg);
        /// <summary>
        /// GetCommonLanguageName
        /// </summary>
        /// <param name="msg></param>
        /// <returns></returns>
        string GetCommonLanguageName(string msg);
        /// <summary>
        /// GetDatalogLanguageName
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        string GetDatalogLanguageName(string msg);
        /// <summary>
        /// GetHelpLanguageName
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        string GetHelpLanguageName(string msg);
        /// <summary>
        /// GetJobsLanguageName
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        string GetJobsLanguageName(string msg);
        /// <summary>
        /// GetMaintenanceLanguageName
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        string GetMaintenanceLanguageName(string msg);
        /// <summary>
        /// GetMainViewLanguageName
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        string GetMainViewLanguageName(string msg);
        /// <summary>
        /// GetRecipeLanguageName
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        string GetRecipeLanguageName(string msg);
        /// <summary>
        /// GetSetupLanguageName
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        string GetSetupLanguageName(string msg);
        #endregion Public Methods and Operators
    }
}