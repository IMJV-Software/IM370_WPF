using MitLib.Infrastructure.Data;
using MitLib.Utility;
using System.Collections.Generic;
using System.Windows.Media;

namespace MitLib.Modules.Wafer.Data
{
    public class ULTModule : ViewModelBase
    {
        public ULTModule(int rejectCodeCount)
        {
            RejectCodes = new Dictionary<short, ULTRejectCode>();
            for (short i = 0; i < rejectCodeCount; i++)
            {
                RejectCodes.Add(i, new ULTRejectCode());
            }
        }

        public string ApplicationDescription { get; set; }

        public Color MainColor
        {
            get { return GetValue(() => this.MainColor); }
            set
            {
                if (SetValue(() => this.MainColor, value))
                    MainColorInt = MethodPool.ColorToInt(value);
            }
        }

        public short PCNo { get; set; }
        public short AppNo { get; set; }
        public int MainColorInt { get; set; }
        public bool IsShow { get; set; }
        public int TotalCount { get; set; }
        public Dictionary<short, ULTRejectCode> RejectCodes { get; set; }
    }
}