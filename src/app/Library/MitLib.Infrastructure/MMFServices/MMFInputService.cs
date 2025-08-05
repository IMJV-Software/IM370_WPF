// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MMFInputService.cs" company="MIT">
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
    [Export(typeof(IMMFService<InputStatus>))]
    public class MMFInputService : IMMFService<InputStatus>
    {
        #region Fields
        private bool bMaintenanceMode = false;

        //private bool bDoorSwitchSnrCheck = false;
        //private IOStatus currentDoorState = IOStatus.Off;

        /// <summary>
        ///     The MachineServer will keep processing message until endWork is true.
        /// </summary>
        private bool endWork;

        /// <summary>
        ///     The worker thread.
        /// </summary>
        private Thread workerThread;

        public const string MMF_INPUT_FILE_NAME = "Global/InputIO";
        public const long MMF_INPUT_FILE_SIZE = 13000;

        // public const int ioststuslength = 101;
        // public const int ionamelength = 100;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="MMFDataService" /> class.
        /// </summary>
        /// <param name="eventAggregator">
        ///     The event aggregator.
        /// </param>
        /// <param name="streamProvider"></param>
        [ImportingConstructor]
        public MMFInputService(IMMFDataService _mmfservice, IEventAggregator eventAggregator)
        {
            this.mmfservice = _mmfservice;
            this.EventAggregator = eventAggregator;
            //this.EventAggregator.GetEvent<MachineDoorSwitchCheckEvent>().Subscribe(OnChedkDoorSwitch, ThreadOption.UIThread);
            this.EventAggregator.GetEvent<MachineMaintenanceModeEvent>().Subscribe(OnMaintenanceMode, ThreadOption.BackgroundThread);
            this.EventAggregator.GetEvent<MachineInputIODisplayEvent>().Subscribe(OnMaintenanceMode, ThreadOption.BackgroundThread);
        }

        ~MMFInputService()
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

        public List<InputStatus> InputStatusList { get; set; }

        #endregion Properties

        #region Public Methods and Operators

        /// <summary>
        /// Start thread
        /// </summary>
        public void Start()
        {
            //this.EventAggregator.GetEvent<MachineDoorSwitchSensorEvent>().Publish("OFF");
            this.workerThread = new Thread(this.MainWorker) { IsBackground = true };
            this.Log().Info(@"Starting Input MMF Service");
            this.workerThread.Start();
        }

        /// <summary>
        /// Stop Thread
        /// </summary>
        /// <returns></returns>
        public bool Stop()
        {
            Debug.WriteLine("\n Stop MMFInputService thread.");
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
                    InputStatusList = GetIOStatus();
                    if ((InputStatusList != null) && (InputStatusList.Count != 0))
                    {
                        this.EventAggregator.GetEvent<MMFInputStatusEvent>().Publish(InputStatusList);
                    }
                }
                //if (/*bDoorSwitchSnrCheck &&*/ (InputStatusList.Count !=0))// start up time can not get messsage from handler, so check here
                //{
                //    foreach (InputStatus input in InputStatusList)
                //    {
                //        if (input.GetInputName() == "X0104: Safety Door Switch Sensor")
                //        {
                //            if (currentDoorState != (IOStatus)input.Status)
                //            {
                //                var onOffStr = (IOStatus)input.Status == IOStatus.Off ? "OFF" : "ON";
                //                this.EventAggregator.GetEvent<MachineDoorSwitchSensorEvent>().Publish(onOffStr);
                //                //bDoorSwitchSnrCheck = false;
                //                break;
                //            }

                //            currentDoorState = (IOStatus)input.Status;

                //        }
                //        // can check other switch here
                //    }
                //    //bDoorSwitchSnrCheck = false;
                //}
                Thread.Sleep(419);
            }

            this.Log().Info(@"Exit main worker");
        }

        public List<InputStatus> GetIOStatus()
        {
            int iostatuslength = 0;
            int ionamelength = 0;
            int ioOnOfflength = 0;

            // get Data length
            InputStatus inputio = new InputStatus();
            ionamelength = inputio.InputName.Length;
            ioOnOfflength = inputio.Status.ToString().Length;
            iostatuslength = ionamelength + ioOnOfflength;//

            // byte[] inputname = new byte[ionamelength];//100
            byte[] ioStatus = new byte[iostatuslength];//101
                                                       // byte onoff;
            List<InputStatus> inputlist = new List<InputStatus>();
            byte[] Buffer = new byte[0];

            // get data from mmf
            try
            {
                Buffer = this.mmfservice.ReadMMFAllBytes(MMF_INPUT_FILE_NAME, MMF_INPUT_FILE_SIZE);
            }
            catch (Exception ex)
            {
                this.Log().Info(@"inputlist/n" + ex);
                return inputlist;
            }

            for (int i = 0; i < (Buffer.Length / iostatuslength); i++)
            {
                InputStatus iostatus = new InputStatus();

                this.mmfservice.CopyData(Buffer, iostatuslength * i, ioStatus, 0, iostatuslength);
                this.mmfservice.CopyData(ioStatus, 0 * i, iostatus.InputName, 0, ionamelength);
                iostatus.Status = ioStatus[ionamelength];
                if (iostatus.InputName[0] == '\0')
                {
                    continue;
                }
                inputlist.Add(iostatus);
            }
            return inputlist;
        }

        public void UpdateData(InputStatus status)
        {
        }

        //public void OnChedkDoorSwitch(string str)
        //{
        //    bDoorSwitchSnrCheck = true;
        //}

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