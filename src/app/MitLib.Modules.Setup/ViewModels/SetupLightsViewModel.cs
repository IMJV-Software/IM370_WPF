// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SetupLightsViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The setup lights view model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.Setup.ViewModels
{
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.Views;
    using MitLib.Utility.IniFiles;
    using MITUserAccounts;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel;
    using System.ComponentModel.Composition;
    using System.Windows.Input;
    using MitLib.Infrastructure.Models;

    /// <summary>
    ///     The setup lights view model.
    /// </summary>
    [Export]
    public class SetupLightsViewModel : ViewModelBase, IHeaderInfoProvider<string>, IActiveAware
    {
        #region Fields

        private GUILogData guilog = new GUILogData("Saving Light Config Parameters", "Machine Status");
        private List<LightConfigDto> lightsB4Update = new List<LightConfigDto>();

        private IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);

        /// <summary>
        /// Send command to Handler
        /// </summary>
        private readonly IMachineService machineService;

        /// <summary>
        ///     The _service.
        /// </summary>
        private readonly IMachineDataService<SubSecurityLevelDto> m_subSecurityService;

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private readonly IEventAggregator eventAggregator;

        /// <summary>
        ///     The _service.
        /// </summary>
        private readonly IMachineDataService<LightConfigDto> m_lightConfigService;

        /// <summary>
        /// the service
        /// </summary>
        private readonly ILanguageSevice languageservice;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SetupLightsViewModel"/> class.
        /// </summary>
        /// <param name="service">
        /// The service.
        /// </param>
        [ImportingConstructor]
        public SetupLightsViewModel(IEventAggregator _eventAggregator, IMachineService _machineService, IMachineDataService<SubSecurityLevelDto> _subsecurityservice, IMachineDataService<LightConfigDto> service,
            ILanguageSevice _languageservice)
        {
            machineService = _machineService;
            // for Security Level
            m_subSecurityService = _subsecurityservice;
            eventAggregator = _eventAggregator;
            m_lightConfigService = service;
            this.languageservice = _languageservice;

            eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);

            UpdateLightConfigList();

            IsDirty = false;
            SaveTowerLightCommand = new DelegateCommand(SaveConfig);
            UndoTowerLightCommand = new DelegateCommand(UndoChanges);

            this.Log().Debug("SetUpLightsViewModel constructed");

            isaccessright = true;

            WriteToRunTimeIniFile();

            UpdateLanguageMenu();
        }

        private void UpdateLightConfigList()
        {
            if (lightsB4Update.Count > 0)
            {
                lightsB4Update.Clear();
            }
            var lightConfigList = m_lightConfigService.FindAll();
            TowerLightConfig = new ObservableCollection<LightConfigDto>(lightConfigList);
            foreach (LightConfigDto lightConfig in lightConfigList)
            {
                lightConfig.PropertyChanged += LightConfigPropertyChanged;
                lightsB4Update.Add(lightConfig.DeepCopy());
            }
        }

        #endregion Constructors and Destructors

        #region Active Page Properties and function

        private bool m_active;

        public event EventHandler IsActiveChanged;

        public bool IsActive
        {
            get { return m_active; }
            set
            {
                m_active = value;
                if (value)
                {
                    if (!isaccessright)
                    {
                        MessageBoxView messagebox = new MessageBoxView("Unauthorized User ! Please Login As a Higher Level!!");
                        messagebox.ShowDialog();
                        return;
                    }
                }
            }
        }

        #endregion Active Page Properties and function

        #region Public Properties

        /// <summary>
        /// User access right
        /// </summary>
        public bool isaccessright
        {
            get { return GetValue(() => isaccessright); }
            set { SetValue(() => isaccessright, value); }
        }

        /// <summary>
        /// Security Data List
        /// </summary>
        private List<SubSecurityLevelDto> SubSecurityList = new List<SubSecurityLevelDto>();

        /// <summary>
        ///     Gets the tower light config list.
        /// </summary>
        public IList<LightConfigDto> TowerLightConfigList
        {
            get;
            private set;
        }

        /// <summary>
        ///     Gets or sets the save tower light command.
        /// </summary>
        public ICommand SaveTowerLightCommand { get; set; }

        public ICommand UndoTowerLightCommand { get; set; }

        /// <summary>
        ///     Gets the header info.
        /// </summary>
        public string HeaderInfo
        {
            get { return SubSecurityLevelPage.Setup_Light; }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether is dirty.
        /// </summary>
        public bool IsDirty
        {
            get { return GetValue(() => IsDirty); }
            set { SetValue(() => IsDirty, value); }
        }

        /// <summary>
        ///     Gets the tower light config.
        /// </summary>
        public ObservableCollection<LightConfigDto> TowerLightConfig
        {
            get { return GetValue(() => TowerLightConfig); }
            set { SetValue(() => TowerLightConfig, value); }
        }

        //public LightConfigDto TowerLightConfigSelected
        //{
        //    get
        //    {
        //        return GetValue(() => TowerLightConfigSelected);
        //    }
        //    set
        //    {
        //        SetValue(() => TowerLightConfigSelected, value);

        //        eventAggregator.GetEvent<SelectedLampChangeEvent>().Publish(TowerLightConfigSelected);
        //    }
        //}

        #endregion Public Properties

        #region Private Methods and Operators

        /// <summary>
        /// User Log In change trigger event
        /// </summary>
        /// <param name="sublist"></param>
        private void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            SubSecurityList = Datalist.Item2;
            User user = Datalist.Item1;
            int i = SubSecurityList.FindIndex(x => x.SubPageName == SubSecurityLevelPage.Setup_Light);
            if (i < 0) return;

            if ((int)user.m_nAccountType < (int)SubSecurityList[i].SecurityLevel)
            {
                isaccessright = false;
            }
            else
            {
                isaccessright = true;
            }
        }

        /// <summary>
        /// The save config.
        /// </summary>
        private void SaveConfig()
        {
            int i = 0;
            foreach (LightConfigDto c in TowerLightConfig)
            {
                m_lightConfigService.Update(c);
                guilog.LogDifferences(lightsB4Update[i], c);
                lightsB4Update[i] = c.DeepCopy();
                i++;
            }
            this.Log().InfoFormat("Successful to Save Light Config Data at Light Config Setting Page!");

            IsDirty = false;

            WriteToRunTimeIniFile();
            // send to ctrl to initialize data
            machineService.SendCommand(CommandString.CMD_INITPARAMETERS);

            eventAggregator.GetEvent<LampConfigUpdateEvent>().Publish(TowerLightConfig);
        }

        private void UndoChanges()
        {
            UpdateLightConfigList();
            IsDirty = false;
        }

        /// <summary>
        /// write to runtime inifile
        /// </summary>
        private void WriteToRunTimeIniFile()
        {
            string MachineStatus = "";
            foreach (LightConfigDto lightconfig in TowerLightConfig)
            {
                List<ColumnInfo> coldatalist = new List<ColumnInfo>();
                coldatalist = m_lightConfigService.GetColumnData(lightconfig);
                int index = coldatalist.FindIndex(x => x.ColumnName == "Machine Status");
                if (index >= 0)
                {
                    MachineStatus = coldatalist[index].columnData.ToString();
                }
                for (int i = 0; i < coldatalist.Count; i++)
                {
                    if (coldatalist[i].columnData != null)
                    {
                        if (coldatalist[i].ColumnName == "Machine Status")
                        {
                            continue;
                        }
                        else
                        {
                            string sectionName = String.Format("{0} {1}", MachineStatus, coldatalist[i].ColumnName);
                            runtimeIni.IniWriteValue(IniConstData.LIGHT_CONFIG_SECTION_NAME, sectionName, coldatalist[i].columnData.ToString());
                        }
                    }
                }
            }
        }

        /// <summary>
        /// The light config_ property changed.
        /// </summary>
        /// <param name="sender">
        /// The sender.
        /// </param>
        /// <param name="e">
        /// The e.
        /// </param>
        private void LightConfigPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            //update Save/Undo availability
            IsDirty = true;

            //update light indicator icon
            eventAggregator.GetEvent<SelectedLampChangeEvent>().Publish((LightConfigDto)sender);
        }
        #endregion Private Methods and Operators

        #region public LanguageProperties and Methods

        /// <summary>
        /// LGSave
        /// </summary>
        public string LGSave
        {
            get { return GetValue(() => LGSave); }
            set { SetValue(() => LGSave, value); }
        }

        /// <summary>
        /// LGUndo
        /// </summary>
        public string LGUndo
        {
            get { return GetValue(() => LGUndo); }
            set { SetValue(() => LGUndo, value); }
        }

        /// <summary>
        /// UpdateLanguageMenu
        /// </summary>
        public void UpdateLanguageMenu()
        {
            LGSave = languageservice.GetSetupLanguageName("Save");
            LGUndo = languageservice.GetSetupLanguageName("Undo");
        }
        #endregion
    }
}