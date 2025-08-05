// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SeupMessageService.cs" company="MIT">
//
// </copyright>
// <summary>
//   The SeupMessageService.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Services
{

    using System.Linq;
    using System.Collections.Generic;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Utility.IniFiles;
    /// <summary>
    /// The recipe info.
    /// </summary>
    public class CommonMessageService
    {
        #region private Fields

        private const int MAX_LANGUAGE = 3;

        private CommonLanguageService service;
        private List<CommonLanguageDto> CommonLanguageList = new List<CommonLanguageDto>();
        private int iCurrentLangageid = 0;
        private bool blanguageenable = false;
        /// <summary>
        /// gui ini file
        /// </summary>
        private IniFile guiinifile = new IniFile(IniConstData.GUIDLL_INI);
        #endregion 

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CommonMessageService"/> class.
        /// </summary>
        public CommonMessageService()
        {
            this.service = new CommonLanguageService(new MachineDatabaseConnectionStringProvider());

            var meList = service.FindAll();
            meList.ToList().ForEach(this.CommonLanguageList.Add);

            iCurrentLangageid = guiinifile.GetInteger("Language", "Language", 0);
            blanguageenable = guiinifile.GetBool("Language", "Support MultiLanguage", "TRUE");
            if (iCurrentLangageid >= MAX_LANGUAGE)
            {
                iCurrentLangageid = 0;
            }
            if (!blanguageenable)
            {
                iCurrentLangageid = 0;
            }
        }

        #endregion Constructors and Destructors

        #region Public Properties

        #endregion Public Properties

        #region Method and function for Message Language Table
        public string GetMessageLanguageName(string msg)
        {
            if (blanguageenable && (iCurrentLangageid> 0))
            {
                int id = CommonLanguageList.FindIndex(x => x.MenuName == msg);
                if (id >= 0)
                {
                    CommonLanguageList[id].LanguageID = iCurrentLangageid;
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
    }
}