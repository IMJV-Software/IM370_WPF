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
    public class SetupMessageService
    {
        #region private Fields

        private const int MAX_LANGUAGE = 3;

        private SetupLanguageService service;
        private List<SetupLanguageDto> SetupLanguageList = new List<SetupLanguageDto>();
        private int iCurrentLangageid = 0;
        private bool blanguageenable = false;
        /// <summary>
        /// gui ini file
        /// </summary>
        private IniFile guiinifile = new IniFile(IniConstData.GUIDLL_INI);
        #endregion 

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MessageService"/> class.
        /// </summary>
        public SetupMessageService()
        {
            this.service = new SetupLanguageService(new MachineDatabaseConnectionStringProvider());

            var meList = service.FindAll();
            meList.ToList().ForEach(this.SetupLanguageList.Add);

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
                int id = SetupLanguageList.FindIndex(x => x.MenuName == msg);
                if (id >= 0)
                {
                    SetupLanguageList[id].LanguageID = iCurrentLangageid;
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