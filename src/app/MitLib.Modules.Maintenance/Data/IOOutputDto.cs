// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IOOutputDto.cs" company="MIT">
//
// </copyright>
// <summary>
//   The IOOutputDto is used to transfer the information from the OutputTable to the application.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using MitLib.Infrastructure.Data;

namespace MitLib.Modules.Maintenance.Data
{
    /// <summary>
    ///     The IOOutputDto is used to transfer the information from the OutputTable to the application.
    /// </summary>
    ///

    [Table(Name = "Output")]
    public class IOOutputDto
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        [Column(Name = "ID", IsPrimaryKey = false)]
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the Output.
        /// </summary>
        [Column(Name = "Module Name", IsPrimaryKey = true)]
        public string ModuleName { get; set; }

        /// <summary>
        /// Gets or sets the Output.
        /// </summary>
        [Column(Name = "Output")]
        public string OutputName { get; set; }

        /// <summary>
        /// Gets or sets the message id.
        /// </summary>
        [Column(Name = "Enable Check")]
        public string EnableCheck { get; set; }

        /// <summary>
        /// Gets or sets the Display Disable.
        /// </summary>
        [Column(Name = "Display Disable")]
        public string DisplayDisable { get; set; }

        [Column(Name = "Slave ID")]
        public long SlaveID { get; set; }

        [Column(Name = "Point No")]
        public long PointNo { get; set; }

        /// <summary>
        /// Gets or sets the Output Status.
        /// </summary>
        // [Column(Name = "", MapEnum = true)]
        public IOStatus OutputStatus { get; set; }

        #endregion Public Properties
    }
}