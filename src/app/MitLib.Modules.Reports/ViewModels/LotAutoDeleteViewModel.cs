namespace MitLib.Modules.Reports.ViewModels
{
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Views;
    using MitLib.Modules.Reports.Data;
    using MitLib.Utility.IniFiles;
    using System;
    using System.ComponentModel.Composition;
    using System.Windows.Input;

    [Export]
    public class LotAutoDeleteViewModel : ViewModelBase, IActiveAware
    {
        #region Private Field

        /// <summary>
        ///     The mcsettingService.
        /// </summary>
        private readonly IMachineDataService<MachineSettingDto> mcsettingService;

        /// <summary>
        /// the language service
        /// </summary>
        private readonly ILanguageSevice languageservice;

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        private MachineSettingDto mcsetting = new MachineSettingDto();

        /// machine service
        /// </summary>
        private readonly IMachineService machineService;

        private readonly IniFile configIni = new IniFile(IniConstData.CONFIG_INI);

        #endregion Private Field

        #region Constructors and Destructors

        [ImportingConstructor]
        public LotAutoDeleteViewModel(IEventAggregator _eventAggregator,
            IMachineService _machineService,
            IMachineDataService<MachineSettingDto> _mcsettingService, ILanguageSevice _languageservice)
        {
            this.eventAggregator = _eventAggregator;
            this.mcsettingService = _mcsettingService;
            this.machineService = _machineService;
            this.languageservice = _languageservice;

            eventAggregator.GetEvent<SetupSystemSaveRequestEvent>().Subscribe(OnSetupSystemSaveRequestEvent, ThreadOption.PublisherThread);

            this.cmdSave = new DelegateCommand(this.OnSave);

            UpdateLanguageMenu();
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
                    var mcsettinglist = this.mcsettingService.FindAll();
                    if (mcsettinglist.Count > 0)
                    {
                        mcsetting = mcsettinglist[0];
                        Day = mcsetting.KeepLotPeriod;
                        IsEnableAutoDeleteLot = mcsetting.AutoDeleteLotEnable;
                        MachineID = mcsetting.MachineID;
                    }
                }
            }
        }

        #endregion Active Page Properties and function

        #region Public Properties

        /// <summary>
        /// Gets or sets the Save command.
        /// </summary>
        public ICommand cmdSave { get; set; }

        /// <summary>
        ///     Gets or sets the MachineID.
        /// </summary>
        public string MachineID
        {
            get
            {
                return this.GetValue(() => this.MachineID);
            }

            set
            {
                this.SetValue(() => this.MachineID, value);
            }
        }

        /// <summary>
        ///     Gets or sets the Day.
        /// </summary>
        public long Day
        {
            get
            {
                return this.GetValue(() => this.Day);
            }

            set
            {
                this.SetValue(() => this.Day, value);
            }
        }

        /// <summary>
        ///     Gets or sets the IsEnableAutoDeleteLot.
        /// </summary>
        public bool IsEnableAutoDeleteLot
        {
            get
            {
                return this.GetValue(() => this.IsEnableAutoDeleteLot);
            }

            set
            {
                this.SetValue(() => this.IsEnableAutoDeleteLot, value);
            }
        }

        #endregion Public Properties

        #region public methods and function

        public void OnSave()
        {
            string csMsg;
            csMsg = String.Format("Do you want to save auto delete lot data?");
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(csMsg);
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }
            mcsetting.KeepLotPeriod = Day;
            mcsetting.AutoDeleteLotEnable = IsEnableAutoDeleteLot;

            this.mcsettingService.UpdateData("ID", mcsetting.ID, "Keep Lot Period", mcsetting.KeepLotPeriod);
            this.mcsettingService.UpdateData("ID", mcsetting.ID, "Auto Delete Lot Enable", mcsetting.AutoDeleteLotEnable);
            this.machineService.SendCommand(CommandString.CMD_INITPARAMETERS);
        }

        private void OnSetupSystemSaveRequestEvent(bool input)
        {
            mcsetting.MachineID = MachineID;
            this.mcsettingService.UpdateData("ID", mcsetting.ID, "Machine ID", mcsetting.MachineID);
            configIni.IniWriteValue("MachineSetting", "Machine ID", mcsetting.MachineID);
        }

        #endregion public methods and function

        #region public LanguageProperties and Methods

        /// <summary>
        /// LGAutoDeleteLot
        /// </summary>
        public string LGAutoDeleteLot
        {
            get { return GetValue(() => LGAutoDeleteLot); }
            set { SetValue(() => LGAutoDeleteLot, value); }
        }

        /// <summary>
        /// LGAfter
        /// </summary>
        public string LGAfter
        {
            get { return GetValue(() => LGAfter); }
            set { SetValue(() => LGAfter, value); }
        }

        /// <summary>
        /// LGEnable
        /// </summary>
        public string LGEnable
        {
            get { return GetValue(() => LGEnable); }
            set { SetValue(() => LGEnable, value); }
        }

        /// <summary>
        /// LGSave
        /// </summary>
        public string LGSave
        {
            get { return GetValue(() => LGSave); }
            set { SetValue(() => LGSave, value); }
        }

        /// <summary>
        /// LGGeneralInfo
        /// </summary>
        public string LGGeneralInfo
        {
            get { return GetValue(() => LGGeneralInfo); }
            set { SetValue(() => LGGeneralInfo, value); }
        }

        /// <summary>
        /// LGMachineID
        /// </summary>
        public string LGMachineID
        {
            get { return GetValue(() => LGMachineID); }
            set { SetValue(() => LGMachineID, value); }
        }

        /// <summary>
        /// UpdateLanguageMenu
        /// </summary>
        public void UpdateLanguageMenu()
        {
            LGAutoDeleteLot = languageservice.GetSetupLanguageName("Auto Delete Lot");
            LGAfter = languageservice.GetSetupLanguageName("After");
            LGEnable = languageservice.GetSetupLanguageName("Enable");
            LGSave = languageservice.GetSetupLanguageName("Save");
            LGGeneralInfo = languageservice.GetSetupLanguageName("General Info");
            LGMachineID = languageservice.GetSetupLanguageName("Machine ID:");
        }
        #endregion
    }
}