// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LotSpcMsgPageViewModel.cs" company="MIT">
// Copyright 2018 All Rights Reserved
// </copyright>
// <summary>
//
// </summary>
// <author> MIT-SGP\mqli </author>
// <date> 12/11/2018 </date>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.DataLog.ViewModels
{
    using Infrastructure.Models;
    using Microsoft.Practices.Prism;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Modules.DataLog.Properties;
    using MitLib.Utility.IniFiles;
    using Reports.Data;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Linq;
    using Microsoft.Practices.Prism.Commands;
    using System.Windows.Input;
    using MitLib.Utility;

    /// <summary>
    /// Defines the <see cref="LotSpcMsgPageViewModel" />
    /// </summary>
    [Export]
    public class LotSpcMsgPageViewModel : ViewModelBase, IHeaderInfoProvider<string>, IActiveAware
    {
        #region Fields & Constant

        #region Private Fields

        private bool m_isActive;

        private IniFile m_runtimIni = new IniFile(IniConstData.RUNTIME_INI);

        private IMachineDataService<LotMessageDto> m_lotMsgService;

        private IMachineDataService<AlarmDto> m_alarmService;

        private List<LotMessageInfo> m_lotMessage = new List<LotMessageInfo>();

        #endregion Private Fields

        #endregion Fields & Constant

        #region Constructor & Destructor

        [ImportingConstructor]
        public LotSpcMsgPageViewModel(IMachineDataService<LotMessageDto> _lotMsgService, IMachineDataService<AlarmDto> _alarmService)
        {
            m_lotMsgService = _lotMsgService;
            m_alarmService = _alarmService;
            cmdLoadPage = new DelegateCommand(OnLoadPage);
            cmdUnLoadPage = new DelegateCommand(onUnloadPage);
            IsViewStatistics = false;
        }

        #endregion Constructor & Destructor

        #region Public Properties

        public ICommand cmdLoadPage { get; set; }

        public ICommand cmdUnLoadPage { get; set; }

        public string HeaderInfo
        {
            get { return Resources.SubTHCurrentMsg; }
        }

        public ObservableCollection<LotMessageInfo> LotMsgList
        {
            get { return GetValue(() => LotMsgList); }
            set { SetValue(() => LotMsgList, value); }
        }


        /// <summary>
        /// Get and set the header of Type
        /// </summary>
        public string TypeName
        {
            get { return this.GetValue(() => this.TypeName); }

            set
            {
                this.SetValue(() => this.TypeName, value);
            }
        }

        /// <summary>
        /// Get and set the header of Date Time
        /// </summary>
        public string StartDateTimeName
        {
            get { return this.GetValue(() => this.StartDateTimeName); }

            set
            {
                this.SetValue(() => this.StartDateTimeName, value);
            }
        }
        public string EndDateTimeName
        {
            get { return this.GetValue(() => this.EndDateTimeName); }

            set
            {
                this.SetValue(() => this.EndDateTimeName, value);
            }
        }
        /// <summary>
        /// Get and set the Toggle button for statistics
        /// </summary>
        public bool IsViewStatistics
        {
            get { return this.GetValue(() => this.IsViewStatistics); }

            set
            {
                this.SetValue(() => this.IsViewStatistics, value);
                UpdateMessage(value);
            }
        }
        public string MsgLotNumber
        {
            get { return this.GetValue(() => this.MsgLotNumber); }

            set
            {
                this.SetValue(() => this.MsgLotNumber, value);
            }
        }
        #endregion 

        #region Active Page

        public bool IsActive
        {
            get { return m_isActive; }
            set
            {
                m_isActive = value;
            }
        }

        #endregion Public Properties

        #region Private Methods

        public string GetMessageCount(IList<LotMessageInfo> msglist, string msgid)
        {
            int msgcnt = 0;
            foreach (LotMessageInfo msg in msglist)
            {
                if (msg.MessageID == msgid)
                {
                    msgcnt++;
                }
            }
            return msgcnt.ToString();
        }

        /// <summary>
        /// The UpdateMessage
        /// </summary>
        private void UpdateMessage(bool bstatistics = false)
        {
            if (!RunTimeData.IsLotOpened())
            {
                MsgLotNumber = "";
                if (LotMsgList != null)
                {
                    LotMsgList.Clear();
                }
                return;
            }
            MsgLotNumber = String.Format("Lot Number[{0}]",RunTimeData.GetLotNumber());
            string currentlotstarttime = m_runtimIni.GetString("Lot Info", "StartTime", "0");
            IList<LotMessageDto> currentLotMsgList = m_lotMsgService.FindSome("Lot Start Date Time", currentlotstarttime);

            List<long> allID = new List<long>();
            List<long> distinctIDs = new List<long>();
            m_lotMessage.Clear();

            foreach (LotMessageDto msgDto in currentLotMsgList)
            {
                m_lotMessage.Add(new LotMessageInfo()
                {
                    MessageID = msgDto.MessageID.ToString(),
                    StartDateTime = MethodPool.GetDateTimeInDifferentFormat(msgDto.DateTime,"", DateFormat.DMY_TIME_FORMAT),
                    EndDateTime = MethodPool.GetDateTimeInDifferentFormat(msgDto.EndDateTime,"", DateFormat.DMY_TIME_FORMAT),
                });
                allID.Add(msgDto.MessageID);
            }
            distinctIDs = allID.Distinct().ToList();

            List<AlarmDto> alarmItems = new List<AlarmDto>();
            foreach (long id in distinctIDs)
            {
                alarmItems.Add(m_alarmService.Find(id));
            }

            AlarmDto alarmItem;
            foreach (LotMessageInfo lotMsg in m_lotMessage)
            {
                alarmItem = alarmItems.First(i => i.Id.ToString() == lotMsg.MessageID);
                lotMsg.ModuleName = alarmItem.ModuleName;
                lotMsg.Type = alarmItem.AlarmType.ToString();
                lotMsg.Message = alarmItem.MessageId + ":" + alarmItem.Message; ;
            }
            if (bstatistics)
            {
                List<LotMessageInfo> messageList = new List<LotMessageInfo>();
                foreach (LotMessageInfo msg in m_lotMessage)
                {
                    LotMessageInfo lotmsg = new LotMessageInfo();

                    lotmsg.Type = GetMessageCount(m_lotMessage, msg.MessageID);
                    lotmsg.ModuleName = msg.ModuleName;
                    lotmsg.Message = msg.Message;
                    lotmsg.MessageID = msg.MessageID;
                    lotmsg.StartDateTime = "";
                    lotmsg.EndDateTime = "";
                    int index = messageList.FindIndex(x => x.MessageID == msg.MessageID);
                    if (index < 0)
                    {
                        messageList.Add(lotmsg);
                    }
                }
                TypeName = "Count";
                StartDateTimeName = "";
                EndDateTimeName = "";

                LotMsgList = new ObservableCollection<LotMessageInfo>(messageList);
            }
            else
            {
                TypeName = "Type";
                StartDateTimeName = "Start Date Time";
                EndDateTimeName = "End Date Time";

                LotMsgList = new ObservableCollection<LotMessageInfo>(m_lotMessage);
            }
        }

        private void OnLoadPage()
        {
            if (IsActive)
            {
                IsViewStatistics = false;
            }
        }

        /// <summary>
        /// The onUnloadPage
        /// </summary>
        private void onUnloadPage()
        {
        }
        #endregion Private Methods

        #region Events & Delegates

        public event EventHandler IsActiveChanged;

        #endregion Events & Delegates
    }

    /// <summary>
    /// Defines the <see cref="LotMessage" />
    /// </summary>
    public class LotMessage : ViewModelBase
    {
        #region Constructor & Destructor

        public LotMessage()
        {
            ModuleName = Message = Type = StartDateTime = EndDateTime = string.Empty;
        }

        #endregion Constructor & Destructor

        #region Public Properties

        public string ModuleName
        {
            get { return GetValue(() => ModuleName); }
            set { SetValue(() => ModuleName, value); }
        }

        public long MsgId
        {
            get { return GetValue(() => MsgId); }
            set { SetValue(() => MsgId, value); }
        }

        public string MsgContent
        {
            get { return GetValue(() => MsgContent); }
            set { SetValue(() => MsgContent, value); }
        }

        public string Message
        {
            get { return GetValue(() => Message); }
            set { SetValue(() => Message, value); }
        }

        public string Type
        {
            get { return GetValue(() => Type); }
            set { SetValue(() => Type, value); }
        }

        public string StartDateTime
        {
            get { return GetValue(() => StartDateTime); }
            set { SetValue(() => StartDateTime, value); }
        }

        public string EndDateTime
        {
            get { return GetValue(() => EndDateTime); }
            set { SetValue(() => EndDateTime, value); }
        }

        #endregion Public Properties
    }
}