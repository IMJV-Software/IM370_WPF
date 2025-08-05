// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MMFWaferInfoService.cs" company="MIT">
// </copyright>
// <summary>
//   The Lot wafer Service.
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
    ///     The MMF Wafer Info service.
    /// </summary>
    [Export(typeof(IMMFService<WaferInfoStatus>))]
    public class MMFWaferInfoService : IMMFService<WaferInfoStatus>
    {
        #region Fields

        /// <summary>
        ///     The MachineServer will keep processing message until endWork is true.
        /// </summary>
        private bool endWork;

        /// <summary>
        ///     The worker thread.
        /// </summary>
        private Thread workerThread;

        public const string MMF_WAFERINFO_FILE_NAME = "Global/Lotwafer";
        public const string MMF_RJT_WAFERINFO_FILE_NAME = "Global/LotRejectwafer";
        public const string MMF_OUT_WAFERINFO_FILE_NAME = "Global/LotOutputwafer";

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="MMFWaferInfoService" /> class.
        /// </summary>
        /// <param name="eventAggregator">
        ///     The event aggregator.
        /// </param>
        /// <param name="streamProvider"></param>
        [ImportingConstructor]
        public MMFWaferInfoService(IMMFDataService _mmfservice, IEventAggregator eventAggregator)
        {
            this.mmfservice = _mmfservice;
            this.EventAggregator = eventAggregator;
        }

        ~MMFWaferInfoService()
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

        public WaferInfoStatus WaferInfoData { get; set; }
        public WaferInfoStatus RejectTrayInfoData { get; set; }
        public WaferInfoStatus OutputTrayInfoData { get; set; }

        #endregion Properties

        #region Public Methods and Operators

        /// <summary>
        /// Start thread
        /// </summary>
        public void Start()
        {
            this.workerThread = new Thread(this.MainWorker) { IsBackground = true };
            this.Log().Info(@"Starting Wafer Info MMF Service");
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
                WaferInfoData = GetData("Input");
                RejectTrayInfoData = GetData("Reject");
                OutputTrayInfoData = GetData("Output");

                if ((WaferInfoData != null) && (RejectTrayInfoData != null) && (OutputTrayInfoData != null))
                {
                    this.EventAggregator.GetEvent<MMFWaferInfoStatusEvent>().Publish(new Tuple<WaferInfoStatus, WaferInfoStatus, WaferInfoStatus>(WaferInfoData, RejectTrayInfoData, OutputTrayInfoData));
                }
                // 500ms -> 300ms for faster refresh
                Thread.Sleep(300);
            }

            this.Log().Info(@"Exit Wafer Info main worker");
        }

        public WaferInfoStatus GetData(string nModuleName)
        {
            // get Data length
            int TotalDoubleLength = (int)nsWaferData.eWaferDbl.MAX_WAFER_DBL_ITEM;
            int TotalIntLength = (int)nsWaferData.eWaferLng.MAX_WAFER_LNG_ITEM;
            int TotalStringLength = (int)nsWaferData.eWaferStr.MAX_WAFER_STR_ITEM;
            int dblSize = sizeof(double);
            int intSize = sizeof(int);
            int byteSize = sizeof(byte);
            int waferstringlength = (int)nsWaferData.eConstants.TEXT_LEN;//  bytes
            int offset = 0;

            int nMaxBufSize = dblSize * TotalDoubleLength + intSize * TotalIntLength + waferstringlength * TotalStringLength + (int)nsWaferData.eWaferByte.MAX_WAFER_BYTE_ITEM;//

            byte[] Buffer = new byte[nMaxBufSize];

            string filename = "";
            if (nModuleName == "Input")
                filename = MMF_WAFERINFO_FILE_NAME;
            else if (nModuleName == "Reject")
                filename = MMF_RJT_WAFERINFO_FILE_NAME;
            else if (nModuleName == "Output")
                filename = MMF_OUT_WAFERINFO_FILE_NAME;

            WaferInfoStatus waferinfo = new WaferInfoStatus();

            // get data from mmf
            try
            {
            Buffer = this.mmfservice.ReadMMFAllBytes(filename, nMaxBufSize);
            }
            catch (Exception ex)
            {
                this.Log().Info(@"waferinfo/n" + ex);
                return waferinfo;
            }

            //var watch = System.Diagnostics.Stopwatch.StartNew();
            // block copy to structure buffer
            // copy [double] block
            offset = 0;
            System.Buffer.BlockCopy(Buffer, offset, waferinfo.DoubleData, 0, dblSize * TotalDoubleLength);

            // copy [int] block
            offset += dblSize * TotalDoubleLength;
            System.Buffer.BlockCopy(Buffer, offset, waferinfo.IntData, 0, intSize * TotalIntLength);

            // copy [string] block 104byte per string
            offset += intSize * TotalIntLength;
            byte[] stringData = new byte[waferstringlength];

            for (int k = 0; k < TotalStringLength; k++)
            {
                System.Buffer.BlockCopy(Buffer, offset + (k * waferstringlength), stringData, 0, waferstringlength);
                waferinfo.StringData[k] = System.Text.Encoding.UTF8.GetString(stringData);
                int index_end = waferinfo.StringData[k].IndexOf("\0");

                if (index_end > 102)
                {
                    // cap to max length
                    index_end = 102;
                }

                if (index_end < 1)
                {
                    waferinfo.StringData[k] = "";
                }
                else
                {
                    waferinfo.StringData[k] = waferinfo.StringData[k].Substring(0, index_end);
                }
            }

            // copy [byte] block
            offset += waferstringlength * TotalStringLength * byteSize;
            System.Buffer.BlockCopy(Buffer, offset, waferinfo.ByteData, 0, byteSize * (int)nsWaferData.eWaferByte.MAX_WAFER_BYTE_ITEM);

            //
            //watch.Stop();
            //var elapsedMs = watch.ElapsedMilliseconds;

            return waferinfo;
        }

        public string ToString(byte[] bytes)
        {
            string response = string.Empty;

            foreach (byte b in bytes)
                response += (Char)b;

            return response;
        }

        public void UpdateData(WaferInfoStatus status)
        {
        }

        #endregion Public Methods and Operators
    }
}