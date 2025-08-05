//--------------------------------------------------------------------------------------------------------------------
//<copyright file="LotMessageDto.cs" company= "MIT">
//
// </copyright>
// <summary>
//   The LotMessageDto is used to transfer the information from the LotMessageTable to the application.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Reports.Data
{
    using MitLib.Infrastructure.Data;

    /// <summary>
    ///  The LotMessageDto is used to transfer the information from the LotMessageTable to the application.
    ///[Total Column in Table = "5")]
    /// </summary>

    [Table(Name = "Lot Message")]
    public class LotMessageDto
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the Lot Number.
        /// </summary>
        [Column(Name = "Lot Number", IsPrimaryKey = false)]
        public string LotNumber { get; set; }

        /// <summary>
        /// Gets or sets the Lot Start Date Time.
        /// </summary>
        [Column(Name = "Lot Start Date Time", IsPrimaryKey = true)]
        public string LotStartDateTime { get; set; }

        /// <summary>
        /// Gets or sets the Date Time.
        /// </summary>
        [Column(Name = "Date Time")]
        public string DateTime { get; set; }

        /// <summary>
        /// Gets or sets the End Date Time.
        /// </summary>
        [Column(Name = "End Date Time")]
        public string EndDateTime { get; set; }

        /// <summary>
        /// Gets or sets the Message ID.
        /// </summary>
        [Column(Name = "Message ID")]
        public long MessageID { get; set; }

        #endregion Public Properties
    }
}