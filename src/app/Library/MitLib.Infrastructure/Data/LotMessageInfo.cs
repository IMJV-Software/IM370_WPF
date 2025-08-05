// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LotMessageInfo.cs" company="">
//
// </copyright>
// <summary>

// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;

namespace MitLib.Infrastructure.Data
{
    /// <summary>
    ///
    /// </summary>
    [Serializable()]
    public class LotMessageInfo : ViewModelBase
    {
        #region Constructors and Destructors

        public string ModuleName
        {
            get { return (GetValue(() => ModuleName)); }
            set { SetValue(() => ModuleName, value); }
        }

        public string Message
        {
            get { return (GetValue(() => Message)); }
            set { SetValue(() => Message, value); }
        }

        public string Type
        {
            get { return (GetValue(() => Type)); }
            set { SetValue(() => Type, value); }
        }

        public string StartDateTime
        {
            get { return (GetValue(() => StartDateTime)); }
            set { SetValue(() => StartDateTime, value); }
        }
        public string EndDateTime
        {
            get { return (GetValue(() => EndDateTime)); }
            set { SetValue(() => EndDateTime, value); }
        }
        public string MessageID
        {
            get { return (GetValue(() => MessageID)); }
            set { SetValue(() => MessageID, value); }
        }

        public LotMessageInfo(string module, string msgid, string msg, string type, string startdatetime, string enddatetime)
        {
            ModuleName = module;
            MessageID = msgid;
            Message = msg;
            Type = type;
            StartDateTime = startdatetime;
            EndDateTime = enddatetime;
        }

        public LotMessageInfo()
        {
            ModuleName = "";
            MessageID = "";
            Message = "";
            Type = "";
            StartDateTime = "";
            EndDateTime = "";
        }

        #endregion Constructors and Destructors
    }
}