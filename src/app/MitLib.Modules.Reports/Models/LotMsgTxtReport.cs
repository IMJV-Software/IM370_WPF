using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MitLib.Infrastructure.Data;
using System.IO;

namespace MitLib.Modules.Reports.Models
{
    class LotMsgTxtReport : LotMsgReport
    {
        /// <summary>
        /// write lot message to txt file
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="list"></param>
        public override bool PrintToFile(string filename, List<LotMessageInfo> lotMsgList, bool IsViewStatistics)
        {
            string curdate = DateTime.Now.ToString("yyyy-MMM-dd-hh");
            // Create a writer and open the file:
            StreamWriter fp;
            fp = new StreamWriter(filename);

            //Header
            string msg = "";
            fp.WriteLine("Lot Message Information\n");
            //
            if (IsViewStatistics)
            {
                msg = String.Format("\nMessage Summary Report\t\t Print On {0}\n", DateTime.Now);
            }
            else
            {
                msg = String.Format("\nMessage Detail Report\t\t Print On {0}\n", DateTime.Now);
            }
            fp.WriteLine(msg);

            msg = String.Format("\t{0,-20} : {1}\n", "Lot Number", LotNumber);
            fp.WriteLine(msg);
            msg = String.Format("\t{0,-20} : {1}\n", "Lot Start Date Time", LotStartTime);
            fp.WriteLine(msg);

            fp.WriteLine();
            fp.WriteLine("");
            string strText = "";
            if (IsViewStatistics)
            {
                strText = String.Format("{0,-20}\t{1,-60}\t{2,-10}\n",
                                    "Module Name", "Message Descriptions", "count");
            }
            else
            {
                strText = String.Format("{0,-20}\t{1,-60}\t{2,-10}\t{3,-20}\t{4,-20}\n",
                                    "Module Name", "Message Descriptions", "Type", "Start Date Time","End Date Time");
            }
            fp.WriteLine(strText);
            foreach (LotMessageInfo cdata in lotMsgList)
            {
                if (IsViewStatistics)
                {
                    strText = String.Format("{0,-20}\t{1,-60}\t{2,-10}", cdata.ModuleName, cdata.Message, cdata.Type);
                }
                else
                {
                    strText = String.Format("{0,-20}\t{1,-60}\t{2,-10}\t{3,-20}\t{4,-20}", cdata.ModuleName, cdata.Message, cdata.Type, cdata.StartDateTime, cdata.EndDateTime);
                }
                fp.WriteLine(strText);
            }
            // Close the stream:
            fp.Close();

            return true;
        }

    }
}
