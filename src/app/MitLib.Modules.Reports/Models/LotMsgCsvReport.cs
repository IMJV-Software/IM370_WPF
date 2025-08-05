using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using MitLib.Infrastructure.Data;

namespace MitLib.Modules.Reports.Models
{
    class LotMsgCsvReport : LotMsgReport
    {
        /// <summary>
        /// write lot message to csv file
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="list"></param>
        public override bool PrintToFile(string filename, List<Infrastructure.Data.LotMessageInfo> lotMsgList, bool IsViewStatistics)
        {
            string curdate = DateTime.Now.ToString("yyyy-MMM-dd-hh");
            // Create a writer and open the file:
            StreamWriter fp;
            fp = new StreamWriter(filename);

            //Header
            string msg = "";
            fp.WriteLine("Lot Message Information\n");

            if (IsViewStatistics)
            {
                msg = String.Format("\nMessage Summary Report,, Print On {0}\n", DateTime.Now);
            }
            else
            {
                msg = String.Format("\nMessage Detail Report,, Print On {0}\n", DateTime.Now);
            }
            fp.WriteLine(msg);

            msg = String.Format(",Lot Number : {0}\n", LotNumber);
            fp.WriteLine(msg);
            msg = String.Format(",Lot Start Date Time : {0}\n", LotStartTime);
            fp.WriteLine(msg);

            fp.WriteLine();
            fp.WriteLine("");
            string strText = "";
            if (IsViewStatistics)
            {
                strText = String.Format("{0},{1},{2}\n",
                                    "Module Name", "Message Descriptions", "count");
            }
            else
            {
                strText = String.Format("{0},{1},{2},{3},{4}\n",
                                    "Module Name", "Message Descriptions", "Type", "Start Date Time", "End Date Time");
            }
            fp.WriteLine(strText);

            foreach (LotMessageInfo cdata in lotMsgList)
            {
                if (IsViewStatistics)
                {
                    strText = String.Format("{0},{1},{2}", cdata.ModuleName, cdata.Message, cdata.Type);
                }
                else
                {
                    strText = String.Format("{0},{1},{2},{3},{4}", cdata.ModuleName, cdata.Message, cdata.Type, cdata.StartDateTime,cdata.EndDateTime);
                }
                fp.WriteLine(strText);
            }
            // Close the stream:
            fp.Close();

            return true;
        }

    }
}
