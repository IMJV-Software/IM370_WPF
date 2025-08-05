using MitLib.Infrastructure.Data;
using MitLib.Utility;
using System.Windows.Media;

namespace MitLib.Modules.Wafer.Data
{
    public class ULTRejectCode : ViewModelBase
    {
        public int RejectCount { get; set; }

        public Color Color
        {
            get { return GetValue(() => this.Color); }
            set
            {
                if (SetValue(() => this.Color, value))
                    ColorInt = MethodPool.ColorToInt(value);
            }
        }

        public int ColorInt { get; set; }
        public bool IsShow { get; set; }
        public string Description { get; set; }
    }
}