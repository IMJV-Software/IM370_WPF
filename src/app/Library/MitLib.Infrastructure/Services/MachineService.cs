namespace MitLib.Infrastructure.Services
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.Models;
    using MitLib.Infrastructure.Views;
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.Composition;
    using System.Diagnostics;
    using System.IO;
    using System.Net;
    using System.Net.Sockets;
    using System.Threading;
    using MitLib.Infrastructure.IniFile;
    using System.Linq;

    [Export(typeof(IMachineService))]
    public class MachineService : IMachineService
    {
        #region Constants

        public bool isDebugMode;
        private const int ServerPort = 7468;

        // Starts  Application in Application_wpf directory if available
        public const string PRJBD_EXE = "D:\\Machine\\Application\\PrjBD.exe";

        public const string PRJ_EXE = "D:\\Machine\\Application\\Prj.exe";

        public const string MAP_VIEWER_EXE = "D:\\Machine\\Application\\MITViewer.exe";

        public string BAT_FILE_NAME = @"D:\Machine\Application\MapViewer.bat";

        private readonly IBackupSystemService bksystemservice;

        private Stack<Process> _startedProcesses = new Stack<Process>();

        #endregion Constants

        #region Fields
        private List<ModuleDto> modulelist = new List<ModuleDto>();

        private RunModeEnum RunMode = RunModeEnum.MCIDLE;

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator EventAggregator { get; set; }

        private IConnectableStreamProvider StreamProvider { get; set; }

        private readonly CancellationTokenSource cts = new CancellationTokenSource();

        /// <summary>
        ///     The message queue.
        /// </summary>
        private readonly BlockingCollection<MachineMessage> messageQueue;

        /// <summary>
        ///     The MachineServer will keep processing message until endWork is true.
        /// </summary>
        private bool endWork;

        /// <summary>
        ///     The worker thread.
        /// </summary>
        private Thread workerThread;

        private string MessageString = "";

        private double YPos = 0.0;

        private double XPos = 0.0;

        private double ThetaPos = 0.0;

        #endregion Fields

        [ImportingConstructor]
        public MachineService(IEventAggregator eventAggregator, IConnectableStreamProvider streamProvider,
            IBackupSystemService _bksystemservice,
            IMachineDataService<ModuleDto> _moduleservice)
        {
            var mQ               = new ConcurrentQueue<MachineMessage>();
            this.messageQueue    = new BlockingCollection<MachineMessage>(mQ);
            this.EventAggregator = eventAggregator;
            this.StreamProvider  = streamProvider;
            this.bksystemservice = _bksystemservice;

            var mlist  = _moduleservice.FindAll();
            modulelist =  mlist.OrderBy(ModuleDto => ModuleDto.Id).ToList();

            this.EventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            this.EventAggregator.GetEvent<MMFMotorStatusEvent>().Subscribe(this.OnMotorStatusUpdate, ThreadOption.UIThread);
            this.EventAggregator.GetEvent<MaintenanceMessageDisplayEvent>().Subscribe(this.OnMaintenanceMessage, ThreadOption.UIThread);
            this.EventAggregator.GetEvent<InitializationDoneEvent>().Subscribe(OnInitializationDone, ThreadOption.UIThread);

            StartBackupSystem();

            this.MapViewerAppStart();
            this.CtrlAppStart();
        }

        ~MachineService()
        {
            this.Stop();
        }

        #region Public Properties

        /// <summary>
        ///     Gets a value indicating whether is connected.
        /// </summary>
        public bool IsConnected
        {
            get
            {
                return this.StreamProvider.IsConnected;
            }
        }

        #endregion Public Properties

        #region public Message process Methods

        /// <summary>
        ///     The send command.
        /// </summary>
        /// <param name="command">
        ///     The command.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public bool SendCommand(string command)
        {
            //return this.SendMessage(new CommandMachineMessage(command));
            string msg = String.Empty;
            bool bsuccess = this.SendMessage(new CommandMachineMessage(command));
            if (bsuccess)
            {
                // trigger to prompt progress display
                this.EventAggregator.GetEvent<MachineControlMessageDisplayEvent>().Publish(command);
            }
            else
            {
                msg = String.Format("Fail to send command message [{0}] to Handler.Please check handler application is running.!!!", command);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
            }

            this.Log().DebugFormat("GUI To Handler: {0}", command);

            return bsuccess;
        }

        /// <summary>
        /// Send string message
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public bool SendString(string command)
        {
           // return this.SendMessage(new StringMachineMessage(command));
            bool bResult = false;
            this.Log().DebugFormat("GUI To Handler(SendString): {0}", command);
            bResult = this.SendMessage(new StringMachineMessage(command));
            if (bResult)
            {
                if (String.Compare(command, StringMessageConstData.MC_MAINTENANCEMODE, ignoreCase: true) == 0)
                {
                    this.EventAggregator.GetEvent<MachineMaintenanceModeEvent>().Publish(true);
                }
                else if (String.Compare(command, StringMessageConstData.MC_MAINTENANCEMODE_RESET, ignoreCase: true) == 0)
                {
                    this.EventAggregator.GetEvent<MachineMaintenanceModeEvent>().Publish(false);
                }
            }
            return bResult;
        }

        /// <summary>
        ///     The start.
        /// </summary>
        public void Start()
        {
            this.workerThread = new Thread(this.MainWorker) { IsBackground = true };
            this.Log().Info(@"Starting Machine Service");
            this.workerThread.Start();
        }

        public bool Stop()
        {
            this.endWork = true;
            this.StreamProvider.Close();
            this.cts.Cancel();
            const int MillisecondsTimeout = 100;
            return JoinThread(this.workerThread, MillisecondsTimeout);
        }

        /// <summary>
        ///     The on message received.
        /// </summary>
        /// <param name="message">
        ///     The message.
        /// </param>
        public void OnMessageReceived(MachineMessage message)
        {
            var alarmMessage = message as AlarmMachineMessage;
            if (alarmMessage == null)
            {
                this.EventAggregator.GetEvent<MachineMessageReceivedEvent>().Publish(message);
            }
            else
            {
                AlarmInfo alarmInfo;
                if (alarmMessage.MessageType == MachineMessage.MachineMessageType.JamMessage)
                {
                     alarmInfo = new AlarmInfo(alarmMessage.Id,1);
                }
                else// warning msg
                {
                    int warningstate = (alarmMessage.State == 0) ? 1 : 0;
                    
                     alarmInfo = new AlarmInfo(alarmMessage.Id, warningstate);
                    
                }
                this.EventAggregator.GetEvent<AlarmUpdateEvent>().Publish(alarmInfo);
            }
        }

        private static bool JoinThread(Thread thread, int millisecondsTimeout)
        {
            return thread == null || thread.Join(millisecondsTimeout);
        }

        /// <summary>
        ///     The connected to server.
        /// </summary>
        /// <returns>
        ///     The <see cref="Stream" />.
        /// </returns>
        private Stream ConnectedToServer()
        {
            this.StreamProvider.Connect(IPAddress.Loopback.ToString(), ServerPort);//0225 7468?
            return this.StreamProvider.GetStream();
        }

        /// <summary>
        ///     The main worker.
        /// </summary>
        private void MainWorker()
        {
            while (!this.endWork)
            {
                try
                {
                    using (var stream = this.ConnectedToServer())//0225 keep connecting?
                    {
                        var decoder = new MachineMessageDecoder { OnDataDecoded = this.OnMessageReceived };
                        this.StreamProvider.StartReceiver(decoder);
                        this.ProcessMessageQueue(stream);
                    }
                }
                catch (SocketException e)
                {
                    this.Log().Error(@"SocketException: ", e);
                    this.EventAggregator.GetEvent<MachineMainMessageUpdateEvent>().Publish("GUI is not connected to Handler!");
                }
            }

            this.Log().Info(@"Exit main worker");
        }

        /// <summary>
        ///     Process the outgoing messages
        /// </summary>
        /// <param name="stream">
        ///     The stream.
        /// </param>
        private void ProcessMessageQueue(Stream stream)
        {
            while (!this.endWork)
            {
                try
                {
                    this.Log().Debug(@"Wait for message");
                    MachineMessage message = this.messageQueue.Take(this.cts.Token);
                    this.Log().Debug(@"Message dequeue");
                    if (this.IsConnected)
                    {
                        message.WriteToStream(stream);
                    }
                }
                catch (OperationCanceledException)
                {
                    this.Log().Info(@"Wait for messages cancelled ");
                }
            }
        }

        /// <summary>
        ///     The send message.
        /// </summary>
        /// <param name="message">
        ///     The message.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        private bool SendMessage(MachineMessage message)
        {
            if (!this.IsConnected)
            {
                return false;
            }
            this.messageQueue.Add(message);
            Thread.Sleep(10);
            return true;
        }

        private void StartBackupSystem()
        {
            this.bksystemservice.SetDirectBackup(true);
            if (!this.bksystemservice.BackupSystemFile(true))
            {
                return;
            }
        }
        /// <summary>
        /// CtrlAppStart
        /// </summary>
        private void CtrlAppStart()
        {
            // before start kill the application
            //    if (KillCtrlApp())
            //    {
            //        Thread.Sleep(200);
            //    }

            string prjExe = PRJBD_EXE;

            if (File.Exists(PRJ_EXE))
                prjExe = PRJ_EXE;
            else if (File.Exists(PRJBD_EXE))
                prjExe = PRJBD_EXE;

            //Console.WriteLine("prjExe = {0}\n", prjExe);
            try
            {
                // System.Diagnostics.Process.Start(PRJ_EXE);
                Process newProcess = new Process();
                newProcess.StartInfo = new ProcessStartInfo(prjExe);
                string prjExeArg = "WPF";
                newProcess.StartInfo.Arguments = prjExeArg;
                newProcess.Start();
                newProcess.WaitForInputIdle();
               // _startedProcesses.Push(newProcess);
                IsCtrlAppRunning();
            }
            catch (Win32Exception e)
            {
                this.Log().ErrorFormat("Process.Start({0}) failed!, e={1}", prjExe, e);
                //Console.WriteLine("Process.Start({0}) failed!, e={1}", prjExe, e);
                MessageBoxView messagebox = new MessageBoxView("Handler application Fail to run!!");
                messagebox.ShowDialog();
            }
        }

        /// <summary>
        /// MapViewerAppStart
        /// </summary>
        private void MapViewerAppStart()
        {
            if (!ConfigData.IsMapViewerEnable)
            {
                return;
            }
            string MapViewerExe = MAP_VIEWER_EXE;
            if (Process.GetProcessesByName("MITViewer").Length > 0)
            {
                return;
            }
            if (!File.Exists(MAP_VIEWER_EXE))
            {
                MessageBoxView messagebox = new MessageBoxView("MITViewer is enable! But MITViwer application does not exist in Application Folder!!Please install application!");
                messagebox.ShowDialog();
                return;
            }
            try
            {
                //Process newProcess = new Process();
                //newProcess.StartInfo = new ProcessStartInfo(MAP_VIEWER_INK);
              //  string mapExeArg = "MIT_BCK";
              //  newProcess.StartInfo.Arguments = mapExeArg;
                //newProcess.Start();
                //newProcess.WaitForInputIdle();
                //_startedProcesses.Push(newProcess);
                RunMapViewerWithBatFile();
                IsMapViewerAppRunning();
            }
            catch (Win32Exception e)
            {
                this.Log().ErrorFormat("MapViewer Process.Start({0}) failed!, e={1}", MapViewerExe, e);
                MessageBoxView messagebox = new MessageBoxView("Map Viwer Application Fail to run!!");
                messagebox.ShowDialog();
            }
            ProcessClose();
            File.Delete(BAT_FILE_NAME);
        }
        private void RunMapViewerWithBatFile()
        {
            string batDir = string.Format(@"D:\Machine\Application\");

            string strData = String.Format(@"{0}MITViewer.exe MIT_BCK", batDir);
            string filename = BAT_FILE_NAME;
            if (File.Exists(filename))
            {
                File.Delete(filename);
               // Console.WriteLine($"{FILE_NAME} already exists!");
            }

            using (FileStream fs = new FileStream(filename, FileMode.CreateNew))
            {
                using (BinaryWriter w = new BinaryWriter(fs))
                {
                    w.Write(strData);
                }
            }
            Process proc = new Process();
            proc.StartInfo.WorkingDirectory = batDir;
            proc.StartInfo.FileName = "MapViewer.bat";
            proc.StartInfo.CreateNoWindow = true;
            proc.StartInfo.WindowStyle = ProcessWindowStyle.Minimized;
            proc.Start();
            _startedProcesses.Push(proc);
        }
        private void ProcessClose()
        {
            while (_startedProcesses.Count > 0)
            {
                Process process = _startedProcesses.Pop();
                if (process != null && !process.HasExited)
                {
                    process.CloseMainWindow();
                    process.Close();
                }
            }
        }
        /// <summary>
        /// IsMapViewerAppRunning
        /// </summary>
        /// <param name="bShowError"></param>
        /// <returns></returns>
        private bool IsMapViewerAppRunning()
        {
            bool bruning = false;
            int icount = 0;

            while (!bruning)
            {
                if (icount > 50)
                {
                    MessageBoxView messagebox = new MessageBoxView("Time out!Map Viewer application Fail to run!!");
                    messagebox.ShowDialog();
                    break;
                }
                var process = Process.GetProcesses();
                if (Process.GetProcessesByName("MITViewer").Length > 0)
                {
                   bruning = true;
                }
                Thread.Sleep(500);
                icount++;
            }
            return bruning;
        }

        private bool KillCtrlApp()
        {
            bool bkill = false;
            Process[] localByName = Process.GetProcessesByName("PrjBD");
            foreach (Process p in localByName)
            {
                p.Kill();
                bkill = true;
            }

            return bkill;
        }

        private bool IsCtrlAppRunning()
        {
            bool bruning = false;
            int icount = 0;

            while (!bruning)
            {
                if (icount > 50)
                {
                    MessageBoxView messagebox = new MessageBoxView("Time out!Handler application Fail to run!!");
                    messagebox.ShowDialog();
                    break;
                }
                if ((Process.GetProcessesByName("PrjBD").Length > 0) ||
                    (Process.GetProcessesByName("Prj").Length > 0))
                {
                    //   strtitle = findw.GetActiveWindowTitle();
                    //   if (strtitle == "Prj")
                    {
                        bruning = true;
                    }
                }
                Thread.Sleep(500);
                icount++;
            }
            return bruning;
        }

        private void OnInitializationDone(bool input)
        {
            Start();
        }

        #endregion public Message process Methods

        #region Public Methods and Operators

        /// <summary>
        /// Send Message To Handler
        /// </summary>
        /// <param name="iModule"></param>
        /// <param name="iReplymessage"></param>
        public void SendMessageToHandler(int iModule, int iReplymessage)
        {
            string csMsg = String.Format("{0}:{1},{2}", StringMessageConstData.MC_MESSAGE_DISPLAY_REPLY, iModule, iReplymessage);
            SendString(csMsg);
        }

        /// <summary>
        /// Send Post Win Msg To Handler
        /// </summary>
        /// <param name="msgid"></param>
        /// <param name="wp"></param>
        /// <param name="lp"></param>
        public void SendPostWinMsgToHandler(int msgid, int wp, int lp)
        {
            string csMsg = String.Format("{0}:{1},{2},{3}", StringMessageConstData.MC_MESSAGE_POST_WIN_MSG, msgid, wp, lp);
            SendString(csMsg);
        }

        /// <summary>
        /// display confirm message box
        /// </summary>
        /// <param name="Ok"></param>
        /// <param name="Cancel"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool DisplayConfirmMessageBox(string Ok, string Cancel, string msg)
        {
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(msg);
            confirmmessagebox.OKText = Ok;
            confirmmessagebox.CancelText = Cancel;
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// display message box
        /// </summary>
        /// <param name="msg"></param>
        public void DisplayMessage(string msg)
        {
            MessageBoxView messagebox = new MessageBoxView(msg);
            messagebox.ShowDialog();
        }

        /// <summary>
        /// SendMessageToHandlerForJog
        /// </summary>
        /// <param name="iModule"></param>
        /// <param name="iReplymessage"></param>
        /// <param name="MoveDistance"></param>
        public void SendMessageToHandlerForJog(int iModule, int iReplymessage, double MoveDistance)
        {
            string csMsg = String.Format("{0}:{1},{2},{3}", StringMessageConstData.MC_MESSAGE_SETUPMODULE, iModule, iReplymessage, MoveDistance);
            this.SendString(csMsg);
        }

        /// <summary>
        /// Send data to handler for out put
        /// </summary>
        /// <param name="iModule"></param>
        /// <param name="iReplymessage"></param>
        public void SendMessageToHandlerForOutput(int iRunclass, int iModule, int iOutput, int iOnOff)
        {
            string csMsg = String.Format("{0}:{1},{2},{3},{4}", StringMessageConstData.MC_MESSAGE_OUTPUT_TRIGGER, iRunclass, iModule, iOutput, iOnOff);
            this.SendString(csMsg);
        }

        #endregion Public Methods and Operators

        #region Public Run Mode Methods

        /// <summary>
        /// Run Mode Status
        /// </summary>
        /// <param name="runmode"></param>
        public void OnRunModeStatus(RunModeEnum runmode)
        {
            RunMode = runmode;
        }

        public RunModeEnum GetRunModeStatus()
        {
            return RunMode;
        }

        /// <summary>
        /// motor status update
        /// </summary>
        /// <param name="motorstatuslist"></param>
        public void OnMotorStatusUpdate(List<MotorStatus> motorstatuslist)
        {
            foreach (MotorStatus status in motorstatuslist)
            {
                string strtemp = status.GetMotorName();
                if (strtemp.Contains("Input Table Y-Axis Servo Motor"))
                {
                    YPos = status.MtrPos;
                }
                else if (strtemp.Contains("Input Table X-Axis Servo Motor"))
                {
                    XPos = status.MtrPos;
                }
                else if (strtemp.Contains("Input Table Theta Expansion Stepper Motor"))
                {
                    ThetaPos = status.MtrPos;
                }
            }
        }

        /// <summary>
        /// Receive maintenance message from handler
        /// </summary>
        /// <param name="msg"></param>
        public void OnMaintenanceMessage(string msg)
        {
            MessageString = msg;
        }

        public void GetInputWaferTableMotorPos(out double ypos, out double xpos, out double thetapos)
        {
            ypos = YPos;
            xpos = XPos;
            thetapos = ThetaPos;
        }

        public string GetMaintenanceMessage()
        {
            if (MessageString == null)
            {
                return "";
            }
            return MessageString;
        }

        /// <summary>
        /// IsHandlerConnected
        /// </summary>
        /// <returns></returns>
        public bool IsHandlerConnected()
        {
            return IsConnected;
        }

        #endregion Public Run Mode Methods


        #region Public Maintenance Command Routines
        public bool MaintMotorHome(int SelectedSequenceNum, int SelectedModuleId, int SelectMotorIndex)
        {
            string _cmd = String.Format("MOTOR,HOME,{0},{1},{2}", SelectedSequenceNum, SelectedModuleId, SelectMotorIndex);
            return SendCommand(_cmd);
        }

        public bool MaintMotorMove(int SelectedSequenceNum, int SelectedModuleId, int SelectMotorIndex, int SelectedMotorPosIndex, string PositionValue, int iSpeed)
        {
            string _cmd = String.Format("MOTOR,MOVE,{0},{1},{2},{3},{4},{5}", SelectedSequenceNum, SelectedModuleId, SelectMotorIndex,
                                                                              SelectedMotorPosIndex, PositionValue, iSpeed);
            return SendCommand(_cmd);
        }

        public bool MaintMotorStop(int SelectedSequenceNum, int SelectedModuleId, int SelectMotorIndex)
        {
            string _cmd = String.Format("MOTOR,STOP,{0},{1},{2}", SelectedSequenceNum, SelectedModuleId, SelectMotorIndex);
            return SendCommand(_cmd);
        }

        public bool MaintMotorOn(int SelectedSequenceNum, int SelectedModuleId, int SelectMotorIndex)
        {
            string _cmd = String.Format("MOTOR,ON,{0},{1},{2}", SelectedSequenceNum, SelectedModuleId, SelectMotorIndex);
            return SendCommand(_cmd);
        }

        public bool MaintMotorOff(int SelectedSequenceNum, int SelectedModuleId, int SelectMotorIndex)
        {
            string _cmd = String.Format("MOTOR,OFF,{0},{1},{2}", SelectedSequenceNum, SelectedModuleId, SelectMotorIndex);
            return SendCommand(_cmd);
        }


        /// <summary>
        /// GetModuleList
        /// </summary>
        /// <returns></returns>
        public List<ModuleDto> GetModuleList(bool bexclusion = false)
        {
            List<ModuleDto> _modulelist = modulelist;
            List<string> exclusionList = new List<string>();
            if (bexclusion)
            {
               
                _modulelist = new List<ModuleDto>();

                foreach (ModuleDto module in modulelist)
                {
                    if (!exclusionList.Exists(x => x == module.ModuleName))
                    {
                        // not under exclusion, add to display
                        _modulelist.Add(module);
                    }
                }
            }
            return _modulelist;
        }
        /// <summary>
        /// GetModuleName
        /// </summary>
        /// <param name="moduleindex"></param>
        /// <returns></returns>
        public string GetModuleName(int moduleindex)
        {
            var modulelist = GetModuleList();
            if (modulelist != null)
            {
                if (modulelist.Count > moduleindex)
                {
                    return modulelist[moduleindex].ModuleName;
                }
            }
            return "";
        }
        #endregion Public Maintenance Command Routines

    }
}