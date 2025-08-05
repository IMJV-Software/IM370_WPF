using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MitLib.Modules.Reports.Models
{
    abstract class LotMsgReport
    {
        string _lotNumber = "";
        string _lotStartTime = "";

        public string LotNumber 
        { 
            get{
                return _lotNumber;
                }

            set { _lotNumber = value; }
        }
        
        public string LotStartTime
        {
            get
            {
                return _lotStartTime;
            }

            set { _lotStartTime = value; }
        }

        
        /// <summary>
        /// abstract method (derived class to implement)
        /// outputs report format for derived template
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="lotMsgList"></param>
        /// <param name="IsViewStatistics"></param>
        /// <returns></returns>
        public abstract bool PrintToFile(string filename, List<Infrastructure.Data.LotMessageInfo> lotMsgList, bool IsViewStatistics);

    }
}
