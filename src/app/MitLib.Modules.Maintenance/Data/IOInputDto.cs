// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IOInputDto.cs" company="MIT">
//
// </copyright>
// <summary>
//   The IOInputDto is used to transfer the information from the OutputTable to the application.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using MitLib.Infrastructure.Data;

namespace MitLib.Modules.Maintenance.Data
{
    /// <summary>
    ///     The IOInputDto is used to transfer the information from the InputTable to the application.
    /// </summary>
    ///

    [Table(Name = "Input")]
    public class IOInputDto
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        [Column(Name = "ID", IsPrimaryKey = false)]
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the Module.
        /// </summary>
        [Column(Name = "Module Name", IsPrimaryKey = true)]
        public string ModuleName { get; set; }

        /// <summary>
        /// Gets or sets the Input.
        /// </summary>
        [Column(Name = "Input")]
        public string InputName { get; set; }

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
        /// Gets or sets the Input Status.
        /// </summary>
       // [Column(Name = "", MapEnum = true)]
        public IOStatus InputStatus { get; set; }

        #endregion Public Properties
    }
}