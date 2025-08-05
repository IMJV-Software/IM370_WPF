// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ControlService.cs" company="MIT">
// </copyright>
// <summary>
//   The control service.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.Services
{
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Models;
    using System.ComponentModel.Composition;
    using System.Threading;

    /// <summary>
    ///     The Control service.
    /// </summary>
    [Export(typeof(IControlService))]
    public class ControlService : IControlService
    {
        #region Constants

        public const string CONTROL_PIPE_RECEIVE_NAME = @"\\.\pipe\myNamedPipe1";// @"\\.\pipe\ControlPipeRS";
        public const string CONTROL_PIPE_SEND_NAME = @"\\.\pipe\myNamedPipe2";// @"\\.\pipe\ControlPipeSendSR";

        public const string CMD_CONTROL_COMMAND = "#G2H_SEND_CONTROL_COMMAND:";
        public const int NUM_CONNCURRENT_THREADS = 5;

        #endregion Constants

        #region Fields

        private NamedPipeServer PControlReceiveServer;
        private NamedPipeServer PControlSendServer;
        private static Semaphore semClose;
        private bool semCloseWasCreated;
        private Thread CloserThread;
        private string m_sysSemaphore = MitLib.Infrastructure.Properties.Resources.AppCloseSemphore;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="MachineService" /> class.
        /// </summary>
        /// <param name="eventAggregator">
        ///     The event aggregator.
        /// </param>
        /// <param name="streamProvider"></param>
        [ImportingConstructor]
        public ControlService()
        {
            // this.EventAggregator = eventAggregator;
            PControlReceiveServer = new NamedPipeServer(CONTROL_PIPE_RECEIVE_NAME, 0);
            PControlSendServer = new NamedPipeServer(CONTROL_PIPE_SEND_NAME, 1);
            semClose = new Semaphore(0, NUM_CONNCURRENT_THREADS, m_sysSemaphore, out semCloseWasCreated);
            this.CloserThread = new Thread(new ThreadStart(AppCloser));
            this.CloserThread.Start();
        }

        #endregion Constructors and Destructors



        #region Properties

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
     //   private IEventAggregator EventAggregator { get; set; }
        /// <summary>
        ///     Gets a value indicating whether is connected.
        /// </summary>
        public bool IsConnected
        {
            get
            {
                return this.PControlSendServer.IsConnected();
            }
        }

        #endregion Properties

        #region Public Methods and Operators

        /// <summary>
        ///     The send command.
        /// </summary>
        /// <param name="command">
        ///     The command.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public void SendCommand(string command)
        {
            if (!this.IsConnected)
            {
                return;
            }
            string cmd = "";
            cmd = CMD_CONTROL_COMMAND + "," + command;
            PControlSendServer.SendMessage(cmd, PControlSendServer.clientse);
        }

        public void Start()
        {
            this.PControlSendServer.Start();
            this.PControlReceiveServer.Start();
        }

        public void Stop()
        {
            this.PControlReceiveServer.StopServer();
            this.PControlSendServer.StopServer();
        }

        private void AppCloser()
        {
            semClose.WaitOne();
            this.Stop();
            semClose.Release();
        }

        #endregion Public Methods and Operators
    }
}