namespace MitLib.InfrastructureModules.MMFServices
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.SharedMem.Data;
    using System;
    using System.ComponentModel.Composition;
    using System.Threading;

    [Export(typeof(IMMFService<MotionControllerdataStatus>))]
    public class MMFMotionControllerdataService : IMMFService<MotionControllerdataStatus>
    {
        public const string MMF_MC_FILE_NAME = "Global/MotionControllerData";
        private bool endWork;
        private bool bMaintenanceMode = false;
        private Thread workerThread;

        [ImportingConstructor]
        public MMFMotionControllerdataService(IMMFDataService _mmfservice, IEventAggregator eventAggregator)
        {
            this.mmfservice = _mmfservice;
            this.EventAggregator = eventAggregator;

            this.EventAggregator.GetEvent<MachineMaintenanceModeEvent>().Subscribe(OnMaintenanceMode, ThreadOption.BackgroundThread);
            this.EventAggregator.GetEvent<MachineInputIODisplayEvent>().Subscribe(OnMaintenanceMode, ThreadOption.BackgroundThread);
        }

        ~MMFMotionControllerdataService()
        {
            this.Stop();
        }

        private IEventAggregator EventAggregator { get; set; }

        private IMMFDataService mmfservice { get; set; }

        public MotionControllerdataStatus MCdata { get; set; }

        public void Start()
        {
            this.workerThread = new Thread(this.MainWorker) { IsBackground = true };
            this.Log().Info(@"Starting Motion Controller Data MMF Service");
            this.workerThread.Start();
        }

        public bool Stop()
        {
            this.endWork = true;
            const int MillisecondsTimeout = 100;
            return JoinThread(this.workerThread, MillisecondsTimeout);
        }

        private static bool JoinThread(Thread thread, int millisecondsTimeout)
        {
            return thread == null || thread.Join(millisecondsTimeout);
        }

        private void MainWorker()
        {
            while (!this.endWork)
            {
                if (bMaintenanceMode)
                {
                    MCdata = GetData();

                    if (MCdata != null)
                    {
                        this.EventAggregator.GetEvent<MMFMotionControllerdataStatusEvent>().Publish(MCdata);
                    }
                }
                
                Thread.Sleep(250);  // faster update to allow better handling
            }

            this.Log().Info(@"Exit Motion Controller Data main worker");
        }

        public MotionControllerdataStatus GetData()
        {
            const int FLATBUFFER_PERBLOCKSIZE = 4096;
            // get Data length
            int TotalInputIOIntLength = (int)nsMotionControllerdata.eInputIOdataDbl.MAX_INPUT_IO_DBL_ITEM;
            int TotalOutputIOIntLength = (int)nsMotionControllerdata.eOutputIOdataDbl.MAX_OUTPUT_IO_DBL_ITEM;
            int TotalPositiveLimitIntLength = (int)nsMotionControllerdata.eMotorPositiveLimitdataDbl.MAX_MOTOR_POSITIVE_LIMIT_DBL_ITEM;
            int TotalNegativeLimitIntLength = (int)nsMotionControllerdata.eMotorNegativeLimitdataDbl.MAX_MOTOR_NEGATIVE_LIMIT_DBL_ITEM;
            int TotalHomeIntLength = (int)nsMotionControllerdata.eMotorHomedataDbl.MAX_MOTOR_HOME_DBL_ITEM;
            int TotalAlarmIntLength = (int)nsMotionControllerdata.eMotorAlarmdataDbl.MAX_MOTOR_ALARM_DBL_ITEM;
            int TotalEnableIntLength = (int)nsMotionControllerdata.eMotorEnabledataDbl.MAX_MOTOR_ENABLE_DBL_ITEM;
            int TotalInPositionIntLength = (int)nsMotionControllerdata.eMotorInPositiondataDbl.MAX_MOTOR_IN_POSITION_DBL_ITEM;
            int TotalCurrentPositionDoubleLength = (int)nsMotionControllerdata.ePositiondataDbl.MAX_CURRENT_POSITION_DBL_ITEM;
            int TotalPositionErrorDoubleLength = (int)nsMotionControllerdata.ePositionErrordataDbl.MAX_POSITION_ERROR_DBL_ITEM;

            int intInputIOSize = sizeof(int);
            int intOutputIOSize = sizeof(int);
            int intPositiveLimitSize = sizeof(int);
            int intNegativeLimitSize = sizeof(int);
            int intHomeSize = sizeof(int);
            int intAlarmSize = sizeof(int);
            int intEnableSize = sizeof(int);
            int intInPositionSize = sizeof(int);
            int doubleCurrentPositionSize = sizeof(double);
            int doublePositionErrorSize = sizeof(double);
            int offset = 0;

            int iolength = intInputIOSize * TotalInputIOIntLength + intOutputIOSize * TotalOutputIOIntLength
                         + intPositiveLimitSize * TotalPositiveLimitIntLength + intNegativeLimitSize * TotalNegativeLimitIntLength
                         + intHomeSize * TotalHomeIntLength
                         + intAlarmSize * TotalAlarmIntLength + intEnableSize * TotalEnableIntLength + intInPositionSize * TotalInPositionIntLength
                         + doubleCurrentPositionSize * TotalCurrentPositionDoubleLength
                         + doublePositionErrorSize * TotalPositionErrorDoubleLength;
            
            byte[] Buffer;
            int FlatBufferMemoryBlocksRequired = (int)Math.Ceiling((double)iolength / FLATBUFFER_PERBLOCKSIZE);

            // get data from mmf
            Buffer = this.mmfservice.ReadMMFAllBytes(MMF_MC_FILE_NAME, FlatBufferMemoryBlocksRequired * FLATBUFFER_PERBLOCKSIZE);

            MotionControllerdataStatus MCdata = new MotionControllerdataStatus();

            // block copy to structure buffer
            // copy [int] block
            offset = 0;
            System.Buffer.BlockCopy(Buffer, offset, MCdata.IntInputIOData, 0, intInputIOSize * TotalInputIOIntLength);

            offset += intInputIOSize * TotalInputIOIntLength;
            System.Buffer.BlockCopy(Buffer, offset, MCdata.IntOutputIOData, 0, intOutputIOSize * TotalOutputIOIntLength);

            offset += intOutputIOSize * TotalOutputIOIntLength;
            System.Buffer.BlockCopy(Buffer, offset, MCdata.IntMotorPositiveLimitData, 0, intPositiveLimitSize * TotalPositiveLimitIntLength);

            offset += intPositiveLimitSize * TotalPositiveLimitIntLength;
            System.Buffer.BlockCopy(Buffer, offset, MCdata.IntMotorNegativeLimitData, 0, intNegativeLimitSize * TotalNegativeLimitIntLength);

            offset += intNegativeLimitSize * TotalNegativeLimitIntLength;
            System.Buffer.BlockCopy(Buffer, offset, MCdata.IntMotorHomeData, 0, intHomeSize * TotalHomeIntLength);

            offset += intHomeSize * TotalHomeIntLength;
            System.Buffer.BlockCopy(Buffer, offset, MCdata.IntMotorAlarmData, 0, intAlarmSize * TotalAlarmIntLength);

            offset += intAlarmSize * TotalAlarmIntLength;
            System.Buffer.BlockCopy(Buffer, offset, MCdata.IntMotorEnableData, 0, intEnableSize * TotalEnableIntLength);

            offset += intEnableSize * TotalEnableIntLength;
            System.Buffer.BlockCopy(Buffer, offset, MCdata.IntMotorInPositionData, 0, intInPositionSize * TotalInPositionIntLength);

            offset += intInPositionSize * TotalInPositionIntLength;
            System.Buffer.BlockCopy(Buffer, offset, MCdata.DoubleCurrentPositionData, 0, doubleCurrentPositionSize * TotalCurrentPositionDoubleLength);

            offset += doubleCurrentPositionSize * TotalCurrentPositionDoubleLength;
            System.Buffer.BlockCopy(Buffer, offset, MCdata.DoublePositionErrorData, 0, doublePositionErrorSize * TotalPositionErrorDoubleLength);

            return MCdata;
        }

        public void UpdateData(MotionControllerdataStatus status)
        {
        }

        public void OnMaintenanceMode(bool bMode)
        {

            bMaintenanceMode = bMode;
        }
    }
}