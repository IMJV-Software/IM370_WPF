// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MaintenanceMainViewModel.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for ModuleMainViewModel.cs
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Maintenance.ViewModels
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Modules.Maintenance.Events;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Linq;
    using MitLib.Infrastructure.Models;
    using MitLib.Modules.Maintenance.Data;
    using MitLib.Infrastructure.Enums;
    using nsPnPStnConfig;
    using MitLib.Infrastructure.PnPStnConfig;

    [Export]
    public class MaintenanceMainViewModel : ViewModelBase
    {
        #region Fields

        /// <summary>
        /// the language service
        /// </summary>
        private readonly ILanguageSevice languageservice;
        private PnPStnConfiguration pnpconfig = new PnPStnConfiguration();

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        #endregion Fields

        #region Constructors and Destructors

        [ImportingConstructor]
        public MaintenanceMainViewModel(IEventAggregator _eventAggregator,
            IMachineService _machineService,
            ILanguageSevice _languageservice)
        {
            //this.service = service;
            this.languageservice = _languageservice;
            this.eventAggregator = _eventAggregator;

            ModuleList = _machineService.GetModuleList(true);
            this.UpdateModuleList = new ObservableCollection<ModuleDto>(ModuleList);

            this.eventAggregator.GetEvent<MaintenanceModuleSelectEvent>().Subscribe(this.OnModuleChange, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MaintenanceMotorJobEvent>().Subscribe(this.OnModuleEnable, ThreadOption.UIThread);
            eventAggregator.GetEvent<MaintenanceMotorViewDoubleClickEvent>().Subscribe(OnMotorViewDoubleClick, ThreadOption.UIThread);

            IsEnableData = true;
            IsPageExpanded = true;

            UpdateLanguageMenu();
        }

        #endregion Constructors and Destructors

        #region Properties

        /// <summary>
        /// Outputt Header Name
        /// </summary>
        public bool IsPageExpanded
        {
            get
            {
                return this.GetValue(() => this.IsPageExpanded);
            }

            set
            {
                this.SetValue(() => this.IsPageExpanded, value);
            }
        }

        #endregion Properties

        #region Properties

        /// <summary>
        ///     Gets the Update Module List.
        /// </summary>
        // public ICollectionView UpdateModuleList { get; private set; }

        /// <summary>
        ///     Gets or sets the Input list.
        /// </summary>
        public ObservableCollection<ModuleDto> UpdateModuleList
        {
            get
            {
                return this.GetValue(() => this.UpdateModuleList);
            }

            set
            {
                this.SetValue(() => this.UpdateModuleList, value);
            }
        }


        /// <summary>
        ///     The hander module select.
        /// </summary>
        private ModuleDto _moduleSelected;
        private ModuleDto _PreviousmoduleSelected;

        private List<ModuleDto> ModuleList;

        /// <summary>
        ///     Gets or sets the IsEnableData.
        /// </summary>
        public bool IsEnableData
        {
            get
            {
                return this.GetValue(() => this.IsEnableData);
            }
            set
            {
                this.SetValue(() => this.IsEnableData, value);
            }
        }

        /// <summary>
        ///     Gets or sets the current module item.
        /// </summary>
        public ModuleDto ModuleSelected
        {
            get
            {
                return this._moduleSelected;
            }

            set
            {
                this._PreviousmoduleSelected = this._moduleSelected;

                if (this._moduleSelected == value)
                {
                    return;
                }

                if (value == null)
                {
                    return;
                }

                this._moduleSelected = value;

                if (!pnpconfig.isEnable(nsPnPStnConfig.ePnPStn.e3D)
                && (this._moduleSelected.ModuleName == "Loader" || this._moduleSelected.ModuleName == "Unloader"))
                {
                    this._moduleSelected = this._PreviousmoduleSelected;
                    return;
                }

                this.eventAggregator.GetEvent<MaintenanceModuleSelectEvent>().Publish(this._moduleSelected);
                foreach (ModuleDto module in ModuleList)
                {
                    module.ModuleStatus = (module.ModuleName == value.ModuleName) 
                        ? IOStatus.On : IOStatus.Off;
                }

                this.UpdateModuleList = new ObservableCollection<ModuleDto>(ModuleList);
            }
        }

        #endregion 

        #region Method and functions
        /// <summary>
        /// Module changes event
        /// </summary>
        /// <param name="module"></param>
        private void OnModuleChange(ModuleDto module)
        {
            ModuleSelected = module;
        }

        private void OnModuleEnable(string msg)
        {
            if (msg == MotionStatus.MOTION_MOVING.ToDescription())
            {
                IsEnableData = false;
            }
            else
            {
                IsEnableData = true;
            }
        }

        private void OnMotorViewDoubleClick(string str)
        {
            IsPageExpanded = !IsPageExpanded;
        }
        #endregion

        #region public LanguageProperties and Methods

        /// <summary>
        /// LGModules
        /// </summary>
        public string LGModules
        {
            get { return GetValue(() => LGModules); }
            set { SetValue(() => LGModules, value); }
        }

        /// <summary>
        /// UpdateLanguageMenu
        /// </summary>
        public void UpdateLanguageMenu()
        {
            LGModules = languageservice.GetMaintenanceLanguageName("Module");
        }
        #endregion
    }
}