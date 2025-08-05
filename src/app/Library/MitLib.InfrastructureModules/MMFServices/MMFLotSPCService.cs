// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MMFLotSPCService.cs" company="MIT">
// </copyright>
// <summary>
//   The Lot SPC Service.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.InfrastructureModules.MMFServices
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.SharedMem.Data;
    using MitLib.InfrastructureModules.Events;
    using System;
    using System.ComponentModel.Composition;
    using System.Threading;

    /// <summary>
    ///     The MMF Lot SPC service.
    /// </summary>
    [Export(typeof(IMMFService<LotSPCStatus>))]
    public class MMFLotSPCService : IMMFService<LotSPCStatus>
    {
        #region Fields

        private bool endWork;

        /// <summary>
        ///     The worker thread.
        /// </summary>
        private Thread workerThread;

        public const string MMF_LOTSPC_FILE_NAME = "Global/LotSPC";

        //    public RunModeEnum previousrunmode = RunModeEnum.MCIDLE;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="MMFLotSPCService" /> class.
        /// </summary>
        /// <param name="eventAggregator">
        ///     The event aggregator.
        /// </param>
        /// <param name="streamProvider"></param>
        [ImportingConstructor]
        public MMFLotSPCService(IMMFDataService _mmfservice, IEventAggregator eventAggregator)
        {
            this.mmfservice = _mmfservice;
            this.EventAggregator = eventAggregator;
        }

        ~MMFLotSPCService()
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

        public LotSPCStatus LotSPCData { get; set; }

        #endregion Properties

        #region Public Methods and Operators

        /// <summary>
        /// Start thread
        /// </summary>
        public void Start()
        {
            this.workerThread = new Thread(this.MainWorker) { IsBackground = true };
            this.Log().Info(@"Starting Lot SPC MMF Service");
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
                LotSPCData = GetData();
                if (LotSPCData != null)
                {
                    this.EventAggregator.GetEvent<MMFLotSPCStatusEvent>().Publish(LotSPCData);
                }
                Thread.Sleep(500);
            }

            this.Log().Info(@"Exit Lot SPC main worker");
        }

        public LotSPCStatus GetData()
        {
            const int FLATBUFFER_PERBLOCKSIZE = 4096;
            // get Data length
            int TotalDoubleLength = (int)nsLotSPC.eSpcDbl.MAX_SPC_DBL_ITEM;
            int TotalIntLength = (int)nsLotSPC.eSpcLng.MAX_SPC_LNG_ITEM;
            int dblSize = sizeof(double);
            int intSize = sizeof(int);
            int byteSize = sizeof(byte);
            int offset = 0;

            int maxBufSize = dblSize * TotalDoubleLength + intSize * TotalIntLength + (int)nsLotSPC.eSpcByte.MAX_SPC_BYTE_ITEM;//

            byte[] Buffer;

            int FlatBufferMemoryBlocksRequired = (int)Math.Ceiling((double)maxBufSize / FLATBUFFER_PERBLOCKSIZE);

            LotSPCStatus lotspc = new LotSPCStatus();

            // get data from mmf
            try
            {
                Buffer = this.mmfservice.ReadMMFAllBytes(MMF_LOTSPC_FILE_NAME, FlatBufferMemoryBlocksRequired * FLATBUFFER_PERBLOCKSIZE);
            }
            catch (Exception ex)
            {
                this.Log().Info(@"lotspc/n" + ex);
                return lotspc;
            }

            //var watch = System.Diagnostics.Stopwatch.StartNew();
            // implement a check @ index 0 for each data block. if below value is updated, then the memory offset and alignment should be correct
            // int = 8888
            // double = 88.88
            // byte = 188
            // block copy to structure buffer
            // copy [double] block
            offset = 0;
            System.Buffer.BlockCopy(Buffer, offset, lotspc.DoubleData, 0, dblSize * TotalDoubleLength);

            // copy [int] block
            offset += dblSize * TotalDoubleLength;
            System.Buffer.BlockCopy(Buffer, offset, lotspc.IntData, 0, intSize * TotalIntLength);

            // copy [byte] block
            offset += intSize * TotalIntLength;
            System.Buffer.BlockCopy(Buffer, offset, lotspc.ByteData, 0, byteSize * (int)nsLotSPC.eSpcByte.MAX_SPC_BYTE_ITEM);
            //
            //System.Threading.Thread.Sleep(10);
            //watch.Stop();
            //var elapsedMs = watch.ElapsedMilliseconds;

            return lotspc;
        }

        public void UpdateData(LotSPCStatus status)
        {
        }

        #endregion Public Methods and Operators
    }
}