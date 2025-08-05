namespace MitLib.Modules.Maintenance.ViewModels
{
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.SharedMem.Data;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Modules.Maintenance.Data;
    using MitLib.Modules.Maintenance.Events;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Linq;

    [Export]
    public class MaintenanceIOInputViewModel : ViewModelBase, IActiveAware
    {
        private readonly IMachineDataService<IOInputDto> service;
        private readonly ILanguageSevice languageservice;
        private int iSingleCardPoint = 16;
        private bool IsModuleChange = false;
        private bool m_active;
        public event EventHandler IsActiveChanged;

        [ImportingConstructor]
        public MaintenanceIOInputViewModel(IEventAggregator eventAggregator, IMachineDataService<IOInputDto> _service, ILanguageSevice _languageservice)
        {
            this.service = _service;
            this.languageservice = _languageservice;
            this.OnModuleChange(new ModuleDto() { ModuleName = "Machine System" });

            eventAggregator.GetEvent<MaintenanceModuleSelectEvent>().Subscribe(this.OnModuleChange, ThreadOption.UIThread);
            eventAggregator.GetEvent<MMFInputStatusEvent>().Subscribe(this.OnInputStatusUpdate, ThreadOption.UIThread, false, x => this.IsActive);
            eventAggregator.GetEvent<MMFMotionControllerdataStatusEvent>().Subscribe(this.OnInputIOStatusUpdate, ThreadOption.UIThread, false, x => this.IsActive);

            IsPageExpanded = false;

            UpdateLanguageMenu();
        }

        public bool IsActive
        {
            get { return m_active; }
            set
            {
                m_active = value;
            }
        }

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

        private List<IOInputDto> DisplayIOInputList = new List<IOInputDto>();

        public ObservableCollection<IOInputDto> IOInputList
        {
            get
            {
                return this.GetValue(() => this.IOInputList);
            }

            set
            {
                this.SetValue(() => this.IOInputList, value);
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

        #region Public Methods and Operators

        public void OnModuleChange(ModuleDto module)
        {
            if (module == null)
            {
                return;
            }

            DisplayIOInputList.Clear();

            if (String.IsNullOrEmpty(module.ModuleName))
            {
                return;
            }

            IsModuleChange = true;
            var inputList = this.service.FindSome("Module Name", module.ModuleName);

            foreach (IOInputDto Input in inputList)
            {
                if (Input.DisplayDisable == "False")
                {
                    DisplayIOInputList.Add(Input);
                }
            }

            this.IOInputList = new ObservableCollection<IOInputDto>(DisplayIOInputList);
            GroupHeader = languageservice.GetMaintenanceLanguageName("Inputs") + " IO [ " + module.ModuleName + " Module ]";
            IsModuleChange = false;
        }

        public void OnInputStatusUpdate(List<InputStatus> inputlist)
        {
            if (IsModuleChange)
                return;

            foreach (IOInputDto input in this.DisplayIOInputList)
            {
                int i = inputlist.FindIndex(x => x.GetInputName() == input.InputName);
                if (i < 0)
                {
                    continue;
                }
 
                input.InputStatus = Convert.ToBoolean(inputlist[i].Status) 
                                        ? IOStatus.On
                                        : IOStatus.Off;
            }
            //
            this.IOInputList = new ObservableCollection<IOInputDto>(DisplayIOInputList);
        }

        public void OnInputIOStatusUpdate(MotionControllerdataStatus MCdata)
        {
            if (IsModuleChange)
                return;

            foreach (IOInputDto input in this.DisplayIOInputList)
            {
                long lInputArray = ((input.SlaveID - 1) * iSingleCardPoint) + input.PointNo;
                input.InputStatus = MCdata.GetIntInputIOData((int)lInputArray) == 1 ? IOStatus.On : IOStatus.Off;
            }

            this.IOInputList = new ObservableCollection<IOInputDto>(DisplayIOInputList);
        }

        #endregion Public Methods and Operators

        #region public LanguageProperties and Methods

        /// <summary>
        /// LGInputs
        /// </summary>
        public string LGInputs
        {
            get { return GetValue(() => LGInputs); }
            set { SetValue(() => LGInputs, value); }
        }

        /// <summary>
        /// UpdateLanguageMenu
        /// </summary>
        public void UpdateLanguageMenu()
        {
            LGInputs = languageservice.GetMaintenanceLanguageName("Inputs");
        }
        #endregion
    }
}