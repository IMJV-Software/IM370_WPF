//--------------------------------------------------------------------------------------------------------------------
//<copyright file="MaintMessageDto.cs" company= "MIT">
//
// </copyright>
// <summary>
//   The MaintMessageDto is used to transfer the information from the MaintMessageTable to the application.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using MitLib.Infrastructure.Data;

namespace MitLib.Modules.StringMessage.Data
{
    /// <summary>
    ///  The MaintMessageDto is used to transfer the information from the MaintMessageTable to the application.
    ///[Total Column in Table = "2")]
    /// </summary>

    [Table(Name = "MaintMessage")]
    public class MaintMessageDto
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the MsgID.
        /// </summary>
        [Column(Name = "MsgID", IsPrimaryKey = true)]
        public long MsgID { get; set; }

        /// <summary>
        /// Gets or sets the Msg.
        /// </summary>
        [Column(Name = "Msg")]
        public string Msg { get; set; }

        #endregion Public Properties
    }
}