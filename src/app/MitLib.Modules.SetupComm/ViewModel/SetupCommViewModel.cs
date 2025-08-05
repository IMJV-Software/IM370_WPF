// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SetupCommViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The Setup Comm View Model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.SetupComm.ViewModels
{
    using Infrastructure.IniFile;
    using Infrastructure.SharedMem.Data;
    using InfrastructureModules.Events;
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Views;
    using MITUserAccounts;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.IO.Ports;
    using System.Windows.Input;
    using Utility.IniFiles;

    /// <summary>
    /// Defines the <see cref="SetupCommViewModel" />
    /// </summary>
    [Export]
    public class SetupCommViewModel : ViewModelBase, IActiveAware
    {
        #region Fields & Constant

        #region Private Fields

        /// <summary>
        ///     The _service.
        /// </summary>
        private readonly IMachineDataService<SubSecurityLevelDto> m_subSecurityLevelService;

        private readonly IMachineService m_machineService;

        private List<SubSecurityLevelDto> m_subSecurityList = new List<SubSecurityLevelDto>();

        private bool m_active;

        private IEventAggregator m_eventAggregator;

        private IniFile m_runiniFile = new IniFile(IniConstData.RUNTIME_INI);

        #endregion Private Fields

        #endregion Fields & Constant

        #region Constructor & Destructor

        /// <summary>
        /// Initializes a new instance of the <see cref="SetupCommViewModel"/> class.
        /// </summary>
        [ImportingConstructor]
        public SetupCommViewModel(IEventAggregator _eventAggregator, IMachineDataService<SubSecurityLevelDto> _subsecurityservice, IMachineService _machineService)
        {
            // for Secsurity Level
            m_subSecurityLevelService = _subsecurityservice;
            m_eventAggregator = _eventAggregator;
            m_machineService = _machineService;
            m_eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            m_eventAggregator.GetEvent<MMFLotSPCStatusEvent>().Subscribe(OnLotSPCStatusUpdate, ThreadOption.UIThread, false, x => IsActive);
            m_eventAggregator.GetEvent<MaintenanceMessageDisplayEvent>().Subscribe(OnMaintenanceMessage, ThreadOption.UIThread, false, x => IsActive);
            isaccessright = true;

            //set maintenance mode
            CmdLoad = new DelegateCommand(OnLoad);
            CmdUnload = new DelegateCommand(OnUnload);

            //send message through comm port
            CmdOpenCom = new DelegateCommand(OnOpenCommPort);
            CmdCloseCom = new DelegateCommand(OnCloseCommPort);
            CmdComSend = new DelegateCommand(OnCommPortSendMessage);

            //send message through tcp/ip
            CmdConnectTCP = new DelegateCommand(OnConnectTCP);
            CmdDisconnectTCP = new DelegateCommand(OnDisconnectTCP);
            CmdSendPacket = new DelegateCommand(OnSendPacket);

            //init controls value
            UpdateCommPortSetting();
            PortNumber = 700;
            IPAddress = "127.0.0.1";

            SendMessage = "Test Message";
            ReceivedMessage = "No Message Received!";
            MaintenanceMessage = "";
        }

        #endregion Constructor & Destructor

        #region Public Properties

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

        /// <summary>
        /// User access right
        /// </summary>
        public bool isaccessright
        {
            get { return GetValue(() => isaccessright); }
            set { SetValue(() => isaccessright, value); }
        }

        /// <summary>
        ///     Gets the header info.
        /// </summary>
        public string HeaderInfo
        {
            get { return SubSecurityLevelPage.COMM_Test; }
        }

        public ObservableCollection<string> CommPortCollection
        {
            get { return GetValue(() => CommPortCollection); }
            set { SetValue(() => CommPortCollection, value); }
        }

        public ObservableCollection<int> BaudRateCollection
        {
            get { return GetValue(() => BaudRateCollection); }
            set { SetValue(() => BaudRateCollection, value); }
        }

        public ObservableCollection<int> DataBitsCollection
        {
            get { return GetValue(() => DataBitsCollection); }
            set { SetValue(() => DataBitsCollection, value); }
        }

        public ObservableCollection<string> ParityCollection
        {
            get { return GetValue(() => ParityCollection); }
            set { SetValue(() => ParityCollection, value); }
        }

        public ObservableCollection<string> StopBitsCollection
        {
            get { return GetValue(() => StopBitsCollection); }
            set { SetValue(() => StopBitsCollection, value); }
        }

        public ObservableCollection<string> FlowControlCollection
        {
            get { return GetValue(() => FlowControlCollection); }
            set { SetValue(() => FlowControlCollection, value); }
        }

        public string SelectedCommPort
        {
            get { return GetValue(() => SelectedCommPort); }
            set { SetValue(() => SelectedCommPort, value); }
        }

        public string SelectedParity
        {
            get { return GetValue(() => SelectedParity); }
            set { SetValue(() => SelectedParity, value); }
        }

        public int SelectedBaudRate
        {
            get { return GetValue(() => SelectedBaudRate); }
            set { SetValue(() => SelectedBaudRate, value); }
        }

        public int SelectedDataBits
        {
            get { return GetValue(() => SelectedDataBits); }
            set { SetValue(() => SelectedDataBits, value); }
        }

        public string SelectedStopBits
        {
            get { return GetValue(() => SelectedStopBits); }
            set { SetValue(() => SelectedStopBits, value); }
        }

        public string SelectedFlowControl
        {
            get { return GetValue(() => SelectedFlowControl); }
            set { SetValue(() => SelectedFlowControl, value); }
        }

        //public bool IsOpen//COMTEST TODO set button enable status based on open/close status
        //{
        //    get { return GetValue(() => IsOpen); }
        //    set { SetValue(() => IsOpen, value); }
        //}
        public bool IsConnected
        {
            get { return GetValue(() => IsConnected); }
            set { SetValue(() => IsConnected, value); }
        }

        public string IPAddress
        {
            get { return GetValue(() => IPAddress); }
            set { SetValue(() => IPAddress, value); }
        }

        public int PortNumber
        {
            get { return GetValue(() => PortNumber); }
            set { SetValue(() => PortNumber, value); }
        }

        public string SendMessage
        {
            get { return GetValue(() => SendMessage); }
            set { SetValue(() => SendMessage, value); }
        }

        public string ReceivedMessage
        {
            get { return GetValue(() => ReceivedMessage); }
            set { SetValue(() => ReceivedMessage, value); }
        }

        public string MaintenanceMessage
        {
            get { return GetValue(() => MaintenanceMessage); }
            set { SetValue(() => MaintenanceMessage, value); }
        }

        public ICommand CmdOpenCom { get; set; }

        public ICommand CmdCloseCom { get; set; }

        public ICommand CmdComSend { get; set; }

        public ICommand CmdConnectTCP { get; set; }

        public ICommand CmdDisconnectTCP { get; set; }

        public ICommand CmdSendPacket { get; set; }

        public ICommand CmdLoad { get; set; }

        public ICommand CmdUnload { get; set; }

        #endregion Public Properties

        #region Private Methods

        /// <summary>
        /// The OnSendPacket
        /// </summary>
        private void OnSendPacket()
        {
            if (SendMessage == "")
            {
                ShowMessageBox("Please key in text to send!");
                return;
            }
            //reset comm test reply msg before get new reply msg
            m_runiniFile.IniWriteValue("Comm Test", "Msg", "");
            SendTCPCommandToHandler(CommandString.CMD_TCP_SEND, SendMessage);
        }

        /// <summary>
        /// The OnDisconnectTCP
        /// </summary>
        private void OnDisconnectTCP()
        {
            SendTCPCommandToHandler(CommandString.CMD_TCP_DISCONNECT);
        }

        /// <summary>
        /// The OnConnectTCP
        /// </summary>
        private void OnConnectTCP()
        {
            if (IPAddress == "")
            {
                ShowMessageBox("Please key in IP Address!");
                return;
            }
            if (PortNumber == 0)
            {
                ShowMessageBox("Please key in Port Number!");
                return;
            }
            SendTCPCommandToHandler(CommandString.CMD_TCP_CONNECT);
        }

        /// <summary>
        /// The ShowMessageBox
        /// </summary>
        /// <param name="msg">The msg<see cref="string"/></param>
        private void ShowMessageBox(string msg)
        {
            MessageBoxView msgBox = new MessageBoxView(msg);
            msgBox.ShowDialog();
        }

        /// <summary>
        /// The SendTCPCommandToHandler
        /// </summary>
        /// <param name="cmd">The cmd<see cref="string"/></param>
        /// <param name="msg">The msg<see cref="string"/></param>
        private void SendTCPCommandToHandler(string cmd, string msg = "0")
        {
            //================================================================
            //TCP,<cmd>,<ip address>,<port>,<msg>
            //TCP,CONNECT,192.168.0.1,700,0
            //TCP,DISCONNECT,192.168.0.1,700,0
            //TCP,SEND,192.168.0.1,700,Hello
            //================================================================

            string cmdMsg = String.Format("{0},{1},{2},{3},{4}", CommandString.CMD_TCP,
                                                                            cmd,
                                                                            IPAddress,
                                                                            PortNumber,
                                                                            msg
                                                                            );
            m_machineService.SendCommand(cmdMsg);
        }

        /// <summary>
        /// The OnMaintenanceMessage
        /// </summary>
        /// <param name="msg">The msg<see cref="string"/></param>
        private void OnMaintenanceMessage(string msg)
        {
            MaintenanceMessage = (msg != "") ? String.Format(MaintenanceMessage + Environment.NewLine + msg) : "";
        }

        /// <summary>
        /// The OnLotSPCStatusUpdate
        /// </summary>
        /// <param name="obj">The obj<see cref="LotSPCStatus"/></param>
        private void OnLotSPCStatusUpdate(LotSPCStatus obj)
        {
            ReceivedMessage = m_runiniFile.GetString("Comm Test", "Msg", "");
        }

        /// <summary>
        /// The OnCommPortSendMessage
        /// </summary>
        private void OnCommPortSendMessage()
        {
            if (SendMessage == "")
            {
                ShowMessageBox("Please key in text to send!");
                return;
            }
            //reset comm test reply msg before get new reply msg
            m_runiniFile.IniWriteValue("Comm Test", "Msg", "");

            SendCOMCommandToHandler(CommandString.CMD_COM_SEND, SendMessage);
        }

        /// <summary>
        /// The OnCloseCommPort
        /// </summary>
        private void OnCloseCommPort()
        {
            SendCOMCommandToHandler(CommandString.CMD_COM_CLOSE);
        }

        /// <summary>
        /// The OnOpenCommPort
        /// </summary>
        private void OnOpenCommPort()
        {
            if (string.IsNullOrEmpty(SelectedCommPort))
            {
                MessageBoxView msgBox = new MessageBoxView("Please select comm port!");
                msgBox.ShowDialog();
                return;
            }
            SendCOMCommandToHandler(CommandString.CMD_COM_OPEN);
        }

        /// <summary>
        /// The OnUnload
        /// </summary>
        private void OnUnload()
        {
            m_machineService.SendString(StringMessageConstData.MC_MAINTENANCEMODE_RESET);
        }

        /// <summary>
        /// The OnLoad
        /// </summary>
        private void OnLoad()
        {
            if (IsActive)
            {
                ResetMessage();
                m_machineService.SendString(StringMessageConstData.MC_MAINTENANCEMODE);
            }
        }

        /// <summary>
        /// The ResetMessage
        /// </summary>
        private void ResetMessage()
        {
            //reset runtime reply message when reload the page
            m_runiniFile.IniWriteValue("Comm Test", "Msg", "");
            ReceivedMessage = "";
            MaintenanceMessage = "";
        }

        /// <summary>
        /// User Log In change trigger event
        /// </summary>
        /// <param name="Datalist">The Datalist<see cref="Tuple{User, List{SubSecurityLevelDto}, List{SecurityLevelDto}}"/></param>
        private void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;
            m_subSecurityList = Datalist.Item2;
            int i = m_subSecurityList.FindIndex(x => x.SubPageName == SubSecurityLevelPage.COMM_Test);
            if (i < 0) return;

            if ((int)user.m_nAccountType < (int)m_subSecurityList[i].SecurityLevel)
            {
                isaccessright = false;
            }
            else
            {
                isaccessright = true;
            }
        }

        /// <summary>
        /// The UpdateCommPortSetting
        /// </summary>
        private void UpdateCommPortSetting()
        {
            //Comm port name
            List<string> nameList = new List<string>(SerialPort.GetPortNames());
            CommPortCollection = new ObservableCollection<string>(nameList);
            SelectedCommPort = (CommPortCollection.Count > 0) ? CommPortCollection[0] : string.Empty;

            //Baud rate
            BaudRateCollection = new ObservableCollection<int> { 4800, 9600, 14400, 19200, 38400, 56000, 57600, 115200, 128000, 256000 };
            SelectedBaudRate = BaudRateCollection[1];//common baud rate for simple stuff where speed isn't critical

            //Data bits
            DataBitsCollection = new ObservableCollection<int> { 8, 7, 6, 5 };
            SelectedDataBits = DataBitsCollection[0];

            //Parity
            ParityCollection = new ObservableCollection<string>
                    {
                        Enum.GetName(typeof(Parity),Parity.Even),
                        Enum.GetName(typeof(Parity),Parity.Odd),
                        Enum.GetName(typeof(Parity),Parity.None),
                        Enum.GetName(typeof(Parity),Parity.Mark),
                        Enum.GetName(typeof(Parity),Parity.Space)
                    };
            SelectedParity = Enum.GetName(typeof(Parity), Parity.Odd);

            //StopBits
            StopBitsCollection = new ObservableCollection<string> { "1.0", "1.5", "2.0", "0" };
            SelectedStopBits = StopBitsCollection[0];

            //Flow control
            FlowControlCollection = new ObservableCollection<string> { "None", "Xon/Xoff", "Hardware" };
            SelectedFlowControl = FlowControlCollection[0];
        }

        /// <summary>
        /// The SendCOMCommandToHandler
        /// </summary>
        /// <param name="cmd">The cmd<see cref="string"/></param>
        /// <param name="message">The message<see cref="string"/></param>
        private void SendCOMCommandToHandler(string cmd, string message = "0")
        {
            //================================================================
            //COM,<cmd>,<Port>,<Baud>,<Bit>,<Parity>,<StopBit>,<FlowCtrl>,<Msg>
            //COM,OPEN,COM2,9600,8,None,2,RTSCTS,0
            //COM,CLOSE,COM2,9600,8,None,2,RTSCTS,0
            //COM,SEND,COM2,9600,8,None,2,RTSCTS,Hello
            //================================================================

            string cmdMsg
                = String.Format("{0},{1},{2},{3},{4},{5},{6},{7},{8}",
                CommandString.CMD_COM,
                cmd,
                SelectedCommPort,
                SelectedBaudRate,
                SelectedDataBits,
                SelectedParity,
                SelectedStopBits,
                SelectedFlowControl,
                message);

            m_machineService.SendCommand(cmdMsg);
        }

        #endregion Private Methods

        #region Events & Delegates

        public event EventHandler IsActiveChanged;

        #endregion Events & Delegates
    }
}