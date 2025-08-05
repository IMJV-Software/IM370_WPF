// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MotorStatus.cs" company="MIT">
//
// </copyright>
// <summary>

// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    /// <summary>
    ///     MotorStatus is read from Share momery file.
    /// </summary>
    public class MotorStatus
    {
        #region Public Properties

        /// <summary>
        /// Gets and sets Negative limit status
        /// </summary>
        public byte NegLimHit { get; set; }

        /// <summary>
        /// Gets and sets positive limit status
        /// </summary>
        public byte PosLimHit { get; set; }

        /// <summary>
        /// Gets and sets home status
        /// </summary>
        public byte Homed { get; set; }

        /// <summary>
        /// Gets and sets servo ready status
        /// </summary>
        public byte ServoReady { get; set; }

        /// <summary>
        /// Gets and sets servo alarm status
        /// </summary>
        public byte ServoAlarm { get; set; }

        /// <summary>
        /// Gets and sets Inposition
        /// </summary>
        public byte InPosition { get; set; }

        /// <summary>
        /// Gets and sets Motor On off status
        /// </summary>
        public byte MtrOn { get; set; }

        /// <summary>
        /// Gets and sets motor current on/off status
        /// </summary>
        public byte MtrCurOnOff { get; set; } // array to store motor On/Off States before maintenance mode

        /// <summary>
        /// Gets and sets Motor position status
        /// </summary>
        public double MtrPos { get; set; }

        /// <summary>
        /// Gets and sets Pos error status
        /// </summary>
        public double PosErr { get; set; }

        /// <summary>
        /// Gets and sets Motion status
        /// </summary>
        public ushort MotionStatus { get; set; }

        /// <summary>
        /// Gets and sets motor IO status
        /// </summary>
        public ushort IOStatus { get; set; }

        /// <summary>
        /// Gets and sets motor number
        /// </summary>
        public int MtrNo { get; set; }        // motor no wrt the type of card used

        /// <summary>
        /// Gets and sets motor type
        /// </summary>
        public int MtrType { get; set; }      // servo or stepper, with or without encoder feedback

        /// <summary>
        /// Gets and sets motor current position
        /// </summary>
        public int MtrCurPos { get; set; }   // array to store motor position before maintenance mode

        /// <summary>
        /// Gets and sets motor name
        /// </summary>
        public byte[] MotorName = new byte[104];

        public string GetMotorName()
        {
            string response = string.Empty;

            foreach (byte b in MotorName)
            {
                if ((char)b == '\0')
                {
                    break;
                }
                response += (char)b;
            }

            return response;
        }

        #endregion Public Properties
    }
}