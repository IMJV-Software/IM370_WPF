// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StringMessageModule.cs" company="">
//
// </copyright>
// <summary>
//   The string message module.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.StringMessage
{
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Modularity;
    using MitLib.Infrastructure.Behavior;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Initialization;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.Models;
    using MitLib.Modules.StringMessage.Data;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Collections.Concurrent;

    /// <summary>
    ///
    /// </summary>
    //[ModuleExport(typeof(StringMessageModule))]
    [CustomModuleExport(typeof(StringMessageModule), ModuleNameEnum.InfraModuleNames)]
    public class StringMessageModule : IModule
    {
        #region Field

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        /// <summary>
        ///     The enum run mode state.
        /// </summary>
        private RunModeEnum enumrunmodeState;

        /// <summary>
        /// message service service
        /// </summary>
        private readonly IMachineDataService<MaintMessageDto> messageeservice;

        /// <summary>
        ///     The run mode state mapper.
        /// </summary>
        private readonly EnumMapper<RunModeEnum> runmodeStateMapper = new EnumMapper<RunModeEnum>();

        #endregion Field

        #region Constructors and Destructors

        /// <summary>
        /// The reci[e Page service
        /// </summary>
        /// <param name="eventAggregator"></param>
        /// <param name="?"></param>
        [ImportingConstructor]
        public StringMessageModule(IEventAggregator _eventAggregator, IMachineDataService<MaintMessageDto> _messageeservice)
        {
            messageeservice = _messageeservice;
            eventAggregator = _eventAggregator;
            eventAggregator.GetEvent<MachineMessageReceivedEvent>().Subscribe(OnMessageReceived, ThreadOption.PublisherThread);
            messagelist = messageeservice.FindAll();
        }

        #endregion Constructors and Destructors

        #region Public Properties

        // public MessageDisplay messagedisplay = new MessageDisplay();
        public PostMessageDisplay messagedisplay = new PostMessageDisplay();

        public ConcurrentQueue<PostMessageDisplay> msg_q = new ConcurrentQueue<PostMessageDisplay>(); 

        /// <summary>
        ///  the maintenance message list
        /// </summary>
        public IList<MaintMessageDto> messagelist { get; private set; }

        //RunModeEnum prerunmode = RunModeEnum.MCIDLE;

        #endregion Public Properties

        #region Public Methods and Operators

        /// <summary>
        /// The alarm machine message received.
        /// </summary>
        /// <param name="message">
        /// The message.
        /// </param>
        public void OnMessageReceived(MachineMessage message)
        {
            var strMessage = message as StringMachineMessage;
            if (strMessage == null)
            {
                return;
            }
            this.Log().Debug(message.ToString());

            string[] str;
            if (strMessage.Text != "")
            {
                str = strMessage.Text.Split(',');

                if (str.Length != 0)
                {
                    if (str[0] == StringMessageConstData.MC_MESSAGE_DISPLAY)
                    {
                        if (str.Length == 4)
                        {
                            PostMessageDisplay msg = new PostMessageDisplay();
                            msg.MsgNo = Convert.ToInt32(str[1]);
                            int wp = 0;
                            int lp = 0;
                            bool bwp = Int32.TryParse(str[2], out wp);
                            bool blp = Int32.TryParse(str[3], out lp);
                            if(bwp && blp)
                            {
                                msg.wp = wp;
                                msg.lp = lp;
                                if (msg.MsgNo == MessageConstantData.WM_ON_GENERAL_MESSAGE)
                                {
                                    //       fixed an id range for Display update event
                                    //       display update : 800-899
                                    if (msg.wp >= 800
                                        && msg.wp < 900) 
                                    {
                                        // for display update only
                                        this.eventAggregator.GetEvent<MachineMessageUpdateDisplayEvent>().Publish(msg);
                                    }
                                    else
                                    {
                                        // queue normal prompt mesage
                                        msg_q.Enqueue(msg);
                                        this.eventAggregator.GetEvent<MachineMessageDisplayEvent>().Publish(msg_q);
                                    }
                                }
                                else
                                {
                                    this.eventAggregator.GetEvent<MachineMessageOthersDisplayEvent>().Publish(msg);
                                }
                            }
                        }
                    }
                    else if (str[0] == StringMessageConstData.MC_IN_WAFER_UPDATE)
                    {
                        if (str.Length == 4)
                        {
                            int row = Convert.ToInt16(str[1]);
                            int col = Convert.ToInt16(str[2]);
                            short binCode = Convert.ToInt16(str[3]);
                            this.eventAggregator.GetEvent<WaferMapBinUpdateEvent>().Publish(new Tuple<int, int, short>(row, col, binCode));
                        }
                    }
                    else if (str[0] == StringMessageConstData.MC_WAFER_ISLAND_UPDATE)
                    {
                        if (str.Length == 2)
                        {
                            int nIsland = Convert.ToInt16(str[1]);

                            this.eventAggregator.GetEvent<MapIslandUpdateEvent>().Publish(nIsland);
                        }
                    }
                    else if (str[0] == StringMessageConstData.MC_WAFER_UPDATE_WITH_RESULT)
                    {
                        if (str.Length == 2)
                        {
                            bool bMapWithResult = false;

                            if (str[1] == "1")
                                bMapWithResult = true;

                            this.eventAggregator.GetEvent<MapUpdateWithResultEvent>().Publish(bMapWithResult);
                        }
                    }
                    else if (str[0] == StringMessageConstData.MC_IN_WAFER_DIE_MOVE)
                    {
                        if (str.Length == 3)
                        {
                            int row = Convert.ToInt16(str[1]);
                            int col = Convert.ToInt16(str[2]);
                            this.eventAggregator.GetEvent<WaferMapDieMoveDisplayEvent>().Publish(new Tuple<int, int>(row, col));
                        }
                    }
                    else if (str[0] == StringMessageConstData.MC_RJT_WAFER_UPDATE)
                    {
                        if (str.Length == 4)
                        {
                            int row = Convert.ToInt16(str[1]);
                            int col = Convert.ToInt16(str[2]);
                            short binCode = Convert.ToInt16(str[3]);
                            this.eventAggregator.GetEvent<RejectTrayMapBinUpdateEvent>().Publish(new Tuple<int, int, short>(row, col, binCode));
                        }
                    }
                    else if (str[0] == StringMessageConstData.MC_RJT_WAFER_DIE_MOVE)
                    {
                        if (str.Length == 3)
                        {
                            int row = Convert.ToInt16(str[1]);
                            int col = Convert.ToInt16(str[2]);
                            this.eventAggregator.GetEvent<RejectTrayMapDieMoveDisplayEvent>().Publish(new Tuple<int, int>(row, col));
                        }
                    }
                    else if (str[0] == StringMessageConstData.MAINTENANCEMODE_JOBDONE)// not in use, change to MMF
                    {
                        if (str.Length == 3)
                        {
                            string msg = str[1];
                            string success = str[2];
                            long msgid = Convert.ToInt64(msg);
                            string msgdetail = "";
                            if (success == "1")
                            {
                                msgdetail = ""; //clear message on success
                            }
                            else
                            {
                                msgdetail = GetMessage(msgid);// +" [" + success + "]";
                            }

                            this.eventAggregator.GetEvent<MaintenanceMessageDisplayEvent>().Publish(msgdetail);
                        }
                    }
                }
            }
          //  this.Log().Debug(message.ToString());
        }

        public string GetRunMode(string rundata)
        {
            if (rundata == "")
            {
                return "";
            }
            enumrunmodeState = (RunModeEnum)(Convert.ToInt32(rundata));
            return this.runmodeStateMapper.StringValue(this.enumrunmodeState);
        }

        /// <summary>
        ///     The initialize.
        /// </summary>
        public void Initialize()
        {
        }

        public string GetMessage(long msgid)
        {
            string str = "";
            foreach (MaintMessageDto msg in messagelist)
            {
                if (msg.MsgID == msgid)
                {
                    return msg.Msg;
                }
            }
            str = String.Format("No detail Message for MSGID = {0} in MaintMessage Table", msgid);
            return str;
        }

        #endregion Public Methods and Operators
    }
}