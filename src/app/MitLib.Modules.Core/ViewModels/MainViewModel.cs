#define USE_TCP

namespace MitLib.Modules.Core.ViewModels
{
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.RecipeDatas;
    using MitLib.Infrastructure.RecipeHandlers;
    using MitLib.Infrastructure.SharedMem.Data;
    using MitLib.InfrastructureModules.Data;
    using MitLib.InfrastructureModules.Events;
    using MitLib.InfrastructureModules.FlatBuffers.Methods;
    using MitLib.Modules.Core.Models;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Threading;
    using System.Windows.Input;
    using System.Windows.Media;
    using turretINFO;
    using MitLib.Infrastructure.Models;
    using Utility.IniFiles;
    using MitLib.Infrastructure.IniFile;
    using nsPnPStnConfig;
    using MitLib.Infrastructure.PnPStnConfig;
    using MitLib.Modules.UserAccount.Interfaces;
    using MitLib.Infrastructure.Views;

    [Export]
    public class MainViewModel : ViewModelBase, IActiveAware
    {
        private readonly IRegionManager regionManager;
        private readonly IEventAggregator eventAggregator;
        private readonly ISharedMemService sharedMemService;
        private readonly IRecipeHandler recipeHandler;
        private readonly IUserAccountService m_UserAccountService;
        private readonly IMachineService machineService;

        private bool m_active;
        private IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);
        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
        private ObservableCollection<StationDetails> pnpStationDetailsList;  
        private CancellationTokenSource cts = new CancellationTokenSource();
        private Dictionary<string, StationOnOffLed> m_StationLedOnOffDictionary = new Dictionary<string, StationOnOffLed>();

        private PnPStnConfiguration pnpconfig = new PnPStnConfiguration();
        
        private byte[] m_PNPLoadBuffer = new byte[200];
        
        public bool IsActive
        {
            get { return m_active; }
            set
            {
                m_active = value;
            }
        }

        public event EventHandler IsActiveChanged;

        public ICommand cmdNavDatalogWaferMap { get; set; }
        public ICommand cmdAutoTransferSetting { get; set; }
        public ICommand cmdHomeXZ { get; set; }
        public ICommand cmdGripperOn { get; set; }
        public ICommand cmdGripperOff { get; set; }
        public ICommand cmdSlotNumber { get; set; }

        string csPLCMessage = "Select Which Module ?";
        string csLoader = "Loader";
        string csUnloader = "Unloader";
        private IniFile plcIni = new IniFile(IniConstData.PLC_INI);

        private const string HomeXZ = "M2";
        private const string Gripper = "M57";
        private const string MagazineSlot = "D10";
        private const string PLCSet = "1";
        private const string PLCReset = "0";

        private enum LOADTYPEEnum
        {
            LOADER = 1,
            UNLOADER,
        };

        public bool LoaderOn
        {
            get { return (GetValue(() => LoaderOn)); }
            set { SetValue(() => LoaderOn, value); }
        }

        public bool ConveyorOn
        {
            get { return (GetValue(() => ConveyorOn)); }
            set { SetValue(() => ConveyorOn, value); }
        }

        public bool UnloaderOn
        {
            get { return (GetValue(() => UnloaderOn)); }
            set { SetValue(() => UnloaderOn, value); }
        }

        public string LGTransferSet
        {
            get { return GetValue(() => LGTransferSet); }
            set { SetValue(() => LGTransferSet, value); }
        }

        public bool m_bTransferSet
        {
            get { return (GetValue(() => m_bTransferSet)); }
            set { SetValue(() => m_bTransferSet, value); }
        }

        public bool IsTransferSetEnable
        {
            get { return (GetValue(() => IsTransferSetEnable)); }
            set { SetValue(() => IsTransferSetEnable, value); }
        }

        public List<string> SlotList
        {
            get { return GetValue(() => SlotList); }
            set { SetValue(() => SlotList, value); }
        }

        public string SelectedSlot
        {
            get { return this.GetValue(() => this.SelectedSlot); }
            set
            {
                this.SetValue(() => this.SelectedSlot, value);
            }
        }

        public bool IsLoaderUnloader
        {
            get { return (GetValue(() => IsLoaderUnloader)); }
            set { SetValue(() => IsLoaderUnloader, value); }
        }
        
        [ImportingConstructor]
        public MainViewModel(IRegionManager _regionManager, IEventAggregator _eventAggregator,ISharedMemService _sharedMemService,
            IRecipeHandler _recipeHandler, IUserAccountService useraccountservice, IMachineService _machineService)
        {
            regionManager = _regionManager;
            eventAggregator = _eventAggregator;
            sharedMemService = _sharedMemService;
            recipeHandler = _recipeHandler;
            m_UserAccountService = useraccountservice;
            machineService = _machineService;

            this.cmdNavDatalogWaferMap = new DelegateCommand(this.OnNavDatalogWaferMapCommand);
            this.cmdAutoTransferSetting = new DelegateCommand(this.OnAutoTransferSetCommand);
            this.cmdHomeXZ = new DelegateCommand(this.OnHomeXZCommand);
            this.cmdGripperOn = new DelegateCommand(this.OnGripperOnCommand);
            this.cmdGripperOff = new DelegateCommand(this.OnGripperOffCommand);
            this.cmdSlotNumber = new DelegateCommand(this.OnSlotNumberCommand);

            IsLoaderUnloader = false;

            InitUIElements();
            AssignEvents();
            UpdateComboBox();

            OnInitParameters(0);
            SettingAutoTransfer(false);
        }

        private void UpdateComboBox()
        {
            List<string> SlotNumberList = new List<string>();

            int iList = Math.Max(plcIni.GetInteger(IniConstData.LOADER_SECTION_NAME, "MagazineSlot", 10, true), plcIni.GetInteger(IniConstData.UNLOADER_SECTION_NAME, "MagazineSlot", 10, true));
            for (int i = 0; i < iList; i++)
            {
                SlotNumberList.Add( Convert.ToString(i + 1) );
            }

            SlotList = new List<string>(SlotNumberList);

            SelectedSlot = "1";
        }

        public void OnNavDatalogWaferMapCommand()
        {
            this.eventAggregator.GetEvent<NavigateToDatalogViewEvent>().Publish("DataLogWaferMapView");
        }

        public void OnHomeXZCommand()
        {
            MessageBoxSelectedEnum m_Enum = DisplayPromptMessageBox(csPLCMessage, MessageBoxTypeEnum.MESSAGE_TYPE_3, csLoader, csUnloader);

            switch (m_Enum)
            {
                case MessageBoxSelectedEnum.USER_SELECT_YES:
                    {
                        plcIni.IniWriteValue(IniConstData.LOADER_SECTION_NAME, IniConstData.PLC_COMMAND_CODE, HomeXZ);
                        plcIni.IniWriteValue(IniConstData.LOADER_SECTION_NAME, IniConstData.PLC_VALUE_SET, PLCSet);

                        this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, (int)LOADTYPEEnum.LOADER);

                        break;
                    }

                case MessageBoxSelectedEnum.USER_SELECT_NO:
                    {
                        plcIni.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, IniConstData.PLC_COMMAND_CODE, HomeXZ);
                        plcIni.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, IniConstData.PLC_VALUE_SET, PLCSet);

                        this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, (int)LOADTYPEEnum.UNLOADER);

                        break;
                    }

                case MessageBoxSelectedEnum.USER_SELECT_CANCEL:
                    {
                        break;
                    }
            
                default:
                    break;
            }
        }

        public void OnGripperOnCommand()
        {
            MessageBoxSelectedEnum m_Enum = DisplayPromptMessageBox(csPLCMessage, MessageBoxTypeEnum.MESSAGE_TYPE_3, csLoader, csUnloader);

            switch (m_Enum)
            {
                case MessageBoxSelectedEnum.USER_SELECT_YES:
                    {
                        plcIni.IniWriteValue(IniConstData.LOADER_SECTION_NAME, IniConstData.PLC_COMMAND_CODE, Gripper);
                        plcIni.IniWriteValue(IniConstData.LOADER_SECTION_NAME, IniConstData.PLC_VALUE_SET, PLCSet);

                        this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, (int)LOADTYPEEnum.LOADER);

                        break;
                    }

                case MessageBoxSelectedEnum.USER_SELECT_NO:
                    {
                        plcIni.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, IniConstData.PLC_COMMAND_CODE, Gripper);
                        plcIni.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, IniConstData.PLC_VALUE_SET, PLCSet);

                        this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, (int)LOADTYPEEnum.UNLOADER);

                        break;
                    }

                case MessageBoxSelectedEnum.USER_SELECT_CANCEL:
                    {
                        break;
                    }

                default:
                    break;
            }
        }

        public void OnGripperOffCommand()
        {
            MessageBoxSelectedEnum m_Enum = DisplayPromptMessageBox(csPLCMessage, MessageBoxTypeEnum.MESSAGE_TYPE_3, csLoader, csUnloader);

            switch (m_Enum)
            {
                case MessageBoxSelectedEnum.USER_SELECT_YES:
                    {
                        plcIni.IniWriteValue(IniConstData.LOADER_SECTION_NAME, IniConstData.PLC_COMMAND_CODE, Gripper);
                        plcIni.IniWriteValue(IniConstData.LOADER_SECTION_NAME, IniConstData.PLC_VALUE_SET, PLCReset);

                        this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, (int)LOADTYPEEnum.LOADER);

                        break;
                    }

                case MessageBoxSelectedEnum.USER_SELECT_NO:
                    {
                        plcIni.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, IniConstData.PLC_COMMAND_CODE, Gripper);
                        plcIni.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, IniConstData.PLC_VALUE_SET, PLCReset);

                        this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, (int)LOADTYPEEnum.UNLOADER);

                        break;
                    }

                case MessageBoxSelectedEnum.USER_SELECT_CANCEL:
                    {
                        break;
                    }

                default:
                    break;
            }
        }

        public void OnSlotNumberCommand()
        {
            MessageBoxSelectedEnum m_Enum = DisplayPromptMessageBox(csPLCMessage, MessageBoxTypeEnum.MESSAGE_TYPE_3, csLoader, csUnloader);

            switch (m_Enum)
            {
                case MessageBoxSelectedEnum.USER_SELECT_YES:
                    {
                        if (Convert.ToInt16(SelectedSlot) > plcIni.GetInteger(IniConstData.LOADER_SECTION_NAME, "MagazineSlot", 10, true))
                        {
                            MessageBoxView msg = new MessageBoxView("Loader Slot cannot exceed " + Convert.ToString(plcIni.GetInteger(IniConstData.LOADER_SECTION_NAME, "MagazineSlot", 10, true)) + " slot!");
                            msg.ShowDialog();
                            return;
                        }

                        plcIni.IniWriteValue(IniConstData.LOADER_SECTION_NAME, IniConstData.PLC_COMMAND_CODE, MagazineSlot);
                        plcIni.IniWriteValue(IniConstData.LOADER_SECTION_NAME, IniConstData.PLC_VALUE_SET, SelectedSlot);

                        this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, (int)LOADTYPEEnum.LOADER);

                        break;
                    }

                case MessageBoxSelectedEnum.USER_SELECT_NO:
                    {
                        if (Convert.ToInt16(SelectedSlot) > plcIni.GetInteger(IniConstData.UNLOADER_SECTION_NAME, "MagazineSlot", 10, true))
                        {
                            MessageBoxView msg = new MessageBoxView("Unloader Slot cannot exceed " + Convert.ToString(plcIni.GetInteger(IniConstData.UNLOADER_SECTION_NAME, "MagazineSlot", 10, true)) + " slot!");
                            msg.ShowDialog();
                            return;
                        }

                        plcIni.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, IniConstData.PLC_COMMAND_CODE, MagazineSlot);
                        plcIni.IniWriteValue(IniConstData.UNLOADER_SECTION_NAME, IniConstData.PLC_VALUE_SET, SelectedSlot);

                        this.machineService.SendPostWinMsgToHandler((int)MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_PLC_SET_DEVICE, (int)LOADTYPEEnum.UNLOADER);

                        break;
                    }

                case MessageBoxSelectedEnum.USER_SELECT_CANCEL:
                    {
                        break;
                    }

                default:
                    break;
            }
        }

        public void OnAutoTransferSetCommand()
        {
            if (RunTimeData.IsLotOpened())
            {
                MessageBoxView messagebox = new MessageBoxView("Lot Not Close!");
                messagebox.ShowDialog();
                return;
            }

            if (m_bTransferSet == false)
            {
                bool bRetry = false;
                string csMessage = "Machine Auto Transfer Without Inspection ?";

                do
                {
                    bRetry = false;
                    bool isConfirm = DisplayConfirmMessageBox(csMessage);
                    if (isConfirm)
                    {
                        if (!m_UserAccountService.IsUserAccountLoginOK())
                            bRetry = true;
                        else
                            SettingAutoTransfer(true);
                    }
                } while (bRetry);
            }
            else
                SettingAutoTransfer(false);
        }

        private bool DisplayConfirmMessageBox(string strmsg, string OKText = "OK", string CancelText = "Cancel")
        {
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(strmsg);
            confirmmessagebox.OKText = OKText;
            confirmmessagebox.CancelText = CancelText;
            confirmmessagebox.ShowDialog();
            return (bool)confirmmessagebox.DialogResult;
        }

        private MessageBoxSelectedEnum DisplayPromptMessageBox(string strmsg, MessageBoxTypeEnum MsgType, string YesText = "Yes", string NoText = "No", string CancelText = "Cancel")
        {
            PromptMessageBoxView promptmessagebox = new PromptMessageBoxView(strmsg, MsgType);
            promptmessagebox.YesText = YesText;
            promptmessagebox.NoText = NoText;
            promptmessagebox.CancelText = CancelText;
            promptmessagebox.ShowDialog();
            return (MessageBoxSelectedEnum)promptmessagebox.UserSelected;
        }

        private void SettingAutoTransfer(bool bTransferSet)
        {
            m_bTransferSet = bTransferSet;
            runtimeIni.IniWriteValue(IniConstData.GANTRY_TABLE_SECTION_NAME, "AutoTransferWithoutVision", bTransferSet ? "Yes" : "No");

            if(bTransferSet == true)
                LGTransferSet = "Machine Auto Transfer Without Inspection";
            else
                LGTransferSet = "Machine Auto Transfer With Inspection";
        }

        private void InitUIElements()
        {
            ObservableCollection<StationDetails> tempPNPArmStationsList = new ObservableCollection<StationDetails>();
            ObservableCollection<StationLabels> tempPNPArmStationsDisplayList = new ObservableCollection<StationLabels>();

            for (int i = 1; i <= 20; i++)
            {
                tempPNPArmStationsList.Add(new StationDetails());
                tempPNPArmStationsDisplayList.Add(new StationLabels
                {
                    LabelString = i.ToString(),
                    LabelBackground = Brushes.White
                });
            }

            pnpStationDetailsList = tempPNPArmStationsList;
            PNPStationDisplayList = tempPNPArmStationsDisplayList;

            LoaderOn = ConveyorOn = UnloaderOn = false;
        }

        public ObservableCollection<StationLabels> PNPStationDisplayList
        {
            get { return GetValue(() => PNPStationDisplayList); }
            set { SetValue(() => PNPStationDisplayList, value); }
        }

        private void AssignEvents()
        {
            eventAggregator.GetEvent<ApplicationClosingEvent>().Subscribe(OnApplicationClosing, ThreadOption.UIThread);
            eventAggregator.GetEvent<RecipeLoadedEvent>().Subscribe(OnLoadedRecipe, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatusUpdate, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachinePNPOnFullStepEvent>().Subscribe(OnPNPFullStep, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachinePNPOnVisionInspectionDoneEvent>().Subscribe(OnPNPVisInspectDone, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineTrackHandlerEvent>().Subscribe(TrackStripHandling, ThreadOption.UIThread);
            eventAggregator.GetEvent<InitParametersEvent>().Subscribe(OnInitParameters, ThreadOption.UIThread);
        }

        private void OnApplicationClosing(bool input)
        {
            cts.Cancel();
        }

        private void OnLoadedRecipe(Tuple<string, string> loadedRecipeNamePackName)
        {
            var loadedRecipe = (RecipeData)recipeHandler.GetRecipeData();
            if (loadedRecipe != null)
            {
                IsLoaderUnloader = (loadedRecipe.WaferLoading == "Loader-Unloader" ? true : false)
                    && !pnpconfig.isEnable(nsPnPStnConfig.ePnPStn.e3D);

                m_StationLedOnOffDictionary = new Dictionary<string, StationOnOffLed>();

                m_StationLedOnOffDictionary.Add(
                        "Loader",
                        new StationOnOffLed 
                        { 
                            DisplayName = "Loader", 
                            IsOn = LoaderOn
                        }
                );

                m_StationLedOnOffDictionary.Add(
                        "Conveyor",
                        new StationOnOffLed
                        {
                            DisplayName = "Conveyor",
                            IsOn = ConveyorOn
                        }
                );

                m_StationLedOnOffDictionary.Add(
                        "Unloader",
                        new StationOnOffLed
                        {
                            DisplayName = "Unloader",
                            IsOn = UnloaderOn
                        }
                );

                StationLedOnOffDictionary = m_StationLedOnOffDictionary;
            }
        }

        private void TrackStripHandling(Tuple<string, bool> m_lStrip)
        {
            m_StationLedOnOffDictionary[m_lStrip.Item1].IsOn = m_lStrip.Item2;

            if (m_lStrip.Item1 == "Loader")
                LoaderOn = m_lStrip.Item2;
            else if (m_lStrip.Item1 == "Conveyor")
                ConveyorOn = m_lStrip.Item2;
            else if (m_lStrip.Item1 == "Unloader")
                UnloaderOn = m_lStrip.Item2;
        }

        private ObservableCollection<ListViewIte> InitNewListViewItem()
        {
            ObservableCollection<ListViewIte> temp = new ObservableCollection<ListViewIte> 
            { 
                new ListViewIte 
                {
                    Name = "Pass",
                    Count = 0,
                },

                new ListViewIte 
                {
                    Name = "Fail",
                    Count = 0,
                }
            };

            return temp;
        }

        public Dictionary<string, StationOnOffLed> StationLedOnOffDictionary
        {
            get { return GetValue(() => StationLedOnOffDictionary); }
            set { SetValue(() => StationLedOnOffDictionary, value); }
        }

        private void OnRunModeStatusUpdate(RunModeEnum runmode)
        {
            IsMachineRunning = runmode == RunModeEnum.MCRUNNING ? true : false;
            if (runmode == RunModeEnum.MCSTOPRUN)
            {
                ReadPNPLabelStringData();
            }
        }

        private void OnInitParameters(int a)
        {
            IsTransferSetEnable = configIni.GetBool(IniConstData.GANTRY_TABLE_SECTION_NAME, " Enable AutoTransferWithoutVision", "0", true);
        }

        public bool IsMachineRunning
        {
            get { return GetValue(() => IsMachineRunning); }
            set { SetValue(() => IsMachineRunning, value); }
        }

        private void ReadPNPLabelStringData()
        {
            int TotalDoubleLength = (int)nsLotSPC.eSpcDbl.MAX_SPC_DBL_ITEM;
            int dblSize = sizeof(double);
            int dblBlockOffset = TotalDoubleLength * dblSize;

            m_PNPLoadBufferProperty = sharedMemService.GetIntBuffer((int)nsLotSPC.eSpcLng.ULT_PNP_STN_MEM_BASE01, 200);
        }

        private byte[] m_PNPLoadBufferProperty
        {
            get
            {
                return m_PNPLoadBuffer;
            }
            set
            {
                m_PNPLoadBuffer = value;
                UpdatePNPCircleLabelData(m_PNPLoadBuffer);
            }
        }

        private void UpdatePNPCircleLabelData(byte[] byteSource)
        {
            using (FbHelper<INFO> PNPINFOFbHelper = new FbHelper<INFO>("PNPINFO2"))
            {
                var obj = PNPINFOFbHelper.DeserializeDataFromMemory(byteSource);
                if (!obj.Equals(default(INFO)))
                {
                    for (int i = 0; i < pnpStationDetailsList.Count; i++)
                    {
                        StationDetails convertedobj = PNPINFOFbHelper.ConvertSinglePropertyFromFbByName<stStnInfo?, StationDetails>(obj.Turret(i), new string[] { "PickDie" });
                        if (convertedobj != null)
                            pnpStationDetailsList[i] = convertedobj;
                    }
                }
            }

            for (int i = 0; i < PNPStationDisplayList.Count; i++)
            {

                PNPStationDisplayList[i].LabelString = ((pnpStationDetailsList[i].PickDieHead)).ToString();
                if (pnpStationDetailsList[i].PickDieExist == 1)
                {
                    //80 = "P"
                    PNPStationDisplayList[i].LabelBackground = pnpStationDetailsList[i].PickDieResult == 80 ? Brushes.LimeGreen : Brushes.Red;
                }
                else
                {
                    PNPStationDisplayList[i].LabelBackground = Brushes.Yellow;
                }
            }
        }

        private void OnPNPFullStep(bool input)
        {
            IsPNPFullStep = true;
            PNPRotateAngle -= 18;
            if (PNPRotateAngle == -360)
                PNPRotateAngle = 0;

            ReadPNPLabelStringData();
        }

        public bool IsPNPFullStep
        {
            get { return GetValue(() => IsPNPFullStep); }
            set { SetValue(() => IsPNPFullStep, value); }
        }

        public double PNPRotateAngle
        {
            get { return GetValue(() => PNPRotateAngle); }
            set { SetValue(() => PNPRotateAngle, value); }
        }

        private void OnPNPVisInspectDone(bool input)
        {
            ReadPNPLabelStringData();
        }
    }

    public class StationLabels : ViewModelBase
    {
        public string LabelString
        {
            get { return (GetValue(() => LabelString)); }
            set { SetValue(() => LabelString, value); }
        }

        public Brush LabelBackground
        {
            get { return (GetValue(() => LabelBackground)); }
            set { SetValue(() => LabelBackground, value); }
        }
    }

    public class StationOnOffLed : ViewModelBase
    {
        public bool IsOn
        {
            get { return (GetValue(() => IsOn)); }
            set { SetValue(() => IsOn, value); }
        }

        public string DisplayName
        {
            get { return (GetValue(() => DisplayName)); }
            set { SetValue(() => DisplayName, value); }
        }
    }

    public class ListViewIte : ViewModelBase
    {
        public string Name
        {
            get { return (GetValue(() => Name)); }
            set { SetValue(() => Name, value); }
        }

        public int Count
        {
            get { return (GetValue(() => Count)); }
            set { SetValue(() => Count, value); }
        }
    }
}

