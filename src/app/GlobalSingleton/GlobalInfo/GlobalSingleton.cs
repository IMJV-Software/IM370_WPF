using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GlobalSingleton
{
    public sealed class GlobalSingleton
    {
        #region Private Properties

        private static readonly object padlock = new object();
        private static GlobalInfo m_Instance = null;

        #endregion Private Properties

        #region Public Methods

        public static GlobalInfo Instance
        {
            get
            {
                if (m_Instance == null)
                {
                    lock (padlock)
                    {
                        if (m_Instance == null)
                        {
                            m_Instance = new GlobalInfo();
                        }
                    }
                }

                return m_Instance;
            }
        }

        #endregion Public Methods
    }
}
