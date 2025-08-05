//--------------------------------------------------------------------------------------------------------------------
//<copyright file="MotorDto.cs" company= "MIT">
//
// </copyright>
// <summary>
//   The MotorDto is used to transfer the information from the MotorTable to the application.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    /// <summary>
    ///  The MotorDto is used to transfer the information from the MotorTable to the application.
    ///[Total Column in Table = "10")]
    /// </summary>

    [Table(Name = "Motor")]
    public class MotorDto
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the ID.
        /// </summary>
        [Column(Name = "ID", IsPrimaryKey = false)]
        public long ID { get; set; }

        /// <summary>
        /// Gets or sets the Module Name.
        /// </summary>
        [Column(Name = "Module Name", IsPrimaryKey = true)]
        public string ModuleName { get; set; }

        /// <summary>
        /// Gets or sets the Motor Name.
        /// </summary>
        [Column(Name = "Motor Name")]
        public string MotorName { get; set; }

        /// <summary>
        /// Gets or sets the Position Name.
        /// </summary>
        [Column(Name = "Position Name")]
        public string PositionName { get; set; }

        /// <summary>
        /// Gets or sets the Teach Enable.
        /// </summary>
        [Column(Name = "Teach Enable")]
        public bool TeachEnable { get; set; }

        /// <summary>
        /// Gets or sets the Save All Pkg.
        /// </summary>
        [Column(Name = "Save All Pkg")]
        public bool SaveAllPkg { get; set; }

        /// <summary>
        /// Gets or sets the Display Enable.
        /// </summary>
        [Column(Name = "Display Enable")]
        public bool DisplayEnable { get; set; }

        /// <summary>
        /// Gets or sets the Check Tolerence.
        /// </summary>
        [Column(Name = "Check Tolerence")]
        public bool CheckTolerence { get; set; }

        /// <summary>
        /// Gets or sets the Max Offset Value.
        /// </summary>
        [Column(Name = "Max Offset Value")]
        public double MaxOffsetValue { get; set; }

        /// <summary>
        /// Gets or sets the Min Offset Value.
        /// </summary>
        [Column(Name = "Min Offset Value")]
        public double MinOffsetValue { get; set; }

        #endregion Public Properties
    }
}