//--------------------------------------------------------------------------------------------------------------------
//<copyright file="MotorPositionDto.cs" company= "MIT">
//
// </copyright>
// <summary>
//   The MotorPositionDto is used to transfer the information from the MotorPositionTable to the application.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    using System;

    /// <summary>
    ///  The MotorPositionDto is used to transfer the information from the MotorPositionTable to the application.
    ///[Total Column in Table = "6")]
    /// </summary>
    [Serializable()]
    [Table(Name = "MotorPosition")]
    public class MotorPositionDto
    {
        #region Fields

        /// <summary>
        /// The Total value.
        /// </summary>
        private double _actualvalue;

        #endregion Fields

        #region Public Properties

        /// <summary>
        /// Gets or sets the Offset Value.
        /// </summary>
      //  [Column(Name = "Total Value")]
        public double ActualValue
        {
            get
            {
                return _actualvalue = CalculatedValue + OffsetValue;
            }
            set
            {
                _actualvalue = value;
            }
        }

        /// <summary>
        /// Gets or sets the ID.
        /// </summary>
        [Column(Name = "ID", IsPrimaryKey = false)]
        public long ID { get; set; }

        /// <summary>
        /// Gets or sets the Package Name.
        /// </summary>
        [Column(Name = "Package Name", IsPrimaryKey = true)]
        public string PackageName { get; set; }

        /// <summary>
        /// Gets or sets the Position Name.
        /// </summary>
        [Column(Name = "Position Name")]
        public string PositionName { get; set; }

        /// <summary>
        /// Gets or sets the Calculated Value.
        /// </summary>
        [Column(Name = "Calculated Value")]
        public double CalculatedValue { get; set; }

        /// <summary>
        /// Gets or sets the Offset Value.
        /// </summary>
        [Column(Name = "Offset Value")]
        public double OffsetValue { get; set; }

        /// <summary>
        /// Gets or sets the Speed Cut Off Value.
        /// </summary>
        [Column(Name = "Speed Cut Off Value")]
        public double SpeedCutOffValue { get; set; }

        #endregion Public Properties
    }
}