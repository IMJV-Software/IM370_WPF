// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ModuleDto.cs" company="MIT">
//
// </copyright>
// <summary>
//   The ModuleDto is used to transfer the information from the ModuleTable to the application.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    /// <summary>
    ///     The ModuleDto is used to transfer the information from the ModuleTable to the application.
    /// </summary>
    ///

    [Table(Name = "Module")]
    public class ModuleDto
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        [Column(Name = "ID", IsPrimaryKey = true)]
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the Module name.
        /// </summary>
        [Column(Name = "Module Name")]
        public string ModuleName { get; set; }

        /// <summary>
        /// Gets or sets the Input Status.
        /// </summary>
        // [Column(Name = "", MapEnum = true)]
        public IOStatus ModuleStatus { get; set; }

        #endregion Public Properties
    }
}