using Microsoft.Practices.Prism;
using Microsoft.Practices.Prism.Commands;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Win32;
using MitLib.Infrastructure.Data;
using MitLib.Infrastructure.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Input;
using System.Xml;
using MitLib.Infrastructure.Interfaces;

namespace MitLib.Modules.Help.ViewModels
{
    [Export]
    public class HelpVersionViewModel : ViewModelBase, IActiveAware
    {
        #region Fields

        private bool m_IsActive;
        private IRegionManager m_regionManager;

        /// <summary>
        /// the language service
        /// </summary>
        private readonly ILanguageSevice languageservice;

        private const string guiFolder = @"D:\Machine\application_wpf";
        private const string handlerFolder = @"D:\Machine\Application";

        #endregion Fields

        #region Properties

        public event EventHandler IsActiveChanged;

        public bool IsActive
        {
            get
            {
                return m_IsActive;
            }
            set
            {
                if (value)
                {
                    OnViewVersion();
                    IsDisplayVersion = true;
                }
            }
        }

        public bool IsDisplayVersion
        {
            get { return GetValue(() => IsDisplayVersion); }
            set { SetValue(() => IsDisplayVersion, value); }
        }

        //public ICommand cmdExit { get; set; }

        public ICommand cmdPrintToFile { get; set; }

        public ObservableCollection<VersionInfo> GUIVersionList
        {
            get { return (GetValue(() => GUIVersionList)); }
            set
            {
                SetValue(() => GUIVersionList, value);
            }
        }

        public ObservableCollection<VersionInfo> HandlerVersionList
        {
            get { return (GetValue(() => HandlerVersionList)); }
            set
            {
                SetValue(() => HandlerVersionList, value);
            }
        }

        #endregion Properties

        #region Constructor and Destructor

        [ImportingConstructor]
        public HelpVersionViewModel(IRegionManager regionManager, ILanguageSevice _languageservice)
        {
            m_regionManager = regionManager;
            this.languageservice = _languageservice;
            //cmdExit = new DelegateCommand(this.OnExit);
            cmdPrintToFile = new DelegateCommand(this.OnPrintToFile);

            UpdateLanguageMenu();
        }

        #endregion Constructor and Destructor

        #region Private Methods

        /// <summary>
        ///  OnViewVersion
        /// </summary>
        private void OnViewVersion()
        {
            this.GUIVersionList = UpdateVersion(guiFolder);
            this.HandlerVersionList = UpdateVersion(handlerFolder);
        }

        /// <summary>
        /// UpdateVersion
        /// </summary>
        /// <returns></returns>
        private ObservableCollection<VersionInfo> UpdateVersion(string folder)
        {
            ObservableCollection<VersionInfo> versionList = new ObservableCollection<VersionInfo>();
            string[] WildCards = { "*.exe", "*.dll" };

            foreach (string wildcard in WildCards)
            {
                string[] files = System.IO.Directory.GetFiles(folder, wildcard);

                foreach (string file in files)
                {
                    VersionInfo fileinfo = new VersionInfo();
                    var versionInfo = FileVersionInfo.GetVersionInfo(file);
                    fileinfo.DllFileName = Path.GetFileName(versionInfo.FileName);
                    fileinfo.Version = versionInfo.FileVersion;
                    fileinfo.CreatedDate = System.IO.File.GetCreationTime(file).ToString(DateFormat.TIME_FORMAT); ;

                    versionList.Add(fileinfo);
                }
            }

            return versionList;
        }

        public void OnPrintToFile()
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "*.xml|*.*";

            if (save.ShowDialog() == true)
            {
                string saveFilename = save.FileName.ToLower().Contains(".xml") ? save.FileName : save.FileName + ".xml";
                if ((this.GUIVersionList == null) || (this.GUIVersionList.Count <= 0))
                {
                    MessageBoxView messagebox = new MessageBoxView("No Data to print for GUI App Version!");
                    messagebox.ShowDialog();
                    return;
                }

                if ((this.HandlerVersionList == null) || (this.HandlerVersionList.Count <= 0))
                {
                    MessageBoxView messagebox = new MessageBoxView("No Data to print for Handler App Version!");
                    messagebox.ShowDialog();
                    return;
                }

                PrintVersionDataToXml(saveFilename, this.GUIVersionList, this.HandlerVersionList);
                string msg = String.Format("Version Record Data File is successfully saved at [{0}]!", saveFilename);
                MessageBoxView messagebox1 = new MessageBoxView(msg);
                messagebox1.ShowDialog();
            }
        }

        /// <summary>
        /// PrintVersionDataToXml
        /// </summary>
        /// <param name="textWriter"></param>
        /// <param name="list"></param>
        private void PrintVersionDataToXml(string filename, ObservableCollection<VersionInfo> guilist, ObservableCollection<VersionInfo> handlerlist)
        {
            // Create a new file in C:\\ dir  
            XmlTextWriter textWriter = new XmlTextWriter(filename, null);
            // Opens the document  
            textWriter.WriteStartDocument();
            // Write comments  
            textWriter.WriteComment("Mit Application Version Record");
            textWriter.WriteComment(filename);

            string curdate = DateTime.Now.ToString(DateFormat.TIME_FORMAT);
            textWriter.WriteStartElement("MitApplicationVersionRecord");
            // for Gui
            textWriter.WriteStartElement("GUIAppVersionRecords");
            textWriter.WriteStartAttribute("Date");
            textWriter.WriteString(curdate);
            foreach (VersionInfo cdata in guilist)
            {
                // Write next element  
                textWriter.WriteStartElement("GUIVersion");
                textWriter.WriteStartElement("FileName");
                textWriter.WriteString(cdata.DllFileName);
                textWriter.WriteEndElement();
                textWriter.WriteStartElement("Version");
                textWriter.WriteString(cdata.Version);
                textWriter.WriteEndElement();
                textWriter.WriteStartElement("DateTime");
                textWriter.WriteString(cdata.CreatedDate);
                textWriter.WriteEndElement();
                textWriter.WriteEndElement();
            }
            textWriter.WriteEndElement();
            // for Handler
            textWriter.WriteStartElement("HandlerAppVersionRecords");
            textWriter.WriteStartAttribute("Date");
            textWriter.WriteString(curdate);
            foreach (VersionInfo cdata in handlerlist)
            {
                // Write next element  
                textWriter.WriteStartElement("HandlerVersion");
                textWriter.WriteStartElement("FileName");
                textWriter.WriteString(cdata.DllFileName);
                textWriter.WriteEndElement();
                textWriter.WriteStartElement("Version");
                textWriter.WriteString(cdata.Version);
                textWriter.WriteEndElement();
                textWriter.WriteStartElement("DateTime");
                textWriter.WriteString(cdata.CreatedDate);
                textWriter.WriteEndElement();
                textWriter.WriteEndElement();
            }
            textWriter.WriteEndElement();
            textWriter.WriteEndElement();
            // Ends the document.  
            textWriter.WriteEndDocument();
            // close writer  
            textWriter.Close();
        }

        #endregion Private Methods

        #region public LanguageProperties and Methods

        /// <summary>
        /// LGGUIAppVersion
        /// </summary>
        public string LGGUIAppVersion
        {
            get { return GetValue(() => LGGUIAppVersion); }
            set { SetValue(() => LGGUIAppVersion, value); }
        }

        /// <summary>
        /// LGHandlerAppVersion
        /// </summary>
        public string LGHandlerAppVersion
        {
            get { return GetValue(() => LGHandlerAppVersion); }
            set { SetValue(() => LGHandlerAppVersion, value); }
        }

        /// <summary>
        /// LGPrintToFile
        /// </summary>
        public string LGPrintToFile
        {
            get { return GetValue(() => LGPrintToFile); }
            set { SetValue(() => LGPrintToFile, value); }
        }

        /// <summary>
        /// UpdateLanguageMenu
        /// </summary>
        public void UpdateLanguageMenu()
        {
            LGGUIAppVersion = languageservice.GetCommonLanguageName("GUI App Version");
            LGHandlerAppVersion = languageservice.GetCommonLanguageName("Handler App Version");
            LGPrintToFile = languageservice.GetCommonLanguageName("Print to File");
        }
        #endregion
    }

    public class VersionInfo : ViewModelBase
    {
        #region Constructors and Destructors

        public string DllFileName
        {
            get { return (GetValue(() => DllFileName)); }
            set { SetValue(() => DllFileName, value); }
        }

        public string Version
        {
            get { return (GetValue(() => Version)); }
            set { SetValue(() => Version, value); }
        }

        public string CreatedDate
        {
            get { return (GetValue(() => CreatedDate)); }
            set { SetValue(() => CreatedDate, value); }
        }

        public VersionInfo(string filename, string version, string createddate)
        {
            DllFileName = filename;
            Version = version;
            CreatedDate = createddate;
        }

        public VersionInfo()
        {
        }

        #endregion Constructors and Destructors
    }
}