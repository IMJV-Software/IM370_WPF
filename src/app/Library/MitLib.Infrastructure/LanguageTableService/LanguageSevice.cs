// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LanguageSevice.cs" company="">
//
// </copyright>
// <summary>
//   The LanguageSevice
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.ComponentModel.Composition;
    using MitLib.Infrastructure.Interfaces;
    using System.IO;
    using System.Diagnostics;
    using System.ComponentModel;
    using MitLib.Infrastructure.Logging;
    using MitLib.Utility.IniFiles;
    using MitLib.Utility.ZipUnZipFile;
    using MitLib.Infrastructure.Views;
    using Microsoft.Win32;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.IniFile;

    /// <summary>
    /// The alarm service.
    /// </summary>
    [Export(typeof(ILanguageSevice))]
    public class LanguageSevice : ILanguageSevice
    {
        #region Fields

        private bool blanguageenable = false;
        private int iCurrentLangageindex = 0;
        private int iSelectedLanguageId = 0;

        /// <summary>
        /// gui ini file
        /// </summary>
        private IniFile guiinifile = new IniFile(IniConstData.GUIDLL_INI);

        /// <summary>
        /// the service
        /// </summary>
        private readonly IMachineDataService<LanguageLanguageDto> langservice;
        private readonly IMachineDataService<AlarmsLanguageDto> alarmservice;
        private readonly IMachineDataService<CommonLanguageDto> commonservice;
        private readonly IMachineDataService<DatalogLanguageDto> datalogservice;
        private readonly IMachineDataService<HelpLanguageDto> helpservice;
        private readonly IMachineDataService<JobsLanguageDto> jobsservice;
        private readonly IMachineDataService<MaintenanceLanguageDto> maintenanceservice;
        private readonly IMachineDataService<MainViewLanguageDto> mainviewservice;
        private readonly IMachineDataService<RecipesLanguageDto> recipesservice;
        private readonly IMachineDataService<SetupLanguageDto> setupservice;


        private List<LanguageLanguageDto> LanguageList = new List<LanguageLanguageDto>();
        private List<AlarmsLanguageDto> AlarmLanguageList = new List<AlarmsLanguageDto>();
        private List<CommonLanguageDto> CommonLanguageList = new List<CommonLanguageDto>();
        private List<DatalogLanguageDto> DatalogLanguageList = new List<DatalogLanguageDto>();
        private List<HelpLanguageDto> HelpLanguageList = new List<HelpLanguageDto>();
        private List<JobsLanguageDto> JobsLanguageList = new List<JobsLanguageDto>();
        private List<MaintenanceLanguageDto> MaintenanceLanguageList = new List<MaintenanceLanguageDto>();
        private List<MainViewLanguageDto> MainViewLanguageList = new List<MainViewLanguageDto>();
        private List<RecipesLanguageDto> RecipesLanguageList = new List<RecipesLanguageDto>();
        private List<SetupLanguageDto> SetupLanguageList = new List<SetupLanguageDto>();

        #endregion

        #region Constructors and Destructors
        /// <summary>
        /// Backup System Sevice
        /// </summary>
        [ImportingConstructor]
        public LanguageSevice(IMachineDataService<LanguageLanguageDto> _langservice,
            IMachineDataService<AlarmsLanguageDto> _alarmservice,
            IMachineDataService<CommonLanguageDto> _commonservice,
            IMachineDataService<DatalogLanguageDto> _datalogservice,
            IMachineDataService<HelpLanguageDto> _helpservice,
            IMachineDataService<JobsLanguageDto> _jobsservice,
            IMachineDataService<MaintenanceLanguageDto> _maintenanceservice,
            IMachineDataService<MainViewLanguageDto> _mainviewservice,
            IMachineDataService<RecipesLanguageDto> _recipesservice,
            IMachineDataService<SetupLanguageDto> _setupservice)
        {
            // service
            langservice = _langservice;
            alarmservice = _alarmservice;
            commonservice = _commonservice;
            datalogservice = _datalogservice;
            helpservice = _helpservice;
            jobsservice = _jobsservice;
            maintenanceservice = _maintenanceservice;
            mainviewservice = _mainviewservice;
            recipesservice = _recipesservice;
            setupservice = _setupservice;

            blanguageenable = guiinifile.GetBool("Language", "Support MultiLanguage", "TRUE");

            GetMitLangauageDatabaseData();
            iCurrentLangageindex = GetSelectedLaguageID();
        }
        #endregion

        #region Method and function
        private void GetMitLangauageDatabaseData()
        {
            // read database;
            var lList = langservice.FindAll();
            lList.ToList().ForEach(this.LanguageList.Add);

            var aList = alarmservice.FindAll();
            aList.ToList().ForEach(this.AlarmLanguageList.Add);

            var cList = commonservice.FindAll();
            cList.ToList().ForEach(this.CommonLanguageList.Add);

            var dList = datalogservice.FindAll();
            dList.ToList().ForEach(this.DatalogLanguageList.Add);

            var hList = helpservice.FindAll();
            hList.ToList().ForEach(this.HelpLanguageList.Add);

            var jList = jobsservice.FindAll();
            jList.ToList().ForEach(this.JobsLanguageList.Add);

            var mList = maintenanceservice.FindAll();
            mList.ToList().ForEach(this.MaintenanceLanguageList.Add);

            var mvList = mainviewservice.FindAll();
            mvList.ToList().ForEach(this.MainViewLanguageList.Add);

            var rList = recipesservice.FindAll();
            rList.ToList().ForEach(this.RecipesLanguageList.Add);

            var sList = setupservice.FindAll();
            sList.ToList().ForEach(this.SetupLanguageList.Add);

        }
        /// <summary>
        /// GetSelectedLaguageID
        /// </summary>
        /// <returns></returns>
        private int GetSelectedLaguageID()
        {
            if (LanguageList == null)
            {
                return 0;
            }

            int index = guiinifile.GetInteger("Language", "Language", 0);

            if ((!blanguageenable) || (blanguageenable && ((index >= LanguageList.Count) || (index < 0))))
            {
                guiinifile.IniWriteValue("Language", "Language", "0");
                index = 0;
            }
            return index;
        }

        #endregion

        #region Method and function for Language lLanguage Table
        /// <summary>
        /// GetEnableLanguageList
        /// </summary>
        /// <returns></returns>
        public List<string> GetEnableLanguageList()
        {
            List<string> languagelist = new List<string>();
            foreach (LanguageLanguageDto language in LanguageList)
            {
                if (language.Enable)
                {
                    languagelist.Add(language.Language);
                }
            }
            return languagelist;
        }
        /// <summary>
        /// GetLanguageName
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public string GetLanguageName(int index)
        {
            if (LanguageList == null)
            {
                return "English";
            }
            return LanguageList[index].Language;
        }
        /// <summary>
        /// GetLanguageIndex
        /// </summary>
        /// <param name="languagename"></param>
        /// <returns></returns>
        public int GetLanguageIndex(string languagename)
        {
            if (LanguageList == null)
            {
                return 0;
            }
            return LanguageList.FindIndex((x => x.Language == languagename));
        }
        /// <summary>
        /// GetCurrentLaguageID
        /// </summary>
        /// <returns></returns>
        public int GetCurrentLaguageID()
        {
            return iCurrentLangageindex;
        }
        /// <summary>
        /// GetCurrentLaguageName
        /// </summary>
        /// <returns></returns>
        public string GetCurrentLaguageName()
        {
            if (LanguageList == null)
            {
                return "English";
            }
            int id = GetCurrentLaguageID();
            return LanguageList[id].Language;
        }
        /// <summary>
        /// IsLanguageEnable
        /// </summary>
        /// <returns></returns>
        public bool IsLanguageEnable()
        {
            if (!blanguageenable)
            {
                guiinifile.IniWriteValue("Language", "Language", "0");
            }

            return blanguageenable;
        }
        /// <summary>
        /// SaveSelectedLanguage
        /// </summary>
        /// <param name="languagename"></param>
        public void SaveSelectedLanguage(string languagename)
        {
            int index = LanguageList.FindIndex(x => x.Language == languagename);
            guiinifile.IniWriteValue("Language", "Language", index.ToString());
        }
        #endregion

        #region Method and function for Alarm Language Table
        public string GetAlarmsLanguageName(string msg)
        {
            if (IsLanguageEnable() && (iCurrentLangageindex > 0))
            {
                int id = AlarmLanguageList.FindIndex(x => x.Language_L0 == msg);
                if (id >= 0)
                {
                    AlarmLanguageList[id].LanguageID = iCurrentLangageindex;
                    if (AlarmLanguageList[id].MenuName != null)
                    {
                        if (AlarmLanguageList[id].MenuName.Length != 0)
                        {
                            return AlarmLanguageList[id].MenuName;
                        }
                    }
                }
            }
            return msg;
        }
        #endregion

        #region Method and function for Common Language Table
        public string GetCommonLanguageName(string msg)
        {
            if (IsLanguageEnable() && (iCurrentLangageindex > 0))
            {
                int id = CommonLanguageList.FindIndex(x => x.Language_L0 == msg);
                if (id >= 0)
                {
                    CommonLanguageList[id].LanguageID = iCurrentLangageindex;
                    if (CommonLanguageList[id].MenuName != null)
                    {
                        if (CommonLanguageList[id].MenuName.Length != 0)
                        {
                            return CommonLanguageList[id].MenuName;
                        }
                    }
                }
            }
            return msg;
        }
        #endregion

        #region Method and function for Datalog Language Table
        public string GetDatalogLanguageName(string msg)
        {
            if (IsLanguageEnable() && (iCurrentLangageindex > 0))
            {
                int id = DatalogLanguageList.FindIndex(x => x.Language_L0 == msg);
                if (id > 0)
                {
                    DatalogLanguageList[id].LanguageID = iCurrentLangageindex;
                    if (DatalogLanguageList[id].MenuName != null)
                    {
                        if (DatalogLanguageList[id].MenuName.Length != 0)
                        {
                            return DatalogLanguageList[id].MenuName;
                        }
                    }
                }
            }
            return msg;
        }
        #endregion

        #region Method and function for Help Language Table
        public string GetHelpLanguageName(string msg)
        {
            if (IsLanguageEnable() && (iCurrentLangageindex > 0))
            {
                int id = HelpLanguageList.FindIndex(x => x.Language_L0 == msg);
                if (id >= 0)
                {
                    HelpLanguageList[id].LanguageID = iCurrentLangageindex;
                    if (HelpLanguageList[id].MenuName != null)
                    {
                        if (HelpLanguageList[id].MenuName.Length != 0)
                        {
                            return HelpLanguageList[id].MenuName;
                        }
                    }
                }
            }
            return msg;

        }
        #endregion

        #region Method and function for Jobs Language Table
        public string GetJobsLanguageName(string msg)
        {
            if (IsLanguageEnable() && (iCurrentLangageindex > 0))
            {
                int id = JobsLanguageList.FindIndex(x => x.Language_L0 == msg);
                if (id >= 0)
                {
                    JobsLanguageList[id].LanguageID = iCurrentLangageindex;
                    if (JobsLanguageList[id].MenuName != null)
                    {
                        if (JobsLanguageList[id].MenuName.Length != 0)
                        {
                            return JobsLanguageList[id].MenuName;
                        }
                    }
                }
            }
            return msg;

        }
        #endregion

        #region Method and function for Maintenance Language Table
        public string GetMaintenanceLanguageName(string msg)
        {
            if (IsLanguageEnable() && (iCurrentLangageindex > 0))
            {
                int id = MaintenanceLanguageList.FindIndex(x => x.Language_L0 == msg);
                if (id >= 0)
                {
                    MaintenanceLanguageList[id].LanguageID = iCurrentLangageindex;
                    if (MaintenanceLanguageList[id].MenuName != null)
                    {
                        if (MaintenanceLanguageList[id].MenuName.Length != 0)
                        {
                            return MaintenanceLanguageList[id].MenuName;
                        }
                    }
                }
            }
            return msg;

        }
        #endregion

        #region Method and function for MainView Language Table
        public string GetMainViewLanguageName(string msg)
        {
            if (IsLanguageEnable() && (iCurrentLangageindex > 0))
            {
                int id = MainViewLanguageList.FindIndex(x => x.Language_L0 == msg);
                if (id >= 0)
                {
                    MainViewLanguageList[id].LanguageID = iCurrentLangageindex;
                    if (MainViewLanguageList[id].MenuName != null)
                    {
                        if (MainViewLanguageList[id].MenuName.Length != 0)
                        {
                            return MainViewLanguageList[id].MenuName;
                        }
                    }
                }
            }
            return msg;

        }
        #endregion

        #region Method and function for Recipes Language Table
        public string GetRecipeLanguageName(string msg)
        {
            if (IsLanguageEnable() && (iCurrentLangageindex > 0))
            {
                int id = RecipesLanguageList.FindIndex(x => x.Language_L0 == msg);
                if (id >= 0)
                {
                    RecipesLanguageList[id].LanguageID = iCurrentLangageindex;
                    if (RecipesLanguageList[id].MenuName != null)
                    {
                        if (RecipesLanguageList[id].MenuName.Length != 0)
                        {
                            return RecipesLanguageList[id].MenuName;
                        }
                    }
                }
            }
            return msg;
        }
        #endregion

        #region Method and function for Setup Language Table
        public string GetSetupLanguageName(string msg)
        {
            if (IsLanguageEnable() && (iCurrentLangageindex > 0))
            {
                int id = SetupLanguageList.FindIndex(x => x.Language_L0 == msg);
                if (id >= 0)
                {
                    SetupLanguageList[id].LanguageID = iCurrentLangageindex;
                    if (SetupLanguageList[id].MenuName != null)
                    {
                        if (SetupLanguageList[id].MenuName.Length != 0)
                        {
                            return SetupLanguageList[id].MenuName;
                        }
                    }
                }
            }
            return msg;
        }
        #endregion

    }
}
