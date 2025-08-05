// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MotorPositionViewModel.cs" company="MIT">
//
// </copyright>
// <summary>
//   The Motor Position Info View Model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.PackagePage.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.PackageDatas;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.Interfaces;
    using Properties;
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
    using MitLib.Infrastructure.Models;

    // using System.Windows.Controls;

    [Export]
    public class MotorPositionViewModel : ViewModelBase, IHeaderInfoProvider<string>
    {
        private readonly IMachineDataService<MotorDto> motorservice;

        private readonly IMachineService machineService;


        #region Constructors and Destructors

        [ImportingConstructor]
        public MotorPositionViewModel(IRegionManager _regionManager, IEventAggregator _eventAggregator,
            IDataReportService _datareportservice, 
            IMachineDataService<MotorPositionDto> _posservice,
            IMachineService _machineService,
            IMachineDataService<MotorDto> _motorservice)
        {
            this.motorservice = _motorservice;
            this.datareportservice = _datareportservice;
            this.regionManager = _regionManager;
            this.posservice = _posservice;
            this.machineService = _machineService;
            this.eventAggregator = _eventAggregator;

            //eventAggregator.GetEvent<RecipeSelectedPackageDisplayEvent>().Subscribe(OnSelectPackage, ThreadOption.UIThread);
            //eventAggregator.GetEvent<DataLogLoadedPackageDisplayEvent>().Subscribe(OnSelectDataLogPage, ThreadOption.UIThread);
            eventAggregator.GetEvent<SelectedPackageEditRequestEvent>().Subscribe(OnSelectedPackageEditRequest, ThreadOption.UIThread);

            this.cmdPageSetup = new DelegateCommand(this.OnPageSetupCommand);
            this.cmdPrint = new DelegateCommand(this.OnPrintCommand);
            this.cmdPrintToFile = new DelegateCommand(this.OnPrintToFileCommand);
            this.cmdExit = new DelegateCommand(this.OnExitCommand);
            // Associate the PrintPage event handler with the PrintPage event.
            printDocument1.PrintPage +=
                new PrintPageEventHandler(printDocument1_PrintPage);
        }

        #endregion Constructors and Destructors

        #region Private Field

        private PrintDocument printDocument1 = new PrintDocument();
        private string stringToPrint;
        private string Printfilename = "";

        private readonly IRegionManager regionManager;

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private readonly IEventAggregator eventAggregator;

        /// <summary>
        /// Report service
        /// </summary>
        private readonly IDataReportService datareportservice;

        /// <summary>
        ///     The _posservice.
        /// </summary>
        private readonly IMachineDataService<MotorPositionDto> posservice;

        /// <summary>
        /// Page setup dialog
        /// </summary>
        private PageSetupDialog psd;

        /// <summary>
        /// Selected Package
        /// </summary>
        private PackageData selectedPackage;

        #endregion Private Field

        #region Public Properties

        /// <summary>
        ///     Gets or sets the Input list.
        /// </summary>
        public ObservableCollection<MotorPositionDto> MotorPositionList
        {
            get { return this.GetValue(() => this.MotorPositionList); }
            set { this.SetValue(() => this.MotorPositionList, value); }
        }

        /// <summary>
        ///     Gets or sets the Group box header.
        /// </summary>
        public string GroupHeader
        {
            get { return this.GetValue(() => this.GroupHeader); }
            set { this.SetValue(() => this.GroupHeader, value); }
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

        /// <summary>
        /// Tab header name
        /// </summary>
        public string HeaderInfo
        {
            get
            {
                return Resources.THMotorPos;
            }
        }

        #endregion Public Properties

        #region Private Methods

        //Commands
        /// <summary>
        /// click PageSetup command
        /// </summary>
        private void OnPageSetupCommand()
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
        private void OnPrintCommand()
        {
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(String.Format("Confirm to print Motor Position data?"));
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }

            // check file exit
            if (Printfilename == ""
                || !File.Exists(Printfilename))
            {
                PrintDataToFile();
            }
            //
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
        private void OnPrintToFileCommand()
        {
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(String.Format("Confirm to print Motor Position data to File?"));
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }

            string filename = PrintDataToFile();

            string msg = String.Format(" Motor Position Data is saved at [{0}]", filename);
            MessageBoxView messagebox = new MessageBoxView(msg);
            messagebox.ShowDialog();
        }

        /// <summary>
        /// click Exit command
        /// </summary>
        private void OnExitCommand()
        {
            //this.regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("RecipesView", UriKind.Relative));
            this.regionManager.RequestNavigate(RegionNames.PackageMainViewRegion, new Uri("PackageMgmtView", UriKind.Relative));
        }

        //Others
        private void OnSelectedPackageEditRequest(object selectedPackageObj)
        {
            var selectedpackage = selectedPackageObj as PackageData;
            selectedPackage = selectedpackage;
            UpdateMotorPosition(selectedpackage.Name);
            GroupHeader = "Package Name[ " + selectedpackage.Name + "]";
        }

        /// <summary>
        /// Update loaded/selected package name
        /// </summary>
        /// <param name="packageName"></param>
        private void UpdateMotorPosition(string packageName)
        {
            if (String.IsNullOrEmpty(packageName))
            {
                return;
            }

            //string PnPModuleName = this.machineService.GetModuleName((int)ModdulesDotH.Modules.MODULE_PNP);

            // prepare list to exclude
            List<MotorDto> exclusionList = new List<MotorDto>();

            //var pnpModule = motorservice.FindSome("Module Name", PnPModuleName).ToList();
           
            List<MotorPositionDto> pList = new List<MotorPositionDto>();

            IList<MotorPositionDto> Poslist = posservice.FindSome("Package Name", packageName);
            foreach (MotorPositionDto pos in Poslist)
            {
                int exclude = exclusionList.FindIndex(x => x.PositionName == pos.PositionName);

                if (exclude == -1) // not in exclusion list
                {
                    pList.Add(pos);
                }
            }

            this.MotorPositionList = new ObservableCollection<MotorPositionDto>(pList);
        }

        /// <summary>
        /// Document print page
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

        /// <summary>
        /// Read File
        /// </summary>
        /// <param name="filename"></param>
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

        /// <summary>
        /// Print motor position data to file
        /// </summary>
        /// <returns></returns>
        private string PrintDataToFile()
        {
            string fullfilename = "";
            string reportname = "MotorPositionReport";
            string filename = this.datareportservice.GetFileName(selectedPackage.Name, reportname);
            fullfilename = this.datareportservice.PrintMotorPositionToFile(filename, MotorPositionList, "csv");
            fullfilename = this.datareportservice.PrintMotorPositionToFile(filename, MotorPositionList, "txt");
            fullfilename = this.datareportservice.PrintMotorPositionToFile(filename, MotorPositionList, "xml");

            return fullfilename;
        }

        #endregion Private Methods
    }
}
