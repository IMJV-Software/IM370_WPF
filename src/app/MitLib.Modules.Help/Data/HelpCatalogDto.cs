// --------------------------------------------------------------------------------------------------------------------
// <copyright file="HelpCategoryDto.cs" company="MIT">
//
// </copyright>
// <summary>
//   The HelpCategoryDto is used to transfer the information from the ManualNavigation Table to the application.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Help.Data
{
    using MitLib.Infrastructure.Data;

    [Table(Name = "ManualNavigation")]
    public class HelpCatalogDto
    {
        #region Public Properties

        /// <summary>
        /// Gets and Sets the Manual Name
        /// </summary>
        [Column(Name = "Manual Name", IsPrimaryKey = true)]
        public string ManualName { get; set; }

        /// <summary>
        /// Gets and Sets the Chapter Names of each manual
        /// </summary>
        [Column(Name = "Chapter Name")]
        public string ChapterName { get; set; }

        /// <summary>
        /// Gets and Sets the saving addresses of chapters
        /// </summary>
        [Column(Name = "Chapter Path")]
        public string ChapterPath { get; set; }

        #endregion Public Properties
    }
}