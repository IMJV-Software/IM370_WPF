using Microsoft.Practices.Prism.Events;
using Microsoft.Practices.Prism.Modularity;
using MitLib.Infrastructure.Data;
using MitLib.Infrastructure.Events;
using MitLib.Infrastructure.Initialization;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Threading;
using System.Collections.Concurrent;

namespace MitLib.Modules.MessageDisplay
{
    [CustomModuleExport(typeof(MessageProcessModule), ModuleNameEnum.InfraModuleNames)]
    public class MessageProcessModule : IModule
    {
        private readonly IEventAggregator eventAggregator;
        //private bool m_bEnter = false;
        //private Mutex muxProcessMsgBox = new Mutex();

        [ImportingConstructor]
        public MessageProcessModule(IEventAggregator _eventAggregator)
        {
            eventAggregator = _eventAggregator;
           // eventAggregator.GetEvent<MessageProcessEvent>().Subscribe(OnMessageProcess, ThreadOption.PublisherThread);
        }

        private void OnMessageProcess(ConcurrentQueue<PostMessageDisplay> msg_q)
        {
            //if (msg_q.Count == 0)
            //    return;
            //if (!m_bEnter)
            //{
            //    m_bEnter = true;
            //    while (msg_q.Count != 0)
            //    {
            //        PostMessageDisplay msg = msg_q.Dequeue();
            //        muxProcessMsgBox.WaitOne();
            //        eventAggregator.GetEvent<MachineMessageDisplayEvent>().Publish(msg);
            //        //ProcessMessageBox(msg);
            //        muxProcessMsgBox.ReleaseMutex();
            //    }
            //    m_bEnter = false;
            //}
        }

        public void Initialize()
        {
        }
    }
}