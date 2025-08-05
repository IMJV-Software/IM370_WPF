// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemMainModeViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The secs gem main mode view model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.SecsGem.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Modules.SecsGem.Data;
    using MitLib.Modules.SecsGem.Interfaces;
    using MITUserAccounts;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Windows.Input;
    using MitLib.Utility.IniFiles;
    using MitLib.Infrastructure.IniFile;

    /// <summary>
    ///     The secs gem main mode view model.
    /// </summary>
    [Export]
    public class SecsGemMainModeViewModel : ViewModelBase
    {
        #region Fields
        private bool bAppStartup = true;

        private SGMainModeEnum MainMode = SGMainModeEnum.NOMATERIAL;

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private readonly IEventAggregator eventAggregator;

        /// <summary>
        ///     The region manager.
        /// </summary>
        private readonly IRegionManager regionManager;

        /// <summary>
        ///     The m_ secsgem service.
        /// </summary>
        private readonly ISecsGemService secsGemService;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SecsGemMainModeViewModel"/> class.
        /// </summary>
        /// <param name="regionManager">
        /// </param>
        /// <param name="eventAggregator">
        /// The event aggregator.
        /// </param>
        /// <param name="secsGemService">
        /// The machine service.
        /// </param>
        [ImportingConstructor]
        public SecsGemMainModeViewModel(IRegionManager regionManager, IEventAggregator eventAggregator, ISecsGemService secsGemService)
        {
            this.regionManager = regionManager;
            this.secsGemService = secsGemService;
            this.eventAggregator = eventAggregator;
            this.ProductionModeCommand = new DelegateCommand(this.ProductionMode);
            this.EngineeringModeCommand = new DelegateCommand(this.EngineeringMode);
            this.ScheduleModeCommand = new DelegateCommand(this.ScheduleMode);
            this.NonScheduleModeCommand = new DelegateCommand(this.NonScheduleMode);
            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
        }

        #endregion Constructors and Destructors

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
        ///     Gets or sets the engineering mode command.
        /// </summary>
        public ICommand EngineeringModeCommand { get; set; }

        /// <summary>
        ///     Gets or sets the non schedule mode command.
        /// </summary>
        public ICommand NonScheduleModeCommand { get; set; }

        /// <summary>
        ///     Gets or sets the production mode command.
        /// </summary>
        public ICommand ProductionModeCommand { get; set; }

        /// <summary>
        ///     Gets or sets the schedule mode command.
        /// </summary>
        public ICommand ScheduleModeCommand { get; set; }

        #endregion Public Properties

        #region Public Methods and Operators
        public void NoMaterialMode()
        {
            this.MainMode = SGMainModeEnum.NOMATERIAL;
            this.secsGemService.SendMainMode(SGMainModeEnum.NOMATERIAL);
            this.regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("SecsGemMainModeView", UriKind.Relative));
            this.eventAggregator.GetEvent<MachineSecsgemMainPageDisplayEvent>().Publish(true);
        }
        /// <summary>
        ///     The engineering mode.
        /// </summary>
        public void EngineeringMode()
        {
            this.SetMainMode(SGMainModeEnum.ENGINEERING);
            this.eventAggregator.GetEvent<MachineSecsgemMainPageDisplayEvent>().Publish(false);
        }

        /// <summary>
        ///     The non schedule mode.
        /// </summary>
        public void NonScheduleMode()
        {
            this.SetMainMode(SGMainModeEnum.NONSCHEDULED);
            this.eventAggregator.GetEvent<MachineSecsgemMainPageDisplayEvent>().Publish(false);
        }

        /// <summary>
        ///     The production mode.
        /// </summary>
        public void ProductionMode()
        {
            this.SetMainMode(SGMainModeEnum.PRODUCTION);
            this.eventAggregator.GetEvent<MachineSecsgemMainPageDisplayEvent>().Publish(false);
        }

        /// <summary>
        ///     The schedule mode.
        /// </summary>
        public void ScheduleMode()
        {
            this.SetMainMode(SGMainModeEnum.SCHEDULED);
            this.eventAggregator.GetEvent<MachineSecsgemMainPageDisplayEvent>().Publish(false);
        }

        #endregion Public Methods and Operators

        #region Methods

        /// <summary>
        /// The set main mode.
        /// </summary>
        /// <param name="enumMain">
        /// The enum main.
        /// </param>
        private void SetMainMode(SGMainModeEnum enumMain)
        {
            this.MainMode = enumMain;
            this.secsGemService.SendMainMode(enumMain);
            this.regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("MainView", UriKind.Relative));
        }

        /// <summary>
        /// User Log In change trigger event
        /// </summary>
        /// <param name="sublist"></param>
        public void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
            bool bSecsGemCapable = configIni.GetBool("SECSGEM", "SecsGemCapable", "0", true);

            User user = Datalist.Item1;

            if ((int)user.m_nAccountType < (int)User.USER_TYPE.USER_ENGINEER)
            {
                isaccessright = false;
            }
            else
            {
                isaccessright = true;
            }
            if (bAppStartup && bSecsGemCapable)
            {
                bAppStartup = false;
                NoMaterialMode();
                return;
            }
            if (((int)user.m_nAccountType == (int)User.USER_TYPE.USER_OPERATOR) && (this.MainMode != SGMainModeEnum.PRODUCTION))
            {
                ProductionMode();
            }
        }

        #endregion Methods
    }
}