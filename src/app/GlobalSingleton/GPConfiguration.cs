using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MitLib.Infrastructure.IniFile;
using MitLib.Utility.IniFiles;

namespace GlobalSingleton
{
    public class GPConfiguration
    {
        #region Private Properties

        private int m_nGPVisionPCNo;

        private List<string> m_listSectionName = new List<string>();
        private List<string> m_listKeyName = new List<string>();

        /// <summary>
        /// Ult ini file
        /// </summary>
        private IniFile ConfigIni = new IniFile(IniConstData.CONFIG_INI);

        #endregion Private Properties

        #region Constructors and Destructors

        public GPConfiguration()
        {
            m_nGPVisionPCNo = ConfigIni.GetInteger("GP Vision", "Vision PC No", 2);

            m_listSectionName.Add("GP Vision");
            m_listKeyName.Add("App");

            for (int i = 1; i < m_nGPVisionPCNo; i++)
            {
                // Section Name
                string strTemp = String.Format("GP Vision {0}", i + 1);
                m_listSectionName.Add(strTemp);

                // Key Name
                strTemp = String.Format("PC{0} App", i + 1);
                m_listKeyName.Add(strTemp);
            }
        }

        #endregion Constructors and Destructors

        #region Public Properties


        #endregion Public Properties

        #region Public Methods

        public bool isMultiplePC()
        {
            return (m_nGPVisionPCNo > 1) ? true : false;
        }

        public int getGPVisionPCNo()
        {
            return m_nGPVisionPCNo;
        }

        public string getKey(int nPcNo)
        {
            if (nPcNo < m_listKeyName.Count)
            {
                return m_listKeyName[nPcNo];
            }

            return m_listKeyName[0];
        }

        public string getSection(int nPcNo)
        {
            if (nPcNo < m_listSectionName.Count)
            {
                return m_listSectionName[nPcNo];
            }

            return m_listSectionName[0];
        }

        #endregion Public Methods
    }
}
