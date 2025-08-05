// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MMFMotorService.cs" company="MIT">
// </copyright>
// <summary>
//   The motor service.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.MMFServices
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Diagnostics;
    using System.Threading;

    /// <summary>
    ///     The motor service.
    /// </summary>
    [Export(typeof(IMMFService<MotorStatus>))]
    public class MMFMotorService : IMMFService<MotorStatus>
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

        public const string MMF_MOTOR_FILE_NAME = "Global/MotorIO";
        public const long MMF_MOTOR_FILE_SIZE = 5350;//4096;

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
        public MMFMotorService(IMMFDataService _mmfservice, IEventAggregator eventAggregator)
        {
            this.mmfservice = _mmfservice;
            this.EventAggregator = eventAggregator;
            this.EventAggregator.GetEvent<MachineMaintenanceModeEvent>().Subscribe(OnMaintenanceMode, ThreadOption.BackgroundThread);
        }

        ~MMFMotorService()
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

        public List<MotorStatus> MotorStatusList { get; set; }

        #endregion Properties

        #region Public Methods and Operators

        /// <summary>
        /// Start thread
        /// </summary>
        public void Start()
        {
            this.workerThread = new Thread(this.MainWorker) { IsBackground = true };
            this.Log().Info(@"Starting Motor MMF Service");
            this.workerThread.Start();
        }

        /// <summary>
        /// Stop Thread
        /// </summary>
        /// <returns></returns>
        public bool Stop()
        {
            Debug.WriteLine("\n Stop MMFMotorService thread.");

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
                    MotorStatusList = GetIOStatus();
                    if (MotorStatusList != null)
                    {
                        if (MotorStatusList.Count != 0)
                        {
                            this.EventAggregator.GetEvent<MMFMotorStatusEvent>().Publish(MotorStatusList);
                        }
                    }
                }
                Thread.Sleep(500);
            }

            this.Log().Info(@"Exit Motor IO main worker");
        }

        public List<MotorStatus> GetIOStatus()
        {
            //int iostatuslength = 0;
            //int ionamelength = 0;
            // int iostatuslength = 0;

            // get Data length
            MotorStatus mtrio = new MotorStatus();
            int mtrnamelength = mtrio.MotorName.Length;
            int mtrbytelength = sizeof(byte);
            int mtrintlength = sizeof(int);
            int mtrdoublelength = sizeof(double);
            int mtrushortlength = sizeof(ushort);
            int mtrstatuslength = mtrnamelength + mtrbytelength * 8 + mtrintlength * 3 + mtrdoublelength * 2 + mtrushortlength * 2;//
            int offset = 0;

            byte[] mtrName = new byte[mtrnamelength];//100
            byte[] mtrStatus = new byte[mtrstatuslength];//1xx

            byte[] mtrintStatus = new byte[mtrintlength];//int byte

            byte[] mtrdoubleStatus = new byte[mtrdoublelength];//int byte

            byte[] mtrushortStatus = new byte[mtrushortlength];//ushort byte

            List<MotorStatus> mtrstatuslist = new List<MotorStatus>();
            byte[] Buffer = new byte[0];

            // get data from mmf
            try
            {
                Buffer = this.mmfservice.ReadMMFAllBytes(MMF_MOTOR_FILE_NAME, MMF_MOTOR_FILE_SIZE);
            }
            catch (Exception ex)
            {
                this.Log().Info(@"mtrstatuslist/n" + ex);
                return mtrstatuslist;
            }

            for (int i = 0; i < (Buffer.Length / mtrstatuslength); i++)
            {
                MotorStatus motorstatus = new MotorStatus();

                this.mmfservice.CopyData(Buffer, mtrstatuslength * i, mtrStatus, 0, mtrstatuslength);

                motorstatus.NegLimHit = mtrStatus[0];
                motorstatus.PosLimHit = mtrStatus[mtrbytelength];
                motorstatus.Homed = mtrStatus[mtrbytelength * 2];
                motorstatus.ServoReady = mtrStatus[mtrbytelength * 3];
                motorstatus.ServoAlarm = mtrStatus[mtrbytelength * 4];
                motorstatus.InPosition = mtrStatus[mtrbytelength * 5];
                motorstatus.MtrOn = mtrStatus[mtrbytelength * 6];
                motorstatus.MtrCurOnOff = mtrStatus[mtrbytelength * 7];

                offset = mtrbytelength * 8;
                this.mmfservice.CopyData(mtrStatus, offset, mtrdoubleStatus, 0, mtrdoublelength);
                motorstatus.MtrPos = BitConverter.ToDouble(mtrdoubleStatus, 0);

                offset = (mtrbytelength * 8) + mtrdoublelength;
                this.mmfservice.CopyData(mtrStatus, offset, mtrdoubleStatus, 0, mtrdoublelength);
                motorstatus.PosErr = BitConverter.ToDouble(mtrdoubleStatus, 0);

                offset = (mtrbytelength * 8) + mtrdoublelength * 2;
                this.mmfservice.CopyData(mtrStatus, offset, mtrushortStatus, 0, mtrushortlength);
                motorstatus.MotionStatus = BitConverter.ToUInt16(mtrushortStatus, 0);

                offset = (mtrbytelength * 8) + mtrdoublelength * 2 + mtrushortlength;
                this.mmfservice.CopyData(mtrStatus, offset, mtrushortStatus, 0, mtrushortlength);
                motorstatus.IOStatus = BitConverter.ToUInt16(mtrushortStatus, 0);

                offset = (mtrbytelength * 8) + mtrdoublelength * 2 + mtrushortlength * 2;
                this.mmfservice.CopyData(mtrStatus, offset, mtrintStatus, 0, mtrintlength);
                motorstatus.MtrNo = BitConverter.ToInt32(mtrintStatus, 0);

                offset = (mtrbytelength * 8) + mtrdoublelength * 2 + mtrushortlength * 2 + mtrintlength;
                this.mmfservice.CopyData(mtrStatus, offset, mtrintStatus, 0, mtrintlength);
                motorstatus.MtrType = BitConverter.ToInt32(mtrintStatus, 0);

                offset = (mtrbytelength * 8) + mtrdoublelength * 2 + mtrushortlength * 2 + mtrintlength * 2;
                this.mmfservice.CopyData(mtrStatus, offset, mtrintStatus, 0, mtrintlength);
                motorstatus.MtrCurPos = BitConverter.ToInt32(mtrintStatus, 0);

                offset = (mtrbytelength * 8) + mtrdoublelength * 2 + mtrushortlength * 2 + mtrintlength * 3;
                this.mmfservice.CopyData(mtrStatus, offset, motorstatus.MotorName, 0, mtrnamelength);
                if (motorstatus.MotorName[0] == '\0')
                {
                    continue;
                }
                /* this.mmfservice.CopyData(mtrStatus, offset, mtrName, 0, mtrnamelength);
                 str = this.mmfservice.BytesToStringConverted(mtrName);
                 string strtemp = str.Replace("\0", string.Empty);
                 if (strtemp == "")
                 {
                     break;
                 }
                 motorstatus.MotorName = strtemp.ToCharArray();*/

                mtrstatuslist.Add(motorstatus);
            }
            return mtrstatuslist;
        }

        public void UpdateData(MotorStatus status)
        {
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