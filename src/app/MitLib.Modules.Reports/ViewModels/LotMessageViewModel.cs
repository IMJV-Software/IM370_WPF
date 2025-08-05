// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LotMessageViewModel.cs" company="MIT">
//
// </copyright>
// <summary>
//   The Lot Message View Model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Reports.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Models;
    using MitLib.Infrastructure.Views;
    using MitLib.Modules.Reports.Data;
    using MitLib.Modules.Reports.Events;
    using MitLib.Modules.Reports.Interfaces;
    using MitLib.Modules.Reports.Properties;
    using MitLib.Utility.IniFiles;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Drawing;
    using System.Drawing.Printing;
    using System.IO;
    using System.Linq;
    using System.Windows.Forms;
    using System.Windows.Input;
    using MitLib.Utility;
    using System.Globalization;

    // using System.Windows.Controls;

    [Export]
    public class LotMessageViewModel : ViewModelBase, IHeaderInfoProvider<string>
    {
        #region Private Field
        private List<LotMessageDto> RecordLotMessage = new List<LotMessageDto>();
        private string lotnumber = "";
        private string startdatetime = "";
        private List<string> lotStartTimelist = new List<string>();
        private PrintDocument printDocument1 = new PrintDocument();
        private string stringToPrint;
        private string Printfilename = "";

        private readonly IRegionManager regionManager;

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        /// <summary>
        ///     The lotmsgservice.
        /// </summary>
        private readonly IMachineDataService<LotMessageDto> lotmsgservice;

        /// <summary>
        /// the alarmService
        /// </summary>
        private readonly IAlarmService alarmService;

        /// <summary>
        /// Report service
        /// </summary>
        private readonly IReportService reportservice;

        #endregion Private Field

        #region Constructors and Destructors

        [ImportingConstructor]
        public LotMessageViewModel(IRegionManager _regionManager, IEventAggregator _eventAggregator, IReportService _reportservice, IAlarmService _alarmService, IMachineDataService<LotMessageDto> _lotmsgservice)
        {
            this.reportservice = _reportservice;
            this.regionManager = _regionManager;
            this.lotmsgservice = _lotmsgservice;
            this.alarmService = _alarmService;

            this.eventAggregator = _eventAggregator;

            this.eventAggregator.GetEvent<LotMessageViewEvent>().Subscribe(OnMessageView, ThreadOption.UIThread);

            this.eventAggregator.GetEvent<UpdateAlarmAtLotMessageDataEvent>().Subscribe(OnUpdateMessageData, ThreadOption.UIThread);
            eventAggregator.GetEvent<LotEndDataUpdateDoneEvent>().Subscribe(OnLotEndDataUpdateDone, ThreadOption.UIThread);

            eventAggregator.GetEvent<PrintToFileEvents>().Subscribe(OnPrintToFile, ThreadOption.UIThread);
            eventAggregator.GetEvent<IsViewStatisticChangedEvents>().Subscribe(ShowMessageData, ThreadOption.UIThread);

            //this.cmdPrintToFile = new DelegateCommand(this.OnPrintToFile);
            this.cmdExit = new DelegateCommand(this.OnExit);

            // Associate the PrintPage event handler with the PrintPage event.
            printDocument1.PrintPage +=
                new PrintPageEventHandler(printDocument1_PrintPage);

            IsViewStatistics = false;
            jamlist = this.alarmService.GetAlarmDataList();
        }

        #endregion Constructors and Destructors

        #region Public Properties

        public IList<AlarmDto> jamlist = new List<AlarmDto>();

        /// <summary>
        ///
        /// </summary>
        public ObservableCollection<LotMessageInfo> LotMessageData
        {
            get { return (GetValue(() => LotMessageData)); }
            set
            {
                SetValue(() => LotMessageData, value);
            }
        }

        public string GroupHeader
        {
            get { return this.GetValue(() => this.GroupHeader); }

            set
            {
                this.SetValue(() => this.GroupHeader, value);
            }
        }

        /// <summary>
        /// Get and set the Toggle button for statistics
        /// </summary>
        public bool IsViewStatistics
        {
            get { return this.GetValue(() => this.IsViewStatistics); }

            set
            {
                this.SetValue(() => this.IsViewStatistics, value);
              //  ShowMessageData(value);
            }
        }

        /// <summary>
        /// Get and set the header of Type
        /// </summary>
        public string TypeName
        {
            get { return this.GetValue(() => this.TypeName); }

            set
            {
                this.SetValue(() => this.TypeName, value);
            }
        }

        /// <summary>
        /// Get and set the header of Date Time
        /// </summary>
        public string StartDateTimeName
        {
            get { return this.GetValue(() => this.StartDateTimeName); }

            set
            {
                this.SetValue(() => this.StartDateTimeName, value);
            }
        }
        public string EndDateTimeName
        {
            get { return this.GetValue(() => this.EndDateTimeName); }

            set
            {
                this.SetValue(() => this.EndDateTimeName, value);
            }
        }
        /// <summary>
        /// Gets or sets the Print command.
        /// </summary>
        public ICommand cmdPrint { get; set; }

        /// <summary>
        /// Gets or sets the PageSetup command.
        /// </summary>
        public ICommand cmdPageSetup { get; set; }

        /// <summary>
        /// Gets or sets the PrintToFile command.
        /// </summary>
        public ICommand cmdPrintToFile { get; set; }

        /// <summary>
        /// Gets or sets the Exit command.
        /// </summary>
        public ICommand cmdExit { get; set; }

        public string HeaderInfo
        {
            get
            {
                return Resources.TabHeaderLotMsg;
            }
        }

        #endregion Public Properties

        #region public methods and function

        public PageSetupDialog psd;

        /// <summary>
        ///
        /// </summary>
        /// <param name="jamno"></param>
        /// <returns></returns>
        public AlarmDto GetJaminfo(long jamno)
        {
            if (jamlist != null)
            {
                foreach (AlarmDto alarm in jamlist)
                {
                    if (alarm.Id == jamno)
                    {
                        return alarm;
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// click PageSetup command
        /// </summary>
        public void OnPageSetup()
        {
            psd = new System.Windows.Forms.PageSetupDialog();
            psd.PageSettings = new System.Drawing.Printing.PageSettings();
            if (psd.ShowDialog() == DialogResult.OK)
            {
            }
        }

        /// <summary>
        /// click print command
        /// </summary>
        public void OnPrint()
        {
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(String.Format("Confirm to print Lot Message data?"));
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }

            // check file exit
            if (Printfilename == ""
                || !File.Exists(Printfilename))
            {
                // auto generate one
                PrintDataToFile();
            }

            ReadFile(Printfilename);
            printDocument1.DefaultPageSettings = psd.PageSettings;
            System.Windows.Forms.PrintDialog printDlg = new System.Windows.Forms.PrintDialog();

            printDlg.Document = printDocument1;
            printDlg.AllowSelection = true;
            printDlg.AllowSomePages = true;
            //Call ShowDialog
            if (printDlg.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        /// <summary>
        /// click PrintToFile command
        /// </summary>
        public void OnPrintToFile(bool input)
        {
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(String.Format("Confirm to print Lot Message data to File?"));
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }
            string filename = PrintDataToFile();
            if (filename != "")
            {
                string msg = String.Format(" Lot Message Data is saved at [{0}]", filename);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
            }
        }

        /// <summary>
        /// click Exit command
        /// </summary>
        public void OnExit()
        {
            eventAggregator.GetEvent<NavigateToDatalogViewEvent>().Publish("LotReportView");
        }

        /// <summary>
        /// Update loaded/selected package name
        /// </summary>
        /// <param name="packagename"></param>
        public void OnMessageView(List<LotInfoDto> lotInfolist)
        {
            jamlist = this.alarmService.GetAlarmDataList();

            lotnumber = lotInfolist[0].LotNumber;
            lotStartTimelist = lotInfolist.Select(x => x.StartLotTime).ToList();
            ShowMessageData(false);
        }

        /// <summary>
        /// Show Message Data
        /// </summary>
        public void ShowMessageData(bool bstatistics)
        {
            GroupHeader = String.Format("Lot Number[{0}]", lotnumber);
          //  IsViewStatistics = bstatistics;
            List<LotMessageInfo> LotMessageList = new List<LotMessageInfo>();
            if (bstatistics)
            {
                LotMessageList = ReadDataFromDatabaseForStatistics(lotStartTimelist);
                TypeName = "Count";
                StartDateTimeName = "";
                EndDateTimeName = "";
            }
            else
            {
                LotMessageList = ReadDataFromDatabase(lotStartTimelist);
                TypeName = "Type";
                StartDateTimeName = "Start Date Time";
                EndDateTimeName = "End Date Time";
            }
            if (LotMessageList == null)
            {
                return;
            }

            this.LotMessageData = new ObservableCollection<LotMessageInfo>(LotMessageList);
        }

        /// <summary>
        /// read datat from database
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public List<LotMessageInfo> ReadDataFromDatabase(List<string> lotTimelist)
        {
            if (lotTimelist == null)
            {
                return null;
            }
            List<LotMessageInfo> messageList = new List<LotMessageInfo>();

            IList<LotMessageDto> lotmsglist = new List<LotMessageDto>();

            foreach (string lotTime in lotTimelist)
            {
                lotmsglist = this.lotmsgservice.FindSome("Lot Start Date Time", lotTime);

                if (lotmsglist.Count > 0)
                {
                    startdatetime = lotmsglist[0].LotStartDateTime.ToString();
                }

                foreach (LotMessageDto msg in lotmsglist)
                {
                    LotMessageInfo lotmsg = new LotMessageInfo();
                    var jam = GetJaminfo(msg.MessageID);
                    if (jam != null)
                    {
                        lotmsg.ModuleName = jam.ModuleName;
                        lotmsg.Type = jam.AlarmType.ToString();
                        lotmsg.Message = jam.MessageId + ":" + jam.Message;
                        lotmsg.StartDateTime = MethodPool.GetDateTimeInDifferentFormat(msg.DateTime, "", DateFormat.DMY_TIME_FORMAT);
                        lotmsg.EndDateTime = MethodPool.GetDateTimeInDifferentFormat(msg.EndDateTime, "", DateFormat.DMY_TIME_FORMAT);
                        lotmsg.MessageID = jam.MessageId;
                        messageList.Add(lotmsg);
                    }
                }
            }
            return messageList;
        }

        /// <summary>
        /// read datat from database
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public List<LotMessageInfo> ReadDataFromDatabaseForStatistics(List<string> lotTimelist)
        {
            if (lotStartTimelist == null)
            {
                return null;
            }
            List<LotMessageInfo> messageList = new List<LotMessageInfo>();

            var msglist = ReadDataFromDatabase(lotTimelist);
            foreach (LotMessageInfo msg in msglist)
            {
                LotMessageInfo lotmsg = new LotMessageInfo();

                lotmsg.Type = GetMessageCount(msglist, msg.MessageID);
                lotmsg.ModuleName = msg.ModuleName;
                lotmsg.Message = msg.Message;
                lotmsg.MessageID = msg.MessageID;
                lotmsg.StartDateTime = "";
                lotmsg.EndDateTime = "";
                int index = messageList.FindIndex(x => x.MessageID == msg.MessageID);
                if (index < 0)
                {
                    messageList.Add(lotmsg);
                }
            }
            return messageList;
        }

        public string GetMessageCount(List<LotMessageInfo> msglist, string msgid)
        {
            int msgcnt = 0;
            foreach (LotMessageInfo msg in msglist)
            {
                if (msg.MessageID == msgid)
                {
                    msgcnt++;
                }
            }
            return msgcnt.ToString();
        }

        /// <summary>
        /// print doc
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            int charactersOnPage = 0;
            int linesPerPage = 0;
            Font font = new Font("Times New Roman", 12.0f);

            // Sets the value of charactersOnPage to the number of characters
            // of stringToPrint that will fit within the bounds of the page.
            e.Graphics.MeasureString(stringToPrint, font,
                e.MarginBounds.Size, StringFormat.GenericTypographic,
                out charactersOnPage, out linesPerPage);

            // Draws the string within the bounds of the page
            e.Graphics.DrawString(stringToPrint, font, Brushes.Black,
                e.MarginBounds, StringFormat.GenericTypographic);

            // Remove the portion of the string that has been printed.
            stringToPrint = stringToPrint.Substring(charactersOnPage);

            // Check to see if more pages are to be printed.
            e.HasMorePages = (stringToPrint.Length > 0);
        }

        private void ReadFile(string filename)
        {
            string docName = Path.GetFileName(filename);//"testPage.txt";
            string docPath = Path.GetDirectoryName(filename);//@"c:\";
            printDocument1.DocumentName = docName;
            using (FileStream stream = new FileStream(docPath + docName, FileMode.Open))
            using (StreamReader reader = new StreamReader(stream))
            {
                stringToPrint = reader.ReadToEnd();
            }
        }

        public string PrintDataToFile()
        {
            if (LotMessageData.Count <= 0)
            {
                MessageBoxView messagebox = new MessageBoxView("No lot Message Data to Print!!!");
                messagebox.ShowDialog();
                return "";
            }

            List<LotMessageInfo> messageList = new List<LotMessageInfo>(LotMessageData);

            string filename = "";
            if (IsViewStatistics)
            {
                filename = this.reportservice.GetFileName(lotnumber, "Msg_Statistics");
            }
            else
            {
                filename = this.reportservice.GetFileName(lotnumber, "Msg");
            }

            string fullfilename = this.reportservice.PrintLotMessageInfoToFile(filename, messageList, IsViewStatistics, startdatetime);

            return fullfilename;
        }

        public void OnViewStatics()
        {
        }

        public void OnUpdateMessageData(AlarmInfo alarm)
        {
            IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);
            bool islotopened = runtimeIni.GetBool(IniConstData.LOT_INFORMATION_SECTION_NAME, "LotOpened", "FALSE");
            if (!islotopened)
            {
                return;
            }
            string currentlotnumber = RunTimeData.GetLotNumber();
            string currentlotstarttime = runtimeIni.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "StartTime", "");
            LotMessageDto lotmsg = new LotMessageDto();
            if (alarm.State == 1)
            {
                lotmsg.LotNumber = currentlotnumber;
                lotmsg.MessageID = alarm.Id;

                lotmsg.DateTime = DateTime.Now.ToString(DateFormat.DMY_TIME_FORMAT); // store in "dd/MM/yyy hh:mm:ss" format
                lotmsg.LotStartDateTime = currentlotstarttime;
                lotmsg.EndDateTime = lotmsg.DateTime;

                int ireturn = lotmsgservice.AddItem(lotmsg);  // add record to mdb
                RecordLotMessage.Add(lotmsg);                 // add to local list
            }
            else
            {
                var msgdatalist = lotmsgservice.FindSome("Lot Start Date Time", currentlotstarttime);
                if (alarm.Id >= 0)
                {
                    var lotmsgdata = GetLotMsgData(alarm.Id);  // check if id within local list
                    if (lotmsgdata != null)
                    {
                        foreach (var msg in msgdatalist)
                        {
                            if (msg.MessageID == lotmsgdata.MessageID)  
                            {
                                // !! system formay must be in "dd/MM/yyyy" format to align with MIT stored pattern to avoid mismatching datetime
                                var dt1 = Convert.ToDateTime(msg.DateTime);  // records from mdb
                                // stored format always in dd/mm/yyyy. use culture to always decode in this pattern
                                // using UK format : dd/MM/YYYY hh:mm:ss (MIT stored datetime string in this format)
                                var dt2 = Convert.ToDateTime(lotmsgdata.DateTime, new CultureInfo("en-GB"));

                                if (dt1 == dt2) // item with same starttime exist in mdb, update the enddatetime
                                {
                                    msg.EndDateTime = DateTime.Now.ToString(DateFormat.DMY_TIME_FORMAT);
                                    this.lotmsgservice.UpdateItem(msg, "Message ID", "MessageID");
                                    return;
                                }
                            }
                        }
                    }
                }
                else// (alarm.Id== -2 or -1)
                {
                    foreach (var msg in msgdatalist)
                    {
                        if (alarm.Id == -2)
                        {
                            if (!IsAlarmId(msg.MessageID))
                            {
                                continue;
                            }
                        }
                        var data = GetLotMsgData(msg.MessageID);
                        if (data == null)
                        {
                            continue;
                        }
                        msg.EndDateTime = DateTime.Now.ToString(DateFormat.DMY_TIME_FORMAT);
                        if (!IsAlarmId(msg.MessageID))// for alarm.Id ==-1
                        {
                            this.lotmsgservice.UpdateItem(msg, "Message ID", "MessageID");
                        }
                        else
                        {
                            this.lotmsgservice.UpdateItem(msg, "Date Time", "DateTime");
                        }
                    }
                    if (alarm.Id == -1)
                    {
                        RecordLotMessage = new List<LotMessageDto>();// clear data
                    }
                }
            }
        }
        
        /// <summary>
        /// End lot data updated event
        /// </summary>
        /// <param name="str"></param>
        private void OnLotEndDataUpdateDone(string str)
        {
            IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);

            string currentlotstarttime = runtimeIni.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "StartTime", "");

            var msgdatalist = lotmsgservice.FindSome("Lot Start Date Time", currentlotstarttime);

            foreach (var msg in msgdatalist)
            {
                var data = GetLotMsgData(msg.MessageID);
                if (data == null)
                {
                    continue;
                }
                msg.EndDateTime = DateTime.Now.ToString(DateFormat.DMY_TIME_FORMAT);
                this.lotmsgservice.UpdateItem(msg, "Message ID", "MessageID");
            }
            RecordLotMessage = new List<LotMessageDto>();// clear data
        }
        /// <summary>
        /// GetLotMsgData
        /// </summary>
        /// <param name="alarmid"></param>
        /// <returns></returns>
        public LotMessageDto GetLotMsgData(long alarmid)
        {
            if (RecordLotMessage.Count == 0)
            {
                return null;
            }
            LotMessageDto msgdata = new LotMessageDto();
            int index = RecordLotMessage.FindIndex(x => x.MessageID == alarmid);
            if (index >= 0)
            {
                msgdata = RecordLotMessage[index];
                RecordLotMessage.RemoveAt(index);
               return msgdata;
            }
            return null;
        }
        public bool IsAlarmId(long msgid)
        {
            bool balarm = false;
            jamlist = this.alarmService.GetAlarmDataList();
            var _jamlist = jamlist.ToList();
            int index = _jamlist.FindIndex(x => x.Id == msgid);
            if (index >= 0)
            {
                if (_jamlist[index].AlarmType == AlarmType.Jam)
                {
                    balarm = true;
                }
            }
            return balarm;
        }
        #endregion public methods and function
    }
}