namespace MitLib.Modules.Maintenance.ViewModels
{
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.DataEnum;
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
    using System.Text;
    using System.Windows.Controls;

    [Export]
    public class MaintenanceIOOutputViewModel : ViewModelBase, IActiveAware
    {
        private List<ModuleDto> allModules = new List<ModuleDto>();
        private readonly IMachineDataService<IOOutputDto> service;
        public IMMFService<OutputStatus> outputservice;
        private readonly ILanguageSevice languageservice;
        private IEventAggregator eventAggregator { get; set; }
        private bool IsModuleChange = false;
        private readonly IMachineDataService<MotorProfileDto> _profileservice;
        public List<IOOutputDto> ModuleIOOutputList = new List<IOOutputDto>();
        public List<IOOutputDto> DisplayIOOutputList = new List<IOOutputDto>();
        private readonly IMachineService machineService;
        public Dictionary<string, int> moduleIndexMap;
        private int iSingleCardPoint = 16;
        private bool isEngineeringMode = false;
        public IList<MotorProfileDto> motorProfilelist { get; private set; }

        [ImportingConstructor]
        public MaintenanceIOOutputViewModel(IEventAggregator _eventAggregator,
            IMachineDataService<MotorProfileDto> profileservice,
            IMachineService _machineService, IMMFService<OutputStatus> _outputService, IMachineDataService<IOOutputDto> _service,
            ILanguageSevice _languageservice)
        {
            this.eventAggregator = _eventAggregator;

            _profileservice = profileservice;
            machineService = _machineService;
            service = _service;
            outputservice = _outputService;
            this.languageservice = _languageservice;

            List<MotorProfileDto> motorprofilelist = new List<MotorProfileDto>();
            motorProfilelist = _profileservice.FindAll();

            allModules = machineService.GetModuleList();

            UpdateModuleList();

            OnModuleChange(new ModuleDto() { ModuleName = "Machine System" });

            this.eventAggregator.GetEvent<MaintenanceModuleSelectEvent>().Subscribe(OnModuleChange, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MMFOutputStatusEvent>().Subscribe(OnOutputStatusUpdate, ThreadOption.UIThread, false, x => this.IsActive);
            this.eventAggregator.GetEvent<MMFMotionControllerdataStatusEvent>().Subscribe(this.OnOutputIOStatusUpdate, ThreadOption.UIThread, false, x => this.IsActive);

            IsPageExpanded = false;
            IsOutputListEnabled = true;

            UpdateLanguageMenu();
        }

        private bool m_active;

        public event EventHandler IsActiveChanged;

        public bool IsActive
        {
            get { return m_active; }
            set
            {
                m_active = value;
            }
        }

        public ObservableCollection<IOOutputDto> IOOutputList
        {
            get { return this.GetValue(() => this.IOOutputList); }
            set { this.SetValue(() => this.IOOutputList, value); }
        }

        public string GroupHeader
        {
            get { return this.GetValue(() => this.GroupHeader); }
            set { this.SetValue(() => this.GroupHeader, value); }
        }

        public bool IsPageExpanded
        {
            get { return this.GetValue(() => this.IsPageExpanded); }
            set { this.SetValue(() => this.IsPageExpanded, value); }
        }

        public DataGridRow SelectedRow
        {
            get { return GetValue(() => SelectedRow); }
            set
            {
                SetValue(() => SelectedRow, value);
                if (SelectedRow != null)
                {
                    IOOutputDto dto = (IOOutputDto)SelectedRow.DataContext;
                    OnMouseClick(dto);
                }
            }
        }

        public bool IsOutputListEnabled
        {
            get { return this.GetValue(() => this.IsOutputListEnabled); }
            set { this.SetValue(() => this.IsOutputListEnabled, value); }
        }

        public void OnModuleChange(ModuleDto module)
        {
            if (module == null)
            {
                return;
            }

            ModuleIOOutputList.Clear();
            DisplayIOOutputList.Clear();

            if (String.IsNullOrEmpty(module.ModuleName))
            {
                return;
            }
            IsModuleChange = true;

            var outputList = this.service.FindSome("@Module Name", module.ModuleName);

            ModuleIOOutputList = outputList.OrderBy(IOOutputDto => IOOutputDto.Id).ToList();

            foreach (IOOutputDto output in ModuleIOOutputList)
            {
                if (output.DisplayDisable == "False")
                {
                    DisplayIOOutputList.Add(output);
                }
            }

            this.IOOutputList = new ObservableCollection<IOOutputDto>(DisplayIOOutputList);
            GroupHeader = languageservice.GetMaintenanceLanguageName("Outputs")+ " IO [ " + module.ModuleName + " Module ]";
            IsModuleChange = false;
        }

        private void OnOutputStatusUpdate(List<OutputStatus> outputlist)
        {
            if (IsModuleChange)
                return;

            foreach (IOOutputDto output in this.DisplayIOOutputList)
            {
                int i = outputlist.FindIndex(x => x.GetOutputName() == output.OutputName);
                if (i < 0)
                {
                    continue;
                }

                output.OutputStatus = Convert.ToBoolean(outputlist[i].Status)
                                            ? IOStatus.On
                                            : IOStatus.Off;
            }
            //
            this.IOOutputList = new ObservableCollection<IOOutputDto>(DisplayIOOutputList);
        }

        public void OnOutputIOStatusUpdate(MotionControllerdataStatus MCdata)
        {
            if (IsModuleChange)
                return;

            foreach (IOOutputDto output in this.DisplayIOOutputList)
            {
                long lOutputArray = ((output.SlaveID - 1) * iSingleCardPoint) + output.PointNo;
                output.OutputStatus = MCdata.GetIntOutputIOData((int)lOutputArray) == 1 ? IOStatus.On : IOStatus.Off;
            }

            this.IOOutputList = new ObservableCollection<IOOutputDto>(DisplayIOOutputList);
        }

        private void OnMouseClick(IOOutputDto selectedItem)
        {
            if (!IsOutputListEnabled)
            {
                return;
            }
            if (selectedItem == null)
            {
                return;
            }
            IOOutputDto output = selectedItem;

            int i = ModuleIOOutputList.FindIndex(x => x.OutputName == output.OutputName);
            var IsTurnOn = (output.OutputStatus == IOStatus.Off);

            if (motorProfilelist[0].CardType < (long)MotorProfileDto.ControllerEnum.ACS_CONTROLLER)
            {
                if (selectedItem.ModuleName == "Machine System" || selectedItem.ModuleName == "Precisor")
                {
                    // update to shm to direct trigger outputs (without interlock)
                    OutputStatus outputupdate = new OutputStatus();
                    outputupdate.OutputName = Encoding.ASCII.GetBytes(output.OutputName);
                    outputupdate.RequestChangeState = 1;

                    if (IsTurnOn)
                    {
                        outputupdate.ChangeStateOn = 1;
                        outputupdate.Status = 0;
                    }
                    else
                    {
                        outputupdate.ChangeStateOn = 0;
                        outputupdate.Status = 1;
                    }

                    this.outputservice.UpdateData(outputupdate);
                }
                else
                {
                    // Trigger to relevant module to handle proper interlock
                    int SelectedModuleId = moduleIndexMap[selectedItem.ModuleName];
                    int SelectedRunID = Array.IndexOf(ModdulesDotH.RunTimeClasses, selectedItem.ModuleName);

                    this.machineService.SendMessageToHandlerForOutput(SelectedRunID, SelectedModuleId, i, IsTurnOn ? 1 : 0);// turn on
                }
            }
            else
            {
                int SelectedModuleId = moduleIndexMap[selectedItem.ModuleName];
                int SelectedRunID = Array.IndexOf(ModdulesDotH.RunTimeClasses, selectedItem.ModuleName);

                this.machineService.SendMessageToHandlerForOutput(SelectedRunID, SelectedModuleId, i, IsTurnOn ? 1 : 0);// turn on
            }
        }

        public void UpdateModuleList()
        {
           // var allModules = new List<ModuleDto>(this.moduleService.FindAll("ID"));
            int index = 0;
            moduleIndexMap = new Dictionary<string, int>();

            foreach (ModuleDto module in allModules)
            {
                moduleIndexMap.Add(module.ModuleName, index);
                index++;
            }
        }

        public string LGOutputs
        {
            get { return GetValue(() => LGOutputs); }
            set { SetValue(() => LGOutputs, value); }
        }

        public void UpdateLanguageMenu()
        {
            LGOutputs = languageservice.GetMaintenanceLanguageName("Outputs");
        }
    }
}