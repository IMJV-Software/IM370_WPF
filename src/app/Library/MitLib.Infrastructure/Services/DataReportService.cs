// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PackageReportService.cs" company="">
// </copyright>
// <summary>
//   The machine service.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.InfrastructureModules.Services
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.IniFile;
    using MitLib.InfrastructureModules.Interfaces;
    using MitLib.Utility.SerializeData;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.IO;
    using System.Xml;
    using System.Xml.Linq;
    using MitLib.Infrastructure.Models;

    /// <summary>
    ///     The machine service.
    /// </summary>
    [Export(typeof(IDataReportService))]
    public class DataReportService : IDataReportService
    {
        #region Fields

        private string m_TypeName = "";
        
        string rptFormat = "xml";

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReportService" /> class.
        /// </summary>
        /// <param name="eventAggregator">
        ///     The event aggregator.
        /// </param>
        /// <param name="streamProvider"></param>
        [ImportingConstructor]
        public DataReportService(IEventAggregator eventAggregator)
        {
            this.eventAggregator = eventAggregator;
        }

        #endregion Constructors and Destructors



        #region Public Methods and Operators

        public string GetFileName(string Typename, string ReportName)
        {
            m_TypeName = Typename;
            string Printfilename = "";
            string curDate = DateTime.Now.ToString(DateFormat.TIME_FORMAT);

            string filename = ReportName + "_" + Typename + "-" + curDate;
            string currentFolder = IniConstData.REPORT_PATH + "\\" + Typename;

            if (!Directory.Exists(currentFolder))
            {
                Directory.CreateDirectory(currentFolder);
            }

            Printfilename = String.Format("{0}\\{1}", currentFolder, filename);
            return Printfilename;
        }

        /// <summary>
        /// // print moror position to file
        /// </summary>
        /// <param name="filename">full file name without extension</param>
        /// <param name="fileExt">eg:txt,csv,xml</param>
        /// <returns></returns>
        public string PrintMotorPositionToFile(string filename, IList<MotorPositionDto> motorPosList, string rptFmt)
        {
            DataReport rpt = GetRptFactory(rptFmt);

            rpt.PackageName = m_TypeName;

            return rpt.PrintMotorPosition(filename, motorPosList);

        }

        /// <summary>
        /// // print Device Data to file
        /// </summary>
        /// <param name="filename">full file name without extension</param>
        /// <param name="fileExt">eg:txt,csv,xml</param>
        /// <returns></returns>
        public string PrintDeviceInfoToFile(string filename, object inputObj, string rptFmt)
        {
            DataReport rpt = GetRptFactory(rptFmt);

            rpt.PackageName = m_TypeName;

            return rpt.PrintDeviceInfo(filename, inputObj);

        }

        /// <summary>
        /// // print RecipeAll Info to file
        /// </summary>
        /// <param name="filename">full file name without extension</param>
        /// <param name="fileExt">eg:txt,csv,xml</param>
        /// <returns></returns>
        public string PrintRecipeAllInfoToFile(string filename, object inputObj, IList<MotorPositionDto> motorPosList, string rptFmt)
        {
            DataReport rpt = GetRptFactory(rptFmt);

            rpt.PackageName = m_TypeName;

            return rpt.PrintAllInfo(filename, inputObj, motorPosList);

        }

        #endregion Public Methods and Operators


        private static DataReport GetRptFactory(string rptFmt)
        {
            DataReport rpt;
            if (rptFmt.ToLower() == "xml")
            {
                rpt = new DataReportXml();
            }
            else if (rptFmt.ToLower() == "csv")
            {
                rpt = new DataReportCsv();
            }
            else
            {
                rpt = new DataReportTxt();
            }
            return rpt;
        }

    }
}