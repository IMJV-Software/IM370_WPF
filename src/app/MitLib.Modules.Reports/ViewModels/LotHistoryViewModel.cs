namespace MitLib.Modules.Reports.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Views;
    using MitLib.Modules.Reports.Events;
    using MitLib.Modules.Reports.Properties;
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
    using MitLib.Utility.IniFiles;
    using MitLib.Infrastructure.Behavior;
    using MitLib.InfrastructureModules.Data;
    using MitLib.Infrastructure.Models;

    [Export]
    public class LotHistoryViewModel : ViewModelBase, IHeaderInfoProvider<string>
    {
        private PrintDocument printDocument1 = new PrintDocument();
        private string stringToPrint;
        private string Printfilename = "";

        private readonly IRegionManager regionManager;
        private IEventAggregator eventAggregator { get; set; }
        private readonly IMachineDataService<MotorPositionDto> posservice;

        [ImportingConstructor]
        public LotHistoryViewModel(IRegionManager _regionManager, IEventAggregator _eventAggregator, IMachineDataService<MotorPositionDto> _posservice)
        {
            this.regionManager = _regionManager;
            this.posservice = _posservice;
            this.eventAggregator = _eventAggregator;

            eventAggregator.GetEvent<LotReportViewEvent>().Subscribe(OnViewReport, ThreadOption.UIThread);

            this.cmdLoadedCommand = new DelegateCommand(this.OnLoaded);
            this.cmdPageSetup = new DelegateCommand(this.OnPageSetup);
            this.cmdPrint = new DelegateCommand(this.OnPrint);
            this.cmdExit = new DelegateCommand(this.OnExit);

            // Associate the PrintPage event handler with the PrintPage event.
            printDocument1.PrintPage +=
                new PrintPageEventHandler(printDocument1_PrintPage);
        }

        #region Public Properties

        /// <summary>
        /// WaferInspectionList
        /// </summary>
        public ObservableCollection<string> WaferInspectionList
        {
            get { return this.GetValue(() => this.WaferInspectionList); }
            set { this.SetValue(() => this.WaferInspectionList, value); }
        }

        public int SelectedItemIndex
        {
            get { return this.GetValue(() => this.SelectedItemIndex); }
            set { this.SetValue(() => this.SelectedItemIndex, value); }
        }
        /// <summary>
        ///
        /// </summary>
        public ObservableCollection<LotReportDataInfo> LotReportData
        {
            get { return (GetValue(() => LotReportData)); }
            set
            {
                SetValue(() => LotReportData, value);
            }
        }

        /// <summary>
        /// selected package name
        /// </summary>
        public string SelectPackageName { get; set; }

        /// <summary>
        ///     Gets or sets the Group box header.
        /// </summary>
        public string GroupHeader
        {
            get { return this.GetValue(() => this.GroupHeader); }

            set
            {
                this.SetValue(() => this.GroupHeader, value);
            }
        }

        /// <summary>
        /// Gets or sets the Loaded command.
        /// </summary>
        public ICommand cmdLoadedCommand { get; set; }

        /// <summary>
        /// Gets or sets the Print command.
        /// </summary>
        public ICommand cmdViewStatics { get; set; }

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
                return Resources.TabHeaderLotHistory;
            }
        }

        #endregion Public Properties

        #region public methods and function

        public PageSetupDialog psd;

        /// <summary>
        /// OnLoaded
        /// </summary>
        public void OnLoaded()
        {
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

        public void OnPrint()
        {
            ConfirmMessageBoxView confirmMessageBox = new ConfirmMessageBoxView(String.Format("Confirm to print Motor Position data?"));
            confirmMessageBox.ShowDialog();
            if (confirmMessageBox.DialogResult == false)
            {
                return;
            }

            // check file exist
            if (!File.Exists(Printfilename))
            {
                MessageBoxView messagebox = new MessageBoxView("Fail to Print. File is not exist!!");
                messagebox.ShowDialog();
                return;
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
        public void OnViewReport(string filename)
        {
            if (String.IsNullOrEmpty(filename)) 
                return;

            if (!File.Exists(filename))
                return;

            string lotfilename = Path.GetFileNameWithoutExtension(filename);

            GroupHeader = String.Format("Report File name [{0}]",lotfilename);

            List<LotReportDataInfo> LotReportList = new List<LotReportDataInfo>();

            LotReportList = ReadDataFromLotReportFile(filename);

            this.LotReportData = new ObservableCollection<LotReportDataInfo>(LotReportList);
            SelectedItemIndex = 0;
        }

        public List<LotReportDataInfo> ReadDataFromLotReportFile(string filename)
        {
            List<LotReportDataInfo> ReportList = new List<LotReportDataInfo>();
            StreamReader objReader = new StreamReader(filename);
            string textLine = String.Empty;
            string[] splitLine;
            int iEmptyLineCnt = 0;

            try
            {
                do
                {
                    textLine = objReader.ReadLine();

                    if (!String.IsNullOrEmpty(textLine))
                    {
                        iEmptyLineCnt = 0;
                        //string field1 = "";
                        //string field2 = "";
                        //string field3 = "";
                        splitLine = textLine.Split(',');
                        /* if (splitLine.Length == 1)
                         {
                             field1 = splitLine[0].Trim();
                         }
                         else if (splitLine.Length ==2)
                         {
                             field1 = splitLine[0].Trim();
                             field2 = splitLine[1].Trim();
                         }
                         else if (splitLine.Length == 3)
                         {
                             field1 = splitLine[0].Trim();
                             field2 = splitLine[1].Trim();
                             field3 = splitLine[2].Trim();
                         }*/
                        if (splitLine.Length > 0)
                        {
                            ReportList.Add(new LotReportDataInfo(splitLine));
                        }
                    }
                    else
                    {
                        if (iEmptyLineCnt == 0)
                        {
                            ReportList.Add(new LotReportDataInfo(null));
                        }

                        iEmptyLineCnt++;
                        if (iEmptyLineCnt > 5)
                        {
                            iEmptyLineCnt = 0;
                            break;
                        }
                    }
                } while (objReader.Peek() != -1);
                objReader.Close();

                return ReportList;
            }
            catch
            {
                MessageBoxView messagebox = new MessageBoxView("Read lot file error.");
                messagebox.ShowDialog();

                return null;
            }
        }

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

        #endregion public methods and function
    }

    public class LotReportDataInfo : ViewModelBase
    {
        private const int MAX_COL = 22;

        public string[] ItemValue
        {
            get { return (GetValue(() => ItemValue)); }
            set { SetValue(() => ItemValue, value); }
        }

        public LotReportDataInfo(string[] data)
        {
            ItemValue = new string[MAX_COL];
            for (int i = 0; i < MAX_COL; i++)
            {
                ItemValue[i] = "";
            }

            if (data == null)
            {
                return;
            }

            for (int k = 0; k < data.Length; k++)
            {
                if (k < MAX_COL)
                {
                    ItemValue[k] = data[k].Trim();
                }
            }
        }
    }
}