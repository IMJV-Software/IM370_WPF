// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AlarmService.cs" company="">
//
// </copyright>
// <summary>
//   The alarm service.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Services
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.Models;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Threading;

    /// <summary>
    /// The alarm service.
    /// </summary>
    [Export(typeof(IAlarmService))]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public class AlarmService : IAlarmService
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

        private IList<AlarmDto> alarmdataList = new List<AlarmDto>();

        /// <summary>
        /// The alarm list.
        /// </summary>
        private readonly List<AlarmInfo> alarmList;

        /// <summary>
        /// Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator EventAggregator;

        /// <summary>
        /// Gets or sets the jam info service.
        /// </summary>
        private IMachineDataService<AlarmDto> JamInfoService;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="AlarmService"/> class.
        /// </summary>
        /// <param name="eventAggregator">
        /// The event aggregator.
        /// </param>
        /// <param name="jamInfoService">
        /// The jam info service.
        /// </param>
        [ImportingConstructor]
        public AlarmService(
            IEventAggregator eventAggregator,
            IMachineDataService<AlarmDto> jamInfoService)
        {
            EventAggregator = eventAggregator;
            JamInfoService = jamInfoService;
            //var evt = eventAggregator.GetEvent<MachineMessageReceivedEvent>();
           // evt.Subscribe(AlarmMachineMessageReceived, ThreadOption.PublisherThread);
            //evt.Subscribe(AlarmMachineMessageReceived, ThreadOption.UIThread);
            eventAggregator.GetEvent<AlarmUpdateEvent>().Subscribe(AlarmUpdateEventReceived, ThreadOption.UIThread);
            eventAggregator.GetEvent<InitializationDoneEvent>().Subscribe(OnInitializationDone, ThreadOption.UIThread);

            alarmList = new List<AlarmInfo>();
        }

        #endregion Constructors and Destructors

        #region Public Methods and Operators

        public IList<AlarmDto> GetAlarmDataList()
        {
            return alarmdataList;
        }

        /// <summary>
        /// The alarm machine message received.
        /// </summary>
        /// <param name="message">
        /// The message.
        /// </param>
        public void AlarmMachineMessageReceived(MachineMessage message)// not in use
        {
            var alarmMessage = message as AlarmMachineMessage;
            if (alarmMessage == null)
            {
                return;
            }

            if (alarmMessage.MessageType == MachineMessage.MachineMessageType.JamMessage)
            {
                AddAlarm(alarmMessage.Id);
            }
            else// warning msg
            {
                if (alarmMessage.State == 0)
                {
                    AddAlarm(alarmMessage.Id);
                }
                else
                {
                    RemoveAlarm(alarmMessage.Id);
                }
            }

           // this.Log().Debug(message.ToString());
        }

        /// <summary>
        /// The start.
        /// </summary>
        public void Start()
        {
            workerThread = new Thread(MainWorker) { IsBackground = true };
            this.Log().Info(@"Starting Wafer Info MMF Service");
            workerThread.Start();
        }

        public int Update(AlarmDto item)
        {
            return JamInfoService.Update(item);
        }

        #endregion Public Methods and Operators

        #region Methods

        /// <summary>
        /// The add alarm.
        /// </summary>
        /// <param name="id">
        /// The id.
        /// </param>
        private void AddAlarm(int id)
        {
            if (id <= 0)
            {
                return;
            }
            var a = alarmList.Find(x => x.Id == id);
            if (a == null)
            {
                var alarmInfo = JamInfoService.Find(id);
                if (alarmInfo == null)
                {
                    EventAggregator.GetEvent<AlarmIDMissingEvent>().Publish(id);
                    return;
                }
                a = new AlarmInfo(id, 1) { AlarmDto = alarmInfo };
                alarmList.Add(a);
                OnAlarmUpdate(new AlarmInfo(a));
            }
            else
            {
                this.Log().ErrorFormat("Duplicate entry {0}", id);
            }
        }

        /// <summary>
        /// The on alarm update.
        /// </summary>
        /// <param name="alarmInfo">
        /// The alarm info.
        /// </param>
        private void OnAlarmUpdate(AlarmInfo alarmInfo)
        {
            EventAggregator.GetEvent<AlarmDisplayEvent>().Publish(alarmInfo);
        }

        /// <summary>
        /// The remove alarm.
        /// </summary>
        /// <param name="id">
        /// The id.
        /// </param>
        private void RemoveAlarm(int id)
        {
            if (id <= 0)
            {
                return;
            }
            AlarmInfo a = alarmList.Find(x => x.Id == id);
            if (a != null)
            {
                alarmList.Remove(a);
                OnAlarmUpdate(new AlarmInfo(id, 0));
            }
            else
            {
                this.Log().ErrorFormat("Alarm can not be removed: {0}", id);
            }
        }

        private bool Stop()
        {
            endWork = true;
            const int MillisecondsTimeout = 100;
            return JoinThread(workerThread, MillisecondsTimeout);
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
            while (!endWork)
            {
                // IList<AlarmDto> alarmList = new List<AlarmDto>();
                alarmdataList = JamInfoService.FindAll();
                if (alarmdataList != null)
                {
                    Stop();
                }
            }

            this.Log().Info(@"Exit alarm main worker");
        }

        /// <summary>
        /// The alarm update event received.
        /// </summary>
        /// <param name="alarmInfo">
        /// The alarm info.
        /// </param>
        private void AlarmUpdateEventReceived(AlarmInfo alarmInfo)
        {
            if (alarmInfo.Id == -1)// for restart button for clear all alarma and warning message
            {
                // alarmList.Clear();
                ClearAllAlarm();
                OnAlarmUpdate(new AlarmInfo(alarmInfo));
                return;
            }
            else if (alarmInfo.Id == -2)// for reset alarm button for clear all alarm message
            {
                List<AlarmInfo> alist = new List<AlarmInfo>();
                foreach (AlarmInfo alarm in alarmList)
                {
                    alist.Add(alarm);
                }
                foreach (AlarmInfo alarm in alist)
                {
                    if (alarm.AlarmDto.AlarmType == AlarmType.Jam)
                    {
                        alarmList.Remove(alarm);
                    }
                }
                OnAlarmUpdate(new AlarmInfo(alarmInfo));
                return;
            }
            else
            {
                if (alarmInfo.State == 1)
                {
                    AddAlarm(alarmInfo.Id);
                }
                else
                {
                    RemoveAlarm(alarmInfo.Id);
                }
            }
        }

        /// <summary>
        /// Clear all alarm except system warning
        /// </summary>
        private void ClearAllAlarm()
        {
            List<AlarmInfo> alist = new List<AlarmInfo>();

            foreach (AlarmInfo alarm in alarmList)
            {
                alist.Add(alarm);
            }
            foreach (AlarmInfo alarm in alist)
            {
                if ((alarm.AlarmDto.AlarmType == AlarmType.Jam) || ((alarm.AlarmDto.AlarmType == AlarmType.Warning) && (alarm.AlarmDto.Id > 14)))
                {
                    alarmList.Remove(alarm);
                }
            }
        }

        private void OnInitializationDone(bool input)
        {
            Start();
        }

        #endregion Methods
    }
}