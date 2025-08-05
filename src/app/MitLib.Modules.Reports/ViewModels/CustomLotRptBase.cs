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
    abstract class CustomLotRptBase
    {
        /// <summary>
        /// config ini file
        /// </summary>
        protected IniFile configIni = new IniFile(IniConstData.CONFIG_INI);

        /// <summary>
        /// runtime ini file
        /// </summary>
        protected IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);

        /// <summary>
        /// Lot Spc Data
        /// </summary>
        protected LotSPCStatus lotSpcData = new LotSPCStatus();

        /// <summary>
        /// Gets or sets the event aggregator.
        /// </summary>
        protected readonly IEventAggregator eventAggregator;

        public CustomLotRptBase(IEventAggregator _eventAggregator, LotSPCStatus _lotSpcData)
        {
            eventAggregator = _eventAggregator;
            lotSpcData = _lotSpcData;
        }

        public abstract void CreateReport();

        public abstract void CreateFinalReport();
    }
}
