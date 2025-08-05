// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MMFOutputService.cs" company="MIT">
// </copyright>
// <summary>
//   The machine service.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.MMFServices
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Diagnostics;
    using System.Threading;
    using System;

    /// <summary>
    ///     The machine service.
    /// </summary>
    [Export(typeof(IMMFService<OutputStatus>))]
    public class MMFOutputService : IMMFService<OutputStatus>
    {
        #region Fields
        private bool bMaintenanceMode = false;
        /// <summary>
        ///     The MachineServer will keep processing message until endWork is true.
        /// </summary>
        private bool endWork;

        /// <summary>
        ///     The worker thread.
        /// </summary>
        private Thread workerThread;

        public const string MMF_OUTPUT_FILE_NAME = "Global/OutputIO";
        public const long MMF_OUTPUT_FILE_SIZE = 30000;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="MMFOutputService" /> class.
        /// </summary>
        /// <param name="eventAggregator">
        ///     The event aggregator.
        /// </param>
        /// <param name="streamProvider"></param>
        [ImportingConstructor]
        public MMFOutputService(IMMFDataService _mmfservice, IEventAggregator eventAggregator)
        {
            this.mmfservice = _mmfservice;
            this.EventAggregator = eventAggregator;
            this.EventAggregator.GetEvent<MachineMaintenanceModeEvent>().Subscribe(OnMaintenanceMode, ThreadOption.BackgroundThread);
        }

        ~MMFOutputService()
        {
            this.Stop();
        }

        #endregion Constructors and Destructors

        #region Properties

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator EventAggregator { get; set; }

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
     //   private IEventAggregator EventAggregator { get; set; }

        private IMMFDataService mmfservice { get; set; }

        public List<OutputStatus> OutputStatusList { get; set; }

        #endregion Properties

        #region Public Methods and Operators

        /// <summary>
        /// Start thread
        /// </summary>
        public void Start()
        {
            this.workerThread = new Thread(this.MainWorker) { IsBackground = true };
            this.Log().Info(@"Starting Output MMF Service");
            this.workerThread.Start();
        }

        /// <summary>
        /// Stop Thread
        /// </summary>
        /// <returns></returns>
        public bool Stop()
        {
            Debug.WriteLine("\n Stop MMFOutputService thread.");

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
                if (bMaintenanceMode)
                {
                    OutputStatusList = GetIOStatus();
                    if (OutputStatusList != null)
                    {
                        if (OutputStatusList.Count != 0)
                        {
                            this.EventAggregator.GetEvent<MMFOutputStatusEvent>().Publish(OutputStatusList);
                        }
                    }
                }
                Thread.Sleep(503);
            }

            this.Log().Info(@"Exit Output IO main worker");
        }

        public List<OutputStatus> GetIOStatus()
        {
            // get Data length
            OutputStatus outputio = new OutputStatus();
            int ionamelength = outputio.OutputName.Length;
            int iobytelength = sizeof(byte);
            int iooutputlength = ionamelength + iobytelength * 3;

            byte[] outputName = new byte[ionamelength];//100
            byte[] ioStatus = new byte[iooutputlength];//1xx

            List<OutputStatus> outputlist = new List<OutputStatus>();
            byte[] Buffer = new byte[0];

            // get data from mmf
            try
            {
                Buffer = this.mmfservice.ReadMMFAllBytes(MMF_OUTPUT_FILE_NAME, MMF_OUTPUT_FILE_SIZE);
            }
            catch (Exception ex)
            {
                this.Log().Info(@"outputlist/n" + ex);
                return outputlist;
            }

            for (int i = 0; i < (Buffer.Length / iooutputlength); i++)
            {
                OutputStatus iostatus = new OutputStatus();

                this.mmfservice.CopyData(Buffer, iooutputlength * i, ioStatus, 0, iooutputlength);
                this.mmfservice.CopyData(ioStatus, 0 * i, iostatus.OutputName, 0, ionamelength);
                if (iostatus.OutputName[0] == '\0')
                {
                    continue;
                }
                /* this.mmfservice.CopyData(ioStatus, 0 * i, outputName, 0, ionamelength);

                 str = this.mmfservice.BytesToStringConverted(outputName);
                 //string strtemp = str.Replace("\0", string.Empty);
                 int index_end = str.IndexOf("\0");
                 string strtemp = ((index_end > 0) ? str.Substring(0, index_end) : str);
                 if (strtemp == "")
                 {
                     break;
                 }

                 iostatus.OutputName = strtemp.ToCharArray();*/
                iostatus.Status = ioStatus[ionamelength];
                iostatus.RequestChangeState = ioStatus[ionamelength + iobytelength];
                iostatus.ChangeStateOn = ioStatus[iooutputlength - iobytelength];
                outputlist.Add(iostatus);
            }
            return outputlist;
        }

        public void UpdateData(OutputStatus outputstatus)
        {
            if (OutputStatusList == null)
            {
                return;
            }
            OutputStatus outputio = new OutputStatus();
            int ionamelength = outputio.OutputName.Length;
            int iobytelength = sizeof(byte);
            int iooutputlength = ionamelength + iobytelength * 3;
            byte[] Buffer = new byte[MMF_OUTPUT_FILE_SIZE];

            byte[] ioStatus = new byte[iooutputlength];//1xx

            int buffercnt = (int)(MMF_OUTPUT_FILE_SIZE / iooutputlength);
            List<OutputStatus> outputlist = new List<OutputStatus>();
            outputlist = OutputStatusList;
            int i = 0;
            foreach (OutputStatus status in outputlist)
            {
                if (status.GetOutputName() == outputstatus.GetOutputName())
                {
                    status.RequestChangeState = outputstatus.RequestChangeState;
                    status.ChangeStateOn = outputstatus.ChangeStateOn;
                }

                this.mmfservice.CopyData(status.OutputName, 0, ioStatus, 0, ionamelength);
                ioStatus[ionamelength] = status.Status;
                ioStatus[ionamelength + iobytelength] = status.RequestChangeState;
                ioStatus[iooutputlength - iobytelength] = status.ChangeStateOn;
                this.mmfservice.CopyData(ioStatus, 0, Buffer, iooutputlength * i, iooutputlength);
                /* string str;
                 str = String.Format("\n Write output IO {0} :IO Name:{1}", i, status.GetOutputName());
                 Debug.WriteLine(str);*/
                i++;
                if (i > (buffercnt - 1))
                {
                    break;
                }
            }
            if (i > 0)
            {
                this.mmfservice.WriteMMF(MMF_OUTPUT_FILE_NAME, MMF_OUTPUT_FILE_SIZE, 0, iooutputlength * (i - 1), Buffer);
            }
        }

        /// <summary>
        /// OnMaintenanceMode
        /// </summary>
        /// <param name="bMode"></param>
        public void OnMaintenanceMode(bool bMode)
        {
            bMaintenanceMode = bMode;
        }
        #endregion Public Methods and Operators
    }
}