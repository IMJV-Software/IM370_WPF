namespace MitLib.Modules.Help.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Modules.Help.Data;
    using MitLib.Modules.Help.Events;
    using MitLib.Utility.IniFiles;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Windows.Input;

    [Export]
    public class HelpCatalogViewModel : ViewModelBase
    {
        #region Private Fields

        //private ICommand showPowerUpCommand;
        //private ICommand showChangeKitTnRCommand;
        //private ICommand showSampleSwf2;
        //private ICommand showSampleHelpHtm;

        private IEventAggregator m_eventAggregator;
        private IRegionManager m_regionManager;
        private readonly IMachineDataService<HelpCatalogDto> m_catalogService;

        /// <summary>
        /// the language service
        /// </summary>
        private readonly ILanguageSevice m_languageservice;

        private object selectobj;

        #endregion Private Fields

        #region Constructor and Destructor

        [ImportingConstructor]
        public HelpCatalogViewModel(IEventAggregator eventAggregator, IMachineDataService<HelpCatalogDto> helpCatalogService, IRegionManager regionManager, ILanguageSevice languageservice)
        {
            this.m_eventAggregator = eventAggregator;
            this.m_catalogService = helpCatalogService;
            this.m_languageservice = languageservice;
            m_regionManager = regionManager;
            LoadManualList();

            //showPowerUpCommand = new DelegateCommand(this.ShowHTM1);
            //showChangeKitTnRCommand = new DelegateCommand(this.showHTM2);
            //showSampleSwf2 = new DelegateCommand(this.showSWF2);
            //showSampleHelpHtm = new DelegateCommand(this.ShowHTM_help);
            cmdViewVersion = new DelegateCommand(OnViewVersion);

            UpdateLanguageMenu();
        }

        #endregion Constructor and Destructor

        #region Public Properties

        //      public ICommand ShowPowerUpCommand
        //      {
        //          get { return this.showPowerUpCommand; }
        //      }
        //      public ICommand ShowChangeKitTnRCommand
        //      {
        //          get { return this.showChangeKitTnRCommand; }
        //      }
        //public ICommand ShowSampleSwf2
        //      {
        //          get { return this.showSampleSwf2; }
        //      }

        //      public ICommand ShowSampleHelpHtm
        //      {
        //          get { return this.showSampleHelpHtm; }
        //      }

        public ICommand cmdViewVersion { get; set; }

        /// <summary>
        /// is expanded
        /// </summary>
        public bool IsDisplayVersion
        {
            get { return GetValue(() => IsDisplayVersion); }
            set { SetValue(() => IsDisplayVersion, value); }
        }

        public List<Manual> ManualList
        {
            get { return this.GetValue(() => this.ManualList); }
            set { this.SetValue(() => this.ManualList, value); }
        }

        public object SelectedArea
        {
            get
            {
                return this.selectobj;
            }

            set
            {
                //LoadManualList();
                this.selectobj = value;

                var selectType = this.selectobj.GetType();
                if (selectType.Name == "Chapter")
                {
                    Chapter chapter = (Chapter)this.selectobj;

                    m_eventAggregator.GetEvent<UpdateManualContentEvent>().Publish(chapter.ChapterPath);
                    m_regionManager.RequestNavigate(RegionNames.HelpDisplayRegion, new Uri("HelpDisplayContainerView", UriKind.Relative));
                }
            }
        }

        #endregion Public Properties

        #region Private Methods

        //private void ShowHTM1()
        //{
        //    m_eventAggregator.GetEvent<UpdateManualContentEvent>().Publish(new Uri("pack://siteoforigin:,,,/HelpResourceHTM/swfSample.htm"));
        //}
        //private void showHTM2()
        //{
        //    m_eventAggregator.GetEvent<UpdateManualContentEvent>().Publish(new Uri("pack://siteoforigin:,,,/HelpResourceHTM/test.htm"));
        //}
        //private void showSWF2()
        //{
        //    m_eventAggregator.GetEvent<UpdateManualContentEvent>().Publish(new Uri("pack://siteoforigin:,,,/HelpResourceHTM/test2.htm"));
        //}
        //private void ShowHTM_help()
        //{
        //    m_eventAggregator.GetEvent<UpdateManualContentEvent>().Publish(new Uri("pack://siteoforigin:,,,/HelpResourceHTM/HELP.htm"));
        //}
        private void LoadManualList()
        {
            string manualPre = "";
            List<Manual> manuals = new List<Manual>();
            List<string> manualNames = GetManualNameList();

            foreach (string manualName in manualNames)
            {
                if (manualPre != manualName)
                {
                    Manual manual = new Manual() { ManualName = manualName };
                    IList<HelpCatalogDto> manualsSelected = m_catalogService.FindSome("Manual Name", manualName);

                    foreach (HelpCatalogDto chapter in manualsSelected)
                    {
                        manual.Chapters.Add(new Chapter(chapter.ChapterName, chapter.ChapterPath));
                    }
                    manuals.Add(manual);
                    manualPre = manual.ManualName;
                }
            }
            ManualList = manuals;
        }

        private List<string> GetManualNameList()
        {
            List<string> manualNames = new List<string>();
            IList<HelpCatalogDto> manuals = m_catalogService.FindAll();

            string manualOrg = "";
            foreach (var manual in manuals)
            {
                if (manual.ManualName != manualOrg)
                {
                    manualNames.Add(manual.ManualName);
                    manualOrg = manual.ManualName;
                }
            }
            return manualNames;
        }

        /// <summary>
        ///  OnViewVersion
        /// </summary>
        private void OnViewVersion()
        {
            m_regionManager.RequestNavigate(HelpRegionNames.HelpDisplayRegion, new Uri("HelpVersionView", UriKind.Relative));
            //IsDisplayVersion = true;
            //   OpenExcelFile();
        }

        #endregion Private Methods

        #region public LanguageProperties and  Methods

        /// <summary>
        /// LGViewVersion
        /// </summary>
        public string LGViewVersion
        {
            get { return GetValue(() => LGViewVersion); }
            set { SetValue(() => LGViewVersion, value); }
        }

        /// <summary>
        /// UpdateLanguageMenu
        /// </summary>
        public void UpdateLanguageMenu()
        {
            LGViewVersion = m_languageservice.GetCommonLanguageName("View Version");
        }
        #endregion
    }

    public class Manual
    {
        private List<Chapter> m_chapters;

        public List<Chapter> Chapters
        {
            get { return m_chapters; }
            set { m_chapters = value; }
        }

        private string m_manualName;

        public string ManualName
        {
            get { return m_manualName; }
            set { m_manualName = value; }
        }

        public Manual()
        {
            this.Chapters = new List<Chapter>();
        }
    }

    public class Chapter
    {
        private string m_chapterName;

        public string ChapterName
        {
            get { return m_chapterName; }
            set { m_chapterName = value; }
        }

        private Uri m_chapterPath;

        public Uri ChapterPath
        {
            get { return m_chapterPath; }
            set { m_chapterPath = value; }
        }

        internal Chapter(string chapterName, string chapterPath)
        {
            IniFile guiIni = new IniFile(IniConstData.GUIDLL_INI);
            string rootPath = guiIni.GetString("Manual Files", "Manual Root Path", IniConstData.MANUAL_PATH, true);
            chapterPath = rootPath + chapterPath;

            this.m_chapterName = chapterName;
            this.m_chapterPath = new Uri("file://" + chapterPath);
        }
    }
}