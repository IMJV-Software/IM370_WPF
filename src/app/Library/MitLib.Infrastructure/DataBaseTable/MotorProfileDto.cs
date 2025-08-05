//--------------------------------------------------------------------------------------------------------------------
//<copyright file="MotorProfileDto.cs" company= "MIT">
//
// </copyright>
// <summary>
//   The MotorProfileDto is used to transfer the information from the MotorProfileTable to the application.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    /// <summary>
    ///  The MotorProfileDto is used to transfer the information from the MotorProfileTable to the application.
    ///[Total Column in Table = "34")]
    /// </summary>

    [Table(Name = "MotorProfile")]
    public class MotorProfileDto
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the ID.
        /// </summary>
        [Column(Name = "ID", IsPrimaryKey = true)]
        public long ID { get; set; }

        /// <summary>
        /// Gets or sets the Motor Name.
        /// </summary>
        [Column(Name = "Motor Name")]
        public string MotorName { get; set; }

        /// <summary>
        /// Gets or sets the Motor No.
        /// </summary>
        [Column(Name = "Motor No")]
        public long MotorNo { get; set; }

        /// <summary>
        /// Gets or sets the Type.
        /// </summary>
        [Column(Name = "Type")]
        public long Type { get; set; }

        /// <summary>
        /// Gets or sets the UPR.
        /// </summary>
        [Column(Name = "UPR")]
        public double UPR { get; set; }

        /// <summary>
        /// Gets or sets the PPR.
        /// </summary>
        [Column(Name = "PPR")]
        public double PPR { get; set; }

        /// <summary>
        /// Gets or sets the EPPR.
        /// </summary>
        [Column(Name = "EPPR")]
        public double EPPR { get; set; }

        /// <summary>
        /// Gets or sets the +ve Dir.
        /// </summary>
        [Column(Name = "+ve Dir")]
        public long PosveDir { get; set; }

        /// <summary>
        /// Gets or sets the Clk.
        /// </summary>
        [Column(Name = "Clk")]
        public long Clk { get; set; }

        /// <summary>
        /// Gets or sets the Home Mode.
        /// </summary>
        [Column(Name = "Home Mode")]
        public long HomeMode { get; set; }

        /// <summary>
        /// Gets or sets the Home Dir.
        /// </summary>
        [Column(Name = "Home Dir")]
        public long HomeDir { get; set; }

        /// <summary>
        /// Gets or sets the Index Logic.
        /// </summary>
        [Column(Name = "Index Logic")]
        public bool IndexLogic { get; set; }

        /// <summary>
        /// Gets or sets the ALM.
        /// </summary>
        [Column(Name = "ALM")]
        public bool ALM { get; set; }

        /// <summary>
        /// Gets or sets the INP.
        /// </summary>
        [Column(Name = "INP")]
        public bool INP { get; set; }

        /// <summary>
        /// Gets or sets the +EL.
        /// </summary>
        [Column(Name = "+EL")]
        public bool PosEL { get; set; }

        /// <summary>
        /// Gets or sets the -EL.
        /// </summary>
        [Column(Name = "-EL")]
        public bool NegEL { get; set; }

        /// <summary>
        /// Gets or sets the ORGI.
        /// </summary>
        [Column(Name = "ORGI")]
        public bool ORGI { get; set; }

        /// <summary>
        /// Gets or sets the RDY.
        /// </summary>
        [Column(Name = "RDY")]
        public bool RDY { get; set; }

        /// <summary>
        /// Gets or sets the EZ.
        /// </summary>
        [Column(Name = "EZ")]
        public bool EZ { get; set; }

        /// <summary>
        /// Gets or sets the SON.
        /// </summary>
        [Column(Name = "SON")]
        public bool SON { get; set; }

        /// <summary>
        /// Gets or sets the CLR.
        /// </summary>
        [Column(Name = "CLR")]
        public bool CLR { get; set; }

        /// <summary>
        /// Gets or sets the Const.
        /// </summary>
        [Column(Name = "Const")]
        public double Const { get; set; }

        /// <summary>
        /// Gets or sets the StartUp.
        /// </summary>
        [Column(Name = "StartUp")]
        public double StartUp { get; set; }

        /// <summary>
        /// Gets or sets the Cruise.
        /// </summary>
        [Column(Name = "Cruise")]
        public double Cruise { get; set; }

        /// <summary>
        /// Gets or sets the Acce.
        /// </summary>
        [Column(Name = "Acce")]
        public double Acce { get; set; }

        /// <summary>
        /// Gets or sets the Dec.
        /// </summary>
        [Column(Name = "Dec")]
        public double Dec { get; set; }

        /// <summary>
        /// Gets or sets the CardType.
        /// </summary>
        [Column(Name = "CardType")]
        public long CardType { get; set; }

        /// <summary>
        /// Gets or sets the SAcce.
        /// </summary>
        [Column(Name = "SAcce")]
        public double SAcce { get; set; }

        /// <summary>
        /// Gets or sets the SDec.
        /// </summary>
        [Column(Name = "SDec")]
        public double SDec { get; set; }

        /// <summary>
        /// Gets or sets the HomeLeaveSteps.
        /// </summary>
        [Column(Name = "HomeLeaveSteps")]
        public double HomeLeaveSteps { get; set; }

        /// <summary>
        /// Gets or sets the EncoderType.
        /// </summary>
        [Column(Name = "EncoderType")]
        public long EncoderType { get; set; }

        /// <summary>
        /// Gets or sets the Positive Soft Limit.
        /// </summary>
        [Column(Name = "Positive Soft Limit")]
        public double PositiveSoftLimit { get; set; }

        /// <summary>
        /// Gets or sets the Negative Soft Limit.
        /// </summary>
        [Column(Name = "Negative Soft Limit")]
        public double NegativeSoftLimit { get; set; }

        /// <summary>
        /// Gets or sets the CardNo.
        /// </summary>
        [Column(Name = "CardNo")]
        public long CardNo { get; set; }

        /// <summary>
        /// Gets or sets the Negative Limit status.
        /// </summary>
        // [Column(Name = "")]
        public IOStatus NLimitStatus { get; set; }

        /// <summary>
        /// Gets or sets the Home Sensor status.
        /// </summary>
        // [Column(Name = "")]
        public IOStatus HomeStatus { get; set; }

        /// <summary>
        /// Gets or sets the positive Limit status.
        /// </summary>
        // [Column(Name = "")]
        public IOStatus PLimitStatus { get; set; }

        /// <summary>
        /// Gets or sets the ready status.
        /// </summary>
        // [Column(Name = "")]
        public IOStatus ReadyStatus { get; set; }

        /// <summary>
        /// Gets or sets the Alarm status.
        /// </summary>
        // [Column(Name = "")]
        public IOStatus AlarmStatus { get; set; }

        /// <summary>
        /// Gets or sets the Alarm status.
        /// </summary>
        // [Column(Name = "")]
        public IOStatus InpositionStatus { get; set; }

        #endregion Public Properties

        public enum ControllerEnum
        {
            ACS_CONTROLLER = 20,
            TWINCAT = 21,
        }
    }
}