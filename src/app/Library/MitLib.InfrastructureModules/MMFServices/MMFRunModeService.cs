// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MMFRunModeService.cs" company="MIT">
// </copyright>
// <summary>
//   The MMF Run Mode Service.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.InfrastructureModules.MMFServices
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.SharedMem.Data;
    using System.ComponentModel.Composition;
    using System.Threading;
    using System;

    /// <summary>
    ///     The MMF Lot SPC service.
    /// </summary>
    [Export(typeof(IMMFService<RunModeStatus>))]
    public class MMFRunModeService : IMMFService<RunModeStatus>
    {
        #region Fields

        private int previousmessageid = -1;
        private MaintenanceModeEnum previousmiantenacemode = MaintenanceModeEnum.NOT_MAINTENANCE_MODE;

        private bool endWork;

        /// <summary>
        ///     The worker thread.
        /// </summary>
        private Thread workerThread;

        public const string MMF_RUNMODE_FILE_NAME = "Global/RunModeData";
        public const long MMF_RUNMODE_FILE_SIZE = 1024;

        public RunModeEnum previousrunmode = RunModeEnum.MCIDLE;
        public int previousOperationMode = -2;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="MMFRunModeService" /> class.
        /// </summary>
        /// <param name="eventAggregator">
        ///     The event aggregator.
        /// </param>
        /// <param name="streamProvider"></param>
        [ImportingConstructor]
        public MMFRunModeService(IMMFDataService _mmfservice, IEventAggregator eventAggregator)
        {
            this.mmfservice = _mmfservice;
            this.EventAggregator = eventAggregator;
        }

        ~MMFRunModeService()
        {
            this.Stop();
        }

        #endregion Constructors and Destructors

        #region Properties

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator EventAggregator { get; set; }

        private IMMFDataService mmfservice { get; set; }

        public RunModeStatus runmodedata { get; set; }

        #endregion Properties

        #region Public Methods and Operators

        /// <summary>
        /// Start thread
        /// </summary>
        public void Start()
        {
            this.workerThread = new Thread(this.MainWorker) { IsBackground = true };
            this.Log().Info(@"Starting Run Mode MMF Service");
            this.workerThread.Start();
        }

        /// <summary>
        /// Stop Thread
        /// </summary>
        /// <returns></returns>
        public bool Stop()
        {
            this.endWork = true;
            const int MillisecondsTimeout = 100;
            return JoinThread(this.workerThread, MillisecondsTimeout);
        }

        /// <summary>
        /// Join Thread
        /// </summary>
        /// <param name="thread"></param>
        /// <param name="millisecondsTimeout"></param>
        /// <returns></returns>
        private static bool JoinThread(Thread thread, int millisecondsTimeout)
        {
            return thread == null || thread.Join(millisecondsTimeout);
        }

        /// <summary>
        ///     The main worker.
        /// </summary>
        private void MainWorker()
        {
            while (!this.endWork)
            {
                runmodedata = GetData();
                if (runmodedata != null)
                {
                    RunModeEnum msg = (RunModeEnum)runmodedata.GetIntData((int)nsRunMode.eRunModeLng.IN_RUN_MODE);
                    if (msg != previousrunmode)
                    {
                        this.EventAggregator.GetEvent<MachineRunModeUpdateEvent>().Publish(msg);
                        previousrunmode = msg;
                    }

                    int OperationMode = runmodedata.GetIntData((int)nsRunMode.eRunModeLng.OPERATION_MODE);
                    if (OperationMode != previousOperationMode)
                    {
                        this.EventAggregator.GetEvent<MachineOperationModeUpdateEvent>().Publish(OperationMode);
                        previousOperationMode = OperationMode;
                    }
                    
                }
                Thread.Sleep(250);  // faster update to allow better TaskOperation handling
            }

            this.Log().Info(@"Exit Run Mode main worker");
        }

        public RunModeStatus GetData()
        {
            // get Data length
            int TotalIntLength = (int)nsRunMode.eRunModeLng.MAX_RUNMODE_LNG_ITEM;
            int intSize = sizeof(int);
            int runmodelength = intSize * TotalIntLength;//
            int offset = 0;

            byte[] Buffer = new byte[MMF_RUNMODE_FILE_SIZE];

            RunModeStatus runmode = new RunModeStatus();

            // get data from mmf
            try
            {
                Buffer = this.mmfservice.ReadMMFAllBytes(MMF_RUNMODE_FILE_NAME, MMF_RUNMODE_FILE_SIZE);
            }
            catch (Exception ex)
            {
                this.Log().Info(@"runmode/n" + ex);
                return runmode;
            }
            
            // block copy to structure buffer
            // copy [int] block
            offset = 0;
            System.Buffer.BlockCopy(Buffer, offset, runmode.IntData, 0, intSize * TotalIntLength);

            return runmode;
        }

        public void UpdateData(RunModeStatus status)
        {
        }

        #endregion Public Methods and Operators
    }
}