using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using MitLib.Utility.SerializeData;
using MitLib.Infrastructure.Data;

namespace MitLib.Modules.Reports.Models
{
    class LotMsgXmlReport : LotMsgReport
    {
        /// <summary>
        /// write lot message to xml file
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="list"></param>
        public override bool PrintToFile(string filename, List<LotMessageInfo> lotMsgList, bool IsViewStatistics)
        {
            XDocument doc1 = new XDocument();
            SerializeDataClass.SerializeParams(doc1, lotMsgList);
            doc1.Save(filename);

            return true;
        }
    }
}
