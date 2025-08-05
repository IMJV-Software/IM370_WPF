//--------------------------------------------------------------------------------------------------------------------
//<copyright file="LotMessageStatisticsDto.cs" company= "MIT">
//
// </copyright>
// <summary>
//   The LotMessageStatisticsDto is used to transfer the information from the LotMessageStatisticsTable to the application.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using MitLib.Infrastructure.Data;

namespace MitLib.Modules.Reports.Data
{
    /// <summary>
    ///  The LotMessageStatisticsDto is used to transfer the information from the LotMessageStatisticsTable to the application.
    ///[Total Column in Table = "6")]
    /// </summary>

    [Table(Name = "Lot Message Statistics")]
    public class LotMessageStatisticsDto
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the Module Name.
        /// </summary>
        [Column(Name = "Module Name")]
        public string ModuleName { get; set; }

        /// <summary>
        /// Gets or sets the Message.
        /// </summary>
        [Column(Name = "Message")]
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the Count.
        /// </summary>
        [Column(Name = "Count")]
        public long Count { get; set; }

        /// <summary>
        /// Gets or sets the MTBM.
        /// </summary>
        [Column(Name = "MTBM")]
        public string MTBM { get; set; }

        /// <summary>
        /// Gets or sets the Lot Number.
        /// </summary>
        [Column(Name = "Lot Number", IsPrimaryKey = true)]
        public string LotNumber { get; set; }

        /// <summary>
        /// Gets or sets the Date Time.
        /// </summary>
        [Column(Name = "Date Time")]
        public string DateTime { get; set; }

        #endregion Public Properties
    }
}