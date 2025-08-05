// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SetupCommSocketViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The Setup Comm socket View Model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.SetupComm.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Views;
    using MitLib.Utility.SerialPorts;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.IO.Ports;
    using System.Linq;
    using System.Text;
    using System.Windows.Input;

    /// <summary>
    ///
    /// </summary>
    [Export]
    public class SetupCommPortViewModel : ViewModelBase
    {
        #region Fields

        public event EventHandler<SerialDataEventArgs> NewSerialDataRecieved;

        public SerialPort _serialPort;
        private SerialPortManager _spManager;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SetupCommPortViewModel"/> class.
        /// </summary>

        [ImportingConstructor]
        public SetupCommPortViewModel()
        {
            this.CmdOpen = new DelegateCommand(this.OnOpen);
            this.CmdClose = new DelegateCommand(this.OnClose);
            this.CmdSend = new DelegateCommand(this.OnSend);

            UserInitialization();

            UpdateCommPortName();
            UpdateBaudRate();
            UpdateDataBits();
            UpdateParity();
            UpdateStopits();
            UpdateFlowControl();

            SendMessage = "Test Message";
            MessageString = "No Message Received!";
            CommStatus = "Not Connected";
            IsConnected = false;
        }

        ~SetupCommPortViewModel()
        {
            if (_spManager != null)
            {
                _spManager.Dispose();
            }
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// Gets or sets the CmdOpen command.
        /// </summary>
        public ICommand CmdOpen { get; set; }

        /// <summary>
        /// Gets or sets the CmdClose command.
        /// </summary>
        public ICommand CmdClose { get; set; }

        /// <summary>
        /// Gets or sets the CmdSend command.
        /// </summary>
        public ICommand CmdSend { get; set; }

        /// <summary>
        ///     Gets or sets the baud rate List.
        /// </summary>
        public ObservableCollection<int> BaudRateList
        {
            get { return this.GetValue(() => this.BaudRateList); }

            set
            {
                this.SetValue(() => this.BaudRateList, value);
            }
        }

        /// <summary>
        ///     Gets or sets the Baud Rate.
        /// </summary>
        public int BaudRate
        {
            get { return this.GetValue(() => this.BaudRate); }

            set
            {
                this.SetValue(() => this.BaudRate, value);
                _spManager.CurrentSerialSettings.BaudRate = value;
            }
        }

        /// <summary>
        ///     Gets or sets the DataBitsList.
        /// </summary>
        public ObservableCollection<int> DataBitsList
        {
            get { return this.GetValue(() => this.DataBitsList); }

            set
            {
                this.SetValue(() => this.DataBitsList, value);
            }
        }

        /// <summary>
        ///     Gets or sets the DataBits.
        /// </summary>
        public int DataBits
        {
            get { return this.GetValue(() => this.DataBits); }

            set
            {
                this.SetValue(() => this.DataBits, value);
                _spManager.CurrentSerialSettings.DataBits = DataBits;
            }
        }

        /// <summary>
        ///     Gets or sets the ParityList.
        /// </summary>
        public ObservableCollection<string> ParityList
        {
            get { return this.GetValue(() => this.ParityList); }

            set
            {
                this.SetValue(() => this.ParityList, value);
            }
        }

        /// <summary>
        ///     Gets or sets the Parity.
        /// </summary>
        public string parity
        {
            get { return this.GetValue(() => this.parity); }

            set
            {
                this.SetValue(() => this.parity, value);
                if (value != "")
                {
                    _spManager.CurrentSerialSettings.Parity = GetParity(value);
                }
            }
        }

        /// <summary>
        ///     Gets or sets the StopBitsList.
        /// </summary>
        public ObservableCollection<string> StopBitsList
        {
            get { return this.GetValue(() => this.StopBitsList); }

            set
            {
                this.SetValue(() => this.StopBitsList, value);
            }
        }

        /// <summary>
        ///     Gets or sets the StopBits.
        /// </summary>
        public string stopbits
        {
            get { return this.GetValue(() => this.stopbits); }

            set
            {
                this.SetValue(() => this.stopbits, value);
                if (value != "")
                {
                    _spManager.CurrentSerialSettings.StopBits = GetStopBit(value);
                }
            }
        }

        /// <summary>
        ///     Gets or sets the FlowControlList.
        /// </summary>
        public ObservableCollection<string> FlowControlList
        {
            get { return this.GetValue(() => this.FlowControlList); }

            set
            {
                this.SetValue(() => this.FlowControlList, value);
            }
        }

        /// <summary>
        ///     Gets or sets the FlowControl.
        /// </summary>
        public string FlowControl
        {
            get { return this.GetValue(() => this.FlowControl); }

            set
            {
                this.SetValue(() => this.FlowControl, value);
            }
        }

        /// <summary>
        ///     Gets or sets the CommPortList.
        /// </summary>
        public ObservableCollection<string> CommPortList
        {
            get { return this.GetValue(() => this.CommPortList); }

            set
            {
                this.SetValue(() => this.CommPortList, value);
            }
        }

        // <summary>
        ///     Gets or sets the comport.
        /// </summary>
        public string comport
        {
            get { return this.GetValue(() => this.comport); }

            set
            {
                this.SetValue(() => this.comport, value);
                if (value != "")
                {
                    _spManager.CurrentSerialSettings.PortName = value;
                }
            }
        }

        // <summary>
        ///     Gets or sets the SendMessage.
        /// </summary>
        public string SendMessage
        {
            get { return this.GetValue(() => this.SendMessage); }

            set
            {
                this.SetValue(() => this.SendMessage, value);
            }
        }

        // <summary>
        ///     Gets or sets the IsConnected.
        /// </summary>
        public bool IsConnected
        {
            get { return this.GetValue(() => this.IsConnected); }

            set
            {
                this.SetValue(() => this.IsConnected, value);
                Isenabled = !value;
            }
        }

        // <summary>
        ///     Gets or sets the IsConnected.
        /// </summary>
        public bool Isenabled
        {
            get { return this.GetValue(() => this.Isenabled); }

            set
            {
                this.SetValue(() => this.Isenabled, value);
            }
        }

        // <summary>
        ///     Gets or sets the MessageString.
        /// </summary>
        public string MessageString
        {
            get { return this.GetValue(() => this.MessageString); }

            set
            {
                this.SetValue(() => this.MessageString, value);
            }
        }

        // <summary>
        ///     Gets or sets the CommStatus.
        /// </summary>
        public string CommStatus
        {
            get { return this.GetValue(() => this.CommStatus); }

            set
            {
                this.SetValue(() => this.CommStatus, value);
            }
        }

        #endregion Public Properties

        #region Public Methods

        public void UpdateCommPortName()
        {
            List<string> dlist = new List<string>();
            foreach (string item in System.IO.Ports.SerialPort.GetPortNames())
            {
                //store the each retrieved available prot names into the Listbox...
                dlist.Add(item);
            }

            this.CommPortList = new ObservableCollection<string>(dlist);
            if (CommPortList.Count > 0)
            {
                comport = CommPortList[0];
            }
        }

        public void UpdateBaudRate()
        {
            this.BaudRateList = new ObservableCollection<int> { 4800, 9600, 14400, 19200, 38400, 56000, 57600, 115200, 128000, 256000 };
            if (this.BaudRateList.Count != 0)
            {
                BaudRate = this.BaudRateList[1];
            }
        }

        public void UpdateDataBits()
        {
            this.DataBitsList = new ObservableCollection<int> { 8, 7, 6, 5 };
            if (this.DataBitsList.Count > 0)
            {
                DataBits = this.DataBitsList[0];
            }
        }

        public void UpdateParity()
        {
            this.ParityList = new ObservableCollection<string> { "Even", "Odd", "None", "Mark", "Space" };
            if (this.ParityList.Count != 0)
            {
                parity = this.ParityList[1];
            }
        }

        public void UpdateStopits()
        {
            this.StopBitsList = new ObservableCollection<string> { "1", "1.5", "2", "None" };
            if (this.StopBitsList.Count > 0)
            {
                stopbits = this.StopBitsList[0];
            }
        }

        public void UpdateFlowControl()
        {
            this.FlowControlList = new ObservableCollection<string> { "None", "Xon/Xoff", "Hardware" };
            if (this.FlowControlList.Count > 0)
            {
                FlowControl = this.FlowControlList[0];
            }
        }

        /// <summary>
        /// OnOpen
        /// </summary>
        public void OnOpen()
        {
            if (comport == "" || comport == null)
            {
                MessageBoxView messagebox = new MessageBoxView("Please select comm port!");
                messagebox.ShowDialog();
                return;
            }
            Parity paritydata = GetParity(parity);
            StopBits stopbitdata = GetStopBit(stopbits);
            if (_spManager.StartListening())
            {
                CommStatus = "Connected";
                IsConnected = true;
            }
            else
            {
                CommStatus = "Not Connected";
                IsConnected = false;
                string msg = String.Format("Fail to connect to comm port[{0}]!", comport);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
            }
            /* _serialPort = new SerialPort(comport, BaudRate, paritydata, DataBits, stopbitdata)
             {
                 WriteTimeout = 500,
                 ReadTimeout = 500,
                 Handshake = Handshake.None
             };
             _serialPort.DataReceived += new SerialDataReceivedEventHandler(_serialPort_DataReceived);

             _serialPort.Open();
             _serialPort.DtrEnable = true;
             _serialPort.RtsEnable = true;
             if (_serialPort.IsOpen)
             {
                 CommStatus = "Connected";
                 IsConnected = true;
             }
             else
             {
                 CommStatus = "Not Connected";
                 IsConnected = false;
             }*/
        }

        /// <summary>
        /// OnClose
        /// </summary>
        public void OnClose()
        {
            /* if (_serialPort.IsOpen)
             {
                 _serialPort.Close();
                 CommStatus = "Not Connected";
             }*/
            _spManager.StopListening();
            CommStatus = "Not Connected";
            IsConnected = false;
        }

        /// <summary>
        /// OnSend
        /// </summary>
        public void OnSend()
        {
            /* Byte[] buffer = Encoding.ASCII.GetBytes(SendMessage);
             _serialPort.RtsEnable = false;
             _serialPort.Write(buffer, 0, buffer.Length);
             _serialPort.RtsEnable = true;

             Thread.Sleep(1);*/
            _spManager.Send(SendMessage);
        }

        /// <summary>
        /// GetParity
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public Parity GetParity(string str)
        {
            Parity parity = new Parity();
            if (str == "Even")
            {
                parity = Parity.Even;
            }
            else if (str == "Odd")
            {
                parity = Parity.Odd;
            }
            else if (str == "None")
            {
                parity = Parity.None;
            }
            else if (str == "Mark")
            {
                parity = Parity.Mark;
            }
            else// if (str == "Space")
            {
                parity = Parity.Space;
            }
            return parity;
        }

        /// <summary>
        /// GetStopBit
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public StopBits GetStopBit(string data)
        {
            StopBits stopbit = new StopBits();
            if (data == "1")
            {
                stopbit = StopBits.One;
            }
            else if (data == "1.5")
            {
                stopbit = StopBits.OnePointFive;
            }
            else if (data == "2")
            {
                stopbit = StopBits.Two;
            }
            else
            {
                stopbit = StopBits.None;
            }

            return stopbit;
        }

        private void UserInitialization()
        {
            _spManager = new SerialPortManager();
            // SerialSettings mySerialSettings = _spManager.CurrentSerialSettings;
            _spManager.NewSerialDataRecieved += new EventHandler<SerialDataEventArgs>(_spManager_NewSerialDataRecieved);
        }

        private void _spManager_NewSerialDataRecieved(object sender, SerialDataEventArgs e)
        {
            // This application is connected to a GPS sending ASCCI characters, so data is converted to text
            MessageString = "";
            MessageString = Encoding.ASCII.GetString(e.Data);
        }

        #endregion Public Methods
    }
}