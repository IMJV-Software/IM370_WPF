using Microsoft.Practices.Prism.Events;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;

using MitLib.Modules.Reports;
using MitLib.Infrastructure.Data;
using MitLib.Infrastructure.Events;
using MitLib.Infrastructure.IniFile;
using MitLib.Infrastructure.Models;
using MitLib.Infrastructure.SharedMem.Data;
using MitLib.InfrastructureModules.Data;
using MitLib.InfrastructureModules.DataConstant;
using MitLib.Utility.IniFiles;

namespace MitLib.Modules.Reports.ViewModels
{
    class CustomLotRptGeneric : CustomLotRptBase
    {
        public CustomLotRptGeneric(IEventAggregator _eventAggregator, LotSPCStatus _lotSpcData)
            : base(_eventAggregator, _lotSpcData)
        {
        }

        public override void CreateReport()
        {
            return;
        }

        public override void CreateFinalReport()
        {
            return;
        }
    }
}
