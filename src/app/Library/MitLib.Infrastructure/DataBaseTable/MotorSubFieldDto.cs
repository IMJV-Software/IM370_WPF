//--------------------------------------------------------------------------------------------------------------------
//<copyright file="MotorSubFieldDto.cs" company= "MIT">
//
// </copyright>
// <summary>
//   The MotorSubFieldDto is used to transfer the information from the MotorSubFieldTable to the application.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    /// <summary>
    ///  The MotorSubFieldDto is used to transfer the information from the MotorSubFieldTable to the application.
    ///[Total Column in Table = "4")]
    /// </summary>

    [Table(Name = "MotorSubField")]
    public class MotorSubFieldDto
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the ID.
        /// </summary>
        [Column(Name = "ID", IsPrimaryKey = false)]
        public double ID { get; set; }

        /// <summary>
        /// Gets or sets the Position Name.
        /// </summary>
        [Column(Name = "Position Name", IsPrimaryKey = true)]
        public string PositionName { get; set; }

        /// <summary>
        /// Gets or sets the SubFieldPosName.
        /// </summary>
        [Column(Name = "SubFieldPosName")]
        public string SubFieldPosName { get; set; }

        /// <summary>
        /// Gets or sets the SubFieldPos.
        /// </summary>
        [Column(Name = "SubFieldPos")]
        public double SubFieldPos { get; set; }

        #endregion Public Properties
    }
}