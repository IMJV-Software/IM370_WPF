using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;

namespace MitLib.Infrastructure.Data
{
    public class MatrixRange
    {
        public short startX;
        public short startY;
        //
        public short endX;
        public short endY;
        //
        public short code;

        public string CmdString()
        {
            // formulate string for sending to handler
            return String.Format("{0},{1},{2},{3},{4}",
                                    startY, startX, endY, endX, code);
        }
    }
}
